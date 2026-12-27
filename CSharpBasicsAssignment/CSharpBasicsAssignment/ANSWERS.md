# Short Answers

## Q1. My .csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

OutputType, TargetFramework, ImplicitUsings and Nullable are all present.

## Q2. Do #region / #endregion change the compiled output?

No. The compiler ignores them. They only let the editor collapse parts of the code, which makes a long file easier to read.

## Q3. When to use /// instead of //?

Use /// to document a class or method. The editor shows that text in IntelliSense when someone uses it, and it can generate documentation. Use // for notes inside the code.

## Q4. Why are there no true global variables in C#?

Every variable must belong to a type or a method, which keeps code organized and avoids names and values being changed from anywhere. The closest equivalent is a public static field or property in a static class.

