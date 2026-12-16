
ordinary: 164 cells, 820 samples
ENV runtime=.NET 10.0.16 platform=linux-x64 dynamic=True route=ordinary solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |
|---|---|---:|---:|---:|---:|---:|---|---|
| decimal-output-0 | write-utf16 | 0.219 | 0.268 | 0.817 | 304.0 | 344.0 | 0.212-0.317 | 0.263-0.331 |
| decimal-output-0 | write-utf8 | 0.204 | 0.206 | 0.990 | 184.0 | 224.0 | 0.143-0.220 | 0.187-0.247 |
| decimal-output-1 | write-utf16 | 0.226 | 0.304 | 0.743 | 304.0 | 344.0 | 0.219-0.367 | 0.301-0.34 |
| decimal-output-1 | write-utf8 | 0.153 | 0.240 | 0.638 | 184.0 | 224.0 | 0.150-0.154 | 0.23-0.267 |
| decimal-output-2 | write-utf16 | 0.246 | 0.355 | 0.693 | 320.0 | 360.0 | 0.243-0.263 | 0.34-0.358 |
| decimal-output-2 | write-utf8 | 0.166 | 0.281 | 0.591 | 184.0 | 224.0 | 0.163-0.272 | 0.277-0.286 |
| decimal-output-3 | write-utf16 | 0.076 | 0.161 | 0.472 | 328.0 | 368.0 | 0.068-0.597 | 0.157-0.172 |
| decimal-output-3 | write-utf8 | 0.063 | 0.165 | 0.382 | 192.0 | 232.0 | 0.061-0.064 | 0.155-0.171 |
| decimal-output-4 | write-utf16 | 0.079 | 0.206 | 0.383 | 344.0 | 384.0 | 0.073-0.080 | 0.195-0.217 |
| decimal-output-4 | write-utf8 | 0.068 | 0.213 | 0.319 | 200.0 | 240.0 | 0.066-0.069 | 0.21-0.217 |
| decimal-output-5 | write-utf16 | 0.105 | 0.233 | 0.451 | 368.0 | 408.0 | 0.099-0.245 | 0.228-0.245 |
| decimal-output-5 | write-utf8 | 0.090 | 0.236 | 0.381 | 208.0 | 248.0 | 0.086-0.094 | 0.23-0.249 |
| decimal-output-6 | write-utf16 | 0.079 | 0.189 | 0.418 | 368.0 | 408.0 | 0.075-0.084 | 0.183-0.201 |
| decimal-output-6 | write-utf8 | 0.063 | 0.185 | 0.341 | 208.0 | 248.0 | 0.062-0.065 | 0.183-0.199 |
| decimal-output-7 | write-utf16 | 0.094 | 0.228 | 0.412 | 360.0 | 400.0 | 0.090-0.121 | 0.224-0.261 |
| decimal-output-7 | write-utf8 | 0.084 | 0.238 | 0.353 | 208.0 | 248.0 | 0.082-0.088 | 0.237-0.263 |
| output-byte | write-utf16 | 0.070 | 0.138 | 0.507 | 312.0 | 352.0 | 0.067-0.104 | 0.131-0.196 |
| output-byte | write-utf8 | 0.056 | 0.142 | 0.394 | 184.0 | 224.0 | 0.054-0.330 | 0.133-0.185 |
| output-sbyte | write-utf16 | 0.070 | 0.133 | 0.526 | 312.0 | 352.0 | 0.065-0.105 | 0.13-0.178 |
| output-sbyte | write-utf8 | 0.055 | 0.137 | 0.401 | 184.0 | 224.0 | 0.053-0.123 | 0.132-0.177 |
| output-int16 | write-utf16 | 0.066 | 0.140 | 0.471 | 320.0 | 360.0 | 0.066-0.116 | 0.136-0.2 |
| output-int16 | write-utf8 | 0.054 | 0.143 | 0.378 | 184.0 | 224.0 | 0.053-0.091 | 0.133-0.178 |
| output-uint16 | write-utf16 | 0.069 | 0.156 | 0.442 | 312.0 | 352.0 | 0.064-0.108 | 0.142-0.182 |
| output-uint16 | write-utf8 | 0.058 | 0.131 | 0.443 | 184.0 | 224.0 | 0.052-0.092 | 0.128-0.424 |
| output-int32 | write-utf16 | 0.073 | 0.167 | 0.437 | 328.0 | 368.0 | 0.067-0.106 | 0.164-0.21 |
| output-int32 | write-utf8 | 0.055 | 0.176 | 0.312 | 192.0 | 232.0 | 0.054-0.096 | 0.167-0.21 |
| output-uint32 | write-utf16 | 0.074 | 0.157 | 0.471 | 328.0 | 368.0 | 0.071-0.110 | 0.155-0.216 |
| output-uint32 | write-utf8 | 0.056 | 0.166 | 0.337 | 192.0 | 232.0 | 0.053-0.104 | 0.163-0.214 |
| output-int64 | write-utf16 | 0.094 | 0.201 | 0.468 | 344.0 | 384.0 | 0.080-0.725 | 0.197-0.241 |
| output-int64 | write-utf8 | 0.067 | 0.220 | 0.305 | 200.0 | 240.0 | 0.065-0.104 | 0.212-0.266 |
| output-uint64 | write-utf16 | 0.081 | 0.203 | 0.399 | 344.0 | 384.0 | 0.079-0.143 | 0.2-0.246 |
| output-uint64 | write-utf8 | 0.066 | 0.221 | 0.299 | 200.0 | 240.0 | 0.064-0.104 | 0.215-0.256 |
| output-intptr | write-utf16 | 0.074 | 0.159 | 0.465 | 328.0 | 368.0 | 0.067-0.107 | 0.155-0.201 |
| output-intptr | write-utf8 | 0.059 | 0.163 | 0.362 | 192.0 | 232.0 | 0.055-0.111 | 0.162-0.219 |
| output-uintptr | write-utf16 | 0.076 | 0.174 | 0.437 | 328.0 | 368.0 | 0.074-0.353 | 0.163-0.205 |
| output-uintptr | write-utf8 | 0.059 | 0.173 | 0.341 | 192.0 | 232.0 | 0.059-0.106 | 0.171-0.215 |
| output-single | write-utf16 | 0.088 | 0.146 | 0.603 | 312.0 | 352.0 | 0.081-0.203 | 0.142-0.189 |
| output-single | write-utf8 | 0.084 | 0.143 | 0.587 | 184.0 | 224.0 | 0.071-0.115 | 0.142-0.222 |
| output-double | write-utf16 | 0.090 | 0.146 | 0.616 | 312.0 | 352.0 | 0.086-0.129 | 0.143-0.215 |
| output-double | write-utf8 | 0.074 | 0.143 | 0.517 | 184.0 | 224.0 | 0.070-0.110 | 0.14-0.206 |
| output-single-general | write-utf16 | 0.200 | omitted | omitted | 328.0 | omitted | 0.194-0.525 | omitted |
| output-single-general | write-utf8 | 0.180 | omitted | omitted | 192.0 | omitted | 0.179-0.187 | omitted |
| output-double-general | write-utf16 | 0.204 | omitted | omitted | 352.0 | omitted | 0.203-0.223 | omitted |
| output-double-general | write-utf8 | 0.184 | omitted | omitted | 200.0 | omitted | 0.183-0.195 | omitted |
| output-half | write-utf16 | 0.189 | omitted | omitted | 312.0 | omitted | 0.181-0.242 | omitted |
| output-half | write-utf8 | 0.174 | omitted | omitted | 184.0 | omitted | 0.172-0.222 | omitted |
| output-char | write-utf16 | 0.068 | 0.144 | 0.472 | 312.0 | 352.0 | 0.065-0.104 | 0.139-0.184 |
| output-char | write-utf8 | 0.054 | 0.139 | 0.388 | 184.0 | 224.0 | 0.053-0.091 | 0.128-0.173 |
| output-bigint-inline | write-utf16 | 0.097 | 0.341 | 0.284 | 344.0 | 560.0 | 0.095-0.132 | 0.329-0.385 |
| output-bigint-inline | write-utf8 | 0.083 | 0.305 | 0.272 | 216.0 | 432.0 | 0.082-0.123 | 0.305-0.785 |
| output-bigint-wide | write-utf16 | 0.286 | omitted | omitted | 432.0 | omitted | 0.279-0.298 | omitted |
| output-bigint-wide | write-utf8 | 0.269 | omitted | omitted | 272.0 | omitted | 0.268-0.272 | omitted |
| output-boolean | write-utf16 | 0.065 | 0.089 | 0.730 | 312.0 | 336.0 | 0.062-0.098 | 0.087-0.131 |
| output-boolean | write-utf8 | 0.051 | 0.083 | 0.614 | 184.0 | 208.0 | 0.050-0.100 | 0.082-0.124 |
| guid | write-utf16 | 0.120 | 0.147 | 0.816 | 384.0 | 512.0 | 0.104-0.148 | 0.145-0.216 |
| guid | write-utf8 | 0.095 | 0.149 | 0.638 | 216.0 | 344.0 | 0.091-0.136 | 0.142-0.553 |
| guid | read-utf16 | 0.052 | 0.164 | 0.317 | 0.0 | 200.0 | 0.051-0.092 | 0.162-0.205 |
| guid | read-utf8 | 0.051 | 0.191 | 0.267 | 0.0 | 200.0 | 0.051-0.087 | 0.184-0.213 |
| base64-0 | write-utf16 | 0.077 | 0.106 | 0.726 | 312.0 | 344.0 | 0.066-0.111 | 0.096-0.154 |
| base64-0 | write-utf8 | 0.059 | 0.099 | 0.596 | 184.0 | 216.0 | 0.055-0.095 | 0.087-0.128 |
| base64-0 | read-utf16 | 0.038 | 0.113 | 0.336 | 0.0 | 128.0 | 0.038-0.071 | 0.11-0.148 |
| base64-0 | read-utf8 | 0.037 | 0.122 | 0.303 | 0.0 | 128.0 | 0.037-0.070 | 0.105-0.157 |
| base64-3 | write-utf16 | 0.075 | 0.137 | 0.547 | 320.0 | 384.0 | 0.069-0.084 | 0.137-0.141 |
| base64-3 | write-utf8 | 0.062 | 0.134 | 0.463 | 184.0 | 248.0 | 0.059-0.064 | 0.131-0.142 |
| base64-3 | read-utf16 | 0.046 | 0.130 | 0.354 | 32.0 | 168.0 | 0.046-0.573 | 0.13-0.139 |
| base64-3 | read-utf8 | 0.050 | 0.144 | 0.347 | 32.0 | 168.0 | 0.049-0.050 | 0.144-0.183 |
| base64-64 | write-utf16 | 0.103 | 0.224 | 0.460 | 488.0 | 720.0 | 0.097-0.117 | 0.223-0.457 |
| base64-64 | write-utf8 | 0.080 | 0.270 | 0.296 | 272.0 | 504.0 | 0.078-0.093 | 0.26-0.278 |
| base64-64 | read-utf16 | 0.161 | 0.382 | 0.421 | 88.0 | 392.0 | 0.160-0.166 | 0.377-0.391 |
| base64-64 | read-utf8 | 0.138 | 0.394 | 0.350 | 88.0 | 392.0 | 0.135-0.167 | 0.386-0.44 |
| base64-4096 | write-utf16 | 2.714 | 4.183 | 0.649 | 27368.0 | 38632.0 | 2.423-2.824 | 3.983-4.444 |
| base64-4096 | write-utf8 | 2.215 | 8.476 | 0.261 | 13712.0 | 24848.0 | 2.000-2.394 | 8.379-8.959 |
| base64-4096 | read-utf16 | 8.367 | 14.038 | 0.596 | 4120.0 | 15176.0 | 8.324-8.449 | 13.808-14.214 |
| base64-4096 | read-utf8 | 7.058 | 14.344 | 0.492 | 4120.0 | 15176.0 | 6.992-7.129 | 14.069-15.954 |
| output-string | write-utf16 | 0.101 | 0.137 | 0.737 | 352.0 | 384.0 | 0.099-0.134 | 0.136-0.143 |
| output-string | write-utf8 | 0.102 | 0.139 | 0.734 | 208.0 | 240.0 | 0.099-0.110 | 0.136-0.145 |
| output-string | read-utf16 | 0.069 | 0.126 | 0.548 | 72.0 | 176.0 | 0.068-0.069 | 0.123-0.164 |
| output-string | read-utf8 | 0.086 | 0.141 | 0.610 | 72.0 | 176.0 | 0.080-0.087 | 0.14-0.145 |
| output-string-unicode | write-utf16 | 0.081 | 0.146 | 0.555 | 328.0 | 360.0 | 0.077-0.424 | 0.141-0.155 |
| output-string-unicode | write-utf8 | 0.074 | 0.150 | 0.493 | 192.0 | 224.0 | 0.071-0.080 | 0.148-0.178 |
| output-string-unicode | read-utf16 | 0.145 | 0.224 | 0.647 | 208.0 | 336.0 | 0.143-0.154 | 0.221-0.237 |
| output-string-unicode | read-utf8 | 0.140 | 0.211 | 0.664 | 208.0 | 336.0 | 0.140-0.141 | 0.206-0.22 |
| output-model | write-utf16 | 0.401 | 2.551 | 0.157 | 1288.0 | 3240.0 | 0.389-0.487 | 2.506-4.939 |
| output-model | write-utf8 | 0.338 | 2.864 | 0.118 | 688.0 | 2640.0 | 0.325-2.373 | 2.819-2.957 |
| output-model | read-utf16 | 1.303 | 5.010 | 0.260 | 304.0 | 3928.0 | 1.270-1.384 | 4.958-5.151 |
| output-model | read-utf8 | 1.357 | 4.421 | 0.307 | 304.0 | 3928.0 | 1.344-1.368 | 4.384-4.508 |

Actual omissions:
OMITTED case=output-single-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-double-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-half engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-bigint-wide engine=indirect reason=tree-precision-or-range-does-not-match

generated: 164 cells, 820 samples
ENV runtime=.NET 10.0.16 platform=linux-x64 dynamic=True route=generated solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |
|---|---|---:|---:|---:|---:|---:|---|---|
| decimal-output-0 | write-utf16 | 0.220 | 0.278 | 0.791 | 304.0 | 344.0 | 0.217-0.301 | 0.262-0.352 |
| decimal-output-0 | write-utf8 | 0.154 | 0.221 | 0.697 | 184.0 | 224.0 | 0.143-0.206 | 0.193-0.253 |
| decimal-output-1 | write-utf16 | 0.229 | 0.315 | 0.727 | 304.0 | 344.0 | 0.220-0.231 | 0.3-0.328 |
| decimal-output-1 | write-utf8 | 0.149 | 0.260 | 0.573 | 184.0 | 224.0 | 0.143-0.158 | 0.242-0.324 |
| decimal-output-2 | write-utf16 | 0.244 | 0.351 | 0.695 | 320.0 | 360.0 | 0.082-0.247 | 0.144-0.36 |
| decimal-output-2 | write-utf8 | 0.158 | 0.264 | 0.598 | 184.0 | 224.0 | 0.067-0.182 | 0.157-1.331 |
| decimal-output-3 | write-utf16 | 0.078 | 0.156 | 0.500 | 328.0 | 368.0 | 0.073-0.087 | 0.155-0.176 |
| decimal-output-3 | write-utf8 | 0.064 | 0.168 | 0.381 | 192.0 | 232.0 | 0.061-0.065 | 0.166-0.168 |
| decimal-output-4 | write-utf16 | 0.085 | 0.212 | 0.401 | 344.0 | 384.0 | 0.085-0.091 | 0.201-0.216 |
| decimal-output-4 | write-utf8 | 0.071 | 0.219 | 0.324 | 200.0 | 240.0 | 0.070-0.072 | 0.216-0.254 |
| decimal-output-5 | write-utf16 | 0.108 | 0.234 | 0.462 | 368.0 | 408.0 | 0.101-0.112 | 0.233-0.249 |
| decimal-output-5 | write-utf8 | 0.087 | 0.235 | 0.370 | 208.0 | 248.0 | 0.086-0.087 | 0.23-0.991 |
| decimal-output-6 | write-utf16 | 0.084 | 0.197 | 0.426 | 368.0 | 408.0 | 0.082-0.085 | 0.189-0.226 |
| decimal-output-6 | write-utf8 | 0.067 | 0.198 | 0.338 | 208.0 | 248.0 | 0.067-0.070 | 0.195-0.206 |
| decimal-output-7 | write-utf16 | 0.100 | 0.231 | 0.433 | 360.0 | 400.0 | 0.100-0.101 | 0.23-0.238 |
| decimal-output-7 | write-utf8 | 0.084 | 0.253 | 0.332 | 208.0 | 248.0 | 0.082-0.085 | 0.249-0.275 |
| output-byte | write-utf16 | 0.067 | 0.137 | 0.489 | 312.0 | 352.0 | 0.065-0.107 | 0.135-0.19 |
| output-byte | write-utf8 | 0.058 | 0.132 | 0.439 | 184.0 | 224.0 | 0.057-0.109 | 0.128-0.502 |
| output-sbyte | write-utf16 | 0.067 | 0.130 | 0.515 | 312.0 | 352.0 | 0.065-0.104 | 0.125-0.174 |
| output-sbyte | write-utf8 | 0.053 | 0.142 | 0.373 | 184.0 | 224.0 | 0.050-0.092 | 0.133-0.175 |
| output-int16 | write-utf16 | 0.070 | 0.141 | 0.496 | 320.0 | 360.0 | 0.064-0.107 | 0.138-0.191 |
| output-int16 | write-utf8 | 0.057 | 0.150 | 0.380 | 184.0 | 224.0 | 0.051-0.093 | 0.143-0.184 |
| output-uint16 | write-utf16 | 0.070 | 0.158 | 0.443 | 312.0 | 352.0 | 0.066-0.104 | 0.138-0.293 |
| output-uint16 | write-utf8 | 0.051 | 0.147 | 0.347 | 184.0 | 224.0 | 0.050-0.092 | 0.145-0.18 |
| output-int32 | write-utf16 | 0.068 | 0.161 | 0.422 | 328.0 | 368.0 | 0.068-0.113 | 0.157-0.201 |
| output-int32 | write-utf8 | 0.055 | 0.177 | 0.311 | 192.0 | 232.0 | 0.054-0.094 | 0.171-0.233 |
| output-uint32 | write-utf16 | 0.069 | 0.155 | 0.445 | 328.0 | 368.0 | 0.067-0.104 | 0.154-0.2 |
| output-uint32 | write-utf8 | 0.057 | 0.171 | 0.333 | 192.0 | 232.0 | 0.054-0.097 | 0.164-0.205 |
| output-int64 | write-utf16 | 0.084 | 0.219 | 0.384 | 344.0 | 384.0 | 0.083-0.124 | 0.204-0.267 |
| output-int64 | write-utf8 | 0.075 | 0.210 | 0.357 | 200.0 | 240.0 | 0.066-0.242 | 0.208-0.271 |
| output-uint64 | write-utf16 | 0.082 | 0.206 | 0.398 | 344.0 | 384.0 | 0.079-0.119 | 0.198-0.246 |
| output-uint64 | write-utf8 | 0.064 | 0.214 | 0.299 | 200.0 | 240.0 | 0.064-0.111 | 0.212-0.25 |
| output-intptr | write-utf16 | 0.073 | 0.158 | 0.462 | 328.0 | 368.0 | 0.071-0.111 | 0.155-0.217 |
| output-intptr | write-utf8 | 0.063 | 0.164 | 0.384 | 192.0 | 232.0 | 0.059-0.098 | 0.161-0.251 |
| output-uintptr | write-utf16 | 0.076 | 0.171 | 0.444 | 328.0 | 368.0 | 0.072-0.109 | 0.16-0.217 |
| output-uintptr | write-utf8 | 0.067 | 0.165 | 0.406 | 192.0 | 232.0 | 0.064-0.276 | 0.163-0.206 |
| output-single | write-utf16 | 0.102 | 0.144 | 0.708 | 312.0 | 352.0 | 0.084-0.146 | 0.142-0.199 |
| output-single | write-utf8 | 0.074 | 0.148 | 0.500 | 184.0 | 224.0 | 0.072-0.112 | 0.145-0.189 |
| output-double | write-utf16 | 0.088 | 0.142 | 0.620 | 312.0 | 352.0 | 0.085-0.127 | 0.14-0.199 |
| output-double | write-utf8 | 0.077 | 0.148 | 0.520 | 184.0 | 224.0 | 0.075-0.115 | 0.147-0.209 |
| output-single-general | write-utf16 | 0.207 | omitted | omitted | 328.0 | omitted | 0.197-0.221 | omitted |
| output-single-general | write-utf8 | 0.187 | omitted | omitted | 192.0 | omitted | 0.182-0.334 | omitted |
| output-double-general | write-utf16 | 0.203 | omitted | omitted | 352.0 | omitted | 0.199-0.213 | omitted |
| output-double-general | write-utf8 | 0.186 | omitted | omitted | 200.0 | omitted | 0.185-0.187 | omitted |
| output-half | write-utf16 | 0.185 | omitted | omitted | 312.0 | omitted | 0.185-0.230 | omitted |
| output-half | write-utf8 | 0.190 | omitted | omitted | 184.0 | omitted | 0.174-0.222 | omitted |
| output-char | write-utf16 | 0.065 | 0.160 | 0.406 | 312.0 | 352.0 | 0.064-0.106 | 0.143-0.18 |
| output-char | write-utf8 | 0.052 | 0.139 | 0.374 | 184.0 | 224.0 | 0.051-0.089 | 0.133-0.179 |
| output-bigint-inline | write-utf16 | 0.095 | 0.321 | 0.296 | 344.0 | 560.0 | 0.092-0.160 | 0.305-0.366 |
| output-bigint-inline | write-utf8 | 0.098 | 0.316 | 0.310 | 216.0 | 432.0 | 0.085-0.127 | 0.3-0.489 |
| output-bigint-wide | write-utf16 | 0.292 | omitted | omitted | 432.0 | omitted | 0.286-0.318 | omitted |
| output-bigint-wide | write-utf8 | 0.268 | omitted | omitted | 272.0 | omitted | 0.266-0.279 | omitted |
| output-boolean | write-utf16 | 0.062 | 0.086 | 0.721 | 312.0 | 336.0 | 0.061-0.102 | 0.084-0.129 |
| output-boolean | write-utf8 | 0.051 | 0.092 | 0.554 | 184.0 | 208.0 | 0.048-0.102 | 0.081-0.123 |
| guid | write-utf16 | 0.106 | 0.157 | 0.675 | 384.0 | 512.0 | 0.103-0.144 | 0.145-0.329 |
| guid | write-utf8 | 0.093 | 0.150 | 0.620 | 216.0 | 344.0 | 0.091-0.146 | 0.149-0.191 |
| guid | read-utf16 | 0.051 | 0.173 | 0.295 | 0.0 | 200.0 | 0.051-0.115 | 0.166-0.222 |
| guid | read-utf8 | 0.051 | 0.177 | 0.288 | 0.0 | 200.0 | 0.050-0.087 | 0.171-0.215 |
| base64-0 | write-utf16 | 0.071 | 0.113 | 0.628 | 312.0 | 344.0 | 0.067-0.105 | 0.098-0.151 |
| base64-0 | write-utf8 | 0.067 | 0.091 | 0.736 | 184.0 | 216.0 | 0.056-0.098 | 0.089-0.144 |
| base64-0 | read-utf16 | 0.039 | 0.109 | 0.358 | 0.0 | 128.0 | 0.039-0.073 | 0.108-0.144 |
| base64-0 | read-utf8 | 0.037 | 0.099 | 0.374 | 0.0 | 128.0 | 0.037-0.070 | 0.098-0.136 |
| base64-3 | write-utf16 | 0.076 | 0.132 | 0.576 | 320.0 | 384.0 | 0.074-0.088 | 0.132-0.144 |
| base64-3 | write-utf8 | 0.066 | 0.133 | 0.496 | 184.0 | 248.0 | 0.064-0.616 | 0.13-0.148 |
| base64-3 | read-utf16 | 0.049 | 0.132 | 0.371 | 32.0 | 168.0 | 0.049-0.049 | 0.132-0.138 |
| base64-3 | read-utf8 | 0.049 | 0.143 | 0.343 | 32.0 | 168.0 | 0.049-0.050 | 0.14-0.177 |
| base64-64 | write-utf16 | 0.104 | 0.223 | 0.466 | 488.0 | 720.0 | 0.099-0.108 | 0.209-0.253 |
| base64-64 | write-utf8 | 0.096 | 0.225 | 0.427 | 272.0 | 504.0 | 0.078-0.236 | 0.224-0.242 |
| base64-64 | read-utf16 | 0.167 | 0.378 | 0.442 | 88.0 | 392.0 | 0.159-0.171 | 0.373-0.409 |
| base64-64 | read-utf8 | 0.140 | 0.384 | 0.365 | 88.0 | 392.0 | 0.139-0.172 | 0.375-0.454 |
| base64-4096 | write-utf16 | 2.600 | 4.678 | 0.556 | 27368.0 | 38632.0 | 2.378-3.089 | 3.939-6.396 |
| base64-4096 | write-utf8 | 2.325 | 4.324 | 0.538 | 13712.0 | 24848.0 | 2.008-2.487 | 4.112-5.029 |
| base64-4096 | read-utf16 | 8.451 | 13.859 | 0.610 | 4120.0 | 15176.0 | 8.336-8.498 | 13.727-14.649 |
| base64-4096 | read-utf8 | 7.213 | 14.100 | 0.512 | 4120.0 | 15176.0 | 7.150-7.304 | 14.026-16.024 |
| output-string | write-utf16 | 0.107 | 0.132 | 0.811 | 352.0 | 384.0 | 0.098-0.120 | 0.129-0.162 |
| output-string | write-utf8 | 0.090 | 0.136 | 0.662 | 208.0 | 240.0 | 0.087-0.097 | 0.133-0.146 |
| output-string | read-utf16 | 0.069 | 0.121 | 0.570 | 72.0 | 176.0 | 0.068-0.070 | 0.121-0.122 |
| output-string | read-utf8 | 0.082 | 0.133 | 0.617 | 72.0 | 176.0 | 0.081-0.083 | 0.131-0.15 |
| output-string-unicode | write-utf16 | 0.081 | 0.142 | 0.570 | 328.0 | 360.0 | 0.079-0.250 | 0.139-0.219 |
| output-string-unicode | write-utf8 | 0.079 | 0.149 | 0.530 | 192.0 | 224.0 | 0.078-0.079 | 0.146-0.187 |
| output-string-unicode | read-utf16 | 0.159 | 0.214 | 0.743 | 208.0 | 336.0 | 0.156-0.171 | 0.207-0.221 |
| output-string-unicode | read-utf8 | 0.144 | 0.208 | 0.692 | 208.0 | 336.0 | 0.143-0.150 | 0.199-0.213 |
| output-model | write-utf16 | 0.407 | 2.669 | 0.152 | 1288.0 | 3240.0 | 0.405-0.413 | 2.571-3.03 |
| output-model | write-utf8 | 0.347 | 2.826 | 0.123 | 688.0 | 2640.0 | 0.326-0.402 | 2.8-3.075 |
| output-model | read-utf16 | 1.339 | 5.160 | 0.259 | 304.0 | 3928.0 | 1.334-1.413 | 5.077-5.29 |
| output-model | read-utf8 | 1.359 | 4.426 | 0.307 | 304.0 | 3928.0 | 1.326-1.398 | 4.329-4.591 |

Actual omissions:
OMITTED case=output-single-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-double-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-half engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-bigint-wide engine=indirect reason=tree-precision-or-range-does-not-match
