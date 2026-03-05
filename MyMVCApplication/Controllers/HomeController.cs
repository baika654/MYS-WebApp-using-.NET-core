using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyMVCApplication.Models;
using MyMVCApplication.Entities;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Collections;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Security;
using MyMVCApplication.MYSProcessing;
using SignalRChat.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace MyMVCApplication.Controllers
{

    public static class SessionExtensions
    {
        public static void SetObject(this ISession session, string key, object value)
        {
            session.SetString(key, Newtonsoft.Json.JsonConvert.SerializeObject(value));
        }

        public static T GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : Newtonsoft.Json.JsonConvert.DeserializeObject<T>(value);
        }
    }
    public class HomeController : Controller
    {
        public string EmailId { get; set; }
        public string PassWordString { get; set; }
        public int Age { get; set; }

        public ProcessingOption optionChoice = default;

        private readonly UserManager<ApplicationUser> _userManager;
        private IHttpContextAccessor _httpContextAccessor;
        private IHubContext<ChatHub> _hubContext;

        public MYSAppModel vFilesToProcess { get; set; } = new MYSAppModel();

        // A global static variable that decides if a user is logged in. Will need to change when routing is introduced.
        private static bool isLoggedIn = false;

        // A variable to test if login was successful. Allows for error box to occur.
        private bool tryLoggingInAgain = false;

        
        readonly static string homePath = (Environment.OSVersion.Platform == PlatformID.Unix ||
                Environment.OSVersion.Platform == PlatformID.MacOSX) ? Environment.GetEnvironmentVariable("HOME") : Environment.ExpandEnvironmentVariables("%HOMEDRIVE%%HOMEPATH%");
        readonly string guacHomePath = Path.Combine(homePath, "guac");


        public HomeController(UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContextAccessor, IHubContext<ChatHub> hubContext)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _hubContext = hubContext;
            
            if (_httpContextAccessor.HttpContext == null)
            {
                vFilesToProcess.TemplateFile = "";
                vFilesToProcess.FilesToProcess = new List<string>();
            }
            else
            {
                if (_httpContextAccessor.HttpContext.Session.GetString(MYSAppModel.vTemplateFile) != null)
                {
                    vFilesToProcess.TemplateFile = _httpContextAccessor.HttpContext.Session.GetString(MYSAppModel.vTemplateFile);
                }
                else
                {
                    vFilesToProcess.TemplateFile = "";                   
                }

                if (_httpContextAccessor.HttpContext.Session.GetString(MYSAppModel.vFilesToProcess) != null)
                {

                    vFilesToProcess.FilesToProcess = _httpContextAccessor.HttpContext.Session.GetObject<List<String>>(MYSAppModel.vFilesToProcess);
                }
                else
                {
                    vFilesToProcess.FilesToProcess = new List<string>();
                }
                
                if (_httpContextAccessor.HttpContext.Session.GetString(MYSAppModel.vProcessOption) != null)
                {
                    vFilesToProcess.ProcessOption = _httpContextAccessor.HttpContext.Session.GetString(MYSAppModel.vProcessOption);
                }
                else
                {
                    vFilesToProcess.ProcessOption = "D";
                }
            }


    }

        public static bool IsUserLoggedIn()
        {
            return isLoggedIn;
        }

        public static void SetUserLoggedIn(bool status)
        {
            isLoggedIn = status;
        }


        public IActionResult Index()
        {
            if (isLoggedIn)
            {
                ViewData["LogStatus"] = "LoggedIn";
            }
            return View();
        }

        public IActionResult Help()
        {
            ViewData["Message"] = "Your application description page.";
            if (isLoggedIn)
            {
                ViewData["LogStatus"] = "LoggedIn";
            }
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";
            if (isLoggedIn)
            {
                ViewData["LogStatus"] = "LoggedIn";
            }
            return View();
        }

        public IActionResult Privacy()
        {
            if (isLoggedIn)
            {
                ViewData["LogStatus"] = "LoggedIn";
            }
            return View();
        }

        public IActionResult Login()
        {
            if (isLoggedIn)
            {
                ViewData["LogStatus"] = "LoggedIn";
            }
            return View();
        }


        public IActionResult MYSApp()
        {
            
            return View("MYSApp", vFilesToProcess);
        }
        // This method reacts to a form submission.

        [HttpPost]
        public ActionResult OnProcessOptionChange(string mode)
        {
            if (mode == "all")
            {
                vFilesToProcess.ProcessOption = "D";
                HttpContext.Session.SetString(MYSAppModel.vProcessOption, "D");
            }
            if (mode == "highlighted")
            {
                vFilesToProcess.ProcessOption = "H";
                HttpContext.Session.SetString(MYSAppModel.vProcessOption, "H");
            }


            return new NoContentResult(); ;
        }

        [HttpPost]
        public ActionResult ProcessSheets()
        {
            return new NoContentResult();
            
        }

        [HttpGet]
        public ActionResult Download()
        {
            return new NoContentResult();
        }

        [Consumes("multipart/form-data")]
        [HttpPost]
        public async Task<IActionResult> UpLoadTemplateFile()
        {
            DirectoryInfo dirInfo = Directory.CreateDirectory(guacHomePath);
            string userId = _userManager.GetUserId(HttpContext.User);
            string guacHomeUserPath = Path.Combine(guacHomePath, userId);
            DirectoryInfo dirInfoUser = Directory.CreateDirectory(guacHomeUserPath);
            string guacHomeUserTemplatePath = Path.Combine(guacHomeUserPath, "template");
            DirectoryInfo dirInfoUserTemplate = Directory.CreateDirectory(guacHomeUserTemplatePath);

            // Clean out old files
            foreach (System.IO.FileInfo oldfile in dirInfoUserTemplate.GetFiles()) oldfile.Delete();

            for (int i = 0; i < Request.Form.Files.Count; i++)
            {
                IFormFile currentFile = Request.Form.Files[i];
                vFilesToProcess.TemplateFile = currentFile.FileName;
                HttpContext.Session.SetString(MYSAppModel.vTemplateFile, currentFile.FileName);
                vFilesToProcess.TemplateFile = currentFile.FileName;
                string newFileName = currentFile.FileName;

                var filePath = Path.Combine(guacHomeUserTemplatePath, newFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    //copy the contents of the received file to the newly created local file 
                    await currentFile.CopyToAsync(stream);
                }
            }
            vFilesToProcess.canDownload = true;
            
            
            return View("MYSApp", vFilesToProcess);
        }

        [Consumes("multipart/form-data")]
        [HttpPost]
        public async Task<IActionResult> UpLoadStudentFiles(IFormFile file)
        {
            
            // createfilesToProcess the new file name consisting of the current time plus a GUID
            //if (vFilesToProcess.Count()!=0)
            //{
            //    vFilesToProcess.ClearFilesList();
            ////}

            // Verify the home-guac directory exists, and combine the home-guac directory with the new file name
            DirectoryInfo dirInfo = Directory.CreateDirectory(guacHomePath);
            string userId = _userManager.GetUserId(HttpContext.User);
            string guacHomeUserPath = Path.Combine(guacHomePath, userId);
            DirectoryInfo dirInfoUser = Directory.CreateDirectory(guacHomeUserPath);
            string guacHomeUserStudentPath = Path.Combine(guacHomeUserPath, "studentfiles");
            DirectoryInfo dirInfoUserStudent = Directory.CreateDirectory(guacHomeUserStudentPath);

            // Clean out old files
            foreach (System.IO.FileInfo oldfile in dirInfoUserStudent.GetFiles()) oldfile.Delete();
            vFilesToProcess.FilesToProcess.Clear();
            for (int i = 0; i < Request.Form.Files.Count; i++)
            {
                
                IFormFile currentFile = Request.Form.Files[i];
                vFilesToProcess.FilesToProcess.Add(currentFile.FileName);
                //vFilesToProcess.Add(currentFile.FileName);
                // Create a new file in the home-guac directory with the newly generated file name
                string newFileName = currentFile.FileName;
                var filePath = Path.Combine(guacHomeUserStudentPath, newFileName);
                
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    //copy the contents of the received file to the newly created local file 
                     await currentFile.CopyToAsync(stream);
                }
                
            }
            HttpContext.Session.SetObject(MYSAppModel.vFilesToProcess, vFilesToProcess.FilesToProcess);
            return View("MYSApp",vFilesToProcess);
        }

        private void LiveLink(string outputFolder)
        {
            // Create a new Linklink file called markingSummary.xlsx
            int rowCount = 3;

            // Check if Marking summary sheets exist and if it does, delete it.

            if (System.IO.File.Exists(outputFolder + "\\" + "markingSummary.xlsx"))
            {
                System.IO.File.Delete(outputFolder + "\\" + "markingSummary.xlsx");
            }

            Console.Write("LiveLink Folder is " + outputFolder + "\\" + "markingSummary.xlsx");
            var newFile = new FileInfo(outputFolder + "\\" + "markingSummary.xlsx");
            ExcelPackage wb1 = new ExcelPackage(newFile);
            ExcelWorksheet ws1 = wb1.Workbook.Worksheets.Add("Summary Sheet");

            // Format markingSummary.xlsx with headers.

            ws1.Cells["A1"].Value = "Last Name";
            ws1.Cells["B1"].Value = "First Name";
            ws1.Cells["C1"].Value = "Student Id";
            ws1.Cells["C1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws1.Cells["D1"].Value = "Qualification";
            ws1.Cells["D1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws1.Cells["F1"].Value = "GreenCount";
            ws1.Cells["F1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws1.Cells["G1"].Value = "YellowCount";
            ws1.Cells["G1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws1.Cells["H1"].Value = "RedCount";
            ws1.Cells["H1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws1.Cells["J1"].Value = "Green%";
            ws1.Cells["J1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws1.Cells["K1"].Value = "Yellow%";
            ws1.Cells["K1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws1.Cells["L1"].Value = "Red%";
            ws1.Cells["L1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws1.Cells["N1"].Value = "Lecturer's Mark";
            ws1.Cells["N1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // Get array of output files and then loop through each file.

            String[] studentFiles;
            studentFiles = Directory.GetFiles(outputFolder, "*.xls*");
            Console.Write("Looping through student Files");
            foreach (string studentfile in studentFiles)
            {
                //Open up each marked student workbook and extract the mark information and stick it into the marking summary sheet.

                var studentFileToCheck = new FileInfo(studentfile);
                string studentfilenopath = studentFileToCheck.Name;
                ExcelPackage student = new ExcelPackage(studentFileToCheck);
                if (student != null)
                {


                    ExcelWorksheet student_sheet;

                    if (student.Workbook.Worksheets["Details"] != null)
                    {
                        // Writing all the formatted output of each result sheet to Marking summary.
                        student_sheet = student.Workbook.Worksheets["Details"];


                        ws1.Cells[rowCount, 1].Formula = "\'" + outputFolder + "\\[" + studentfilenopath + "]Details\'!$F$11\n";
                        ws1.Cells[rowCount, 2].Formula = "\'" + outputFolder + "\\[" + studentfilenopath + "]Details\'!$C$11\n";
                        ws1.Cells[rowCount, 3].Formula = "\'" + outputFolder + "\\[" + studentfilenopath + "]Details\'!$I$11\n";
                        ws1.Cells[rowCount, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws1.Cells[rowCount, 4].Formula = "\'" + outputFolder + "\\[" + studentfilenopath + "]Details'!$L$11\n";
                        ws1.Cells[rowCount, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws1.Cells[rowCount, 6].Formula = "\'" + outputFolder + "\\[" + studentfilenopath + "]Details'!$E$17\n";
                        ws1.Cells[rowCount, 6].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws1.Cells[rowCount, 6].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0x33, 0xff, 0x8a));
                        ws1.Cells[rowCount, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws1.Cells[rowCount, 7].Formula = "\'" + outputFolder + "\\[" + studentfilenopath + "]Details'!$H$17\n";
                        ws1.Cells[rowCount, 7].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws1.Cells[rowCount, 7].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0xfe, 0xf5, 0x61));
                        ws1.Cells[rowCount, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws1.Cells[rowCount, 8].Formula = "\'" + outputFolder + "\\[" + studentfilenopath + "]Details'!$K$17\n";
                        ws1.Cells[rowCount, 8].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws1.Cells[rowCount, 8].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0xff, 0x7f, 0x7f));
                        ws1.Cells[rowCount, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws1.Cells[rowCount, 10].Formula = string.Format("IF(SUM($F${0}:$H${0})=0,\"\",ROUND(F{0}/SUM($F${0}:$H${0})*100,1))\n", rowCount);
                        ws1.Cells[rowCount, 10].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws1.Cells[rowCount, 10].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0x33, 0xff, 0x8a));
                        ws1.Cells[rowCount, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws1.Cells[rowCount, 11].Formula = string.Format("IF(SUM($F${0}:$H${0})=0,\"\",ROUND(G{0}/SUM($F${0}:$H${0})*100,1))\n", rowCount);
                        ws1.Cells[rowCount, 11].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws1.Cells[rowCount, 11].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0xfe, 0xf5, 0x61));
                        ws1.Cells[rowCount, 11].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws1.Cells[rowCount, 12].Formula = string.Format("IF(SUM($G${0}:$H${0})=0,\"\",ROUND(H{0}/SUM($F${0}:$H${0})*100,1))\n", rowCount);
                        ws1.Cells[rowCount, 12].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws1.Cells[rowCount, 12].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0xff, 0x7f, 0x7f));
                        ws1.Cells[rowCount, 12].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws1.Cells[rowCount, 14].Formula = "\'" + outputFolder + "\\[" + studentfilenopath + "]Details'!$C$24\n"; ;
                        ws1.Cells[rowCount, 14].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;


                        rowCount += 1;//AppendLine("Adding details worksheet");
                    }

                }






            }

            // Final formatting of the Marking Summary File before it is closed.

            ws1.Column(1).Width = 14;
            ws1.Column(2).Width = 14;
            ws1.Column(3).Width = 10;
            ws1.Column(4).Width = 12;
            ws1.Column(5).Width = 8;
            ws1.Column(6).Width = 11;
            ws1.Column(7).Width = 11;
            ws1.Column(8).Width = 10;
            ws1.Column(9).Width = 8;
            ws1.Column(10).Width = 9;
            ws1.Column(11).Width = 9;
            ws1.Column(12).Width = 9;
            ws1.Column(13).Width = 8;
            ws1.Column(14).Width = 16;

            wb1.Save();
            Console.Write("Saving summary sheet");
            wb1.Dispose();


        }

        [HttpPost]
        public ActionResult StartProcessing()
        {
            // Setup some variables

        //private String[] studentFiles;
        //private String studentFilesDirectory;
        //private String templateFile;
        //private String outputFolder;
        //private String nextFolder;
        DateTime startTime;
        ExcelPackage DO_template_wb;
        ExcelPackage template_wb;
        //private OpenFileDialog openTemplateFileDialog;
        //private FolderBrowserDialog openDirectoryDialog;

        // Get template filepath.
        string userId = _userManager.GetUserId(HttpContext.User);
            string guacHomeUserPath = Path.Combine(guacHomePath, userId);
            string guacHomeUserTemplatePath = Path.Combine(guacHomeUserPath, "template");
            string guacHomeUserStudentPath = Path.Combine(guacHomeUserPath, "studentfiles");
            string templateFile = HttpContext.Session.GetString(MYSAppModel.vTemplateFile);
            var filePath = Path.Combine(guacHomeUserTemplatePath, templateFile);
            string nextFolder = Path.Combine(guacHomeUserStudentPath, "Answers");
            DirectoryInfo di = Directory.CreateDirectory(nextFolder);
            // Setup some variables



            if (System.IO.File.Exists(filePath))
            {
                var fileToOpen = new FileInfo(filePath);
                DO_template_wb = new ExcelPackage(fileToOpen);
                template_wb = new ExcelPackage(fileToOpen);
            }
            else
            {
                Console.Write("The filename and path given is not a valid template file.");
                return new NoContentResult();
            }

            // start time for processing
            startTime = DateTime.Now;

            // Initialise and populate flattenedTemplate object.
            FlattenedAnswers flattenedTemplates = new FlattenedAnswers(template_wb, (vFilesToProcess.ProcessOption == "D") ? ProcessingOption.@default : ProcessingOption.highlighted , _hubContext);

            Processor WorkbookManager = new Processor(template_wb, flattenedTemplates, nextFolder, _hubContext);

            string[] studentFiles = Directory.GetFiles(guacHomeUserStudentPath, "*.xls*");

            foreach (String student in studentFiles)
            {


                // begin deconstruction of workbooks, then sheets, then comparisons
                WorkbookManager.processWorkbooks(student);


            }

            LiveLink(nextFolder);
            // print out time taken
            var elapsedTime = (DateTime.Now - startTime).TotalSeconds;
            Console.Write("Processing required " + elapsedTime + " seconds");

            return new NoContentResult();
        }

        [HttpPost]
        public ActionResult Subscribe(Login model)
        {
            
            if (ModelState.IsValid)
            {
                //TODO: SubscribeUser(model.Email);
                if (model.PassWordString != null)
                {

                    if (model.PassWordString.Equals("ilovemylittlepony"))
                    {
                        ViewData["LogStatus"] = "LoggedIn";
                        isLoggedIn = true;
                    }
                    else
                    {
                        tryLoggingInAgain = true;
                        ViewData["TryLoggingInAgain"] = "t";
                    }
                }
            }

            return View("Login", model);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public void OnSuccessfulLogin()
        {
            isLoggedIn = (bool)TempData["PassMeToOtherControllers"];
            // Now u can use value in your second controller
            return;
            
        }
    }
}

/*
Then for set value on it

   var user = new User();
   HttpContext.Session.SetObject("User", user);


finaly get your value

var sessionUser = HttpContext.Session.GetObject<User>("User");

    */
