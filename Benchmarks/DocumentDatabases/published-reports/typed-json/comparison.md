
ordinary: 164 cells, 820 samples
ENV runtime=.NET 10.0.12 platform=arch-x64 dynamic=True route=ordinary solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Direct us | Indirect us | Direct/indirect | Direct bytes | Indirect bytes | Direct min-max | Indirect min-max |
|---|---|---:|---:|---:|---:|---:|---|---|
| decimal-output-0 | write-utf16 | 0.128 | 0.157 | 0.815 | 304.0 | 344.0 | 0.115-0.178 | 0.142-0.205 |
| decimal-output-0 | write-utf8 | 0.079 | 0.112 | 0.705 | 184.0 | 224.0 | 0.077-0.137 | 0.108-0.176 |
| decimal-output-1 | write-utf16 | 0.070 | 0.183 | 0.383 | 304.0 | 344.0 | 0.062-0.230 | 0.117-0.681 |
| decimal-output-1 | write-utf8 | 0.061 | 0.112 | 0.545 | 184.0 | 224.0 | 0.053-0.088 | 0.099-0.164 |
| decimal-output-2 | write-utf16 | 0.082 | 0.141 | 0.582 | 320.0 | 360.0 | 0.078-0.092 | 0.135-0.148 |
| decimal-output-2 | write-utf8 | 0.071 | 0.137 | 0.518 | 184.0 | 224.0 | 0.068-0.072 | 0.134-0.578 |
| decimal-output-3 | write-utf16 | 0.142 | 0.157 | 0.904 | 328.0 | 368.0 | 0.134-0.147 | 0.152-0.162 |
| decimal-output-3 | write-utf8 | 0.063 | 0.149 | 0.423 | 192.0 | 232.0 | 0.059-0.071 | 0.145-0.155 |
| decimal-output-4 | write-utf16 | 0.152 | 0.201 | 0.756 | 344.0 | 384.0 | 0.152-0.154 | 0.192-0.304 |
| decimal-output-4 | write-utf8 | 0.152 | 0.189 | 0.804 | 200.0 | 240.0 | 0.136-0.172 | 0.184-0.196 |
| decimal-output-5 | write-utf16 | 0.167 | 0.213 | 0.784 | 368.0 | 408.0 | 0.160-0.179 | 0.209-0.282 |
| decimal-output-5 | write-utf8 | 0.149 | 0.203 | 0.734 | 208.0 | 248.0 | 0.147-0.166 | 0.2-0.207 |
| decimal-output-6 | write-utf16 | 0.147 | 0.177 | 0.831 | 368.0 | 408.0 | 0.140-0.150 | 0.172-0.186 |
| decimal-output-6 | write-utf8 | 0.132 | 0.168 | 0.786 | 208.0 | 248.0 | 0.131-0.135 | 0.164-0.173 |
| decimal-output-7 | write-utf16 | 0.163 | 0.220 | 0.741 | 360.0 | 400.0 | 0.157-0.164 | 0.214-0.282 |
| decimal-output-7 | write-utf8 | 0.143 | 0.213 | 0.671 | 208.0 | 248.0 | 0.140-0.150 | 0.211-0.214 |
| output-byte | write-utf16 | 0.063 | 0.123 | 0.512 | 312.0 | 352.0 | 0.063-0.212 | 0.117-0.175 |
| output-byte | write-utf8 | 0.051 | 0.119 | 0.429 | 184.0 | 224.0 | 0.049-0.093 | 0.114-0.163 |
| output-sbyte | write-utf16 | 0.064 | 0.127 | 0.504 | 312.0 | 352.0 | 0.061-0.104 | 0.126-0.174 |
| output-sbyte | write-utf8 | 0.049 | 0.120 | 0.408 | 184.0 | 224.0 | 0.048-0.103 | 0.113-0.163 |
| output-int16 | write-utf16 | 0.064 | 0.134 | 0.478 | 320.0 | 360.0 | 0.062-0.302 | 0.133-0.191 |
| output-int16 | write-utf8 | 0.050 | 0.134 | 0.373 | 184.0 | 224.0 | 0.050-0.096 | 0.126-0.17 |
| output-uint16 | write-utf16 | 0.063 | 0.130 | 0.485 | 312.0 | 352.0 | 0.063-0.259 | 0.129-0.181 |
| output-uint16 | write-utf8 | 0.050 | 0.120 | 0.417 | 184.0 | 224.0 | 0.049-0.094 | 0.118-0.173 |
| output-int32 | write-utf16 | 0.138 | 0.155 | 0.890 | 328.0 | 368.0 | 0.129-0.175 | 0.151-0.21 |
| output-int32 | write-utf8 | 0.054 | 0.152 | 0.355 | 192.0 | 232.0 | 0.052-0.101 | 0.15-0.19 |
| output-uint32 | write-utf16 | 0.141 | 0.159 | 0.887 | 328.0 | 368.0 | 0.138-0.185 | 0.153-0.205 |
| output-uint32 | write-utf8 | 0.053 | 0.147 | 0.361 | 192.0 | 232.0 | 0.052-0.111 | 0.14-0.193 |
| output-int64 | write-utf16 | 0.144 | 0.196 | 0.735 | 344.0 | 384.0 | 0.139-0.182 | 0.183-0.387 |
| output-int64 | write-utf8 | 0.129 | 0.186 | 0.694 | 200.0 | 240.0 | 0.128-0.185 | 0.18-0.231 |
| output-uint64 | write-utf16 | 0.146 | 0.192 | 0.760 | 344.0 | 384.0 | 0.142-0.355 | 0.186-0.238 |
| output-uint64 | write-utf8 | 0.130 | 0.185 | 0.703 | 200.0 | 240.0 | 0.124-0.183 | 0.179-0.234 |
| output-intptr | write-utf16 | 0.136 | 0.153 | 0.889 | 328.0 | 368.0 | 0.128-0.173 | 0.151-0.196 |
| output-intptr | write-utf8 | 0.054 | 0.148 | 0.365 | 192.0 | 232.0 | 0.052-0.098 | 0.145-0.19 |
| output-uintptr | write-utf16 | 0.138 | 0.156 | 0.885 | 328.0 | 368.0 | 0.136-0.181 | 0.149-0.192 |
| output-uintptr | write-utf8 | 0.055 | 0.152 | 0.362 | 192.0 | 232.0 | 0.055-0.512 | 0.146-0.189 |
| output-single | write-utf16 | 0.075 | 0.138 | 0.543 | 312.0 | 352.0 | 0.073-0.408 | 0.132-0.185 |
| output-single | write-utf8 | 0.065 | 0.134 | 0.485 | 184.0 | 224.0 | 0.064-0.112 | 0.133-0.177 |
| output-double | write-utf16 | 0.082 | 0.135 | 0.607 | 312.0 | 352.0 | 0.078-0.124 | 0.127-0.181 |
| output-double | write-utf8 | 0.069 | 0.133 | 0.519 | 184.0 | 224.0 | 0.067-0.113 | 0.127-0.17 |
| output-single-general | write-utf16 | 0.163 | omitted | omitted | 328.0 | omitted | 0.163-0.173 | omitted |
| output-single-general | write-utf8 | 0.157 | omitted | omitted | 192.0 | omitted | 0.152-0.474 | omitted |
| output-double-general | write-utf16 | 0.176 | omitted | omitted | 352.0 | omitted | 0.173-0.182 | omitted |
| output-double-general | write-utf8 | 0.167 | omitted | omitted | 200.0 | omitted | 0.163-0.177 | omitted |
| output-half | write-utf16 | 0.158 | omitted | omitted | 312.0 | omitted | 0.155-0.205 | omitted |
| output-half | write-utf8 | 0.144 | omitted | omitted | 184.0 | omitted | 0.141-0.199 | omitted |
| output-char | write-utf16 | 0.064 | 0.129 | 0.496 | 312.0 | 352.0 | 0.063-0.103 | 0.126-0.632 |
| output-char | write-utf8 | 0.050 | 0.116 | 0.431 | 184.0 | 224.0 | 0.049-0.121 | 0.114-0.168 |
| output-bigint-inline | write-utf16 | 0.080 | 0.269 | 0.297 | 344.0 | 560.0 | 0.078-0.122 | 0.265-0.721 |
| output-bigint-inline | write-utf8 | 0.069 | 0.252 | 0.274 | 216.0 | 432.0 | 0.067-0.113 | 0.244-0.309 |
| output-bigint-wide | write-utf16 | 0.312 | omitted | omitted | 432.0 | omitted | 0.311-0.312 | omitted |
| output-bigint-wide | write-utf8 | 0.315 | omitted | omitted | 272.0 | omitted | 0.304-0.317 | omitted |
| output-boolean | write-utf16 | 0.060 | 0.081 | 0.741 | 312.0 | 336.0 | 0.059-0.112 | 0.08-0.131 |
| output-boolean | write-utf8 | 0.049 | 0.145 | 0.338 | 184.0 | 208.0 | 0.045-0.506 | 0.141-0.197 |
| guid | write-utf16 | 0.186 | 0.144 | 1.292 | 384.0 | 512.0 | 0.176-0.869 | 0.138-0.204 |
| guid | write-utf8 | 0.163 | 0.155 | 1.052 | 216.0 | 344.0 | 0.158-0.214 | 0.152-0.203 |
| guid | read-utf16 | 0.041 | 0.111 | 0.369 | 0.0 | 128.0 | 0.040-0.083 | 0.108-0.151 |
| guid | read-utf8 | 0.041 | 0.121 | 0.339 | 0.0 | 128.0 | 0.041-0.080 | 0.115-0.158 |
| base64-0 | write-utf16 | 0.066 | 0.100 | 0.660 | 312.0 | 344.0 | 0.064-0.109 | 0.099-0.588 |
| base64-0 | write-utf8 | 0.053 | 0.088 | 0.602 | 184.0 | 216.0 | 0.050-0.100 | 0.085-0.134 |
| base64-0 | read-utf16 | 0.030 | 0.062 | 0.484 | 0.0 | 56.0 | 0.030-0.072 | 0.061-0.104 |
| base64-0 | read-utf8 | 0.029 | 0.056 | 0.518 | 0.0 | 56.0 | 0.029-0.067 | 0.056-0.098 |
| base64-3 | write-utf16 | 0.069 | 0.138 | 0.500 | 320.0 | 384.0 | 0.067-0.362 | 0.134-0.143 |
| base64-3 | write-utf8 | 0.056 | 0.135 | 0.415 | 184.0 | 248.0 | 0.055-0.059 | 0.134-0.137 |
| base64-3 | read-utf16 | 0.039 | 0.085 | 0.459 | 32.0 | 96.0 | 0.038-0.040 | 0.084-0.085 |
| base64-3 | read-utf8 | 0.039 | 0.098 | 0.398 | 32.0 | 96.0 | 0.038-0.039 | 0.096-0.106 |
| base64-64 | write-utf16 | 0.092 | 0.212 | 0.434 | 488.0 | 720.0 | 0.090-0.105 | 0.204-0.48 |
| base64-64 | write-utf8 | 0.074 | 0.226 | 0.327 | 272.0 | 504.0 | 0.071-0.075 | 0.214-0.233 |
| base64-64 | read-utf16 | 0.136 | 0.289 | 0.471 | 88.0 | 320.0 | 0.134-0.142 | 0.285-0.304 |
| base64-64 | read-utf8 | 0.114 | 0.296 | 0.385 | 88.0 | 320.0 | 0.111-0.117 | 0.287-0.302 |
| base64-4096 | write-utf16 | 2.932 | 4.529 | 0.647 | 27368.0 | 38632.0 | 2.335-3.006 | 4.113-4.738 |
| base64-4096 | write-utf8 | 1.647 | 3.406 | 0.484 | 13712.0 | 24848.0 | 1.320-1.840 | 3.363-3.461 |
| base64-4096 | read-utf16 | 7.003 | 12.212 | 0.573 | 4120.0 | 15104.0 | 6.801-7.236 | 12.162-12.37 |
| base64-4096 | read-utf8 | 6.110 | 12.131 | 0.504 | 4120.0 | 15104.0 | 5.978-6.395 | 12.045-12.963 |
| output-string | write-utf16 | 0.161 | 0.140 | 1.150 | 352.0 | 384.0 | 0.156-0.166 | 0.135-0.147 |
| output-string | write-utf8 | 0.152 | 0.140 | 1.086 | 208.0 | 240.0 | 0.150-0.159 | 0.133-0.142 |
| output-string | read-utf16 | 0.056 | 0.075 | 0.747 | 72.0 | 104.0 | 0.055-0.057 | 0.075-0.077 |
| output-string | read-utf8 | 0.065 | 0.087 | 0.747 | 72.0 | 104.0 | 0.064-0.543 | 0.085-0.097 |
| output-string-unicode | write-utf16 | 0.147 | 0.157 | 0.936 | 328.0 | 360.0 | 0.142-0.152 | 0.151-0.158 |
| output-string-unicode | write-utf8 | 0.072 | 0.167 | 0.431 | 192.0 | 224.0 | 0.069-0.074 | 0.16-0.178 |
| output-string-unicode | read-utf16 | 0.091 | 0.114 | 0.798 | 136.0 | 168.0 | 0.089-0.102 | 0.109-0.12 |
| output-string-unicode | read-utf8 | 0.091 | 0.121 | 0.752 | 136.0 | 168.0 | 0.089-0.101 | 0.113-0.545 |
| output-model | write-utf16 | 0.584 | 2.767 | 0.211 | 1288.0 | 3240.0 | 0.555-0.720 | 2.63-2.86 |
| output-model | write-utf8 | 0.474 | 3.030 | 0.156 | 688.0 | 2640.0 | 0.438-0.484 | 2.965-6.582 |
| output-model | read-utf16 | 1.343 | 3.973 | 0.338 | 304.0 | 2920.0 | 1.339-1.353 | 3.928-4.093 |
| output-model | read-utf8 | 1.379 | 3.420 | 0.403 | 304.0 | 2920.0 | 1.360-1.389 | 3.357-3.845 |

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
| decimal-output-0 | write-utf16 | 0.060 | 0.082 | 0.732 | 304.0 | 344.0 | 0.058-1.611 | 0.077-0.127 |
| decimal-output-0 | write-utf8 | 0.046 | 0.069 | 0.667 | 184.0 | 224.0 | 0.044-0.094 | 0.066-0.124 |
| decimal-output-1 | write-utf16 | 0.067 | 0.123 | 0.545 | 304.0 | 344.0 | 0.061-0.069 | 0.117-0.124 |
| decimal-output-1 | write-utf8 | 0.054 | 0.101 | 0.535 | 184.0 | 224.0 | 0.052-0.059 | 0.095-0.109 |
| decimal-output-2 | write-utf16 | 0.081 | 0.147 | 0.551 | 320.0 | 360.0 | 0.079-0.090 | 0.145-0.598 |
| decimal-output-2 | write-utf8 | 0.070 | 0.134 | 0.522 | 184.0 | 224.0 | 0.069-0.071 | 0.13-0.136 |
| decimal-output-3 | write-utf16 | 0.148 | 0.162 | 0.914 | 328.0 | 368.0 | 0.141-0.155 | 0.157-0.395 |
| decimal-output-3 | write-utf8 | 0.065 | 0.146 | 0.445 | 192.0 | 232.0 | 0.062-0.072 | 0.142-0.149 |
| decimal-output-4 | write-utf16 | 0.152 | 0.200 | 0.760 | 344.0 | 384.0 | 0.150-0.153 | 0.197-0.21 |
| decimal-output-4 | write-utf8 | 0.144 | 0.189 | 0.762 | 200.0 | 240.0 | 0.138-0.146 | 0.187-0.19 |
| decimal-output-5 | write-utf16 | 0.165 | 0.208 | 0.793 | 368.0 | 408.0 | 0.161-0.173 | 0.205-4.239 |
| decimal-output-5 | write-utf8 | 0.145 | 0.193 | 0.751 | 208.0 | 248.0 | 0.142-0.156 | 0.187-0.194 |
| decimal-output-6 | write-utf16 | 0.150 | 0.179 | 0.838 | 368.0 | 408.0 | 0.146-0.152 | 0.178-0.184 |
| decimal-output-6 | write-utf8 | 0.133 | 0.159 | 0.836 | 208.0 | 248.0 | 0.127-0.141 | 0.158-0.547 |
| decimal-output-7 | write-utf16 | 0.163 | 0.220 | 0.741 | 360.0 | 400.0 | 0.161-0.235 | 0.215-0.234 |
| decimal-output-7 | write-utf8 | 0.144 | 0.210 | 0.686 | 208.0 | 248.0 | 0.142-0.148 | 0.207-0.211 |
| output-byte | write-utf16 | 0.064 | 0.132 | 0.485 | 312.0 | 352.0 | 0.062-0.108 | 0.121-0.17 |
| output-byte | write-utf8 | 0.052 | 0.113 | 0.460 | 184.0 | 224.0 | 0.048-0.092 | 0.107-0.161 |
| output-sbyte | write-utf16 | 0.064 | 0.139 | 0.460 | 312.0 | 352.0 | 0.063-0.182 | 0.134-0.188 |
| output-sbyte | write-utf8 | 0.054 | 0.117 | 0.462 | 184.0 | 224.0 | 0.053-0.096 | 0.115-0.163 |
| output-int16 | write-utf16 | 0.066 | 0.139 | 0.475 | 320.0 | 360.0 | 0.063-0.107 | 0.138-0.187 |
| output-int16 | write-utf8 | 0.053 | 0.126 | 0.421 | 184.0 | 224.0 | 0.050-0.181 | 0.122-0.168 |
| output-uint16 | write-utf16 | 0.065 | 0.133 | 0.489 | 312.0 | 352.0 | 0.063-0.121 | 0.131-0.178 |
| output-uint16 | write-utf8 | 0.050 | 0.120 | 0.417 | 184.0 | 224.0 | 0.049-0.097 | 0.117-0.182 |
| output-int32 | write-utf16 | 0.138 | 0.165 | 0.836 | 328.0 | 368.0 | 0.133-0.273 | 0.162-0.216 |
| output-int32 | write-utf8 | 0.053 | 0.150 | 0.353 | 192.0 | 232.0 | 0.052-0.098 | 0.146-0.194 |
| output-uint32 | write-utf16 | 0.137 | 0.161 | 0.851 | 328.0 | 368.0 | 0.131-0.174 | 0.159-0.215 |
| output-uint32 | write-utf8 | 0.055 | 0.146 | 0.377 | 192.0 | 232.0 | 0.052-0.170 | 0.144-0.197 |
| output-int64 | write-utf16 | 0.148 | 0.204 | 0.725 | 344.0 | 384.0 | 0.144-0.193 | 0.202-0.255 |
| output-int64 | write-utf8 | 0.138 | 0.198 | 0.697 | 200.0 | 240.0 | 0.132-0.195 | 0.195-0.258 |
| output-uint64 | write-utf16 | 0.147 | 0.201 | 0.731 | 344.0 | 384.0 | 0.141-0.194 | 0.194-0.347 |
| output-uint64 | write-utf8 | 0.134 | 0.193 | 0.694 | 200.0 | 240.0 | 0.124-0.180 | 0.184-0.233 |
| output-intptr | write-utf16 | 0.141 | 0.163 | 0.865 | 328.0 | 368.0 | 0.139-0.183 | 0.161-0.21 |
| output-intptr | write-utf8 | 0.055 | 0.159 | 0.346 | 192.0 | 232.0 | 0.054-0.182 | 0.15-0.198 |
| output-uintptr | write-utf16 | 0.140 | 0.163 | 0.859 | 328.0 | 368.0 | 0.138-0.184 | 0.153-0.22 |
| output-uintptr | write-utf8 | 0.055 | 0.153 | 0.359 | 192.0 | 232.0 | 0.053-0.102 | 0.152-0.204 |
| output-single | write-utf16 | 0.077 | 0.140 | 0.550 | 312.0 | 352.0 | 0.076-0.128 | 0.139-0.188 |
| output-single | write-utf8 | 0.066 | 0.133 | 0.496 | 184.0 | 224.0 | 0.063-0.192 | 0.129-0.178 |
| output-double | write-utf16 | 0.082 | 0.135 | 0.607 | 312.0 | 352.0 | 0.080-0.126 | 0.134-0.262 |
| output-double | write-utf8 | 0.069 | 0.130 | 0.531 | 184.0 | 224.0 | 0.069-0.115 | 0.121-0.181 |
| output-single-general | write-utf16 | 0.167 | omitted | omitted | 328.0 | omitted | 0.163-0.178 | omitted |
| output-single-general | write-utf8 | 0.159 | omitted | omitted | 192.0 | omitted | 0.153-0.172 | omitted |
| output-double-general | write-utf16 | 0.176 | omitted | omitted | 352.0 | omitted | 0.170-0.182 | omitted |
| output-double-general | write-utf8 | 0.163 | omitted | omitted | 200.0 | omitted | 0.159-0.180 | omitted |
| output-half | write-utf16 | 0.169 | omitted | omitted | 312.0 | omitted | 0.168-0.214 | omitted |
| output-half | write-utf8 | 0.159 | omitted | omitted | 184.0 | omitted | 0.153-0.284 | omitted |
| output-char | write-utf16 | 0.063 | 0.133 | 0.474 | 312.0 | 352.0 | 0.062-0.104 | 0.13-0.183 |
| output-char | write-utf8 | 0.050 | 0.122 | 0.410 | 184.0 | 224.0 | 0.048-0.092 | 0.119-0.17 |
| output-bigint-inline | write-utf16 | 0.080 | 0.274 | 0.292 | 344.0 | 560.0 | 0.078-0.121 | 0.268-0.389 |
| output-bigint-inline | write-utf8 | 0.069 | 0.256 | 0.270 | 216.0 | 432.0 | 0.068-0.115 | 0.249-0.301 |
| output-bigint-wide | write-utf16 | 0.315 | omitted | omitted | 432.0 | omitted | 0.306-0.433 | omitted |
| output-bigint-wide | write-utf8 | 0.302 | omitted | omitted | 272.0 | omitted | 0.296-0.316 | omitted |
| output-boolean | write-utf16 | 0.060 | 0.084 | 0.714 | 312.0 | 336.0 | 0.059-0.100 | 0.081-0.126 |
| output-boolean | write-utf8 | 0.049 | 0.145 | 0.338 | 184.0 | 208.0 | 0.045-0.089 | 0.143-0.188 |
| guid | write-utf16 | 0.170 | 0.137 | 1.241 | 384.0 | 512.0 | 0.166-0.217 | 0.135-0.192 |
| guid | write-utf8 | 0.157 | 0.152 | 1.033 | 216.0 | 344.0 | 0.155-0.300 | 0.146-0.202 |
| guid | read-utf16 | 0.041 | 0.108 | 0.380 | 0.0 | 128.0 | 0.040-0.084 | 0.104-0.152 |
| guid | read-utf8 | 0.040 | 0.121 | 0.331 | 0.0 | 128.0 | 0.039-0.079 | 0.119-0.159 |
| base64-0 | write-utf16 | 0.064 | 0.108 | 0.593 | 312.0 | 344.0 | 0.062-0.106 | 0.094-0.23 |
| base64-0 | write-utf8 | 0.051 | 0.085 | 0.600 | 184.0 | 216.0 | 0.048-0.096 | 0.082-0.134 |
| base64-0 | read-utf16 | 0.029 | 0.060 | 0.483 | 0.0 | 56.0 | 0.028-0.067 | 0.059-0.098 |
| base64-0 | read-utf8 | 0.029 | 0.056 | 0.518 | 0.0 | 56.0 | 0.029-0.064 | 0.055-0.103 |
| base64-3 | write-utf16 | 0.074 | 0.137 | 0.540 | 320.0 | 384.0 | 0.068-0.200 | 0.134-0.14 |
| base64-3 | write-utf8 | 0.056 | 0.138 | 0.406 | 184.0 | 248.0 | 0.055-0.058 | 0.132-0.142 |
| base64-3 | read-utf16 | 0.038 | 0.081 | 0.469 | 32.0 | 96.0 | 0.038-0.039 | 0.08-0.082 |
| base64-3 | read-utf8 | 0.039 | 0.094 | 0.415 | 32.0 | 96.0 | 0.038-0.041 | 0.092-0.103 |
| base64-64 | write-utf16 | 0.096 | 0.215 | 0.447 | 488.0 | 720.0 | 0.095-0.204 | 0.203-0.288 |
| base64-64 | write-utf8 | 0.073 | 0.221 | 0.330 | 272.0 | 504.0 | 0.071-0.074 | 0.205-0.223 |
| base64-64 | read-utf16 | 0.144 | 0.288 | 0.500 | 88.0 | 320.0 | 0.138-0.146 | 0.285-0.302 |
| base64-64 | read-utf8 | 0.120 | 0.300 | 0.400 | 88.0 | 320.0 | 0.115-0.123 | 0.292-0.309 |
| base64-4096 | write-utf16 | 2.433 | 3.442 | 0.707 | 27368.0 | 38632.0 | 1.971-2.661 | 3.026-3.674 |
| base64-4096 | write-utf8 | 1.385 | 2.970 | 0.466 | 13712.0 | 24848.0 | 1.252-1.728 | 2.728-3.151 |
| base64-4096 | read-utf16 | 7.303 | 11.960 | 0.611 | 4120.0 | 15104.0 | 7.218-7.607 | 11.879-12.026 |
| base64-4096 | read-utf8 | 6.109 | 12.022 | 0.508 | 4120.0 | 15104.0 | 6.049-6.141 | 11.867-13.306 |
| output-string | write-utf16 | 0.163 | 0.138 | 1.181 | 352.0 | 384.0 | 0.156-0.171 | 0.135-0.273 |
| output-string | write-utf8 | 0.152 | 0.139 | 1.094 | 208.0 | 240.0 | 0.148-0.156 | 0.135-0.151 |
| output-string | read-utf16 | 0.057 | 0.077 | 0.740 | 72.0 | 104.0 | 0.057-0.057 | 0.074-0.079 |
| output-string | read-utf8 | 0.068 | 0.090 | 0.756 | 72.0 | 104.0 | 0.068-0.078 | 0.089-0.101 |
| output-string-unicode | write-utf16 | 0.150 | 0.163 | 0.920 | 328.0 | 360.0 | 0.144-0.162 | 0.161-0.169 |
| output-string-unicode | write-utf8 | 0.068 | 0.165 | 0.412 | 192.0 | 224.0 | 0.066-0.071 | 0.163-0.167 |
| output-string-unicode | read-utf16 | 0.089 | 0.116 | 0.767 | 136.0 | 168.0 | 0.089-0.097 | 0.112-0.12 |
| output-string-unicode | read-utf8 | 0.098 | 0.115 | 0.852 | 136.0 | 168.0 | 0.096-0.235 | 0.109-0.119 |
| output-model | write-utf16 | 0.609 | 2.656 | 0.229 | 1288.0 | 3240.0 | 0.559-0.617 | 2.525-2.841 |
| output-model | write-utf8 | 0.479 | 2.811 | 0.170 | 688.0 | 2640.0 | 0.474-0.652 | 2.751-2.988 |
| output-model | read-utf16 | 1.332 | 3.993 | 0.334 | 304.0 | 2920.0 | 1.318-1.347 | 3.969-4.18 |
| output-model | read-utf8 | 1.373 | 3.491 | 0.393 | 304.0 | 2920.0 | 1.368-1.505 | 3.445-3.674 |

Actual omissions:
OMITTED case=output-single-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-double-general engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-half engine=indirect reason=tree-precision-or-range-does-not-match
OMITTED case=output-bigint-wide engine=indirect reason=tree-precision-or-range-does-not-match
