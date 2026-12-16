import sys,json,statistics
from pathlib import Path
from collections import defaultdict
here=Path(__file__).resolve().parent
outputs={"comparison":([],[]),"engines":([],[])}
def fmt(value): return f"{value:.3f}" if value is not None else "omitted"
for filename in sys.argv[1:]:
    p=Path(filename); samples=defaultdict(list); admissions={}; omitted=[]; env=[]; wire=[]
    lines=p.read_text().splitlines()
    kind="engines" if any(line.startswith("PASS typed-json complete") for line in lines) else "comparison"
    if kind=="comparison" and not any(line.startswith("PASS formatted output") for line in lines): raise SystemExit(str(p)+": observation did not complete")
    rows,report=outputs[kind]
    for line in lines:
        if line.startswith("ENV "): env.append(line)
        if line.startswith("OMITTED "): omitted.append(line)
        if line.startswith("WIRE "): wire.append(line)
        if line.startswith(("SAMPLE ","OUTPUT_CASE ")):
            data=dict(part.split("=",1) for part in line.split()[1:])
            if line.startswith("OUTPUT_CASE "): admissions[data["name"]]=data["indirect-wire-match"]
            else: samples[data["case"],data["operation"],data["engine"]].append(data)
    route="generated" if any("route=generated" in line for line in env) else "ordinary"
    cells={}
    for key,values in samples.items():
        if len(values)!=5 or {int(v["sample"]) for v in values} != set(range(5)): raise SystemExit("Incomplete samples "+str(key))
        times=[float(v["us"]) for v in values]; allocations=[float(v["bytes"]) for v in values]
        cells[key]={"median_us":statistics.median(times),"min_us":min(times),"max_us":max(times),"bytes":statistics.median(allocations)}
    report.extend(["\n"+route+": "+str(len(cells))+" cells, "+str(sum(len(v) for v in samples.values()))+" samples",*env])
    if kind=="engines":
        # Every engine beside SoloDB direct on the same input; time and bytes relative to SoloDB.
        report.extend(["\n| Case | Operation | Engine | Median us | Min-max us | Bytes | Time/SoloDB | Bytes/SoloDB |","|---|---|---|---:|---|---:|---:|---:|"])
        for case,operation,engine in cells:
            c=cells[case,operation,engine]; s=cells.get((case,operation,"solodb"))
            if s is None: raise SystemExit("Missing solodb "+str((case,operation)))
            time_ratio=c["median_us"]/s["median_us"]; byte_ratio=c["bytes"]/s["bytes"] if s["bytes"] else None
            rows.append({"route":route,"case":case,"operation":operation,"engine":engine,**c,"time_vs_solodb":time_ratio,"bytes_vs_solodb":byte_ratio})
            report.append(f"| {case} | {operation} | {engine} | {c['median_us']:.3f} | {c['min_us']:.3f}-{c['max_us']:.3f} | {c['bytes']:.1f} | {time_ratio:.2f} | {fmt(byte_ratio)} |")
        report.extend(["\nWire output (exact-solo=False marks a different escaping policy, not a different value):",*wire])
        continue
    report.extend(["\n| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |","|---|---|---:|---:|---:|---:|---:|---|---|"])
    for case,operation in dict.fromkeys((key[0],key[1]) for key in cells):
        d=cells.get((case,operation,"direct")); i=cells.get((case,operation,"indirect"))
        if d is None: raise SystemExit("Missing direct "+str((case,operation)))
        if operation.startswith("write") and i is not None and admissions.get(case)!="True": raise SystemExit("Unadmitted wire match "+case)
        ratio=d["median_us"]/i["median_us"] if i else None
        row={"route":route,"case":case,"operation":operation,"direct":d,"indirect":i,"ratio":ratio}; rows.append(row)
        report.append(f"| {case} | {operation} | {fmt(d['median_us'])} | {fmt(i['median_us']) if i else 'omitted'} | {fmt(ratio)} | {d['bytes']:.1f} | {i['bytes'] if i else 'omitted'} | {d['min_us']:.3f}-{d['max_us']:.3f} | {str(i['min_us'])+'-'+str(i['max_us']) if i else 'omitted'} |")
    report.extend(["\nActual omissions:",*omitted])
for name,(rows,report) in outputs.items():
    if not rows: continue
    (here/(name+".json")).write_text(json.dumps(rows,indent=2))
    (here/(name+".md")).write_text("\n".join(report)+"\n")
    if name=="comparison":
        for row in rows:
            if row['case']=='output-model': print(json.dumps(row))
        print('Matched rows',sum(row['ratio'] is not None for row in rows),'direct-only rows',sum(row['ratio'] is None for row in rows))
    else: print('Engine rows',len(rows))
