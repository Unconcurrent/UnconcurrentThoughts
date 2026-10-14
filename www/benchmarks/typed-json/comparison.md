
ordinary: 164 cells, 820 samples
ENV runtime=.NET 10.0.12 platform=arch-x64 dynamic=True route=ordinary solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |
|---|---|---:|---:|---:|---:|---:|---|---|
| decimal-output-0 | write-utf16 | 0.118 | 0.149 | 0.792 | 304.0 | 344.0 | 0.116-0.178 | 0.144-0.2 |
| decimal-output-0 | write-utf8 | 0.080 | 0.116 | 0.690 | 184.0 | 224.0 | 0.075-0.133 | 0.113-0.163 |
| decimal-output-1 | write-utf16 | 0.078 | 0.187 | 0.417 | 304.0 | 344.0 | 0.061-0.176 | 0.116-0.659 |
| decimal-output-1 | write-utf8 | 0.052 | 0.106 | 0.491 | 184.0 | 224.0 | 0.050-0.100 | 0.1-0.19 |
| decimal-output-2 | write-utf16 | 0.085 | 0.146 | 0.582 | 320.0 | 360.0 | 0.075-0.090 | 0.144-0.177 |
| decimal-output-2 | write-utf8 | 0.069 | 0.138 | 0.500 | 184.0 | 224.0 | 0.067-0.070 | 0.136-0.529 |
| decimal-output-3 | write-utf16 | 0.139 | 0.155 | 0.897 | 328.0 | 368.0 | 0.131-0.141 | 0.151-0.156 |
| decimal-output-3 | write-utf8 | 0.062 | 0.146 | 0.425 | 192.0 | 232.0 | 0.059-0.068 | 0.142-0.153 |
| decimal-output-4 | write-utf16 | 0.147 | 0.195 | 0.754 | 344.0 | 384.0 | 0.144-0.151 | 0.184-0.285 |
| decimal-output-4 | write-utf8 | 0.132 | 0.176 | 0.750 | 200.0 | 240.0 | 0.130-0.148 | 0.175-0.183 |
| decimal-output-5 | write-utf16 | 0.158 | 0.208 | 0.760 | 368.0 | 408.0 | 0.150-0.167 | 0.198-0.268 |
| decimal-output-5 | write-utf8 | 0.141 | 0.197 | 0.716 | 208.0 | 248.0 | 0.139-0.143 | 0.19-0.212 |
| decimal-output-6 | write-utf16 | 0.138 | 0.182 | 0.758 | 368.0 | 408.0 | 0.136-0.141 | 0.175-0.185 |
| decimal-output-6 | write-utf8 | 0.128 | 0.165 | 0.776 | 208.0 | 248.0 | 0.121-0.132 | 0.163-0.166 |
| decimal-output-7 | write-utf16 | 0.152 | 0.217 | 0.700 | 360.0 | 400.0 | 0.150-0.152 | 0.212-0.27 |
| decimal-output-7 | write-utf8 | 0.140 | 0.202 | 0.693 | 208.0 | 248.0 | 0.135-0.144 | 0.197-0.212 |
| output-byte | write-utf16 | 0.061 | 0.126 | 0.484 | 312.0 | 352.0 | 0.059-0.198 | 0.12-0.162 |
| output-byte | write-utf8 | 0.048 | 0.110 | 0.436 | 184.0 | 224.0 | 0.045-0.090 | 0.104-0.154 |
| output-sbyte | write-utf16 | 0.062 | 0.131 | 0.473 | 312.0 | 352.0 | 0.059-0.103 | 0.124-0.173 |
| output-sbyte | write-utf8 | 0.047 | 0.118 | 0.398 | 184.0 | 224.0 | 0.047-0.091 | 0.116-0.162 |
| output-int16 | write-utf16 | 0.062 | 0.132 | 0.470 | 320.0 | 360.0 | 0.061-0.295 | 0.13-0.182 |
| output-int16 | write-utf8 | 0.049 | 0.133 | 0.368 | 184.0 | 224.0 | 0.048-0.091 | 0.131-0.169 |
| output-uint16 | write-utf16 | 0.067 | 0.133 | 0.504 | 312.0 | 352.0 | 0.059-0.222 | 0.129-0.184 |
| output-uint16 | write-utf8 | 0.049 | 0.123 | 0.398 | 184.0 | 224.0 | 0.046-0.091 | 0.114-0.174 |
| output-int32 | write-utf16 | 0.130 | 0.158 | 0.823 | 328.0 | 368.0 | 0.122-0.171 | 0.152-0.205 |
| output-int32 | write-utf8 | 0.051 | 0.141 | 0.362 | 192.0 | 232.0 | 0.050-0.096 | 0.135-0.183 |
| output-uint32 | write-utf16 | 0.137 | 0.156 | 0.878 | 328.0 | 368.0 | 0.131-0.187 | 0.148-0.213 |
| output-uint32 | write-utf8 | 0.053 | 0.143 | 0.371 | 192.0 | 232.0 | 0.050-0.130 | 0.141-0.182 |
| output-int64 | write-utf16 | 0.145 | 0.197 | 0.736 | 344.0 | 384.0 | 0.138-0.179 | 0.194-0.385 |
| output-int64 | write-utf8 | 0.131 | 0.176 | 0.744 | 200.0 | 240.0 | 0.123-0.177 | 0.174-0.23 |
| output-uint64 | write-utf16 | 0.143 | 0.191 | 0.749 | 344.0 | 384.0 | 0.140-0.346 | 0.186-0.237 |
| output-uint64 | write-utf8 | 0.126 | 0.179 | 0.704 | 200.0 | 240.0 | 0.117-0.170 | 0.173-0.215 |
| output-intptr | write-utf16 | 0.132 | 0.152 | 0.868 | 328.0 | 368.0 | 0.127-0.184 | 0.147-0.197 |
| output-intptr | write-utf8 | 0.053 | 0.141 | 0.376 | 192.0 | 232.0 | 0.051-0.098 | 0.136-0.187 |
| output-uintptr | write-utf16 | 0.137 | 0.156 | 0.878 | 328.0 | 368.0 | 0.132-0.178 | 0.145-0.201 |
| output-uintptr | write-utf8 | 0.066 | 0.145 | 0.455 | 192.0 | 232.0 | 0.055-0.329 | 0.142-0.194 |
| output-single | write-utf16 | 0.075 | 0.137 | 0.547 | 312.0 | 352.0 | 0.073-0.416 | 0.131-0.186 |
| output-single | write-utf8 | 0.063 | 0.126 | 0.500 | 184.0 | 224.0 | 0.063-0.108 | 0.122-0.173 |
| output-double | write-utf16 | 0.078 | 0.138 | 0.565 | 312.0 | 352.0 | 0.076-0.117 | 0.135-0.177 |
| output-double | write-utf8 | 0.066 | 0.131 | 0.504 | 184.0 | 224.0 | 0.064-0.110 | 0.125-0.183 |
| output-single-general | write-utf16 | 0.163 | omitted | omitted | 328.0 | omitted | 0.160-0.167 | omitted |
| output-single-general | write-utf8 | 0.162 | omitted | omitted | 192.0 | omitted | 0.152-0.462 | omitted |
| output-double-general | write-utf16 | 0.174 | omitted | omitted | 352.0 | omitted | 0.169-0.180 | omitted |
| output-double-general | write-utf8 | 0.161 | omitted | omitted | 200.0 | omitted | 0.156-0.165 | omitted |
| output-half | write-utf16 | 0.157 | omitted | omitted | 312.0 | omitted | 0.157-0.214 | omitted |
| output-half | write-utf8 | 0.151 | omitted | omitted | 184.0 | omitted | 0.141-0.195 | omitted |
| output-char | write-utf16 | 0.064 | 0.131 | 0.489 | 312.0 | 352.0 | 0.061-0.103 | 0.13-0.673 |
| output-char | write-utf8 | 0.050 | 0.117 | 0.427 | 184.0 | 224.0 | 0.048-0.127 | 0.115-0.165 |
| output-bigint-inline | write-utf16 | 0.080 | 0.268 | 0.299 | 344.0 | 560.0 | 0.078-0.120 | 0.259-0.727 |
| output-bigint-inline | write-utf8 | 0.069 | 0.253 | 0.273 | 216.0 | 432.0 | 0.065-0.110 | 0.246-0.295 |
| output-bigint-wide | write-utf16 | 0.306 | omitted | omitted | 432.0 | omitted | 0.299-0.319 | omitted |
| output-bigint-wide | write-utf8 | 0.306 | omitted | omitted | 272.0 | omitted | 0.302-0.317 | omitted |
| output-boolean | write-utf16 | 0.060 | 0.083 | 0.723 | 312.0 | 336.0 | 0.059-0.120 | 0.079-0.129 |
| output-boolean | write-utf8 | 0.048 | 0.146 | 0.329 | 184.0 | 208.0 | 0.044-0.495 | 0.143-0.186 |
| guid | write-utf16 | 0.182 | 0.143 | 1.273 | 384.0 | 512.0 | 0.175-0.890 | 0.127-0.19 |
| guid | write-utf8 | 0.162 | 0.153 | 1.059 | 216.0 | 344.0 | 0.161-0.203 | 0.152-0.197 |
| guid | read-utf16 | 0.040 | 0.111 | 0.360 | 0.0 | 128.0 | 0.040-0.082 | 0.105-0.153 |
| guid | read-utf8 | 0.040 | 0.119 | 0.336 | 0.0 | 128.0 | 0.040-0.079 | 0.115-0.175 |
| base64-0 | write-utf16 | 0.062 | 0.095 | 0.653 | 312.0 | 344.0 | 0.060-0.112 | 0.092-0.542 |
| base64-0 | write-utf8 | 0.050 | 0.082 | 0.610 | 184.0 | 216.0 | 0.048-0.095 | 0.079-0.126 |
| base64-0 | read-utf16 | 0.028 | 0.059 | 0.475 | 0.0 | 56.0 | 0.028-0.064 | 0.057-0.098 |
| base64-0 | read-utf8 | 0.028 | 0.054 | 0.519 | 0.0 | 56.0 | 0.027-0.071 | 0.054-0.092 |
| base64-3 | write-utf16 | 0.069 | 0.132 | 0.523 | 320.0 | 384.0 | 0.065-0.367 | 0.129-0.135 |
| base64-3 | write-utf8 | 0.056 | 0.126 | 0.444 | 184.0 | 248.0 | 0.054-0.057 | 0.119-0.127 |
| base64-3 | read-utf16 | 0.036 | 0.077 | 0.468 | 32.0 | 96.0 | 0.035-0.036 | 0.076-0.079 |
| base64-3 | read-utf8 | 0.037 | 0.086 | 0.430 | 32.0 | 96.0 | 0.037-0.037 | 0.084-0.087 |
| base64-64 | write-utf16 | 0.086 | 0.195 | 0.441 | 488.0 | 720.0 | 0.081-0.093 | 0.183-0.429 |
| base64-64 | write-utf8 | 0.067 | 0.200 | 0.335 | 272.0 | 504.0 | 0.066-0.070 | 0.2-0.208 |
| base64-64 | read-utf16 | 0.130 | 0.271 | 0.480 | 88.0 | 320.0 | 0.126-0.141 | 0.269-0.278 |
| base64-64 | read-utf8 | 0.105 | 0.274 | 0.383 | 88.0 | 320.0 | 0.103-0.116 | 0.271-0.276 |
| base64-4096 | write-utf16 | 2.867 | 4.635 | 0.619 | 27368.0 | 38632.0 | 2.108-3.065 | 4.046-4.867 |
| base64-4096 | write-utf8 | 1.618 | 3.309 | 0.489 | 13712.0 | 24848.0 | 1.259-1.765 | 3.207-3.677 |
| base64-4096 | read-utf16 | 6.919 | 11.953 | 0.579 | 4120.0 | 15104.0 | 6.654-6.998 | 11.604-11.987 |
| base64-4096 | read-utf8 | 5.875 | 11.903 | 0.494 | 4120.0 | 15104.0 | 5.673-6.196 | 11.823-12.671 |
| output-string | write-utf16 | 0.154 | 0.131 | 1.176 | 352.0 | 384.0 | 0.153-0.162 | 0.124-0.134 |
| output-string | write-utf8 | 0.146 | 0.127 | 1.150 | 208.0 | 240.0 | 0.145-0.147 | 0.126-0.128 |
| output-string | read-utf16 | 0.055 | 0.072 | 0.764 | 72.0 | 104.0 | 0.054-0.057 | 0.071-0.075 |
| output-string | read-utf8 | 0.063 | 0.082 | 0.768 | 72.0 | 104.0 | 0.062-0.541 | 0.081-0.092 |
| output-string-unicode | write-utf16 | 0.146 | 0.149 | 0.980 | 328.0 | 360.0 | 0.140-0.156 | 0.145-0.163 |
| output-string-unicode | write-utf8 | 0.069 | 0.154 | 0.448 | 192.0 | 224.0 | 0.068-0.075 | 0.15-0.159 |
| output-string-unicode | read-utf16 | 0.090 | 0.111 | 0.811 | 136.0 | 168.0 | 0.088-0.091 | 0.107-0.115 |
| output-string-unicode | read-utf8 | 0.089 | 0.111 | 0.802 | 136.0 | 168.0 | 0.086-0.090 | 0.108-0.52 |
| output-model | write-utf16 | 0.576 | 2.504 | 0.230 | 1288.0 | 3240.0 | 0.555-0.627 | 2.46-2.644 |
| output-model | write-utf8 | 0.439 | 2.730 | 0.161 | 688.0 | 2640.0 | 0.422-0.451 | 2.675-6.408 |
| output-model | read-utf16 | 1.260 | 3.729 | 0.338 | 304.0 | 2920.0 | 1.220-1.276 | 3.59-3.798 |
| output-model | read-utf8 | 1.328 | 3.181 | 0.417 | 304.0 | 2920.0 | 1.276-1.352 | 3.115-3.466 |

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
| decimal-output-0 | write-utf16 | 0.059 | 0.081 | 0.728 | 304.0 | 344.0 | 0.057-1.390 | 0.077-0.123 |
| decimal-output-0 | write-utf8 | 0.046 | 0.071 | 0.648 | 184.0 | 224.0 | 0.045-0.103 | 0.068-0.111 |
| decimal-output-1 | write-utf16 | 0.062 | 0.113 | 0.549 | 304.0 | 344.0 | 0.058-0.063 | 0.103-0.12 |
| decimal-output-1 | write-utf8 | 0.052 | 0.105 | 0.495 | 184.0 | 224.0 | 0.050-0.053 | 0.098-0.109 |
| decimal-output-2 | write-utf16 | 0.078 | 0.138 | 0.565 | 320.0 | 360.0 | 0.077-0.495 | 0.137-0.143 |
| decimal-output-2 | write-utf8 | 0.069 | 0.132 | 0.523 | 184.0 | 224.0 | 0.067-0.070 | 0.126-0.137 |
| decimal-output-3 | write-utf16 | 0.139 | 0.148 | 0.939 | 328.0 | 368.0 | 0.130-0.146 | 0.147-0.154 |
| decimal-output-3 | write-utf8 | 0.061 | 0.145 | 0.421 | 192.0 | 232.0 | 0.060-0.241 | 0.144-0.156 |
| decimal-output-4 | write-utf16 | 0.148 | 0.190 | 0.779 | 344.0 | 384.0 | 0.144-0.151 | 0.185-0.199 |
| decimal-output-4 | write-utf8 | 0.139 | 0.185 | 0.751 | 200.0 | 240.0 | 0.133-0.146 | 0.179-0.188 |
| decimal-output-5 | write-utf16 | 0.162 | 0.208 | 0.779 | 368.0 | 408.0 | 0.161-0.177 | 0.201-0.4 |
| decimal-output-5 | write-utf8 | 0.148 | 0.203 | 0.729 | 208.0 | 248.0 | 0.144-0.150 | 0.2-0.213 |
| decimal-output-6 | write-utf16 | 0.142 | 0.173 | 0.821 | 368.0 | 408.0 | 0.138-0.144 | 0.172-0.184 |
| decimal-output-6 | write-utf8 | 0.130 | 0.164 | 0.793 | 208.0 | 248.0 | 0.127-0.138 | 0.158-0.328 |
| decimal-output-7 | write-utf16 | 0.155 | 0.212 | 0.731 | 360.0 | 400.0 | 0.154-0.156 | 0.211-0.218 |
| decimal-output-7 | write-utf8 | 0.139 | 0.215 | 0.647 | 208.0 | 248.0 | 0.135-0.143 | 0.209-0.381 |
| output-byte | write-utf16 | 0.061 | 0.123 | 0.496 | 312.0 | 352.0 | 0.060-0.102 | 0.117-0.168 |
| output-byte | write-utf8 | 0.048 | 0.113 | 0.425 | 184.0 | 224.0 | 0.048-0.089 | 0.107-0.154 |
| output-sbyte | write-utf16 | 0.064 | 0.123 | 0.520 | 312.0 | 352.0 | 0.060-0.103 | 0.123-0.172 |
| output-sbyte | write-utf8 | 0.051 | 0.124 | 0.411 | 184.0 | 224.0 | 0.049-0.097 | 0.116-0.468 |
| output-int16 | write-utf16 | 0.063 | 0.133 | 0.474 | 320.0 | 360.0 | 0.061-0.107 | 0.131-0.178 |
| output-int16 | write-utf8 | 0.050 | 0.124 | 0.403 | 184.0 | 224.0 | 0.049-0.095 | 0.121-0.163 |
| output-uint16 | write-utf16 | 0.062 | 0.132 | 0.470 | 312.0 | 352.0 | 0.060-0.461 | 0.13-0.177 |
| output-uint16 | write-utf8 | 0.051 | 0.124 | 0.411 | 184.0 | 224.0 | 0.050-0.106 | 0.12-0.165 |
| output-int32 | write-utf16 | 0.136 | 0.159 | 0.855 | 328.0 | 368.0 | 0.135-0.418 | 0.158-0.207 |
| output-int32 | write-utf8 | 0.051 | 0.152 | 0.336 | 192.0 | 232.0 | 0.051-0.100 | 0.146-0.202 |
| output-uint32 | write-utf16 | 0.132 | 0.154 | 0.857 | 328.0 | 368.0 | 0.131-0.185 | 0.146-0.197 |
| output-uint32 | write-utf8 | 0.054 | 0.145 | 0.372 | 192.0 | 232.0 | 0.051-0.096 | 0.145-0.19 |
| output-int64 | write-utf16 | 0.148 | 0.194 | 0.763 | 344.0 | 384.0 | 0.138-0.190 | 0.191-0.251 |
| output-int64 | write-utf8 | 0.131 | 0.186 | 0.704 | 200.0 | 240.0 | 0.128-0.189 | 0.178-0.238 |
| output-uint64 | write-utf16 | 0.145 | 0.208 | 0.697 | 344.0 | 384.0 | 0.144-0.188 | 0.194-0.555 |
| output-uint64 | write-utf8 | 0.131 | 0.184 | 0.712 | 200.0 | 240.0 | 0.127-0.176 | 0.178-0.236 |
| output-intptr | write-utf16 | 0.144 | 0.156 | 0.923 | 328.0 | 368.0 | 0.130-0.486 | 0.149-0.206 |
| output-intptr | write-utf8 | 0.053 | 0.141 | 0.376 | 192.0 | 232.0 | 0.051-0.109 | 0.139-0.191 |
| output-uintptr | write-utf16 | 0.136 | 0.151 | 0.901 | 328.0 | 368.0 | 0.132-0.186 | 0.144-0.209 |
| output-uintptr | write-utf8 | 0.053 | 0.145 | 0.366 | 192.0 | 232.0 | 0.052-0.100 | 0.144-0.191 |
| output-single | write-utf16 | 0.075 | 0.137 | 0.547 | 312.0 | 352.0 | 0.072-0.132 | 0.132-0.186 |
| output-single | write-utf8 | 0.065 | 0.126 | 0.516 | 184.0 | 224.0 | 0.063-0.110 | 0.125-0.539 |
| output-double | write-utf16 | 0.079 | 0.139 | 0.568 | 312.0 | 352.0 | 0.079-0.126 | 0.137-0.192 |
| output-double | write-utf8 | 0.078 | 0.126 | 0.619 | 184.0 | 224.0 | 0.066-0.502 | 0.124-0.167 |
| output-single-general | write-utf16 | 0.165 | omitted | omitted | 328.0 | omitted | 0.164-0.177 | omitted |
| output-single-general | write-utf8 | 0.157 | omitted | omitted | 192.0 | omitted | 0.155-0.166 | omitted |
| output-double-general | write-utf16 | 0.177 | omitted | omitted | 352.0 | omitted | 0.168-0.180 | omitted |
| output-double-general | write-utf8 | 0.158 | omitted | omitted | 200.0 | omitted | 0.154-0.174 | omitted |
| output-half | write-utf16 | 0.166 | omitted | omitted | 312.0 | omitted | 0.160-0.567 | omitted |
| output-half | write-utf8 | 0.155 | omitted | omitted | 184.0 | omitted | 0.146-0.205 | omitted |
| output-char | write-utf16 | 0.062 | 0.132 | 0.470 | 312.0 | 352.0 | 0.060-0.112 | 0.13-0.179 |
| output-char | write-utf8 | 0.050 | 0.121 | 0.413 | 184.0 | 224.0 | 0.048-0.093 | 0.119-0.166 |
| output-bigint-inline | write-utf16 | 0.078 | 0.268 | 0.291 | 344.0 | 560.0 | 0.075-0.119 | 0.264-0.323 |
| output-bigint-inline | write-utf8 | 0.068 | 0.261 | 0.261 | 216.0 | 432.0 | 0.066-0.112 | 0.247-0.545 |
| output-bigint-wide | write-utf16 | 0.305 | omitted | omitted | 432.0 | omitted | 0.300-0.620 | omitted |
| output-bigint-wide | write-utf8 | 0.292 | omitted | omitted | 272.0 | omitted | 0.288-0.301 | omitted |
| output-boolean | write-utf16 | 0.066 | 0.082 | 0.805 | 312.0 | 336.0 | 0.060-0.098 | 0.078-0.122 |
| output-boolean | write-utf8 | 0.048 | 0.142 | 0.338 | 184.0 | 208.0 | 0.044-0.087 | 0.141-0.184 |
| guid | write-utf16 | 0.175 | 0.151 | 1.159 | 384.0 | 512.0 | 0.169-0.219 | 0.146-0.193 |
| guid | write-utf8 | 0.163 | 0.149 | 1.094 | 216.0 | 344.0 | 0.156-0.206 | 0.147-0.509 |
| guid | read-utf16 | 0.040 | 0.111 | 0.360 | 0.0 | 128.0 | 0.039-0.079 | 0.108-0.151 |
| guid | read-utf8 | 0.040 | 0.120 | 0.333 | 0.0 | 128.0 | 0.039-0.095 | 0.115-0.16 |
| base64-0 | write-utf16 | 0.064 | 0.093 | 0.688 | 312.0 | 344.0 | 0.061-0.433 | 0.088-0.135 |
| base64-0 | write-utf8 | 0.049 | 0.082 | 0.598 | 184.0 | 216.0 | 0.048-0.092 | 0.08-0.126 |
| base64-0 | read-utf16 | 0.029 | 0.058 | 0.500 | 0.0 | 56.0 | 0.028-0.074 | 0.057-0.123 |
| base64-0 | read-utf8 | 0.029 | 0.053 | 0.547 | 0.0 | 56.0 | 0.029-0.076 | 0.053-0.094 |
| base64-3 | write-utf16 | 0.067 | 0.132 | 0.508 | 320.0 | 384.0 | 0.063-0.070 | 0.128-0.132 |
| base64-3 | write-utf8 | 0.054 | 0.128 | 0.422 | 184.0 | 248.0 | 0.054-0.066 | 0.127-0.131 |
| base64-3 | read-utf16 | 0.037 | 0.079 | 0.468 | 32.0 | 96.0 | 0.036-0.045 | 0.077-0.091 |
| base64-3 | read-utf8 | 0.038 | 0.086 | 0.442 | 32.0 | 96.0 | 0.037-0.039 | 0.085-0.336 |
| base64-64 | write-utf16 | 0.092 | 0.222 | 0.414 | 488.0 | 720.0 | 0.087-0.191 | 0.203-0.481 |
| base64-64 | write-utf8 | 0.070 | 0.214 | 0.327 | 272.0 | 504.0 | 0.070-0.133 | 0.204-0.313 |
| base64-64 | read-utf16 | 0.141 | 0.290 | 0.486 | 88.0 | 320.0 | 0.139-0.156 | 0.277-0.368 |
| base64-64 | read-utf8 | 0.123 | 0.285 | 0.432 | 88.0 | 320.0 | 0.117-0.137 | 0.278-0.349 |
| base64-4096 | write-utf16 | 2.798 | 4.091 | 0.684 | 27368.0 | 38632.0 | 2.518-3.032 | 3.683-4.393 |
| base64-4096 | write-utf8 | 1.591 | 3.352 | 0.475 | 13712.0 | 24848.0 | 1.510-1.810 | 3.119-3.575 |
| base64-4096 | read-utf16 | 7.283 | 11.694 | 0.623 | 4120.0 | 15104.0 | 7.154-7.376 | 11.61-11.939 |
| base64-4096 | read-utf8 | 5.813 | 11.648 | 0.499 | 4120.0 | 15104.0 | 5.687-5.976 | 11.521-11.839 |
| output-string | write-utf16 | 0.162 | 0.138 | 1.174 | 352.0 | 384.0 | 0.158-0.164 | 0.135-0.146 |
| output-string | write-utf8 | 0.153 | 0.135 | 1.133 | 208.0 | 240.0 | 0.149-0.157 | 0.132-0.145 |
| output-string | read-utf16 | 0.058 | 0.077 | 0.753 | 72.0 | 104.0 | 0.056-0.058 | 0.076-0.084 |
| output-string | read-utf8 | 0.066 | 0.086 | 0.767 | 72.0 | 104.0 | 0.066-0.076 | 0.085-0.496 |
| output-string-unicode | write-utf16 | 0.150 | 0.158 | 0.949 | 328.0 | 360.0 | 0.141-0.467 | 0.152-0.166 |
| output-string-unicode | write-utf8 | 0.070 | 0.163 | 0.429 | 192.0 | 224.0 | 0.070-0.070 | 0.155-0.171 |
| output-string-unicode | read-utf16 | 0.086 | 0.110 | 0.782 | 136.0 | 168.0 | 0.084-0.087 | 0.109-0.115 |
| output-string-unicode | read-utf8 | 0.097 | 0.112 | 0.866 | 136.0 | 168.0 | 0.092-0.107 | 0.109-0.116 |
| output-model | write-utf16 | 0.593 | 2.586 | 0.229 | 1288.0 | 3240.0 | 0.561-0.720 | 2.437-2.712 |
| output-model | write-utf8 | 0.495 | 2.771 | 0.179 | 688.0 | 2640.0 | 0.475-0.946 | 2.644-3.233 |
| output-model | read-utf16 | 1.277 | 3.951 | 0.323 | 304.0 | 2920.0 | 1.237-1.296 | 3.873-8.335 |
| output-model | read-utf8 | 1.338 | 3.341 | 0.400 | 304.0 | 2920.0 | 1.320-1.351 | 3.274-3.512 |

Actual omissions:
OMITTED case=output-single-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-double-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-half engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-bigint-wide engine=indirect reason=tree-precision-or-range-does-not-match
