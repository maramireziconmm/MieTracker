```

BenchmarkDotNet v0.15.2, Windows 11 (10.0.26100.4770/24H2/2024Update/HudsonValley)
Unknown processor
.NET SDK 9.0.304
  [Host]     : .NET 9.0.8 (9.0.825.36511), X64 RyuJIT AVX2
  Job-LUQXIP : .NET 9.0.8 (9.0.825.36511), X64 RyuJIT AVX2

Runtime=.NET 9.0  Force=True  InvocationCount=1  
IterationCount=1  LaunchCount=1  UnrollFactor=1  
WarmupCount=0  

```

| Method                                                                    | N      | DuplicatePercent |    Mean | Error | Rank | Baseline |        Gen0 | Completed Work Items | Lock Contentions |        Gen1 |      Gen2 |  Allocated |
|---------------------------------------------------------------------------|--------|------------------|--------:|------:|-----:|----------|------------:|---------------------:|-----------------:|------------:|----------:|-----------:|
| &#39;Who’s missing (ventana) + InsertMany solo nuevos (Current day)&#39;  | 250000 | 99               | 10.63 s |    NA |    1 | No       |  15000.0000 |            2262.0000 |                - |  11000.0000 |         - |  237.41 MB |
| &#39;Who’s missing (ventana) + InsertMany solo nuevos (Now minus 6h)&#39; | 250000 | 99               | 14.76 s |    NA |    2 | No       |  45000.0000 |            3394.0000 |           1.0000 |  29000.0000 |         - |  669.37 MB |
| &#39;InsertMany pararelo con % duplicados preconstruidos&#39;             | 250000 | 99               | 18.63 s |    NA |    3 | No       | 134000.0000 |            7081.0000 |           4.0000 |  76000.0000 | 1000.0000 | 1952.72 MB |
| &#39;InsertMany con % duplicados preconstruidos&#39;                      | 250000 | 99               | 41.36 s |    NA |    4 | No       | 133000.0000 |            6815.0000 |           1.0000 |  72000.0000 | 1000.0000 | 1951.36 MB |
| &#39;BulkWrite con Upsert + $setOnInsert&#39;                             | 250000 | 99               | 93.16 s |    NA |    5 | No       | 314000.0000 |            1966.0000 |          15.0000 | 105000.0000 | 1000.0000 | 3814.51 MB |
| &#39;BulkWrite con Upsert + $setOnInsert With PararellForEach&#39;        | 250000 | 99               | 93.81 s |    NA |    6 | No       | 315000.0000 |            2023.0000 |          29.0000 | 106000.0000 | 1000.0000 | 3822.18 MB |
