using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMVCApplication.MYSProcessing
{
    public class TemplateAnswerClass
    {
        public int i, j;
        public String cellValue, formulaValue;
        public TemplateAnswerClass(int i, int j , String cellValue, String formulaValue)
        {
            this.i = i;
            this.j = j;
            this.cellValue = cellValue;
            this.formulaValue = formulaValue;
        }
    }
}
