<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Examtimetable.aspx.cs" Inherits="Document_Examtimetable"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
    <script language="javascript" type="text/javascript">
        $(document).ready(function() 
        {
            $('#ddlbatch').val("0");
           $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
           $("#txtdate").click(function() 
           {
                return validateDate($("#txtdate")[0].value, "#txtdate");
           });
           $("#txtdate").blur(function() 
            {
                if($("#txtdate")[0].value!="")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $('#txtdate')[0].value = fngetDate();      
            
         fngetbatchcode("1");
         $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function() 
		    {
			    if ($(this).val() != "0") 
			    { 
				    fngetStandard($('#ddlbatch option:selected').text());
				    $('#hiddenIsEnter')[0].value="2";
			    }
			    else
			     $('#hiddenIsEnter')[0].value="1";
		    });            
            $('#ddlbatch').focus();
            });
        function validateDate(FromDate, FieldName) 
        {
            if (FromDate != "") 
            {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate))
                {
                }
                else 
                {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
       
        function GetcourseDetail()
        {        
            $('#ExamTable').show();
            deleteRow('ExamTable');
             if ($('#ddlbatch option:selected').val() == "0") 
             {
                 jAlert('Please enter Section code', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "") {
                jAlert('Please select class.', 'Information Message', function(r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            var enter=1;
            var batchid=$('#ddlbatch option:selected').text();
            var datas="{BatchID:'" + batchid + "',semester:'"+$('#ddlsemester option:selected').val()+"',exam:'"+0+"',IsEnter:'"+ enter +"',ClassID:'"+$('#ddlclass option:selected').val()+"'}";
            $('#btnsubmit').attr('disabled',true);
            $.ajax({
                type: "POST",
                data: datas,
                url: "Examtimetable.aspx/GetCourseCodeDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg != "null" && msg != null) 
                    {
                        if (msg.d != "null" && msg.d != null) 
                        {
                            if (msg.d.length > 0) 
                            {
                                addTableRow('#ExamTable',msg);           
                            } 
                            else 
                            {
                                jAlert('Record not found.', 'Information Message', function(r) 
                                {
                                    $('#ddlbatch').focus();
                                   
                                });
                            }
                         }
                    }
                },
                error: function() 
                {
                    jAlert('Error Occurred  while loading data.', 'Information Message', function(r) 
                    {
                    document.body.style.cursor = "default";
                    $('#btnsubmit').prop('disabled', null);
                    $('#ExamTable').hide();
                    });
                }
            });
        }  
    function addTableRow(jQtable, msg)         {            var table = document.getElementById(jQtable.replace('#', ''));            jQtable = $(jQtable);            for(var z=0;z< msg.d.length;z++)            {   				var count = table.rows.length;				jQtable.each(function()				{					var $table = $(this);        					var n = $('tr:last td', this).length + 1;					var tds;					if (((count) % 2) === 0)						tds = "<tr class='odd'>";					else						tds = "<tr class='even'>";                 					for (var i = 0; i < n; i++) 					{						switch (i) 						{							case 0:								tds += "<td style='width:5%;'align='center' >";								tds += count;								tds += "</td>";								break;//							case 1://								tds += "<td style='width:20%;'align='center' >";//								tds += msg.d[z].BatchCode;//								tds += "</td>";//								break;    							case 1:								tds += "<td style='width:20%;'align='left' >";								tds += msg.d[z].SubjectCode;								tds += "</td>";								break;							case 2:								tds += "<td style='width:20%;'align='left' >";								tds += msg.d[z].Title;								tds += "</td>";								break;							case 3:								tds += "<td style='width:15%;'align='left' >";								tds += msg.d[z].Date;								tds+="</td>";								  								break;							case 4:								tds += "<td style='width:15%;'align='left' >";								tds += msg.d[z].Time;								tds+="</td>";								  								break;						}					}							tds += '</tr>';              							if ($('tbody', this).length > 0) 							{								$('tbody', this).append(tds);							}							else 							{								$(this).append(tds);							}				});			}        }
        function deleteRow(tableID) {

            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            } catch (e) {
                alert(e);
            }
        }

        function CheckboxCheck(control){
            if(control.value=="1"){
                $('#chksemester').attr('checked', 'checked');
                $('#chkatkt').prop('checked', null); 
            }else{
                $('#chkatkt').attr('checked', 'checked');
                $('#chksemester').prop('checked', null); 
            }
            
        }

        function ClearForm(){
            $('#hiddenBatchID')[0].value = "";
            $('#txtbatchfor')[0].innerHTML="";
            deleteRow('ExamTable');          
            $('#btnsubmit').attr('disabled',false);
            $('#btndownload').attr('disabled',false);
            $('#ddlbatch').val("0");
            $('#ddlbatch').focus();
            $('#ddlclass').val("0");
        }
        
        function CreateTimeTable()
        {
            $('#btndownload').attr('disabled',true);
            var batchid=$('#ddlbatch option:selected').text();
            var enter=1;
             var data="{BatchID:'" + batchid + "',semester:'"+$('#ddlsemester option:selected').val()+"',exam:'"+0+"',IsEnter:'"+ enter +"',ClassID:'"+$('#ddlclass option:selected').val()+"'}";
            $.ajax({
                type: "POST",
                data: data,
                url: "Examtimetable.aspx/CreateTimeTable",  
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg)
                 {
                     getExcelFile(0);
                },
                error: function(msg) {
                     jAlert('Error while creating file.', 'Error Message', function(r) {
                         $('#btnsubmit').focus();
                     });
                     document.body.style.cursor = "default";
                     
                }
            });
        }
        function getExcelFile(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            fileName.value = 0;
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");

            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }


        function getIFrameWindow() {
            debugger;
            var ifr = document.getElementById("fileFrame");
//            ifr = "";
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            debugger;
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            debugger;
            var frameWindow = window.frames["fileFrame"];
            var content = "";
            
                content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=TimeTable.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
    </script>

    <input type="hidden" id="hiddenIsEnter" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hidden1" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Examination >> Time Table Report For Examination</span>--%>
    <div class="header" style="padding-left: 0px;color:White;">
        <center><table>
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="../Reports/TimeTableReport.aspx">
                        <input type="radio" value="9"  id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('../Reports/TimeTableReport.aspx','_self');" />&nbsp;&nbsp;CLASS 
                        </a>&nbsp;&nbsp;
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="../Reports/ProfessorLectureDetails.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('../Reports/ProfessorLectureDetails.aspx','_self');" />&nbsp;&nbsp;TEACHER&nbsp;&nbsp;
                        </a>
                </td>
               <td id="Td1" <%--style="display: none;"--%>>
                    <a href="../Document/Examtimetable.aspx">
                        <input type="radio" checked="checked" value="3" id="Radio1" class="inputRadio"
                            name="menu" onclick="window.open('../Document/Examtimetable.aspx','_self');" />&nbsp;&nbsp;EXAM
                        </a>
                </td>
            </tr>
        </table></center>
    </div>
    <div class="form">
        <table style="width: 100%;" class="data-table" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Date&nbsp;&nbsp;
                </td>  
                <td class="Label" colspan="1">
                 <input id="txtdate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
           <%-- </tr>
            <tr>--%>
                <td class="Label" align="right">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="2">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;">
                       <option value="3">First Unit Test</option>
                        <option value="1">First Semester</option>
                        <option value="4">Second Unit Test</option>
                        <option value="2">Second Semester</option>
                        
                        
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Section &nbsp;&nbsp;
                </td>
                <td align="left">
                    <select id="ddlbatch" style="width: 150px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
               <%-- <td class="Label" align="left">
                    <table>
                        <tr>
                            <td id="txtbatchfor" align="left">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>--%>
            <%--<tr>--%>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="3" style="height: 20px">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                <input class="button" id="btnsubmit" value="Get Detail" type="button" onclick="GetcourseDetail();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="CreateTimeTable();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                </td>
            </tr>
        </table>
        <table id="ExamTable" class="data-table" style="width: 90%;" align="center">
            <tr align="center" style="color:Blue;">
                <td style="width: 5%;" >
                    <b>Sr No</b>
                </td>
                <%--<td style="width: 20%;">
                    Batch Code
                </td>--%>
                <td style="width: 20%;" align="left">
                    <b> Subject Code</b>
                </td>
                <td style="width: 20%;" align="left">
                     <b>Subject</b>
                </td>
                <td style="width: 15%;" align="left">
                    <b> Exam Date</b>
                </td>
                <td style="width: 15%;" align="left">
                    <b> Exam Time</b>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
