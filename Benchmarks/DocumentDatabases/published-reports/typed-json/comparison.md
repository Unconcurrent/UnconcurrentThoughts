
ordinary: 164 cells, 820 samples
ENV runtime=.NET 10.0.12 platform=arch-x64 dynamic=True route=ordinary solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |
|---|---|---:|---:|---:|---:|---:|---|---|
| decimal-output-0 | write-utf16 | 0.132 | 0.154 | 0.857 | 304.0 | 344.0 | 0.117-0.183 | 0.151-0.22 |
| decimal-output-0 | write-utf8 | 0.085 | 0.115 | 0.739 | 184.0 | 224.0 | 0.079-0.153 | 0.112-0.169 |
| decimal-output-1 | write-utf16 | 0.070 | 0.192 | 0.365 | 304.0 | 344.0 | 0.062-0.135 | 0.118-0.709 |
| decimal-output-1 | write-utf8 | 0.055 | 0.119 | 0.462 | 184.0 | 224.0 | 0.054-0.091 | 0.109-0.162 |
| decimal-output-2 | write-utf16 | 0.082 | 0.146 | 0.562 | 320.0 | 360.0 | 0.081-0.083 | 0.142-0.152 |
| decimal-output-2 | write-utf8 | 0.071 | 0.146 | 0.486 | 184.0 | 224.0 | 0.070-0.073 | 0.141-0.561 |
| decimal-output-3 | write-utf16 | 0.144 | 0.158 | 0.911 | 328.0 | 368.0 | 0.135-0.152 | 0.155-0.162 |
| decimal-output-3 | write-utf8 | 0.061 | 0.149 | 0.409 | 192.0 | 232.0 | 0.058-0.062 | 0.146-0.151 |
| decimal-output-4 | write-utf16 | 0.151 | 0.198 | 0.763 | 344.0 | 384.0 | 0.150-0.156 | 0.192-0.293 |
| decimal-output-4 | write-utf8 | 0.137 | 0.184 | 0.745 | 200.0 | 240.0 | 0.136-0.146 | 0.181-0.194 |
| decimal-output-5 | write-utf16 | 0.160 | 0.204 | 0.784 | 368.0 | 408.0 | 0.157-0.162 | 0.203-0.259 |
| decimal-output-5 | write-utf8 | 0.150 | 0.199 | 0.754 | 208.0 | 248.0 | 0.147-0.167 | 0.195-0.208 |
| decimal-output-6 | write-utf16 | 0.143 | 0.171 | 0.836 | 368.0 | 408.0 | 0.142-0.147 | 0.17-0.18 |
| decimal-output-6 | write-utf8 | 0.131 | 0.167 | 0.784 | 208.0 | 248.0 | 0.130-0.132 | 0.166-0.174 |
| decimal-output-7 | write-utf16 | 0.153 | 0.213 | 0.718 | 360.0 | 400.0 | 0.148-0.154 | 0.21-0.271 |
| decimal-output-7 | write-utf8 | 0.147 | 0.206 | 0.714 | 208.0 | 248.0 | 0.144-0.154 | 0.2-0.214 |
| output-byte | write-utf16 | 0.072 | 0.118 | 0.610 | 312.0 | 352.0 | 0.061-0.208 | 0.116-0.168 |
| output-byte | write-utf8 | 0.050 | 0.111 | 0.450 | 184.0 | 224.0 | 0.049-0.089 | 0.106-0.149 |
| output-sbyte | write-utf16 | 0.061 | 0.129 | 0.473 | 312.0 | 352.0 | 0.060-0.103 | 0.126-0.173 |
| output-sbyte | write-utf8 | 0.049 | 0.118 | 0.415 | 184.0 | 224.0 | 0.047-0.092 | 0.115-0.163 |
| output-int16 | write-utf16 | 0.064 | 0.133 | 0.481 | 320.0 | 360.0 | 0.062-0.291 | 0.129-0.181 |
| output-int16 | write-utf8 | 0.054 | 0.133 | 0.406 | 184.0 | 224.0 | 0.049-0.091 | 0.126-0.172 |
| output-uint16 | write-utf16 | 0.063 | 0.127 | 0.496 | 312.0 | 352.0 | 0.059-0.248 | 0.123-0.171 |
| output-uint16 | write-utf8 | 0.050 | 0.113 | 0.442 | 184.0 | 224.0 | 0.047-0.090 | 0.111-0.166 |
| output-int32 | write-utf16 | 0.131 | 0.156 | 0.840 | 328.0 | 368.0 | 0.128-0.173 | 0.149-0.199 |
| output-int32 | write-utf8 | 0.053 | 0.141 | 0.376 | 192.0 | 232.0 | 0.051-0.100 | 0.138-0.183 |
| output-uint32 | write-utf16 | 0.134 | 0.154 | 0.870 | 328.0 | 368.0 | 0.132-0.178 | 0.149-0.201 |
| output-uint32 | write-utf8 | 0.052 | 0.140 | 0.371 | 192.0 | 232.0 | 0.050-0.097 | 0.138-0.186 |
| output-int64 | write-utf16 | 0.147 | 0.197 | 0.746 | 344.0 | 384.0 | 0.145-0.185 | 0.189-0.38 |
| output-int64 | write-utf8 | 0.142 | 0.196 | 0.724 | 200.0 | 240.0 | 0.132-0.177 | 0.192-0.231 |
| output-uint64 | write-utf16 | 0.157 | 0.192 | 0.818 | 344.0 | 384.0 | 0.145-0.355 | 0.189-0.24 |
| output-uint64 | write-utf8 | 0.129 | 0.182 | 0.709 | 200.0 | 240.0 | 0.123-0.177 | 0.176-0.228 |
| output-intptr | write-utf16 | 0.135 | 0.155 | 0.871 | 328.0 | 368.0 | 0.131-0.184 | 0.146-0.2 |
| output-intptr | write-utf8 | 0.054 | 0.138 | 0.391 | 192.0 | 232.0 | 0.052-0.100 | 0.134-0.186 |
| output-uintptr | write-utf16 | 0.139 | 0.156 | 0.891 | 328.0 | 368.0 | 0.132-0.175 | 0.148-0.198 |
| output-uintptr | write-utf8 | 0.058 | 0.141 | 0.411 | 192.0 | 232.0 | 0.054-0.338 | 0.139-0.199 |
| output-single | write-utf16 | 0.077 | 0.142 | 0.542 | 312.0 | 352.0 | 0.075-0.432 | 0.136-0.189 |
| output-single | write-utf8 | 0.067 | 0.134 | 0.500 | 184.0 | 224.0 | 0.066-0.114 | 0.128-0.173 |
| output-double | write-utf16 | 0.077 | 0.149 | 0.517 | 312.0 | 352.0 | 0.075-0.119 | 0.134-0.178 |
| output-double | write-utf8 | 0.067 | 0.129 | 0.519 | 184.0 | 224.0 | 0.066-0.119 | 0.125-0.167 |
| output-single-general | write-utf16 | 0.167 | omitted | omitted | 328.0 | omitted | 0.165-0.169 | omitted |
| output-single-general | write-utf8 | 0.158 | omitted | omitted | 192.0 | omitted | 0.155-0.465 | omitted |
| output-double-general | write-utf16 | 0.174 | omitted | omitted | 352.0 | omitted | 0.173-0.184 | omitted |
| output-double-general | write-utf8 | 0.163 | omitted | omitted | 200.0 | omitted | 0.161-0.174 | omitted |
| output-half | write-utf16 | 0.162 | omitted | omitted | 312.0 | omitted | 0.155-0.207 | omitted |
| output-half | write-utf8 | 0.152 | omitted | omitted | 184.0 | omitted | 0.144-0.195 | omitted |
| output-char | write-utf16 | 0.069 | 0.131 | 0.527 | 312.0 | 352.0 | 0.065-0.106 | 0.128-0.654 |
| output-char | write-utf8 | 0.054 | 0.119 | 0.454 | 184.0 | 224.0 | 0.051-0.124 | 0.115-0.18 |
| output-bigint-inline | write-utf16 | 0.084 | 0.278 | 0.302 | 344.0 | 560.0 | 0.077-0.122 | 0.265-0.784 |
| output-bigint-inline | write-utf8 | 0.071 | 0.262 | 0.271 | 216.0 | 432.0 | 0.067-0.113 | 0.243-0.306 |
| output-bigint-wide | write-utf16 | 0.310 | omitted | omitted | 432.0 | omitted | 0.307-0.313 | omitted |
| output-bigint-wide | write-utf8 | 0.313 | omitted | omitted | 272.0 | omitted | 0.304-0.322 | omitted |
| output-boolean | write-utf16 | 0.064 | 0.086 | 0.744 | 312.0 | 336.0 | 0.060-0.118 | 0.082-0.134 |
| output-boolean | write-utf8 | 0.050 | 0.152 | 0.329 | 184.0 | 208.0 | 0.047-0.513 | 0.147-0.191 |
| guid | write-utf16 | 0.175 | 0.143 | 1.224 | 384.0 | 512.0 | 0.173-0.880 | 0.136-0.191 |
| guid | write-utf8 | 0.159 | 0.153 | 1.039 | 216.0 | 344.0 | 0.153-0.206 | 0.147-0.205 |
| guid | read-utf16 | 0.041 | 0.116 | 0.353 | 0.0 | 128.0 | 0.040-0.082 | 0.106-0.148 |
| guid | read-utf8 | 0.041 | 0.118 | 0.347 | 0.0 | 128.0 | 0.040-0.080 | 0.114-0.158 |
| base64-0 | write-utf16 | 0.065 | 0.099 | 0.657 | 312.0 | 344.0 | 0.062-0.106 | 0.094-0.563 |
| base64-0 | write-utf8 | 0.054 | 0.083 | 0.651 | 184.0 | 216.0 | 0.049-0.096 | 0.081-0.129 |
| base64-0 | read-utf16 | 0.029 | 0.069 | 0.420 | 0.0 | 56.0 | 0.029-0.067 | 0.068-0.112 |
| base64-0 | read-utf8 | 0.029 | 0.066 | 0.439 | 0.0 | 56.0 | 0.028-0.066 | 0.066-0.104 |
| base64-3 | write-utf16 | 0.069 | 0.135 | 0.511 | 320.0 | 384.0 | 0.065-0.360 | 0.129-0.136 |
| base64-3 | write-utf8 | 0.055 | 0.129 | 0.426 | 184.0 | 248.0 | 0.053-0.056 | 0.123-0.135 |
| base64-3 | read-utf16 | 0.036 | 0.089 | 0.404 | 32.0 | 96.0 | 0.036-0.047 | 0.088-0.09 |
| base64-3 | read-utf8 | 0.038 | 0.098 | 0.388 | 32.0 | 96.0 | 0.037-0.038 | 0.097-0.109 |
| base64-64 | write-utf16 | 0.093 | 0.207 | 0.449 | 488.0 | 720.0 | 0.088-0.093 | 0.198-0.471 |
| base64-64 | write-utf8 | 0.071 | 0.210 | 0.338 | 272.0 | 504.0 | 0.070-0.072 | 0.208-0.22 |
| base64-64 | read-utf16 | 0.136 | 0.292 | 0.466 | 88.0 | 320.0 | 0.132-0.137 | 0.282-0.299 |
| base64-64 | read-utf8 | 0.114 | 0.297 | 0.384 | 88.0 | 320.0 | 0.108-0.118 | 0.294-0.301 |
| base64-4096 | write-utf16 | 3.504 | 4.962 | 0.706 | 27368.0 | 38632.0 | 3.407-3.831 | 4.6-6.178 |
| base64-4096 | write-utf8 | 2.001 | 3.776 | 0.530 | 13712.0 | 24848.0 | 1.823-2.343 | 3.604-4.841 |
| base64-4096 | read-utf16 | 6.893 | 12.463 | 0.553 | 4120.0 | 15104.0 | 6.695-7.379 | 11.967-13.207 |
| base64-4096 | read-utf8 | 6.090 | 12.715 | 0.479 | 4120.0 | 15104.0 | 5.852-6.446 | 12.086-13.921 |
| output-string | write-utf16 | 0.155 | 0.131 | 1.183 | 352.0 | 384.0 | 0.153-0.167 | 0.127-0.134 |
| output-string | write-utf8 | 0.147 | 0.134 | 1.097 | 208.0 | 240.0 | 0.145-0.156 | 0.129-0.135 |
| output-string | read-utf16 | 0.054 | 0.074 | 0.730 | 72.0 | 104.0 | 0.053-0.066 | 0.073-0.076 |
| output-string | read-utf8 | 0.065 | 0.084 | 0.774 | 72.0 | 104.0 | 0.064-0.568 | 0.083-0.084 |
| output-string-unicode | write-utf16 | 0.147 | 0.157 | 0.936 | 328.0 | 360.0 | 0.144-0.156 | 0.151-0.171 |
| output-string-unicode | write-utf8 | 0.074 | 0.162 | 0.457 | 192.0 | 224.0 | 0.071-0.082 | 0.154-0.164 |
| output-string-unicode | read-utf16 | 0.091 | 0.109 | 0.835 | 136.0 | 168.0 | 0.090-0.092 | 0.107-0.113 |
| output-string-unicode | read-utf8 | 0.090 | 0.119 | 0.756 | 136.0 | 168.0 | 0.090-0.093 | 0.116-0.547 |
| output-model | write-utf16 | 0.604 | 2.719 | 0.222 | 1288.0 | 3240.0 | 0.569-0.718 | 2.572-3.284 |
| output-model | write-utf8 | 0.465 | 2.871 | 0.162 | 688.0 | 2640.0 | 0.437-0.624 | 2.826-6.748 |
| output-model | read-utf16 | 1.337 | 3.858 | 0.347 | 304.0 | 2920.0 | 1.269-1.435 | 3.678-4.262 |
| output-model | read-utf8 | 1.362 | 3.514 | 0.388 | 304.0 | 2920.0 | 1.309-1.396 | 3.16-3.817 |

Actual omissions:
OMITTED case=output-single-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-double-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-half engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-bigint-wide engine=indirect reason=tree-precision-or-range-does-not-match

generated: 164 cells, 820 samples
ENV runtime=.NET 10.0.12 platform=arch-x64 dynamic=True route=generated solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |
|---|---|---:|---:|---:|---:|---:|---|---|
| decimal-output-0 | write-utf16 | 0.059 | 0.083 | 0.711 | 304.0 | 344.0 | 0.058-1.862 | 0.078-0.124 |
| decimal-output-0 | write-utf8 | 0.045 | 0.067 | 0.672 | 184.0 | 224.0 | 0.044-0.093 | 0.065-0.11 |
| decimal-output-1 | write-utf16 | 0.063 | 0.121 | 0.521 | 304.0 | 344.0 | 0.060-0.069 | 0.118-0.122 |
| decimal-output-1 | write-utf8 | 0.053 | 0.108 | 0.491 | 184.0 | 224.0 | 0.052-0.056 | 0.1-0.111 |
| decimal-output-2 | write-utf16 | 0.077 | 0.151 | 0.510 | 320.0 | 360.0 | 0.077-0.080 | 0.144-0.763 |
| decimal-output-2 | write-utf8 | 0.069 | 0.123 | 0.561 | 184.0 | 224.0 | 0.069-0.070 | 0.122-0.127 |
| decimal-output-3 | write-utf16 | 0.138 | 0.154 | 0.896 | 328.0 | 368.0 | 0.135-0.151 | 0.152-0.434 |
| decimal-output-3 | write-utf8 | 0.061 | 0.140 | 0.436 | 192.0 | 232.0 | 0.059-0.062 | 0.137-0.147 |
| decimal-output-4 | write-utf16 | 0.150 | 0.195 | 0.769 | 344.0 | 384.0 | 0.143-0.152 | 0.188-0.203 |
| decimal-output-4 | write-utf8 | 0.135 | 0.175 | 0.771 | 200.0 | 240.0 | 0.128-0.138 | 0.171-0.177 |
| decimal-output-5 | write-utf16 | 0.162 | 0.208 | 0.779 | 368.0 | 408.0 | 0.156-0.164 | 0.202-5.265 |
| decimal-output-5 | write-utf8 | 0.147 | 0.195 | 0.754 | 208.0 | 248.0 | 0.142-0.150 | 0.193-0.198 |
| decimal-output-6 | write-utf16 | 0.146 | 0.182 | 0.802 | 368.0 | 408.0 | 0.141-0.149 | 0.178-0.194 |
| decimal-output-6 | write-utf8 | 0.130 | 0.164 | 0.793 | 208.0 | 248.0 | 0.125-0.131 | 0.158-0.61 |
| decimal-output-7 | write-utf16 | 0.156 | 0.221 | 0.706 | 360.0 | 400.0 | 0.153-0.251 | 0.216-0.222 |
| decimal-output-7 | write-utf8 | 0.143 | 0.199 | 0.719 | 208.0 | 248.0 | 0.139-0.147 | 0.198-0.201 |
| output-byte | write-utf16 | 0.067 | 0.135 | 0.496 | 312.0 | 352.0 | 0.065-0.122 | 0.126-0.171 |
| output-byte | write-utf8 | 0.050 | 0.116 | 0.431 | 184.0 | 224.0 | 0.048-0.094 | 0.114-0.165 |
| output-sbyte | write-utf16 | 0.068 | 0.137 | 0.496 | 312.0 | 352.0 | 0.066-0.190 | 0.136-0.188 |
| output-sbyte | write-utf8 | 0.056 | 0.116 | 0.483 | 184.0 | 224.0 | 0.054-0.098 | 0.109-0.163 |
| output-int16 | write-utf16 | 0.076 | 0.153 | 0.497 | 320.0 | 360.0 | 0.067-0.110 | 0.132-0.199 |
| output-int16 | write-utf8 | 0.078 | 0.140 | 0.557 | 184.0 | 224.0 | 0.052-0.205 | 0.122-0.193 |
| output-uint16 | write-utf16 | 0.066 | 0.132 | 0.500 | 312.0 | 352.0 | 0.065-0.104 | 0.13-0.178 |
| output-uint16 | write-utf8 | 0.049 | 0.117 | 0.419 | 184.0 | 224.0 | 0.047-0.093 | 0.11-0.16 |
| output-int32 | write-utf16 | 0.131 | 0.161 | 0.814 | 328.0 | 368.0 | 0.130-0.267 | 0.153-0.209 |
| output-int32 | write-utf8 | 0.052 | 0.138 | 0.377 | 192.0 | 232.0 | 0.051-0.094 | 0.134-0.187 |
| output-uint32 | write-utf16 | 0.134 | 0.160 | 0.838 | 328.0 | 368.0 | 0.132-0.187 | 0.153-0.204 |
| output-uint32 | write-utf8 | 0.053 | 0.138 | 0.384 | 192.0 | 232.0 | 0.051-0.172 | 0.136-0.188 |
| output-int64 | write-utf16 | 0.161 | 0.204 | 0.789 | 344.0 | 384.0 | 0.159-0.203 | 0.202-0.246 |
| output-int64 | write-utf8 | 0.133 | 0.179 | 0.743 | 200.0 | 240.0 | 0.132-0.186 | 0.178-0.233 |
| output-uint64 | write-utf16 | 0.141 | 0.196 | 0.719 | 344.0 | 384.0 | 0.137-0.187 | 0.195-0.343 |
| output-uint64 | write-utf8 | 0.126 | 0.184 | 0.685 | 200.0 | 240.0 | 0.124-0.180 | 0.18-0.223 |
| output-intptr | write-utf16 | 0.140 | 0.164 | 0.854 | 328.0 | 368.0 | 0.138-0.184 | 0.154-0.206 |
| output-intptr | write-utf8 | 0.054 | 0.136 | 0.397 | 192.0 | 232.0 | 0.052-0.193 | 0.134-0.194 |
| output-uintptr | write-utf16 | 0.138 | 0.163 | 0.847 | 328.0 | 368.0 | 0.135-0.193 | 0.155-0.21 |
| output-uintptr | write-utf8 | 0.058 | 0.141 | 0.411 | 192.0 | 232.0 | 0.058-0.107 | 0.138-0.188 |
| output-single | write-utf16 | 0.077 | 0.142 | 0.542 | 312.0 | 352.0 | 0.076-0.128 | 0.139-0.189 |
| output-single | write-utf8 | 0.065 | 0.130 | 0.500 | 184.0 | 224.0 | 0.064-0.204 | 0.128-0.174 |
| output-double | write-utf16 | 0.080 | 0.142 | 0.563 | 312.0 | 352.0 | 0.076-0.122 | 0.128-0.272 |
| output-double | write-utf8 | 0.067 | 0.122 | 0.549 | 184.0 | 224.0 | 0.065-0.113 | 0.119-0.167 |
| output-single-general | write-utf16 | 0.169 | omitted | omitted | 328.0 | omitted | 0.164-0.175 | omitted |
| output-single-general | write-utf8 | 0.154 | omitted | omitted | 192.0 | omitted | 0.151-0.156 | omitted |
| output-double-general | write-utf16 | 0.176 | omitted | omitted | 352.0 | omitted | 0.175-0.232 | omitted |
| output-double-general | write-utf8 | 0.162 | omitted | omitted | 200.0 | omitted | 0.157-0.168 | omitted |
| output-half | write-utf16 | 0.170 | omitted | omitted | 312.0 | omitted | 0.167-0.213 | omitted |
| output-half | write-utf8 | 0.153 | omitted | omitted | 184.0 | omitted | 0.148-0.302 | omitted |
| output-char | write-utf16 | 0.074 | 0.134 | 0.552 | 312.0 | 352.0 | 0.064-0.104 | 0.127-0.179 |
| output-char | write-utf8 | 0.051 | 0.118 | 0.432 | 184.0 | 224.0 | 0.048-0.101 | 0.114-0.163 |
| output-bigint-inline | write-utf16 | 0.079 | 0.263 | 0.300 | 344.0 | 560.0 | 0.076-0.126 | 0.25-0.383 |
| output-bigint-inline | write-utf8 | 0.066 | 0.247 | 0.267 | 216.0 | 432.0 | 0.065-0.111 | 0.235-0.28 |
| output-bigint-wide | write-utf16 | 0.318 | omitted | omitted | 432.0 | omitted | 0.307-0.421 | omitted |
| output-bigint-wide | write-utf8 | 0.294 | omitted | omitted | 272.0 | omitted | 0.288-0.336 | omitted |
| output-boolean | write-utf16 | 0.060 | 0.088 | 0.682 | 312.0 | 336.0 | 0.060-0.098 | 0.079-0.124 |
| output-boolean | write-utf8 | 0.047 | 0.143 | 0.329 | 184.0 | 208.0 | 0.043-0.087 | 0.14-0.187 |
| guid | write-utf16 | 0.181 | 0.149 | 1.215 | 384.0 | 512.0 | 0.172-0.213 | 0.144-0.195 |
| guid | write-utf8 | 0.169 | 0.159 | 1.063 | 216.0 | 344.0 | 0.159-0.279 | 0.157-0.212 |
| guid | read-utf16 | 0.044 | 0.111 | 0.396 | 0.0 | 128.0 | 0.044-0.097 | 0.108-0.15 |
| guid | read-utf8 | 0.040 | 0.126 | 0.317 | 0.0 | 128.0 | 0.039-0.080 | 0.125-0.17 |
| base64-0 | write-utf16 | 0.066 | 0.107 | 0.617 | 312.0 | 344.0 | 0.064-0.103 | 0.095-0.228 |
| base64-0 | write-utf8 | 0.051 | 0.083 | 0.614 | 184.0 | 216.0 | 0.049-0.093 | 0.081-0.129 |
| base64-0 | read-utf16 | 0.028 | 0.059 | 0.475 | 0.0 | 56.0 | 0.028-0.064 | 0.057-0.096 |
| base64-0 | read-utf8 | 0.028 | 0.055 | 0.509 | 0.0 | 56.0 | 0.027-0.064 | 0.053-0.101 |
| base64-3 | write-utf16 | 0.069 | 0.134 | 0.515 | 320.0 | 384.0 | 0.064-0.165 | 0.133-0.15 |
| base64-3 | write-utf8 | 0.054 | 0.128 | 0.422 | 184.0 | 248.0 | 0.054-0.056 | 0.126-0.131 |
| base64-3 | read-utf16 | 0.037 | 0.079 | 0.468 | 32.0 | 96.0 | 0.036-0.037 | 0.078-0.088 |
| base64-3 | read-utf8 | 0.037 | 0.088 | 0.420 | 32.0 | 96.0 | 0.036-0.038 | 0.087-0.097 |
| base64-64 | write-utf16 | 0.097 | 0.205 | 0.473 | 488.0 | 720.0 | 0.092-0.208 | 0.2-0.279 |
| base64-64 | write-utf8 | 0.072 | 0.204 | 0.353 | 272.0 | 504.0 | 0.070-0.074 | 0.199-0.213 |
| base64-64 | read-utf16 | 0.140 | 0.273 | 0.513 | 88.0 | 320.0 | 0.138-0.142 | 0.272-0.287 |
| base64-64 | read-utf8 | 0.116 | 0.284 | 0.408 | 88.0 | 320.0 | 0.110-0.126 | 0.283-0.288 |
| base64-4096 | write-utf16 | 2.132 | 3.449 | 0.618 | 27368.0 | 38632.0 | 1.945-2.597 | 3.019-3.598 |
| base64-4096 | write-utf8 | 1.450 | 2.700 | 0.537 | 13712.0 | 24848.0 | 1.180-1.495 | 2.682-2.859 |
| base64-4096 | read-utf16 | 7.126 | 11.528 | 0.618 | 4120.0 | 15104.0 | 7.010-8.947 | 11.354-11.672 |
| base64-4096 | read-utf8 | 5.870 | 11.666 | 0.503 | 4120.0 | 15104.0 | 5.838-6.124 | 11.311-12.316 |
| output-string | write-utf16 | 0.160 | 0.136 | 1.176 | 352.0 | 384.0 | 0.157-0.161 | 0.135-0.273 |
| output-string | write-utf8 | 0.155 | 0.134 | 1.157 | 208.0 | 240.0 | 0.152-0.165 | 0.127-0.136 |
| output-string | read-utf16 | 0.055 | 0.076 | 0.724 | 72.0 | 104.0 | 0.054-0.069 | 0.073-0.077 |
| output-string | read-utf8 | 0.067 | 0.090 | 0.744 | 72.0 | 104.0 | 0.066-0.068 | 0.088-0.09 |
| output-string-unicode | write-utf16 | 0.145 | 0.166 | 0.873 | 328.0 | 360.0 | 0.140-0.156 | 0.16-0.169 |
| output-string-unicode | write-utf8 | 0.066 | 0.155 | 0.426 | 192.0 | 224.0 | 0.065-0.069 | 0.152-0.159 |
| output-string-unicode | read-utf16 | 0.089 | 0.125 | 0.712 | 136.0 | 168.0 | 0.087-0.099 | 0.123-0.134 |
| output-string-unicode | read-utf8 | 0.099 | 0.127 | 0.780 | 136.0 | 168.0 | 0.095-0.214 | 0.12-0.133 |
| output-model | write-utf16 | 0.609 | 2.804 | 0.217 | 1288.0 | 3240.0 | 0.602-0.654 | 2.614-2.83 |
| output-model | write-utf8 | 0.491 | 2.841 | 0.173 | 688.0 | 2640.0 | 0.486-0.734 | 2.771-2.958 |
| output-model | read-utf16 | 1.326 | 3.882 | 0.342 | 304.0 | 2920.0 | 1.294-1.332 | 3.844-4.052 |
| output-model | read-utf8 | 1.349 | 3.409 | 0.396 | 304.0 | 2920.0 | 1.316-1.521 | 3.346-3.592 |

Actual omissions:
OMITTED case=output-single-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-double-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-half engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-bigint-wide engine=indirect reason=tree-precision-or-range-does-not-match
