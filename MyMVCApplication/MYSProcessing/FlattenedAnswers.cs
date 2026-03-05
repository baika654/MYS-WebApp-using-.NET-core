using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using OfficeOpenXml;
using SignalRChat.Hubs;
using Microsoft.Extensions;
using Microsoft.AspNetCore.SignalR;


namespace MyMVCApplication.MYSProcessing
{
    

        public enum ProcessingOption { @default, highlighted }

        class FlattenedAnswers
        {
            private bool radioButtonHighlighted;
            private bool radioButtonDefault;
            private ExcelPackage template;
            private ChatHub _chatHub;
            

            public Dictionary<string, List<TemplateAnswerClass>> workbook_dict;

            //public enum option { @default, highlighted }
            
            
        public FlattenedAnswers(ExcelPackage template, ProcessingOption cell_option, IHubContext<ChatHub> hubContext)
            {
                this.template = template;
                _chatHub = new ChatHub(hubContext);   
                choose_option(cell_option);

                flattenWorkBooks();
                
            }

            
            void choose_option(ProcessingOption cell_option)
            {
                if (cell_option == ProcessingOption.@default)
                {
                    _chatHub.SendMessage("Default option picked");
                    this.radioButtonDefault = true;
                }
                else if (cell_option == ProcessingOption.highlighted)
                {
                    _chatHub.SendMessage("Highlighted option picked");
                    this.radioButtonHighlighted = true;
                }
                else
                {
                    _chatHub.SendMessage("Named option picked");

                }

            }

            // This iterates through the template, depending on chosen option, and creates a flattened dictionary for use by workbook processor class

            void flattenWorkBooks()
            {
                //form_1.AppendLine("Workbook flattening to begin");
                workbook_dict = new Dictionary<string, List<TemplateAnswerClass>>();
                if (this.radioButtonDefault)
                {
                    //form_1.AppendLine("Default option has been chosen.");
                    foreach (ExcelWorksheet template_sheet in template.Workbook.Worksheets)
                    {
                        List<TemplateAnswerClass> template_cell_array = new List<TemplateAnswerClass>();
                        //this.form_1.AppendLine("The size of the current worksheet is " + template_sheet.Dimension.Columns + " x " + template_sheet.Dimension.Rows);
                        for (int j = 1; j < template_sheet.Dimension.Columns + 1; j++)
                        {
                            for (int i = 1; i < template_sheet.Dimension.Rows + 1; i++)
                            {

                                template_cell_array.Add(new TemplateAnswerClass(i, j, template_sheet.Cells[i, j].Text, template_sheet.Cells[i, j].Formula));

                            }
                        }
                        //form_1.AppendLine("This sheet name written to flattened template class is " + template_sheet.Name);
                        //form_1.AppendLine("The flattened template sheet contains " + template_cell_array.Count + " cell entries");
                        workbook_dict.Add(template_sheet.Name, template_cell_array);
                    }

                }
                else if (this.radioButtonHighlighted)
                {
                    foreach (ExcelWorksheet template_sheet in template.Workbook.Worksheets)
                    {
                        List<TemplateAnswerClass> template_cell_array = new List<TemplateAnswerClass>();
                        for (int j = 1; j < template_sheet.Dimension.Columns + 1; j++)
                        {
                            for (int i = 1; i < template_sheet.Dimension.Rows + 1; i++)
                            {
                                // check for filled cells of any colour
                                if (template_sheet.Cells[i, j].Style.Fill.BackgroundColor.Rgb != null)
                                {
                                    if (!template_sheet.Cells[i, j].Style.Fill.BackgroundColor.Rgb.Equals(""))
                                    {
                                        //this.form_1.AppendLine("The color of the cell is " + template_sheet.Cells[i, j].Style.Fill.BackgroundColor.Rgb);

                                        template_cell_array.Add(new TemplateAnswerClass(i, j, template_sheet.Cells[i, j].Text, template_sheet.Cells[i, j].Formula));
                                    }
                                }
                            }
                        }
                        workbook_dict.Add(template_sheet.Name, template_cell_array);
                    }
                }
            }

        }
    

}
