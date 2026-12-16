
ordinary: 162 cells, 810 samples
ENV runtime=.NET 10.0.16 platform=linux-x64 dynamic=True route=ordinary solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |
|---|---|---:|---:|---:|---:|---:|---|---|
| decimal-output-0 | write-utf16 | 0.227 | 0.278 | 0.817 | 304.0 | 344.0 | 0.226-0.298 | 0.273-0.339 |
| decimal-output-0 | write-utf8 | 0.173 | 0.206 | 0.840 | 184.0 | 224.0 | 0.155-0.248 | 0.202-0.271 |
| decimal-output-1 | write-utf16 | 0.235 | 0.330 | 0.712 | 304.0 | 344.0 | 0.231-0.246 | 0.32-0.39 |
| decimal-output-1 | write-utf8 | 0.164 | 0.250 | 0.656 | 184.0 | 224.0 | 0.163-0.174 | 0.237-0.27 |
| decimal-output-2 | write-utf16 | 0.258 | 0.361 | 0.715 | 320.0 | 360.0 | 0.245-0.295 | 0.348-0.429 |
| decimal-output-2 | write-utf8 | 0.179 | 0.281 | 0.637 | 184.0 | 224.0 | 0.170-0.185 | 0.268-0.297 |
| decimal-output-3 | write-utf16 | 0.081 | 0.167 | 0.485 | 328.0 | 368.0 | 0.077-0.630 | 0.163-0.178 |
| decimal-output-3 | write-utf8 | 0.068 | 0.169 | 0.402 | 192.0 | 232.0 | 0.067-0.069 | 0.167-0.182 |
| decimal-output-4 | write-utf16 | 0.086 | 0.206 | 0.417 | 344.0 | 384.0 | 0.081-0.087 | 0.206-0.221 |
| decimal-output-4 | write-utf8 | 0.074 | 0.216 | 0.343 | 200.0 | 240.0 | 0.072-0.075 | 0.215-0.244 |
| decimal-output-5 | write-utf16 | 0.108 | 0.239 | 0.452 | 368.0 | 408.0 | 0.104-0.273 | 0.235-0.283 |
| decimal-output-5 | write-utf8 | 0.092 | 0.228 | 0.404 | 208.0 | 248.0 | 0.090-0.093 | 0.227-0.24 |
| decimal-output-6 | write-utf16 | 0.087 | 0.207 | 0.420 | 368.0 | 408.0 | 0.084-0.106 | 0.202-0.223 |
| decimal-output-6 | write-utf8 | 0.072 | 0.192 | 0.375 | 208.0 | 248.0 | 0.070-0.080 | 0.188-0.203 |
| decimal-output-7 | write-utf16 | 0.102 | 0.239 | 0.427 | 360.0 | 400.0 | 0.096-0.105 | 0.238-0.244 |
| decimal-output-7 | write-utf8 | 0.089 | 0.246 | 0.362 | 208.0 | 248.0 | 0.086-0.094 | 0.244-0.28 |
| output-byte | write-utf16 | 0.065 | 0.135 | 0.481 | 312.0 | 352.0 | 0.064-0.105 | 0.131-0.177 |
| output-byte | write-utf8 | 0.081 | 0.123 | 0.659 | 184.0 | 224.0 | 0.053-0.249 | 0.122-0.184 |
| output-sbyte | write-utf16 | 0.068 | 0.138 | 0.493 | 312.0 | 352.0 | 0.065-0.121 | 0.133-0.184 |
| output-sbyte | write-utf8 | 0.053 | 0.128 | 0.414 | 184.0 | 224.0 | 0.053-0.115 | 0.127-0.168 |
| output-int16 | write-utf16 | 0.069 | 0.161 | 0.429 | 320.0 | 360.0 | 0.067-0.135 | 0.143-0.211 |
| output-int16 | write-utf8 | 0.057 | 0.138 | 0.413 | 184.0 | 224.0 | 0.054-0.096 | 0.136-0.179 |
| output-uint16 | write-utf16 | 0.069 | 0.144 | 0.479 | 312.0 | 352.0 | 0.067-0.107 | 0.143-0.189 |
| output-uint16 | write-utf8 | 0.054 | 0.150 | 0.360 | 184.0 | 224.0 | 0.053-0.099 | 0.136-0.429 |
| output-int32 | write-utf16 | 0.076 | 0.177 | 0.429 | 328.0 | 368.0 | 0.070-0.125 | 0.165-0.224 |
| output-int32 | write-utf8 | 0.058 | 0.176 | 0.330 | 192.0 | 232.0 | 0.056-0.102 | 0.174-0.223 |
| output-uint32 | write-utf16 | 0.074 | 0.166 | 0.446 | 328.0 | 368.0 | 0.072-0.116 | 0.161-0.208 |
| output-uint32 | write-utf8 | 0.056 | 0.182 | 0.308 | 192.0 | 232.0 | 0.055-0.107 | 0.169-0.207 |
| output-int64 | write-utf16 | 0.085 | 0.207 | 0.411 | 344.0 | 384.0 | 0.082-0.393 | 0.205-0.251 |
| output-int64 | write-utf8 | 0.070 | 0.217 | 0.323 | 200.0 | 240.0 | 0.069-0.161 | 0.213-0.262 |
| output-uint64 | write-utf16 | 0.088 | 0.221 | 0.398 | 344.0 | 384.0 | 0.081-0.130 | 0.205-0.252 |
| output-uint64 | write-utf8 | 0.069 | 0.217 | 0.318 | 200.0 | 240.0 | 0.068-0.108 | 0.215-0.324 |
| output-intptr | write-utf16 | 0.071 | 0.164 | 0.433 | 328.0 | 368.0 | 0.070-0.113 | 0.161-0.226 |
| output-intptr | write-utf8 | 0.060 | 0.179 | 0.335 | 192.0 | 232.0 | 0.059-0.105 | 0.163-0.204 |
| output-uintptr | write-utf16 | 0.083 | 0.163 | 0.509 | 328.0 | 368.0 | 0.081-0.859 | 0.161-0.225 |
| output-uintptr | write-utf8 | 0.069 | 0.171 | 0.404 | 192.0 | 232.0 | 0.067-0.108 | 0.17-0.212 |
| output-single | write-utf16 | 0.088 | 0.154 | 0.571 | 312.0 | 352.0 | 0.087-0.127 | 0.153-0.197 |
| output-single | write-utf8 | 0.076 | 0.143 | 0.531 | 184.0 | 224.0 | 0.074-0.119 | 0.141-0.183 |
| output-double | write-utf16 | 0.091 | 0.152 | 0.599 | 312.0 | 352.0 | 0.086-0.144 | 0.149-0.194 |
| output-double | write-utf8 | 0.077 | 0.145 | 0.531 | 184.0 | 224.0 | 0.075-0.127 | 0.142-0.189 |
| output-single-general | write-utf16 | 0.205 | omitted | omitted | 328.0 | omitted | 0.198-0.591 | omitted |
| output-single-general | write-utf8 | 0.190 | omitted | omitted | 192.0 | omitted | 0.189-0.209 | omitted |
| output-double-general | write-utf16 | 0.208 | omitted | omitted | 352.0 | omitted | 0.205-0.213 | omitted |
| output-double-general | write-utf8 | 0.194 | omitted | omitted | 200.0 | omitted | 0.193-0.197 | omitted |
| output-half | write-utf16 | 0.195 | omitted | omitted | 312.0 | omitted | 0.193-0.243 | omitted |
| output-half | write-utf8 | 0.188 | omitted | omitted | 184.0 | omitted | 0.187-0.232 | omitted |
| output-char | write-utf16 | 0.068 | omitted | omitted | 312.0 | omitted | 0.067-0.161 | omitted |
| output-char | write-utf8 | 0.054 | omitted | omitted | 184.0 | omitted | 0.053-0.095 | omitted |
| output-bigint-inline | write-utf16 | 0.107 | 0.347 | 0.308 | 344.0 | 560.0 | 0.095-0.142 | 0.332-0.402 |
| output-bigint-inline | write-utf8 | 0.092 | 0.354 | 0.260 | 216.0 | 432.0 | 0.086-0.130 | 0.317-0.812 |
| output-bigint-wide | write-utf16 | 0.297 | omitted | omitted | 432.0 | omitted | 0.291-0.298 | omitted |
| output-bigint-wide | write-utf8 | 0.294 | omitted | omitted | 272.0 | omitted | 0.282-0.302 | omitted |
| output-boolean | write-utf16 | 0.064 | 0.087 | 0.736 | 312.0 | 336.0 | 0.062-0.104 | 0.085-0.133 |
| output-boolean | write-utf8 | 0.052 | 0.083 | 0.627 | 184.0 | 208.0 | 0.050-0.099 | 0.081-0.142 |
| guid | write-utf16 | 0.112 | 0.153 | 0.732 | 384.0 | 512.0 | 0.111-0.152 | 0.151-0.211 |
| guid | write-utf8 | 0.098 | 0.165 | 0.594 | 216.0 | 344.0 | 0.098-0.198 | 0.162-0.206 |
| guid | read-utf16 | 0.055 | 0.189 | 0.291 | 0.0 | 200.0 | 0.055-0.096 | 0.175-0.652 |
| guid | read-utf8 | 0.054 | 0.199 | 0.271 | 0.0 | 200.0 | 0.054-0.105 | 0.185-0.246 |
| base64-0 | write-utf16 | 0.071 | 0.111 | 0.640 | 312.0 | 344.0 | 0.069-0.112 | 0.108-0.158 |
| base64-0 | write-utf8 | 0.058 | 0.107 | 0.542 | 184.0 | 216.0 | 0.056-0.101 | 0.095-0.188 |
| base64-0 | read-utf16 | 0.041 | 0.119 | 0.345 | 0.0 | 128.0 | 0.041-0.077 | 0.117-0.153 |
| base64-0 | read-utf8 | 0.039 | 0.114 | 0.342 | 0.0 | 128.0 | 0.039-0.074 | 0.113-0.177 |
| base64-3 | write-utf16 | 0.078 | 0.142 | 0.549 | 320.0 | 384.0 | 0.075-0.085 | 0.14-0.153 |
| base64-3 | write-utf8 | 0.066 | 0.170 | 0.388 | 184.0 | 248.0 | 0.065-0.076 | 0.146-0.191 |
| base64-3 | read-utf16 | 0.052 | 0.150 | 0.347 | 32.0 | 168.0 | 0.051-0.101 | 0.146-0.182 |
| base64-3 | read-utf8 | 0.053 | 0.158 | 0.335 | 32.0 | 168.0 | 0.053-0.068 | 0.149-0.226 |
| base64-64 | write-utf16 | 0.104 | 0.231 | 0.450 | 488.0 | 720.0 | 0.101-0.121 | 0.216-0.264 |
| base64-64 | write-utf8 | 0.084 | 0.238 | 0.353 | 272.0 | 504.0 | 0.082-0.108 | 0.23-0.267 |
| base64-64 | read-utf16 | 0.174 | 0.395 | 0.441 | 88.0 | 392.0 | 0.172-0.189 | 0.392-0.401 |
| base64-64 | read-utf8 | 0.152 | 0.416 | 0.365 | 88.0 | 392.0 | 0.151-0.154 | 0.414-0.425 |
| base64-4096 | write-utf16 | 2.558 | 4.423 | 0.578 | 27368.0 | 38632.0 | 2.223-3.084 | 3.928-4.553 |
| base64-4096 | write-utf8 | 2.235 | 4.431 | 0.504 | 13712.0 | 24848.0 | 2.133-2.320 | 4.361-4.465 |
| base64-4096 | read-utf16 | 8.603 | 14.354 | 0.599 | 4120.0 | 15176.0 | 8.536-8.703 | 14.249-14.515 |
| base64-4096 | read-utf8 | 7.469 | 14.522 | 0.514 | 4120.0 | 15176.0 | 7.316-7.508 | 14.399-17.015 |
| output-string | write-utf16 | 0.117 | 0.152 | 0.770 | 352.0 | 384.0 | 0.105-0.127 | 0.151-0.167 |
| output-string | write-utf8 | 0.096 | 0.157 | 0.611 | 208.0 | 240.0 | 0.094-0.098 | 0.156-0.185 |
| output-string | read-utf16 | 0.073 | 0.131 | 0.557 | 72.0 | 176.0 | 0.073-0.074 | 0.13-0.147 |
| output-string | read-utf8 | 0.086 | 0.140 | 0.614 | 72.0 | 176.0 | 0.086-0.102 | 0.139-0.17 |
| output-string-unicode | write-utf16 | 0.084 | 0.168 | 0.500 | 328.0 | 360.0 | 0.084-0.085 | 0.153-0.184 |
| output-string-unicode | write-utf8 | 0.078 | 0.164 | 0.476 | 192.0 | 224.0 | 0.077-0.104 | 0.162-0.186 |
| output-string-unicode | read-utf16 | 0.185 | 0.225 | 0.822 | 208.0 | 336.0 | 0.174-0.188 | 0.222-0.244 |
| output-string-unicode | read-utf8 | 0.163 | 0.233 | 0.700 | 208.0 | 336.0 | 0.161-0.537 | 0.227-0.276 |
| output-model | write-utf16 | 0.422 | 2.660 | 0.159 | 1288.0 | 3240.0 | 0.396-0.457 | 2.608-5.109 |
| output-model | write-utf8 | 0.334 | 3.012 | 0.111 | 688.0 | 2640.0 | 0.323-0.356 | 2.948-7.275 |
| output-model | read-utf16 | 1.356 | 5.297 | 0.256 | 304.0 | 3928.0 | 1.350-1.382 | 5.232-5.339 |
| output-model | read-utf8 | 1.388 | 4.440 | 0.313 | 304.0 | 3928.0 | 1.371-1.423 | 4.383-4.492 |

Actual omissions:
OMITTED case=output-single-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-double-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-half engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-char engine=indirect reason=tree-serialize-raises-InvalidCastException
OMITTED case=output-bigint-wide engine=indirect reason=tree-precision-or-range-does-not-match

generated: 162 cells, 810 samples
ENV runtime=.NET 10.0.16 platform=linux-x64 dynamic=True route=generated solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |
|---|---|---:|---:|---:|---:|---:|---|---|
| decimal-output-0 | write-utf16 | 0.237 | 0.306 | 0.775 | 304.0 | 344.0 | 0.228-0.315 | 0.279-0.365 |
| decimal-output-0 | write-utf8 | 0.153 | 0.228 | 0.671 | 184.0 | 224.0 | 0.152-0.225 | 0.2-0.279 |
| decimal-output-1 | write-utf16 | 0.272 | 0.322 | 0.845 | 304.0 | 344.0 | 0.245-0.297 | 0.317-0.335 |
| decimal-output-1 | write-utf8 | 0.166 | 0.262 | 0.634 | 184.0 | 224.0 | 0.162-0.173 | 0.256-0.302 |
| decimal-output-2 | write-utf16 | 0.249 | 0.350 | 0.711 | 320.0 | 360.0 | 0.080-0.259 | 0.15-0.363 |
| decimal-output-2 | write-utf8 | 0.174 | 0.336 | 0.518 | 184.0 | 224.0 | 0.072-0.190 | 0.161-1.319 |
| decimal-output-3 | write-utf16 | 0.086 | 0.159 | 0.541 | 328.0 | 368.0 | 0.081-0.094 | 0.159-0.162 |
| decimal-output-3 | write-utf8 | 0.067 | 0.180 | 0.372 | 192.0 | 232.0 | 0.066-0.081 | 0.177-0.225 |
| decimal-output-4 | write-utf16 | 0.093 | 0.219 | 0.425 | 344.0 | 384.0 | 0.087-0.115 | 0.207-0.226 |
| decimal-output-4 | write-utf8 | 0.077 | 0.232 | 0.332 | 200.0 | 240.0 | 0.075-0.091 | 0.228-0.242 |
| decimal-output-5 | write-utf16 | 0.106 | 0.240 | 0.442 | 368.0 | 408.0 | 0.103-0.109 | 0.236-0.276 |
| decimal-output-5 | write-utf8 | 0.093 | 0.252 | 0.369 | 208.0 | 248.0 | 0.092-0.101 | 0.249-1.117 |
| decimal-output-6 | write-utf16 | 0.085 | 0.204 | 0.417 | 368.0 | 408.0 | 0.082-0.101 | 0.201-0.224 |
| decimal-output-6 | write-utf8 | 0.075 | 0.200 | 0.375 | 208.0 | 248.0 | 0.069-0.097 | 0.195-0.217 |
| decimal-output-7 | write-utf16 | 0.107 | 0.244 | 0.439 | 360.0 | 400.0 | 0.102-0.108 | 0.24-0.264 |
| decimal-output-7 | write-utf8 | 0.094 | 0.282 | 0.333 | 208.0 | 248.0 | 0.092-0.106 | 0.266-0.296 |
| output-byte | write-utf16 | 0.069 | 0.134 | 0.515 | 312.0 | 352.0 | 0.066-0.108 | 0.13-0.245 |
| output-byte | write-utf8 | 0.056 | 0.153 | 0.366 | 184.0 | 224.0 | 0.055-0.350 | 0.143-0.239 |
| output-sbyte | write-utf16 | 0.071 | 0.149 | 0.477 | 312.0 | 352.0 | 0.066-0.109 | 0.135-0.183 |
| output-sbyte | write-utf8 | 0.058 | 0.148 | 0.392 | 184.0 | 224.0 | 0.055-0.095 | 0.145-0.21 |
| output-int16 | write-utf16 | 0.072 | 0.144 | 0.500 | 320.0 | 360.0 | 0.068-0.129 | 0.143-0.205 |
| output-int16 | write-utf8 | 0.057 | 0.156 | 0.365 | 184.0 | 224.0 | 0.055-0.097 | 0.15-0.189 |
| output-uint16 | write-utf16 | 0.067 | 0.140 | 0.479 | 312.0 | 352.0 | 0.066-0.130 | 0.139-0.309 |
| output-uint16 | write-utf8 | 0.055 | 0.142 | 0.387 | 184.0 | 224.0 | 0.054-0.100 | 0.141-0.184 |
| output-int32 | write-utf16 | 0.070 | 0.176 | 0.398 | 328.0 | 368.0 | 0.068-0.112 | 0.166-0.209 |
| output-int32 | write-utf8 | 0.058 | 0.186 | 0.312 | 192.0 | 232.0 | 0.057-0.097 | 0.185-0.287 |
| output-uint32 | write-utf16 | 0.070 | 0.160 | 0.438 | 328.0 | 368.0 | 0.069-0.106 | 0.158-0.204 |
| output-uint32 | write-utf8 | 0.058 | 0.181 | 0.320 | 192.0 | 232.0 | 0.055-0.126 | 0.177-0.23 |
| output-int64 | write-utf16 | 0.085 | 0.208 | 0.409 | 344.0 | 384.0 | 0.084-0.125 | 0.206-0.267 |
| output-int64 | write-utf8 | 0.073 | 0.224 | 0.326 | 200.0 | 240.0 | 0.072-0.208 | 0.218-0.257 |
| output-uint64 | write-utf16 | 0.084 | 0.207 | 0.406 | 344.0 | 384.0 | 0.082-0.121 | 0.204-0.251 |
| output-uint64 | write-utf8 | 0.070 | 0.229 | 0.306 | 200.0 | 240.0 | 0.069-0.113 | 0.227-0.265 |
| output-intptr | write-utf16 | 0.070 | 0.158 | 0.443 | 328.0 | 368.0 | 0.069-0.111 | 0.156-0.22 |
| output-intptr | write-utf8 | 0.060 | 0.176 | 0.341 | 192.0 | 232.0 | 0.060-0.106 | 0.169-0.219 |
| output-uintptr | write-utf16 | 0.076 | 0.164 | 0.463 | 328.0 | 368.0 | 0.075-0.114 | 0.162-0.365 |
| output-uintptr | write-utf8 | 0.061 | 0.177 | 0.345 | 192.0 | 232.0 | 0.060-0.118 | 0.171-0.216 |
| output-single | write-utf16 | 0.088 | 0.149 | 0.591 | 312.0 | 352.0 | 0.086-0.131 | 0.146-0.222 |
| output-single | write-utf8 | 0.075 | 0.166 | 0.452 | 184.0 | 224.0 | 0.074-0.117 | 0.165-0.205 |
| output-double | write-utf16 | 0.089 | 0.151 | 0.589 | 312.0 | 352.0 | 0.086-0.127 | 0.143-0.194 |
| output-double | write-utf8 | 0.075 | 0.149 | 0.503 | 184.0 | 224.0 | 0.074-0.125 | 0.148-0.204 |
| output-single-general | write-utf16 | 0.202 | omitted | omitted | 328.0 | omitted | 0.198-0.383 | omitted |
| output-single-general | write-utf8 | 0.204 | omitted | omitted | 192.0 | omitted | 0.192-0.210 | omitted |
| output-double-general | write-utf16 | 0.208 | omitted | omitted | 352.0 | omitted | 0.203-0.234 | omitted |
| output-double-general | write-utf8 | 0.193 | omitted | omitted | 200.0 | omitted | 0.193-0.202 | omitted |
| output-half | write-utf16 | 0.206 | omitted | omitted | 312.0 | omitted | 0.192-0.232 | omitted |
| output-half | write-utf8 | 0.187 | omitted | omitted | 184.0 | omitted | 0.180-0.227 | omitted |
| output-char | write-utf16 | 0.070 | omitted | omitted | 312.0 | omitted | 0.068-0.109 | omitted |
| output-char | write-utf8 | 0.055 | omitted | omitted | 184.0 | omitted | 0.053-0.095 | omitted |
| output-bigint-inline | write-utf16 | 0.095 | 0.334 | 0.284 | 344.0 | 560.0 | 0.094-0.152 | 0.312-0.513 |
| output-bigint-inline | write-utf8 | 0.086 | 0.351 | 0.245 | 216.0 | 432.0 | 0.085-0.127 | 0.321-0.366 |
| output-bigint-wide | write-utf16 | 0.300 | omitted | omitted | 432.0 | omitted | 0.297-0.310 | omitted |
| output-bigint-wide | write-utf8 | 0.291 | omitted | omitted | 272.0 | omitted | 0.290-0.302 | omitted |
| output-boolean | write-utf16 | 0.065 | 0.091 | 0.714 | 312.0 | 336.0 | 0.062-0.103 | 0.086-0.154 |
| output-boolean | write-utf8 | 0.052 | 0.084 | 0.619 | 184.0 | 208.0 | 0.050-0.092 | 0.081-0.124 |
| guid | write-utf16 | 0.108 | 0.152 | 0.711 | 384.0 | 512.0 | 0.107-0.153 | 0.148-0.195 |
| guid | write-utf8 | 0.096 | 0.157 | 0.611 | 216.0 | 344.0 | 0.095-0.256 | 0.155-0.244 |
| guid | read-utf16 | 0.057 | 0.172 | 0.331 | 0.0 | 200.0 | 0.054-0.100 | 0.171-0.212 |
| guid | read-utf8 | 0.055 | 0.181 | 0.304 | 0.0 | 200.0 | 0.053-0.106 | 0.178-0.235 |
| base64-0 | write-utf16 | 0.069 | 0.104 | 0.663 | 312.0 | 344.0 | 0.068-0.134 | 0.102-0.151 |
| base64-0 | write-utf8 | 0.058 | 0.091 | 0.637 | 184.0 | 216.0 | 0.058-0.100 | 0.09-0.135 |
| base64-0 | read-utf16 | 0.041 | 0.131 | 0.313 | 0.0 | 128.0 | 0.041-0.076 | 0.123-0.163 |
| base64-0 | read-utf8 | 0.041 | 0.106 | 0.387 | 0.0 | 128.0 | 0.040-0.077 | 0.105-0.142 |
| base64-3 | write-utf16 | 0.079 | 0.136 | 0.581 | 320.0 | 384.0 | 0.077-0.103 | 0.135-0.139 |
| base64-3 | write-utf8 | 0.063 | 0.146 | 0.432 | 184.0 | 248.0 | 0.062-0.065 | 0.141-0.309 |
| base64-3 | read-utf16 | 0.052 | 0.145 | 0.359 | 32.0 | 168.0 | 0.051-0.079 | 0.143-0.172 |
| base64-3 | read-utf8 | 0.053 | 0.146 | 0.363 | 32.0 | 168.0 | 0.053-0.060 | 0.145-0.161 |
| base64-64 | write-utf16 | 0.108 | 0.227 | 0.476 | 488.0 | 720.0 | 0.102-0.150 | 0.217-0.253 |
| base64-64 | write-utf8 | 0.082 | 0.241 | 0.340 | 272.0 | 504.0 | 0.081-0.087 | 0.24-0.254 |
| base64-64 | read-utf16 | 0.179 | 0.392 | 0.457 | 88.0 | 392.0 | 0.172-0.182 | 0.383-0.419 |
| base64-64 | read-utf8 | 0.139 | 0.402 | 0.346 | 88.0 | 392.0 | 0.139-0.141 | 0.39-0.463 |
| base64-4096 | write-utf16 | 2.771 | 4.830 | 0.574 | 27368.0 | 38632.0 | 2.217-3.146 | 4.208-5.151 |
| base64-4096 | write-utf8 | 2.256 | 4.369 | 0.516 | 13712.0 | 24848.0 | 2.090-2.327 | 4.168-4.404 |
| base64-4096 | read-utf16 | 9.177 | 14.300 | 0.642 | 4120.0 | 15176.0 | 9.122-9.398 | 14.11-14.547 |
| base64-4096 | read-utf8 | 7.333 | 14.526 | 0.505 | 4120.0 | 15176.0 | 7.242-7.611 | 14.192-16.915 |
| output-string | write-utf16 | 0.101 | 0.138 | 0.732 | 352.0 | 384.0 | 0.099-0.127 | 0.134-0.151 |
| output-string | write-utf8 | 0.095 | 0.150 | 0.633 | 208.0 | 240.0 | 0.093-0.096 | 0.146-0.152 |
| output-string | read-utf16 | 0.074 | 0.131 | 0.565 | 72.0 | 176.0 | 0.073-0.091 | 0.13-0.166 |
| output-string | read-utf8 | 0.089 | 0.138 | 0.645 | 72.0 | 176.0 | 0.088-0.089 | 0.138-0.139 |
| output-string-unicode | write-utf16 | 0.083 | 0.144 | 0.576 | 328.0 | 360.0 | 0.082-0.092 | 0.142-0.159 |
| output-string-unicode | write-utf8 | 0.077 | 0.155 | 0.497 | 192.0 | 224.0 | 0.075-0.090 | 0.154-0.159 |
| output-string-unicode | read-utf16 | 0.153 | 0.218 | 0.702 | 208.0 | 336.0 | 0.152-0.298 | 0.218-0.235 |
| output-string-unicode | read-utf8 | 0.152 | 0.216 | 0.704 | 208.0 | 336.0 | 0.151-0.153 | 0.214-0.221 |
| output-model | write-utf16 | 0.395 | 2.662 | 0.148 | 1288.0 | 3240.0 | 0.386-0.582 | 2.641-2.686 |
| output-model | write-utf8 | 0.333 | 2.984 | 0.112 | 688.0 | 2640.0 | 0.327-0.359 | 2.915-3.343 |
| output-model | read-utf16 | 1.292 | 5.126 | 0.252 | 304.0 | 3928.0 | 1.283-1.336 | 5.124-5.35 |
| output-model | read-utf8 | 1.356 | 4.478 | 0.303 | 304.0 | 3928.0 | 1.342-1.386 | 4.419-4.581 |

Actual omissions:
OMITTED case=output-single-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-double-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-half engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-char engine=indirect reason=tree-serialize-raises-InvalidCastException
OMITTED case=output-bigint-wide engine=indirect reason=tree-precision-or-range-does-not-match
