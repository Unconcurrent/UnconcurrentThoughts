import json
import statistics


def measurement_samples(blocks):
 metrics={}
 for block in blocks:
  for measurement in block['measurements']:
   metrics.setdefault(measurement['name'],[]).extend(sample['ms'] for sample in measurement['samples'])
 same_sets=[set(block.get('sameApiOperations',[])) for block in blocks]
 if any(group!=same_sets[0] for group in same_sets):
  raise RuntimeError('API equivalence differs between blocks')
 for name in sorted(same_sets[0]):
  if name+'.optimized' in metrics:
   raise RuntimeError('Identical APIs must have one measured population')
  metrics[name+'.optimized']=list(metrics[name+'.ordinary'])
 return metrics


def main_medians(blocks):
 metrics=measurement_samples(blocks)
 metrics['Insert200000']=[sample['ms'] for block in blocks for sample in block['inserts']]
 metrics['Prepare']=[block['compile']['ms'] for block in blocks]
 metrics['Index']=[block['indexMs'] for block in blocks]
 return {name:statistics.median(samples) for name,samples in metrics.items()}


def file_medians(blocks):
 for block in blocks:
  if block['scale']!=100 or block['initialFileBytes']!=6553600:
   raise RuntimeError('Unexpected file-edit sizes')
 return {name:statistics.median(samples) for name,samples in measurement_samples(blocks).items()}


def best_variant(ordinary,alternative):
 return (ordinary,'ordinary') if ordinary<=alternative else (alternative,'alternative')


volatile_mongo_keys={'$db','lsid','$clusterTime','operationTime','namespace','queryHash',
                     'nss','planCacheShapeHash','planCacheKey','queryShapeHash','serverInfo',
                     'serverParameters'}
def public_mongo_value(value):
 if isinstance(value,dict):
  return {key:public_mongo_value(item) for key,item in value.items() if key not in volatile_mongo_keys}
 if isinstance(value,list):return [public_mongo_value(item) for item in value]
 return value

def public_block(engine,block):
 fields=('engine','rows','iterations','sameApiOperations','indexMs','runtime','logicalCpus',
         'bodyChars','inserts','compile','measurements','correctness')
 result={key:block[key] for key in fields}
 if engine=='mongo':
  settings=('Server','Driver','WriteConcern','ReadConcern','ReadPreference','WriteTransactions','Deployment')
  result['settings']={key:block['settings'][key] for key in settings}
  result['plans']=[{'name':plan['name'],
                    'command':public_mongo_value(json.loads(plan['command'])),
                    'plan':public_mongo_value(json.loads(plan['plan']))}
                   for plan in block['plans']]
 else:
  result['settings']=block['settings']
  result['plans']=block['plans']
 return result



def public_file_block(block):
 fields=('engine','iterations','scale','initialFileBytes','operations','runtime','measurements','correctness')
 result={key:block[key] for key in fields}
 result['settings']={key:value for key,value in block['settings'].items()
                     if key not in ('Connection','Files','Storage')}
 return result
