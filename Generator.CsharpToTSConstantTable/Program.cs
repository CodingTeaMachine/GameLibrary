using System.Text;
using System.Text.RegularExpressions;

var inputPath = Environment.GetEnvironmentVariable("INPUT_PATH");
var outputPath = Environment.GetEnvironmentVariable("OUTPUT_PATH");

if (string.IsNullOrWhiteSpace(inputPath))
{
	Console.WriteLine("Missing INPUT_PATH environment variable.");
	return;
}

if (string.IsNullOrWhiteSpace(outputPath))
{
	Console.WriteLine("Missing OUTPUT_PATH environment variable.");
	return;
}

if (!Directory.Exists(inputPath))
{
	Console.WriteLine($"Input directory does not exist: {inputPath}");
	return;
}

Console.WriteLine("Using input path: " + inputPath);
Console.WriteLine("Using output path: " + outputPath);

Directory.CreateDirectory(outputPath);

var files = Directory.GetFiles(inputPath, "*.cs", SearchOption.TopDirectoryOnly);

foreach (var file in files)
{
	try
	{
		GenerateTsFile(file, outputPath);

		Console.WriteLine($"Generated: {Path.GetFileNameWithoutExtension(file)}.ts");
	}
	catch (Exception ex)
	{
		Console.WriteLine($"Failed: {Path.GetFileName(file)}");
		Console.WriteLine(ex.Message);
	}
}

Console.WriteLine("Done.");

return;


static void GenerateTsFile(string csFilePath, string outputDirectory)
{
	var content = File.ReadAllText(csFilePath);
	var imports = new HashSet<string>();

	const string constantImportPlaceholderText = "CONSTANT_IMPORT_PLACEHOLDER";
	const string indent = "\t";

	var classMatch = Regex.Match(
		content,
		@"public\s+static\s+class\s+(\w+)"
	);

	if (!classMatch.Success)
	{
		throw new Exception("Could not find static class name.");
	}

	var className = classMatch.Groups[1].Value;

	var itemRegex = new Regex(
		"""
		public\s+static\s+readonly\s+(\w+)\s+(\w+)\s*=\s*new\(\)\s*
		\{
		(?<body>.*?)
		\};
		""",
		RegexOptions.Singleline |
		RegexOptions.IgnorePatternWhitespace
	);

	var propertyRegex = new Regex(
		"""
		(\w+)\s*=\s*
		(
		    "(?:\\.|[^"])*"
		    |
		    (?:true|false)
		    |
		    -?\d+(?:\.\d+)?
		    |
		    [A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*
		)
		\s*,?
		""",
		RegexOptions.Singleline |
		RegexOptions.IgnorePatternWhitespace
	);

	var matches = itemRegex.Matches(content);

	if (matches.Count == 0)
	{
		throw new Exception("No constant items found.");
	}

	var modelType = matches[0].Groups[1].Value;

	var sb = new StringBuilder();

	sb.AppendLine($"import type {{ {modelType} }} from \"~/lib/types/Igdb/Models\";");
	sb.AppendLine(constantImportPlaceholderText);

	sb.AppendLine($"export const {className} = {{");

	foreach (Match match in matches)
	{
		var propertyName = match.Groups[2].Value;
		var body = match.Groups["body"].Value;

		sb.AppendLine($"{indent}{propertyName}: {{");

		var propertyMatches = propertyRegex.Matches(body);

		foreach (Match propertyMatch in propertyMatches)
		{
			var property = propertyMatch.Groups[1].Value;
			var value = propertyMatch.Groups[2].Value;

			var isImportableReference = Regex.Match(value, @"^([A-Za-z_]\w*)\.");

			if (isImportableReference.Success)
			{
				var constType = isImportableReference.Groups[1].Value;
				imports.Add(constType);
			}

			var tsProperty = ToCamelCase(property);

			sb.AppendLine($"{indent}{indent}{tsProperty}: {value},");
		}

		sb.AppendLine($"{indent}}},");
		sb.AppendLine();
	}

	sb.AppendLine($"}} as const satisfies Record<string, {modelType}>;");
	sb.AppendLine();

	sb.AppendLine(
		$"export const All{modelType}s: readonly {modelType}[] = Object.values({className});"
	);

	if (imports.Count > 0)
	{
		var importSb = new StringBuilder();
		foreach (var imp in imports)
		{
			importSb.AppendLine($"import {{ {imp} }} from \"./{imp}\";");
		}

		sb.Replace(constantImportPlaceholderText, importSb.ToString());
	}
	else
	{
		sb.Replace(constantImportPlaceholderText, "");
	}


	var outputFile = Path.Combine(
		outputDirectory,
		$"{Path.GetFileNameWithoutExtension(csFilePath)}.ts"
	);

	File.WriteAllText(outputFile, sb.ToString());
}

static string ToCamelCase(string value)
{
	if (string.IsNullOrWhiteSpace(value))
	{
		return value;
	}

	return char.ToLowerInvariant(value[0]) + value[1..];
}