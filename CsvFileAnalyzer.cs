using System;
using System.Collections.Generic;
using System.Text;

namespace text_data_analyzer
{
    internal class CsvFileAnalyzer : FileAnalyzer, IFileAnalysis
    {
        public void AnalyzeFile(FileInfo fileinfo)
        {
            string[] fileString = File.ReadAllLines(fileinfo.FullName);

            var rowElement = fileString[0].Split(",");

            AnalysisResults results = new AnalysisResults();

            results.FieldsCount = rowElement.Length;

            SetResults(results);
        }
    }
}
