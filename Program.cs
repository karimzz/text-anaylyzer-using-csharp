

using text_data_analyzer;

Console.WriteLine("Welcome to File Analyzer");

Console.Write("Please enter folder path to analyze: ");

string folderPath = Console.ReadLine();

DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);


if(!directoryInfo.Exists)
{
    Console.WriteLine("Folder doesn't exist");
    return;
}

IFileAnalysis fileAnalysis = null;

var filenames = directoryInfo.GetFiles();

foreach (var file in filenames)
{
    if(file.IsTextFile())
    {
        fileAnalysis = new TxtFileAnalyzer();
        fileAnalysis.AnalyzeFile(file);

        var results = ((FileAnalyzer)fileAnalysis).GetResults();

        Console.WriteLine($"File name: {file.Name}");
        Console.WriteLine($"Word Count: {results.WordCount}");
        Console.WriteLine($"Character Count: {results.CharacterCount}");
        Console.WriteLine($"Line Count: {results.LineCount}");
    }
    else if (file.IsCsvFile())
    {
        fileAnalysis = new CsvFileAnalyzer();
        fileAnalysis.AnalyzeFile(file);

        var results = ((FileAnalyzer)fileAnalysis).GetResults();

        Console.WriteLine($"File name: {file.Name}");
        Console.WriteLine($"Word Count: {results.FieldsCount}");
        
    }

}