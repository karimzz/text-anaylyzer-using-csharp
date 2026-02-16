using System;
using System.Collections.Generic;
using System.Text;

namespace text_data_analyzer
{
    public interface IFileAnalysis
    {
        public void AnalyzeFile(FileInfo fileinfo);
    }
}
