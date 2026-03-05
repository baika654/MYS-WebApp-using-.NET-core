using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using SignalRChat.Hubs;
using Microsoft.AspNetCore.SignalR;
using SignalRChat.Hubs;

namespace MyMVCApplication.MYSProcessing
{
    class Processor
    {
        struct FileData{
            ExcelPackage template_wb;
            String saveDir;
            ExcelWorksheets template_sheets;
        }

        private ExcelPackage template_wb;
        private String saveDir;
        private Dictionary<string, List<TemplateAnswerClass>> flattened_sheets;
        private ExcelWorksheets template_sheets;
        private int counts_correct;
        private int counts_formulas;
        private int counts_incorrect;
        private ChatHub _chatHub;



        public Processor(ExcelPackage template, FlattenedAnswers flattened_sheets, String saveDir, IHubContext<ChatHub> hubContext)
        {
            this.saveDir = saveDir;
            this.flattened_sheets = flattened_sheets.workbook_dict;
            this.template_wb = template;
            this.template_sheets = this.template_wb.Workbook.Worksheets;
            _chatHub = new ChatHub(hubContext);
            //this.fileData.saveDir = saveDir;
        }

        // work through comparisons of each template and student sheet (4 sheets as parameters) doesn't matter which sheets, as all same length

        public void processWorkbooks(String student_workbook)
        {
            // set up student workbooks and save their sheet names as a list
            var fileToOpen = new FileInfo(student_workbook);
            ExcelPackage student_wb = new ExcelPackage(fileToOpen);
            ExcelWorksheets student_sheets = student_wb.Workbook.Worksheets;

            counts_correct = 0;
            counts_formulas = 0;
            counts_incorrect = 0;


            _chatHub.SendMessage("Processing " + fileToOpen.Name + "\n");


            // iterate through sheets



            foreach (ExcelWorksheet sheet in template_wb.Workbook.Worksheets)
            {
                // For understanding: one sheet below = a workbook[list of its sheets [whichever sheet as an index]] essentially all sheets of a workbook one at a time
                // list taken from dictionary - might be a small speed increase

                
                //form_1.AppendLine("sheet reference name is " + sheet.Name);
                List<TemplateAnswerClass> template_sheet = this.flattened_sheets[sheet.Name];
                ExcelWorksheet student_sheet = student_wb.Workbook.Worksheets[sheet.Name];

                

                // compare sheets
                if (!compare_sheets( template_sheet,  student_sheet, student_wb))
                {
                    _chatHub.SendMessage("The file " + fileToOpen.Name + " does not appear to be a valid student sheet. Skipping.");
                    student_wb.Dispose();
                    return;
                }
                // change directory and save changes made to student sheet
                // os.chdir(self.save_dir);
                

            }

            // Write checked and modified Student File to "Output" folder. If a name details are given call the output file by its names and ID number.

            string Student_Named_File;
            if (student_wb.Workbook.Worksheets["Details"] != null) {
                ExcelWorksheet student_sheet_details = student_wb.Workbook.Worksheets["Details"];
                Student_Named_File = student_sheet_details.Cells["F11"].Value + " " + student_sheet_details.Cells["C11"].Value + " " + student_sheet_details.Cells["I11"].Text +".xlsx";
                _chatHub.SendMessage("The output file name is " + Student_Named_File);
            } else
            {
                Student_Named_File = student_wb.File.Name;
                _chatHub.SendMessage("The output file name is " + Student_Named_File);
            }
                    var fileToSave = new FileInfo(saveDir + "\\" + Student_Named_File);
            //form_1.AppendLine("Student File name to save is called " + fileToSave.FullName);
            student_wb.SaveAs(fileToSave);
            student_wb.Dispose();
            
            

        }


       // ****************************************************************
       // Compare sheets in student file with flattened template object.
       // ******************************************************************

        public bool compare_sheets( List<TemplateAnswerClass> template_sheet,  ExcelWorksheet student_sheet, ExcelPackage student_wb)
        {

            // go through the cells of the flattened template array in dict
            
            for (int i = 0; i < template_sheet.Count; i++)
            {
                // coordinates taken from templateAnswerClass objects
                
                int coordinateX = template_sheet[i].i;
                int coordinateY = template_sheet[i].j;
                string templ_cell = template_sheet[i].cellValue;
                string templ_cell_formula = template_sheet[i].formulaValue;

                // Check that the excel sheet being looked at is actually a submitted student sheet. This is done by checking if cell being checked exists.

                try {
                    string testForOutOfBounds = student_sheet.Cells[coordinateX, coordinateY].Text;
                
                }
                catch (NullReferenceException e)
                {
                    
                    return false;
                }

                string student_cell_formula = student_sheet.Cells[coordinateX, coordinateY].Formula;
                string student_cell = student_sheet.Cells[coordinateX, coordinateY].Text;

                Double v, w;
                long x, y;

                CultureInfo provider = CultureInfo.InvariantCulture;
                // case 1: both are numbers
                if (((double.TryParse(templ_cell.Trim(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint , provider, out v)) || (long.TryParse(templ_cell.Trim(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, provider, out x))) && ((Double.TryParse(student_cell.Trim(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, provider, out w)) || (long.TryParse(student_cell.Trim(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, provider,  out y))))
                {
                    // numbers match (including bracketed Numbers)
                    if (templ_cell == student_cell)
                    {
                        // mark green
                        student_sheet.Cells[coordinateX, coordinateY].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        student_sheet.Cells[coordinateX, coordinateY].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0x33, 0xff, 0x8a)); // fill = PatternFill("solid", fgColor = "33FF8A");
                        counts_correct++;


                    }


                    // numbers don't match but formulas do
                    else if (((templ_cell != student_cell) && (templ_cell_formula.Equals(student_cell_formula))) && !(templ_cell_formula.Equals("")))
                    {
                        /* if (student_sheet.Name.Equals("IS-BS"))
                        {
                            // form_1.AppendLine("Student Formula Cell [" + coordinateX + "," + coordinateY + "] = " + student_cell_formula + " and Template Formula Cell [" + coordinateX + "," + coordinateY + "] = " + templ_cell_formula);
                            if (templ_cell_formula.Equals(student_cell_formula))
                            {
                                form_1.AppendLine("Student Formula Cell [" + coordinateX + "," + coordinateY + "] =  Template Formula Cell [" + coordinateX + "," + coordinateY + "] ");
                            }
                        }  */
                        // mark yellow
                        student_sheet.Cells[coordinateX, coordinateY].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        student_sheet.Cells[coordinateX, coordinateY].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0xfe, 0xf5, 0x61)); //.fill = PatternFill("solid", fgColor = "FEF561");
                        counts_formulas++;
                    }
                    //neither numbers nor formulas match
                    else //if (((templ_cell != student_cell) && !(templ_cell_formula.Equals(student_cell_formula))) && !(templ_cell_formula.Equals("")))
                    {
                        // mark red
                        student_sheet.Cells[coordinateX, coordinateY].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        student_sheet.Cells[coordinateX, coordinateY].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0xff, 0x7f, 0x7f));  //.fill = PatternFill("solid", fgColor = "FF7f7F");
                        counts_incorrect++;
                    }
                }    
            }

            // After the highlighting of compared cells has occurred the following code outputs the 
            // count results (correct, formulas, and incorrect) to the details sheets of the marked student
            // worksheet. A small amount of formatting occurs with the outputing of the data.                    
            ExcelWorksheet student_sheet_details = student_wb.Workbook.Worksheets["Details"];
            student_sheet_details.Cells["E17:F17"].Merge = true;
            student_sheet_details.Cells["H17:I17"].Merge = true;
            student_sheet_details.Cells["K17:L17"].Merge = true;
            student_sheet_details.Cells["E16"].Style.Font.Name = "arial";
            student_sheet_details.Cells["E16"].Style.Font.Size = 14;
            student_sheet_details.Cells["H16"].Style.Font.Name = "arial";
            student_sheet_details.Cells["H16"].Style.Font.Size = 14;
            student_sheet_details.Cells["K16"].Style.Font.Name = "arial";
            student_sheet_details.Cells["K16"].Style.Font.Size = 14;
            student_sheet_details.Cells["E17"].Style.Font.Name = "arial";
            student_sheet_details.Cells["E17"].Style.Font.Size = 14;
            student_sheet_details.Cells["H17"].Style.Font.Name = "arial";
            student_sheet_details.Cells["H17"].Style.Font.Size = 14;
            student_sheet_details.Cells["K17"].Style.Font.Name = "arial";
            student_sheet_details.Cells["K17"].Style.Font.Size = 14;
            student_sheet_details.Cells["E18"].Style.Font.Name = "arial";
            student_sheet_details.Cells["E18"].Style.Font.Size = 14;
            student_sheet_details.Cells["H18"].Style.Font.Name = "arial";
            student_sheet_details.Cells["H18"].Style.Font.Size = 14;
            student_sheet_details.Cells["K18"].Style.Font.Name = "arial";
            student_sheet_details.Cells["K18"].Style.Font.Size = 14;
            student_sheet_details.Cells["E16"].Value = "Correct Answer";
            student_sheet_details.Cells["H16"].Value = "Formulas Correct";
            student_sheet_details.Cells["K16"].Value = "Incorrect Answer";
            student_sheet_details.Cells["E17"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            student_sheet_details.Cells["H17"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            student_sheet_details.Cells["K17"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            student_sheet_details.Cells["E18"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            student_sheet_details.Cells["H18"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            student_sheet_details.Cells["K18"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            student_sheet_details.Cells["E17"].Value = counts_correct;
            student_sheet_details.Cells["H17"].Value = counts_formulas;
            student_sheet_details.Cells["K17"].Value = counts_incorrect;
            student_sheet_details.Cells["E18"].Formula = "=ROUND(E17/(E17+H17+K17)*100,1)";
            student_sheet_details.Cells["H18"].Formula = "=ROUND(H17/(E17+H17+K17)*100,1)";
            student_sheet_details.Cells["K18"].Formula = "=ROUND(K17/(E17+H17+K17)*100,1)";
            student_sheet_details.Cells["C17"].Value = "RAW";
            student_sheet_details.Cells["C18"].Value = "%";
            student_sheet_details.Cells["C19"].Value = "AUTOMARK";
            student_sheet_details.Cells["E19:F19"].Merge = true;
            student_sheet_details.Cells["E19"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            student_sheet_details.Cells["E19"].Style.Font.Name = "arial";
            student_sheet_details.Cells["E19"].Style.Font.Size = 14;
            student_sheet_details.Cells["E19"].Formula = "=ROUND(E18/100*F8,0)";
            student_sheet_details.Cells["C17"].Style.Font.Name = "arial";
            student_sheet_details.Cells["C17"].Style.Font.Size = 14;
            student_sheet_details.Cells["C18"].Style.Font.Name = "arial";
            student_sheet_details.Cells["C18"].Style.Font.Size = 14;
            student_sheet_details.Cells["C19"].Style.Font.Name = "arial";
            student_sheet_details.Cells["C19"].Style.Font.Size = 14;
            student_sheet_details.Cells["E18:F18"].Merge = true;
            student_sheet_details.Cells["H18:I18"].Merge = true;
            student_sheet_details.Cells["K18:L18"].Merge = true;



            student_sheet_details.Cells["E16:G19"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            student_sheet_details.Cells["E16:G19"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0x33, 0xff, 0x8a));
            student_sheet_details.Cells["H16:J18"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            student_sheet_details.Cells["H16:J18"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0xfe, 0xf5, 0x61));
            student_sheet_details.Cells["K16:M18"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            student_sheet_details.Cells["K16:M18"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0xff, 0x7f, 0x7f));

            student_sheet_details.Cells["D14"].Value = "Automated Marking";
            student_sheet_details.Cells["D14"].Style.Font.Name = "arial";
            student_sheet_details.Cells["D14"].Style.Font.Size = 14;
            student_sheet_details.Cells["C13:M20"].Style.Border.BorderAround(ExcelBorderStyle.Thick, System.Drawing.Color.Black);
            student_sheet_details.Cells["C23"].Value = "Lecturer's Mark";
            student_sheet_details.Cells["C23"].Style.Font.Name = "arial";
            student_sheet_details.Cells["C23"].Style.Font.Size = 14;
            student_sheet_details.Cells["C24:D24"].Merge = true;
            student_sheet_details.Cells["C24"].Style.Font.Name = "arial";
            student_sheet_details.Cells["C23"].Style.Font.Size = 14;
            student_sheet_details.Cells["C24"].Value = "0";
            student_sheet_details.Cells["C24"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            student_sheet_details.Cells["C24"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0x33, 0xff, 0x8a));

            return true;

        }

        


           

    }
}



