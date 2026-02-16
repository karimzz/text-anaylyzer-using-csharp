using System;
using System.Collections.Generic;
using System.Text;

namespace text_data_analyzer
{
    internal class TxtFileAnalyzer : FileAnalyzer, IFileAnalysis
    {
        public void AnalyzeFile(FileInfo fileinfo)
        {
            string fileString = File.ReadAllText(fileinfo.FullName);

            var words = fileString.Split(new char[] {' ' , '\n' , '\r'});

            AnalysisResults results = new AnalysisResults();

            results.WordCount = words.Length;
            results.CharacterCount = fileString.Length;
            
            var lines = fileString.Split(new char[] {'\n' });

            results.LineCount = lines.Length;

            SetResults(results);
        }
    }
}
