using System;
using System.Collections.Generic;
using System.Text;

namespace text_data_analyzer
{
    public static class FileInfoExtensions
    {
        public static bool IsTextFile(this FileInfo fileinfo)
        {
            return fileinfo.Extension == ".txt";
        }

        public static bool IsCsvFile(this FileInfo fileinfo)
        {
            return fileinfo.Extension == ".csv";
        }
    }
}
