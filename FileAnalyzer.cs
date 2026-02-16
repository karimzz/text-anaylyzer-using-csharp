using System;
using System.Collections.Generic;
using System.Text;

namespace text_data_analyzer
{
    public class FileAnalyzer
    {
        private AnalysisResults _results;

        public AnalysisResults GetResults()
        {
            return _results;
        }

        public void SetResults(AnalysisResults results)
        {
            _results = results;
        }
    }
}
