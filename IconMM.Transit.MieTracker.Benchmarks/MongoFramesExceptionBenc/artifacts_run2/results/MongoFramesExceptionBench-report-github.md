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

| Method                                                             | N      | DuplicatePercent |    Mean | Error | Rank | Baseline | Completed Work Items | Lock Contentions |        Gen0 |        Gen1 |      Gen2 |  Allocated |
|--------------------------------------------------------------------|--------|------------------|--------:|------:|-----:|----------|---------------------:|-----------------:|------------:|------------:|----------:|-----------:|
| &#39;Who’s missing (ventana) + InsertMany solo nuevos&#39;         | 250000 | 99               | 10.83 s |    NA |    1 | No       |            2341.0000 |           1.0000 |  15000.0000 |  11000.0000 |         - |  237.68 MB |
| &#39;InsertMany pararelo con % duplicados preconstruidos&#39;      | 250000 | 99               | 19.14 s |    NA |    2 | No       |            6355.0000 |           2.0000 | 136000.0000 |  80000.0000 | 1000.0000 | 1954.73 MB |
| &#39;InsertMany con % duplicados preconstruidos&#39;               | 250000 | 99               | 41.79 s |    NA |    3 | No       |            7050.0000 |           2.0000 | 133000.0000 |  74000.0000 | 1000.0000 | 1954.45 MB |
| &#39;BulkWrite con Upsert + $setOnInsert&#39;                      | 250000 | 99               | 95.35 s |    NA |    4 | No       |            1925.0000 |          16.0000 | 314000.0000 | 105000.0000 | 1000.0000 |  3814.7 MB |
| &#39;BulkWrite con Upsert + $setOnInsert With PararellForEach&#39; | 250000 | 99               | 97.21 s |    NA |    5 | No       |            2106.0000 |          22.0000 | 313000.0000 | 104000.0000 |         - | 3822.37 MB |
