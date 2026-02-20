# C# SIMD Benchmark

Add nuget packages `BenchmarkDotNet` and `Accord.Math`.  
Select option `Allow unsafe code` in Debug/Release configurations.  
Must run in **Release** mode to compile SIMD instructions.  

On my machine  

- Dot product  

| Method    | Mean       | Error    | StdDev  |
|---------- |-----------:|---------:|--------:|
| NaiveDot  | 1,021.9 ns |  4.78 ns | 4.24 ns |
| AvxDot    |   117.9 ns |  0.75 ns | 0.70 ns |
| AccordDot | 2,164.1 ns | 10.43 ns | 9.75 ns |

- Add  

| Method    | Mean        | Error     | StdDev    |
|---------- |------------:|----------:|----------:|
| NaiveAdd  |   902.11 ns | 17.602 ns | 25.800 ns |
| AvxAdd    |    59.69 ns |  0.896 ns |  0.748 ns |
| AccordAdd | 1,013.16 ns |  4.833 ns |  3.774 ns |
