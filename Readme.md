# EasyCsv

Write a CSV from a list of objects, or read a CSV back into rows, without building a writer yourself.

[![NuGet](https://img.shields.io/nuget/v/Rhyous.EasyCsv.svg)](https://www.nuget.org/packages/Rhyous.EasyCsv)

```bash
dotnet add package Rhyous.EasyCsv
```

The package targets `netstandard2.0`, so the same binary works from .NET Framework, .NET Core, and current .NET.

## Write a CSV in one call

```csharp
using Rhyous.EasyCsv.Extensions;

var csv = new[]
{
    new { Id = 10, Name = "Awesome Name" },
    new { Id = 11, Name = "Awesome Name, Inc" }
}.ToCsv();
```

```text
Id,Name
10,Awesome Name
11,"Awesome Name, Inc"
```

Property names are the headers. A comma inside a name is quoted. The default line ending is `\r\n`, and the last data row does not grow an extra blank line.

`ToCsv` is an extension on `IEnumerable<T>` where `T` is a class, so lists, arrays, and anonymous types all work. Pass `newLine: "\n"` when the file or the HTTP response should be LF only:

```csharp
var csv = subscribers.ToCsv(newLine: "\n");
await File.WriteAllTextAsync("subscribers.csv", csv);
```

A column is included when the public property is a primitive (`bool`, an integer, `double`, `float`, `char`), a `string`, a `DateTime`, a `Guid`, or a `Nullable<T>`. Columns follow the order `Type.GetProperties` returns, which for a type's own properties is declaration order. `decimal` and `DateTimeOffset` are not columns of `ToCsv`. `CsvSerializer.Serialize` writes every public property when you need those.

An empty or null sequence is the header plus one newline. Trim that newline when a header-only file must not end with one:

```csharp
var csv = rows.ToCsv(newLine: "\n");
if (rows == null || !rows.Any())
    csv = csv.TrimEnd('\n');
```

## Cells you do not format yourself

| Value | What is written |
| --- | --- |
| `bool` | `true` or `false` |
| `DateTime` | ISO-8601 UTC, `2026-10-15T14:30:00.0000000Z`. Local values are converted. Unspecified values are labeled UTC. |
| numbers | Invariant culture, so `-1.5` stays `-1.5` |
| `Guid` | `012ed0c2-3f58-11f1-9ef2-4a1aa327191e` |
| `null` | an empty cell |
| text with a comma, a quote, or a line break | quoted, and each `"` doubled |
| text that starts with `=`, `+`, `-`, `@`, a tab, or a carriage return | a leading `'`, so a spreadsheet does not run it as a formula |
| an international phone such as `+1 555-0100` | the number, with no prefix |

```csharp
new[] { new { Name = "=1+1", Telephone = "+1 555-0100" } }.ToCsv(newLine: "\n");
```

```text
Name,Telephone
'=1+1,+1 555-0100
```

Bools, dates, Guids, and numbers are never given that prefix, so a negative number stays a number.

## Change the file

```csharp
rows.ToCsv(includeHeaders: false);
rows.ToCsv("|");
rows.ToCsv(format: new CsvFormat { BooleanCasing = BooleanCasing.Pascal });
rows.ToCsv(comparer: comparer);
```

`BooleanCasing.Pascal` writes `True` and `False`. The same `CsvFormat` applies to `ToCsv`, `ToCsvRow`, and `CsvSerializer`. `comparer` is an `IComparer<string>` over the header names when declaration order is the wrong column order.

One object, with the headers you name:

```csharp
person.ToCsvRow(new[] { "Id", "Name" });
```

One value:

```csharp
CsvCell.Format(DateTime.UtcNow);   // 2026-10-15T14:30:00.0000000Z
CsvCell.Format(true);              // true
```

`DateTimeOffset` formatted on its own is ISO-8601 UTC with a `+00:00` offset.

## Read a file

```csharp
using Rhyous.EasyCsv;

var csv = new Csv(@"C:\data\subscribers.csv");
foreach (var row in csv.Rows)
{
    var id = row["Id"];
    var name = row[0];
}
```

`new Csv(path)` expects a header row and a comma. A quoted comma or a quoted line break stays in the cell.

```csharp
var noHeader = new Csv(path, hasHeaderRow: false);
var pipes = new Csv(path, delimiter: '|');

using var stream = File.OpenRead(path);
var fromStream = new Csv(stream);
```

`row["Id"]` matches the header text exactly. A missing header returns the default value. Set `ThrowExceptionOnMissingHeader` when a missing column should fail the read.

`NaiveCsv` splits each line on the delimiter and trims the cells. Use it for a file you produced and already know is one row per line. Use `Csv` for a file someone else produced.

```csharp
DataTable table = csv.ToDataTable();
```

## Turn rows back into objects

```csharp
var serializer = new CsvSerializer();

var person = serializer.Deserialize<Person>(text);
var people = serializer.Deserialize<List<Person>>(text);
```

Headers map to public properties, ignoring case. The type needs a public parameterless constructor. Deserializing one object uses the first data row. Deserializing `List<T>` uses every data row.

`Serialize` is the writer with no header line. It includes every public property, which is how `decimal` and `DateTimeOffset` get into the file. A list ends each row with `Environment.NewLine`, including the last row. An empty list returns `""`. One object is a single line with no trailing newline.

```csharp
serializer.Format = new CsvFormat { BooleanCasing = BooleanCasing.Pascal };
var lines = serializer.Serialize(people);
var pipes = serializer.Serialize(people, "|");
```

## Which method

| You have | Call |
| --- | --- |
| objects, and you want a header row | `rows.ToCsv()` |
| one object, and you want to name the columns | `obj.ToCsvRow(headers)` |
| one value | `CsvCell.Format(value)` |
| a file, and you want cells | `new Csv(path)` |
| a file, and you want objects | `new CsvSerializer().Deserialize<List<T>>(text)` |
| objects, and you want every property and no header | `new CsvSerializer().Serialize(rows)` |

## License

You can ship the compiled library inside an application. The license is a BSD-style grant and does not allow a competing CSV product without a separate license. See [License.txt](License.txt).

## Publishing

Packages publish to nuget.org on every push to `master` with [NuGet trusted publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing). No API key is stored in GitHub. The `NUGET_USER` secret is the nuget.org profile name of the person who owns the trusted-publisher policy.
