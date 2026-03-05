using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Web;
using Microsoft.AspNetCore.Http;







namespace MyMVCApplication.Models
{
    /*public class DummyReference
    {
        private IHttpContextAccessor _httpContextAccessor;
        public DummyReference(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private List<string> FilesToProcess
        {



            get { return _httpContextAccessor.HttpContext.Session["FilesToProcess"] as List<string>; }
            set { _httpContextAccessor.HttpContext.Session["FilesToProcess"] = value; }
        }

    }*/

    public class MYSAppModel 
    {
        public List<string> FilesToProcess { get; set; }
        public string ProcessOption { get; set; }  // 'H' = highlighted, 'D' = default.
        public  string TemplateFile { get; set; }   
        public bool canDownload { get; set; }


        public const string vFilesToProcess = "vFilesToProcess";
        public const string vTemplateFile = "vTemplateFile";
        public const string vProcessOption = "vProcessOption";
        /*
        public void ClearFilesList()
        {
            filesToProcess.Clear();
        }

        public int Count()
        {
            return filesToProcess.Count();
        }

        public void Add(string fileName)
        {
            filesToProcess.Add(fileName);
        }

        public string Print()
        {
            return String.Join(" + ", filesToProcess);
        }*/
    }

    
}
