
ordinary: 110 cells, 550 samples
ENV runtime=.NET 10.0.16 platform=linux-x64 dynamic=True route=ordinary solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Engine | Median us | Min-max us | Bytes | Time/SoloDB | Bytes/SoloDB |
|---|---|---|---:|---|---:|---:|---:|
| primitive-object | write-utf16 | solodb | 0.505 | 0.466-1.281 | 1312.0 | 1.00 | 1.000 |
| primitive-object | write-utf8 | solodb | 0.415 | 0.389-0.899 | 696.0 | 1.00 | 1.000 |
| primitive-object | write-utf16 | stj-owned | 1.292 | 1.271-1.643 | 496.0 | 2.56 | 0.378 |
| primitive-object | write-utf8 | stj-owned | 1.187 | 1.177-1.313 | 264.0 | 2.86 | 0.379 |
| primitive-object | write-utf16 | stj-writer | 1.433 | 1.381-4.332 | 1744.0 | 2.84 | 1.329 |
| primitive-object | write-utf8 | stj-writer | 1.260 | 1.243-2.034 | 1248.0 | 3.04 | 1.793 |
| primitive-object | write-utf16 | newtonsoft | 3.007 | 2.909-4.629 | 2528.0 | 5.95 | 1.927 |
| primitive-object | write-utf8 | newtonsoft | 3.084 | 3.027-5.112 | 2792.0 | 7.43 | 4.011 |
| primitive-object | write-utf8 | newtonsoft-stream | 3.190 | 3.130-8.194 | 4024.0 | 7.69 | 5.782 |
| primitive-object | read-utf16 | solodb | 1.654 | 1.647-1.904 | 416.0 | 1.00 | 1.000 |
| primitive-object | read-utf8 | solodb | 1.664 | 1.650-1.724 | 416.0 | 1.00 | 1.000 |
| primitive-object | read-utf16 | stj | 2.553 | 2.523-2.734 | 960.0 | 1.54 | 2.308 |
| primitive-object | read-utf8 | stj | 2.370 | 2.330-2.426 | 960.0 | 1.42 | 2.308 |
| primitive-object | read-utf16 | newtonsoft | 5.005 | 4.976-5.145 | 3232.0 | 3.03 | 7.769 |
| primitive-object | read-utf8 | newtonsoft | 5.089 | 5.061-5.641 | 3728.0 | 3.06 | 8.962 |
| primitive-object | read-utf8 | newtonsoft-stream | 5.518 | 5.446-5.610 | 6544.0 | 3.32 | 15.731 |
| escaped-nested | write-utf16 | solodb | 0.681 | 0.675-0.697 | 2480.0 | 1.00 | 1.000 |
| escaped-nested | write-utf8 | solodb | 0.636 | 0.616-0.650 | 1296.0 | 1.00 | 1.000 |
| escaped-nested | write-utf16 | stj-owned | 1.750 | 1.722-1.780 | 664.0 | 2.57 | 0.268 |
| escaped-nested | write-utf8 | stj-owned | 1.614 | 1.575-1.629 | 344.0 | 2.54 | 0.265 |
| escaped-nested | write-utf16 | stj-writer | 2.155 | 2.107-2.226 | 5800.0 | 3.16 | 2.339 |
| escaped-nested | write-utf8 | stj-writer | 1.982 | 1.937-2.123 | 5160.0 | 3.12 | 3.981 |
| escaped-nested | write-utf16 | newtonsoft | 3.378 | 3.288-3.492 | 3264.0 | 4.96 | 1.316 |
| escaped-nested | write-utf8 | newtonsoft | 3.557 | 3.539-3.598 | 3592.0 | 5.59 | 2.772 |
| escaped-nested | write-utf8 | newtonsoft-stream | 3.583 | 3.522-3.734 | 4160.0 | 5.63 | 3.210 |
| escaped-nested | read-utf16 | solodb | 2.648 | 2.594-2.753 | 1640.0 | 1.00 | 1.000 |
| escaped-nested | read-utf8 | solodb | 2.552 | 2.511-2.560 | 1640.0 | 1.00 | 1.000 |
| escaped-nested | read-utf16 | stj | 3.264 | 3.220-3.275 | 1016.0 | 1.23 | 0.620 |
| escaped-nested | read-utf8 | stj | 3.035 | 3.024-3.111 | 1016.0 | 1.19 | 0.620 |
| escaped-nested | read-utf16 | newtonsoft | 5.667 | 5.598-5.838 | 5408.0 | 2.14 | 3.298 |
| escaped-nested | read-utf8 | newtonsoft | 5.932 | 5.720-6.034 | 6072.0 | 2.32 | 3.702 |
| escaped-nested | read-utf8 | newtonsoft-stream | 6.127 | 6.069-6.380 | 8720.0 | 2.40 | 5.317 |
| plain-string | write-utf16 | solodb | 2.605 | 2.491-4.233 | 6832.0 | 1.00 | 1.000 |
| plain-string | write-utf8 | solodb | 1.859 | 1.809-3.011 | 3456.0 | 1.00 | 1.000 |
| plain-string | write-utf16 | stj-owned | 0.582 | 0.562-0.637 | 2432.0 | 0.22 | 0.356 |
| plain-string | write-utf8 | stj-owned | 0.409 | 0.385-0.431 | 1232.0 | 0.22 | 0.356 |
| plain-string | write-utf16 | stj-writer | 0.851 | 0.696-1.026 | 7464.0 | 0.33 | 1.093 |
| plain-string | write-utf8 | stj-writer | 0.540 | 0.471-0.615 | 5032.0 | 0.29 | 1.456 |
| plain-string | write-utf16 | newtonsoft | 1.631 | 1.545-1.691 | 7896.0 | 0.63 | 1.156 |
| plain-string | write-utf8 | newtonsoft | 1.821 | 1.680-1.990 | 9128.0 | 0.98 | 2.641 |
| plain-string | write-utf8 | newtonsoft-stream | 1.901 | 1.775-2.003 | 10208.0 | 1.02 | 2.954 |
| plain-string | read-utf16 | solodb | 1.019 | 0.964-1.071 | 2424.0 | 1.00 | 1.000 |
| plain-string | read-utf8 | solodb | 0.617 | 0.602-0.644 | 2424.0 | 1.00 | 1.000 |
| plain-string | read-utf16 | stj | 0.497 | 0.484-0.548 | 2424.0 | 0.49 | 1.000 |
| plain-string | read-utf8 | stj | 0.335 | 0.300-0.488 | 2424.0 | 0.54 | 1.000 |
| plain-string | read-utf16 | newtonsoft | 2.955 | 2.779-3.032 | 8904.0 | 2.90 | 3.673 |
| plain-string | read-utf8 | newtonsoft | 3.191 | 3.068-3.211 | 11336.0 | 5.17 | 4.677 |
| plain-string | read-utf8 | newtonsoft-stream | 3.312 | 3.203-3.475 | 12216.0 | 5.37 | 5.040 |
| unicode-string | read-utf16 | solodb | 1.076 | 1.038-1.260 | 1624.0 | 1.00 | 1.000 |
| unicode-string | read-utf8 | solodb | 1.586 | 1.571-1.625 | 1624.0 | 1.00 | 1.000 |
| array-9 | write-utf16 | solodb | 0.123 | 0.120-0.252 | 352.0 | 1.00 | 1.000 |
| array-9 | write-utf8 | solodb | 0.111 | 0.111-0.114 | 200.0 | 1.00 | 1.000 |
| array-9 | write-utf16 | stj-owned | 0.349 | 0.346-0.400 | 72.0 | 2.84 | 0.205 |
| array-9 | write-utf8 | stj-owned | 0.325 | 0.323-0.326 | 48.0 | 2.93 | 0.240 |
| array-9 | write-utf16 | stj-writer | 0.336 | 0.323-0.348 | 568.0 | 2.73 | 1.614 |
| array-9 | write-utf8 | stj-writer | 0.298 | 0.296-0.309 | 496.0 | 2.68 | 2.480 |
| array-9 | write-utf16 | newtonsoft | 0.848 | 0.820-0.938 | 1016.0 | 6.89 | 2.886 |
| array-9 | write-utf8 | newtonsoft | 0.860 | 0.847-0.868 | 1064.0 | 7.75 | 5.320 |
| array-9 | write-utf8 | newtonsoft-stream | 1.176 | 1.139-1.378 | 3384.0 | 10.59 | 16.920 |
| array-9 | read-utf16 | solodb | 0.410 | 0.408-0.420 | 208.0 | 1.00 | 1.000 |
| array-9 | read-utf8 | solodb | 0.424 | 0.411-0.430 | 208.0 | 1.00 | 1.000 |
| array-9 | read-utf16 | stj | 0.559 | 0.554-0.572 | 280.0 | 1.36 | 1.346 |
| array-9 | read-utf8 | stj | 0.517 | 0.508-0.554 | 280.0 | 1.22 | 1.346 |
| array-9 | read-utf16 | newtonsoft | 1.280 | 1.226-1.743 | 2712.0 | 3.12 | 13.038 |
| array-9 | read-utf8 | newtonsoft | 1.277 | 1.226-1.283 | 2784.0 | 3.01 | 13.385 |
| array-9 | read-utf8 | newtonsoft-stream | 1.667 | 1.627-1.722 | 6024.0 | 3.93 | 28.962 |
| array-4096 | write-utf16 | solodb | 50.451 | 47.597-51.381 | 173896.0 | 1.00 | 1.000 |
| array-4096 | write-utf8 | solodb | 41.436 | 39.617-43.054 | 87072.0 | 1.00 | 1.000 |
| array-4096 | write-utf16 | stj-owned | 91.205 | 90.180-91.336 | 42864.0 | 1.81 | 0.246 |
| array-4096 | write-utf8 | stj-owned | 87.118 | 87.028-87.740 | 21448.0 | 2.10 | 0.246 |
| array-4096 | write-utf16 | stj-writer | 104.846 | 101.074-105.420 | 130136.0 | 2.08 | 0.748 |
| array-4096 | write-utf8 | stj-writer | 98.001 | 97.422-98.496 | 87272.0 | 2.37 | 1.002 |
| array-4096 | write-utf16 | newtonsoft | 251.171 | 249.690-253.349 | 190936.0 | 4.98 | 1.098 |
| array-4096 | write-utf8 | newtonsoft | 254.182 | 250.540-255.301 | 212384.0 | 6.13 | 2.439 |
| array-4096 | write-utf8 | newtonsoft-stream | 243.142 | 240.662-245.221 | 190352.0 | 5.87 | 2.186 |
| array-4096 | read-utf16 | solodb | 146.613 | 145.907-146.930 | 32976.0 | 1.00 | 1.000 |
| array-4096 | read-utf8 | solodb | 149.266 | 148.688-149.499 | 32976.0 | 1.00 | 1.000 |
| array-4096 | read-utf16 | stj | 195.202 | 191.920-196.450 | 49456.0 | 1.33 | 1.500 |
| array-4096 | read-utf8 | stj | 191.051 | 190.843-191.714 | 49456.0 | 1.28 | 1.500 |
| array-4096 | read-utf16 | newtonsoft | 315.712 | 312.785-321.235 | 149976.0 | 2.15 | 4.548 |
| array-4096 | read-utf8 | newtonsoft | 321.192 | 319.097-323.817 | 192840.0 | 2.15 | 5.848 |
| array-4096 | read-utf8 | newtonsoft-stream | 320.070 | 318.413-380.649 | 153288.0 | 2.14 | 4.648 |
| numeric-byte | read-utf16 | solodb | 0.041 | 0.039-0.044 | 0.0 | 1.00 | omitted |
| numeric-byte | read-utf8 | solodb | 0.040 | 0.040-0.043 | 0.0 | 1.00 | omitted |
| numeric-sbyte | read-utf16 | solodb | 0.042 | 0.041-0.046 | 0.0 | 1.00 | omitted |
| numeric-sbyte | read-utf8 | solodb | 0.045 | 0.044-0.054 | 0.0 | 1.00 | omitted |
| numeric-int16 | read-utf16 | solodb | 0.043 | 0.042-0.050 | 0.0 | 1.00 | omitted |
| numeric-int16 | read-utf8 | solodb | 0.044 | 0.042-0.046 | 0.0 | 1.00 | omitted |
| numeric-uint16 | read-utf16 | solodb | 0.043 | 0.040-0.044 | 0.0 | 1.00 | omitted |
| numeric-uint16 | read-utf8 | solodb | 0.043 | 0.040-0.054 | 0.0 | 1.00 | omitted |
| numeric-int32 | read-utf16 | solodb | 0.047 | 0.046-0.060 | 0.0 | 1.00 | omitted |
| numeric-int32 | read-utf8 | solodb | 0.048 | 0.047-0.050 | 0.0 | 1.00 | omitted |
| numeric-uint32 | read-utf16 | solodb | 0.045 | 0.044-0.050 | 0.0 | 1.00 | omitted |
| numeric-uint32 | read-utf8 | solodb | 0.045 | 0.045-0.054 | 0.0 | 1.00 | omitted |
| numeric-int64 | read-utf16 | solodb | 0.051 | 0.050-0.055 | 0.0 | 1.00 | omitted |
| numeric-int64 | read-utf8 | solodb | 0.051 | 0.050-0.055 | 0.0 | 1.00 | omitted |
| numeric-uint64 | read-utf16 | solodb | 0.051 | 0.048-0.055 | 0.0 | 1.00 | omitted |
| numeric-uint64 | read-utf8 | solodb | 0.049 | 0.048-0.052 | 0.0 | 1.00 | omitted |
| numeric-intptr | read-utf16 | solodb | 0.051 | 0.048-0.052 | 0.0 | 1.00 | omitted |
| numeric-intptr | read-utf8 | solodb | 0.052 | 0.050-0.055 | 0.0 | 1.00 | omitted |
| numeric-uintptr | read-utf16 | solodb | 0.050 | 0.048-0.052 | 0.0 | 1.00 | omitted |
| numeric-uintptr | read-utf8 | solodb | 0.052 | 0.048-0.052 | 0.0 | 1.00 | omitted |
| numeric-single-general | read-utf16 | solodb | 0.104 | 0.103-0.108 | 0.0 | 1.00 | omitted |
| numeric-single-general | read-utf8 | solodb | 0.105 | 0.102-0.108 | 0.0 | 1.00 | omitted |
| numeric-double-general | read-utf16 | solodb | 0.103 | 0.102-0.110 | 0.0 | 1.00 | omitted |
| numeric-double-general | read-utf8 | solodb | 0.107 | 0.104-0.110 | 0.0 | 1.00 | omitted |
| numeric-decimal | read-utf16 | solodb | 0.098 | 0.097-0.102 | 0.0 | 1.00 | omitted |
| numeric-decimal | read-utf8 | solodb | 0.095 | 0.093-0.100 | 0.0 | 1.00 | omitted |
| numeric-half | read-utf16 | solodb | 0.092 | 0.091-0.097 | 0.0 | 1.00 | omitted |
| numeric-half | read-utf8 | solodb | 0.092 | 0.090-0.095 | 0.0 | 1.00 | omitted |

Wire output (exact-solo=False marks a different escaping policy, not a different value):
WIRE case=primitive-object engine=solodb chars=237 bytes=237 exact-solo=True stj-route=not-stj input-bytes=237
WIRE case=primitive-object engine=stj-owned chars=237 bytes=237 exact-solo=True stj-route=default-options-generated-handler input-bytes=237
WIRE case=primitive-object engine=stj-writer chars=237 bytes=237 exact-solo=True stj-route=direct-generated-handler input-bytes=237
WIRE case=primitive-object engine=newtonsoft chars=237 bytes=237 exact-solo=True stj-route=not-stj input-bytes=237
WIRE case=primitive-object engine=newtonsoft-stream chars=237 bytes=237 exact-solo=True stj-route=not-stj input-bytes=237
WIRE case=escaped-nested engine=solodb chars=295 bytes=299 exact-solo=True stj-route=not-stj input-bytes=319
WIRE case=escaped-nested engine=stj-owned chars=319 bytes=319 exact-solo=False stj-route=default-options-generated-handler input-bytes=319
WIRE case=escaped-nested engine=stj-writer chars=309 bytes=311 exact-solo=False stj-route=direct-generated-handler input-bytes=319
WIRE case=escaped-nested engine=newtonsoft chars=299 bytes=303 exact-solo=False stj-route=not-stj input-bytes=319
WIRE case=escaped-nested engine=newtonsoft-stream chars=299 bytes=303 exact-solo=False stj-route=not-stj input-bytes=319
WIRE case=plain-string engine=solodb chars=1202 bytes=1202 exact-solo=True stj-route=not-stj input-bytes=1202
WIRE case=plain-string engine=stj-owned chars=1202 bytes=1202 exact-solo=True stj-route=intrinsic input-bytes=1202
WIRE case=plain-string engine=stj-writer chars=1202 bytes=1202 exact-solo=True stj-route=intrinsic input-bytes=1202
WIRE case=plain-string engine=newtonsoft chars=1202 bytes=1202 exact-solo=True stj-route=not-stj input-bytes=1202
WIRE case=plain-string engine=newtonsoft-stream chars=1202 bytes=1202 exact-solo=True stj-route=not-stj input-bytes=1202
WIRE case=array-9 engine=solodb chars=23 bytes=23 exact-solo=True stj-route=not-stj input-bytes=23
WIRE case=array-9 engine=stj-owned chars=23 bytes=23 exact-solo=True stj-route=default-options-generated-handler input-bytes=23
WIRE case=array-9 engine=stj-writer chars=23 bytes=23 exact-solo=True stj-route=direct-generated-handler input-bytes=23
WIRE case=array-9 engine=newtonsoft chars=23 bytes=23 exact-solo=True stj-route=not-stj input-bytes=23
WIRE case=array-9 engine=newtonsoft-stream chars=23 bytes=23 exact-solo=True stj-route=not-stj input-bytes=23
WIRE case=array-4096 engine=solodb chars=21419 bytes=21419 exact-solo=True stj-route=not-stj input-bytes=21419
WIRE case=array-4096 engine=stj-owned chars=21419 bytes=21419 exact-solo=True stj-route=default-options-generated-handler input-bytes=21419
WIRE case=array-4096 engine=stj-writer chars=21419 bytes=21419 exact-solo=True stj-route=direct-generated-handler input-bytes=21419
WIRE case=array-4096 engine=newtonsoft chars=21419 bytes=21419 exact-solo=True stj-route=not-stj input-bytes=21419
WIRE case=array-4096 engine=newtonsoft-stream chars=21419 bytes=21419 exact-solo=True stj-route=not-stj input-bytes=21419

generated: 110 cells, 550 samples
ENV runtime=.NET 10.0.16 platform=linux-x64 dynamic=True route=generated solodb=.NETCoreApp,Version=v6.0 stj=10.0.0.0 tiered=0
ENV newtonsoft=13.0.0.0 package=13.0.4 contracts=reused escaping=EscapeHtml

| Case | Operation | Engine | Median us | Min-max us | Bytes | Time/SoloDB | Bytes/SoloDB |
|---|---|---|---:|---|---:|---:|---:|
| primitive-object | write-utf16 | solodb | 0.449 | 0.435-1.272 | 1312.0 | 1.00 | 1.000 |
| primitive-object | write-utf8 | solodb | 0.387 | 0.359-0.847 | 696.0 | 1.00 | 1.000 |
| primitive-object | write-utf16 | stj-owned | 1.305 | 1.273-1.646 | 496.0 | 2.91 | 0.378 |
| primitive-object | write-utf8 | stj-owned | 1.183 | 1.167-1.306 | 264.0 | 3.06 | 0.379 |
| primitive-object | write-utf16 | stj-writer | 1.377 | 1.350-2.437 | 1744.0 | 3.07 | 1.329 |
| primitive-object | write-utf8 | stj-writer | 1.261 | 1.239-2.661 | 1248.0 | 3.26 | 1.793 |
| primitive-object | write-utf16 | newtonsoft | 2.967 | 2.899-4.492 | 2528.0 | 6.61 | 1.927 |
| primitive-object | write-utf8 | newtonsoft | 3.133 | 2.979-4.806 | 2792.0 | 8.10 | 4.011 |
| primitive-object | write-utf8 | newtonsoft-stream | 3.214 | 3.139-7.014 | 4024.0 | 8.30 | 5.782 |
| primitive-object | read-utf16 | solodb | 1.564 | 1.523-1.631 | 416.0 | 1.00 | 1.000 |
| primitive-object | read-utf8 | solodb | 1.597 | 1.572-1.687 | 416.0 | 1.00 | 1.000 |
| primitive-object | read-utf16 | stj | 2.504 | 2.466-2.561 | 960.0 | 1.60 | 2.308 |
| primitive-object | read-utf8 | stj | 2.317 | 2.291-2.388 | 960.0 | 1.45 | 2.308 |
| primitive-object | read-utf16 | newtonsoft | 4.787 | 4.719-4.919 | 3232.0 | 3.06 | 7.769 |
| primitive-object | read-utf8 | newtonsoft | 4.869 | 4.786-4.926 | 3728.0 | 3.05 | 8.962 |
| primitive-object | read-utf8 | newtonsoft-stream | 5.314 | 5.214-5.618 | 6544.0 | 3.33 | 15.731 |
| escaped-nested | write-utf16 | solodb | 0.708 | 0.664-0.718 | 2480.0 | 1.00 | 1.000 |
| escaped-nested | write-utf8 | solodb | 0.619 | 0.591-0.645 | 1296.0 | 1.00 | 1.000 |
| escaped-nested | write-utf16 | stj-owned | 1.724 | 1.719-1.794 | 664.0 | 2.44 | 0.268 |
| escaped-nested | write-utf8 | stj-owned | 1.638 | 1.618-1.667 | 344.0 | 2.65 | 0.265 |
| escaped-nested | write-utf16 | stj-writer | 2.195 | 2.132-2.233 | 5800.0 | 3.10 | 2.339 |
| escaped-nested | write-utf8 | stj-writer | 1.985 | 1.899-2.277 | 5160.0 | 3.21 | 3.981 |
| escaped-nested | write-utf16 | newtonsoft | 3.437 | 3.400-3.543 | 3264.0 | 4.85 | 1.316 |
| escaped-nested | write-utf8 | newtonsoft | 3.573 | 3.547-3.723 | 3592.0 | 5.77 | 2.772 |
| escaped-nested | write-utf8 | newtonsoft-stream | 3.662 | 3.631-4.002 | 4160.0 | 5.92 | 3.210 |
| escaped-nested | read-utf16 | solodb | 2.612 | 2.563-2.704 | 1640.0 | 1.00 | 1.000 |
| escaped-nested | read-utf8 | solodb | 2.546 | 2.490-2.771 | 1640.0 | 1.00 | 1.000 |
| escaped-nested | read-utf16 | stj | 3.246 | 3.217-3.408 | 1016.0 | 1.24 | 0.620 |
| escaped-nested | read-utf8 | stj | 3.020 | 2.986-3.186 | 1016.0 | 1.19 | 0.620 |
| escaped-nested | read-utf16 | newtonsoft | 5.394 | 5.346-5.721 | 5408.0 | 2.07 | 3.298 |
| escaped-nested | read-utf8 | newtonsoft | 5.724 | 5.540-5.753 | 6072.0 | 2.25 | 3.702 |
| escaped-nested | read-utf8 | newtonsoft-stream | 6.057 | 5.836-6.273 | 8720.0 | 2.38 | 5.317 |
| plain-string | write-utf16 | solodb | 2.650 | 2.594-2.816 | 6832.0 | 1.00 | 1.000 |
| plain-string | write-utf8 | solodb | 1.899 | 1.838-1.940 | 3456.0 | 1.00 | 1.000 |
| plain-string | write-utf16 | stj-owned | 0.576 | 0.550-0.603 | 2432.0 | 0.22 | 0.356 |
| plain-string | write-utf8 | stj-owned | 0.405 | 0.381-0.450 | 1232.0 | 0.21 | 0.356 |
| plain-string | write-utf16 | stj-writer | 0.834 | 0.741-0.853 | 7464.0 | 0.31 | 1.093 |
| plain-string | write-utf8 | stj-writer | 0.579 | 0.502-0.750 | 5032.0 | 0.30 | 1.456 |
| plain-string | write-utf16 | newtonsoft | 1.644 | 1.525-1.722 | 7896.0 | 0.62 | 1.156 |
| plain-string | write-utf8 | newtonsoft | 1.854 | 1.737-1.984 | 9128.0 | 0.98 | 2.641 |
| plain-string | write-utf8 | newtonsoft-stream | 1.942 | 1.836-4.866 | 10208.0 | 1.02 | 2.954 |
| plain-string | read-utf16 | solodb | 0.908 | 0.894-1.116 | 2424.0 | 1.00 | 1.000 |
| plain-string | read-utf8 | solodb | 0.716 | 0.630-0.765 | 2424.0 | 1.00 | 1.000 |
| plain-string | read-utf16 | stj | 0.521 | 0.493-0.682 | 2424.0 | 0.57 | 1.000 |
| plain-string | read-utf8 | stj | 0.342 | 0.314-0.363 | 2424.0 | 0.48 | 1.000 |
| plain-string | read-utf16 | newtonsoft | 2.923 | 2.829-3.012 | 8904.0 | 3.22 | 3.673 |
| plain-string | read-utf8 | newtonsoft | 3.101 | 3.061-3.294 | 11336.0 | 4.33 | 4.677 |
| plain-string | read-utf8 | newtonsoft-stream | 3.385 | 3.276-3.511 | 12216.0 | 4.73 | 5.040 |
| unicode-string | read-utf16 | solodb | 1.080 | 1.065-1.111 | 1624.0 | 1.00 | 1.000 |
| unicode-string | read-utf8 | solodb | 1.590 | 1.578-1.746 | 1624.0 | 1.00 | 1.000 |
| array-9 | write-utf16 | solodb | 0.133 | 0.129-0.143 | 352.0 | 1.00 | 1.000 |
| array-9 | write-utf8 | solodb | 0.117 | 0.116-0.142 | 200.0 | 1.00 | 1.000 |
| array-9 | write-utf16 | stj-owned | 0.351 | 0.347-0.355 | 72.0 | 2.64 | 0.205 |
| array-9 | write-utf8 | stj-owned | 0.333 | 0.320-0.360 | 48.0 | 2.85 | 0.240 |
| array-9 | write-utf16 | stj-writer | 0.331 | 0.328-0.367 | 568.0 | 2.49 | 1.614 |
| array-9 | write-utf8 | stj-writer | 0.310 | 0.301-0.353 | 496.0 | 2.65 | 2.480 |
| array-9 | write-utf16 | newtonsoft | 0.884 | 0.859-0.908 | 1016.0 | 6.65 | 2.886 |
| array-9 | write-utf8 | newtonsoft | 0.901 | 0.887-1.031 | 1064.0 | 7.70 | 5.320 |
| array-9 | write-utf8 | newtonsoft-stream | 1.240 | 1.211-1.381 | 3384.0 | 10.60 | 16.920 |
| array-9 | read-utf16 | solodb | 0.466 | 0.453-0.481 | 208.0 | 1.00 | 1.000 |
| array-9 | read-utf8 | solodb | 0.467 | 0.454-0.514 | 208.0 | 1.00 | 1.000 |
| array-9 | read-utf16 | stj | 0.602 | 0.571-0.776 | 280.0 | 1.29 | 1.346 |
| array-9 | read-utf8 | stj | 0.535 | 0.522-0.555 | 280.0 | 1.15 | 1.346 |
| array-9 | read-utf16 | newtonsoft | 1.313 | 1.261-1.508 | 2712.0 | 2.82 | 13.038 |
| array-9 | read-utf8 | newtonsoft | 1.321 | 1.286-1.485 | 2784.0 | 2.83 | 13.385 |
| array-9 | read-utf8 | newtonsoft-stream | 1.946 | 1.727-1.983 | 6024.0 | 4.17 | 28.962 |
| array-4096 | write-utf16 | solodb | 52.312 | 50.175-55.710 | 173896.0 | 1.00 | 1.000 |
| array-4096 | write-utf8 | solodb | 43.984 | 42.770-47.973 | 87072.0 | 1.00 | 1.000 |
| array-4096 | write-utf16 | stj-owned | 88.309 | 87.506-88.871 | 42864.0 | 1.69 | 0.246 |
| array-4096 | write-utf8 | stj-owned | 86.612 | 85.511-90.162 | 21448.0 | 1.97 | 0.246 |
| array-4096 | write-utf16 | stj-writer | 101.875 | 100.254-103.836 | 130136.0 | 1.95 | 0.748 |
| array-4096 | write-utf8 | stj-writer | 97.175 | 95.301-97.659 | 87272.0 | 2.21 | 1.002 |
| array-4096 | write-utf16 | newtonsoft | 251.474 | 250.700-258.190 | 190936.0 | 4.81 | 1.098 |
| array-4096 | write-utf8 | newtonsoft | 255.406 | 252.002-256.869 | 212384.0 | 5.81 | 2.439 |
| array-4096 | write-utf8 | newtonsoft-stream | 274.048 | 272.351-276.760 | 190352.0 | 6.23 | 2.186 |
| array-4096 | read-utf16 | solodb | 143.990 | 143.518-145.640 | 32976.0 | 1.00 | 1.000 |
| array-4096 | read-utf8 | solodb | 144.914 | 143.910-144.954 | 32976.0 | 1.00 | 1.000 |
| array-4096 | read-utf16 | stj | 193.007 | 191.659-195.890 | 49456.0 | 1.34 | 1.500 |
| array-4096 | read-utf8 | stj | 192.321 | 190.541-193.605 | 49456.0 | 1.33 | 1.500 |
| array-4096 | read-utf16 | newtonsoft | 316.272 | 312.454-317.010 | 149976.0 | 2.20 | 4.548 |
| array-4096 | read-utf8 | newtonsoft | 321.046 | 318.772-323.902 | 192840.0 | 2.22 | 5.848 |
| array-4096 | read-utf8 | newtonsoft-stream | 319.696 | 316.271-325.545 | 153288.0 | 2.21 | 4.648 |
| numeric-byte | read-utf16 | solodb | 0.040 | 0.038-0.044 | 0.0 | 1.00 | omitted |
| numeric-byte | read-utf8 | solodb | 0.041 | 0.039-0.042 | 0.0 | 1.00 | omitted |
| numeric-sbyte | read-utf16 | solodb | 0.041 | 0.040-0.044 | 0.0 | 1.00 | omitted |
| numeric-sbyte | read-utf8 | solodb | 0.043 | 0.041-0.043 | 0.0 | 1.00 | omitted |
| numeric-int16 | read-utf16 | solodb | 0.044 | 0.041-0.047 | 0.0 | 1.00 | omitted |
| numeric-int16 | read-utf8 | solodb | 0.043 | 0.041-0.046 | 0.0 | 1.00 | omitted |
| numeric-uint16 | read-utf16 | solodb | 0.041 | 0.039-0.043 | 0.0 | 1.00 | omitted |
| numeric-uint16 | read-utf8 | solodb | 0.040 | 0.040-0.044 | 0.0 | 1.00 | omitted |
| numeric-int32 | read-utf16 | solodb | 0.047 | 0.045-0.051 | 0.0 | 1.00 | omitted |
| numeric-int32 | read-utf8 | solodb | 0.046 | 0.046-0.050 | 0.0 | 1.00 | omitted |
| numeric-uint32 | read-utf16 | solodb | 0.044 | 0.044-0.051 | 0.0 | 1.00 | omitted |
| numeric-uint32 | read-utf8 | solodb | 0.053 | 0.047-0.056 | 0.0 | 1.00 | omitted |
| numeric-int64 | read-utf16 | solodb | 0.051 | 0.049-0.054 | 0.0 | 1.00 | omitted |
| numeric-int64 | read-utf8 | solodb | 0.050 | 0.048-0.053 | 0.0 | 1.00 | omitted |
| numeric-uint64 | read-utf16 | solodb | 0.051 | 0.050-0.057 | 0.0 | 1.00 | omitted |
| numeric-uint64 | read-utf8 | solodb | 0.050 | 0.048-0.053 | 0.0 | 1.00 | omitted |
| numeric-intptr | read-utf16 | solodb | 0.052 | 0.049-0.055 | 0.0 | 1.00 | omitted |
| numeric-intptr | read-utf8 | solodb | 0.050 | 0.050-0.053 | 0.0 | 1.00 | omitted |
| numeric-uintptr | read-utf16 | solodb | 0.049 | 0.047-0.051 | 0.0 | 1.00 | omitted |
| numeric-uintptr | read-utf8 | solodb | 0.051 | 0.047-0.056 | 0.0 | 1.00 | omitted |
| numeric-single-general | read-utf16 | solodb | 0.103 | 0.102-0.109 | 0.0 | 1.00 | omitted |
| numeric-single-general | read-utf8 | solodb | 0.103 | 0.100-0.106 | 0.0 | 1.00 | omitted |
| numeric-double-general | read-utf16 | solodb | 0.104 | 0.102-0.108 | 0.0 | 1.00 | omitted |
| numeric-double-general | read-utf8 | solodb | 0.105 | 0.103-0.108 | 0.0 | 1.00 | omitted |
| numeric-decimal | read-utf16 | solodb | 0.098 | 0.096-0.103 | 0.0 | 1.00 | omitted |
| numeric-decimal | read-utf8 | solodb | 0.093 | 0.092-0.098 | 0.0 | 1.00 | omitted |
| numeric-half | read-utf16 | solodb | 0.094 | 0.090-0.097 | 0.0 | 1.00 | omitted |
| numeric-half | read-utf8 | solodb | 0.091 | 0.089-0.094 | 0.0 | 1.00 | omitted |

Wire output (exact-solo=False marks a different escaping policy, not a different value):
WIRE case=primitive-object engine=solodb chars=237 bytes=237 exact-solo=True stj-route=not-stj input-bytes=237
WIRE case=primitive-object engine=stj-owned chars=237 bytes=237 exact-solo=True stj-route=default-options-generated-handler input-bytes=237
WIRE case=primitive-object engine=stj-writer chars=237 bytes=237 exact-solo=True stj-route=direct-generated-handler input-bytes=237
WIRE case=primitive-object engine=newtonsoft chars=237 bytes=237 exact-solo=True stj-route=not-stj input-bytes=237
WIRE case=primitive-object engine=newtonsoft-stream chars=237 bytes=237 exact-solo=True stj-route=not-stj input-bytes=237
WIRE case=escaped-nested engine=solodb chars=295 bytes=299 exact-solo=True stj-route=not-stj input-bytes=319
WIRE case=escaped-nested engine=stj-owned chars=319 bytes=319 exact-solo=False stj-route=default-options-generated-handler input-bytes=319
WIRE case=escaped-nested engine=stj-writer chars=309 bytes=311 exact-solo=False stj-route=direct-generated-handler input-bytes=319
WIRE case=escaped-nested engine=newtonsoft chars=299 bytes=303 exact-solo=False stj-route=not-stj input-bytes=319
WIRE case=escaped-nested engine=newtonsoft-stream chars=299 bytes=303 exact-solo=False stj-route=not-stj input-bytes=319
WIRE case=plain-string engine=solodb chars=1202 bytes=1202 exact-solo=True stj-route=not-stj input-bytes=1202
WIRE case=plain-string engine=stj-owned chars=1202 bytes=1202 exact-solo=True stj-route=intrinsic input-bytes=1202
WIRE case=plain-string engine=stj-writer chars=1202 bytes=1202 exact-solo=True stj-route=intrinsic input-bytes=1202
WIRE case=plain-string engine=newtonsoft chars=1202 bytes=1202 exact-solo=True stj-route=not-stj input-bytes=1202
WIRE case=plain-string engine=newtonsoft-stream chars=1202 bytes=1202 exact-solo=True stj-route=not-stj input-bytes=1202
WIRE case=array-9 engine=solodb chars=23 bytes=23 exact-solo=True stj-route=not-stj input-bytes=23
WIRE case=array-9 engine=stj-owned chars=23 bytes=23 exact-solo=True stj-route=default-options-generated-handler input-bytes=23
WIRE case=array-9 engine=stj-writer chars=23 bytes=23 exact-solo=True stj-route=direct-generated-handler input-bytes=23
WIRE case=array-9 engine=newtonsoft chars=23 bytes=23 exact-solo=True stj-route=not-stj input-bytes=23
WIRE case=array-9 engine=newtonsoft-stream chars=23 bytes=23 exact-solo=True stj-route=not-stj input-bytes=23
WIRE case=array-4096 engine=solodb chars=21419 bytes=21419 exact-solo=True stj-route=not-stj input-bytes=21419
WIRE case=array-4096 engine=stj-owned chars=21419 bytes=21419 exact-solo=True stj-route=default-options-generated-handler input-bytes=21419
WIRE case=array-4096 engine=stj-writer chars=21419 bytes=21419 exact-solo=True stj-route=direct-generated-handler input-bytes=21419
WIRE case=array-4096 engine=newtonsoft chars=21419 bytes=21419 exact-solo=True stj-route=not-stj input-bytes=21419
WIRE case=array-4096 engine=newtonsoft-stream chars=21419 bytes=21419 exact-solo=True stj-route=not-stj input-bytes=21419
