using System;
using System.Collections.Generic;
using System.Text;

namespace Util
{
    public class RunModel
    {
        public string RelativePath { get; set; } = "";
        public string ImagesPath { get; set; } = "";

        public bool IsCorrect()
        {
            return RelativePath != string.Empty && ImagesPath != string.Empty;
        }

        public override string ToString()
        {
            return $"\tRelative Path: {RelativePath},\n\tImages Path: {ImagesPath}";
        }
    }
}
