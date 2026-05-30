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
        $(document).ready(function() {
            $('#wait').hide();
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






//            $('#ddlclass').bind('change', function () {
//                debugger;
//                if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
//                    debugger;
//                    //                    $("option[value='5']").remove();
//                    //                    $("option[value='6']").remove();
//                    $("option[value='2']").remove();
//                    $("option[value='4']").remove();
//                    $("#ddlsemester").append('<option value="4">First Preliminary</option>');
//                    $("#ddlsemester").append('<option value="2">Second Preliminary</option>');


//                }
//                else {
//                    $("option[value='4']").remove();
//                    $("option[value='2']").remove();
//                    $("#ddlsemester").append('<option value="4">Second UNIT TEST</option>');
//                    $("#ddlsemester").append('<option value="2">Second TERM</option>');


//                }
//            });


            $('#ddlclass').bind('change', function () {
                debugger;
                if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
                    debugger;
                    //                        $("option[value='2']").remove();
                    //                        $("option[value='4']").remove();

                    $("#ddlsemester option[value='2']").remove();
                    $("#ddlsemester option[value='4']").remove();

                    $("#ddlsemester").append('<option value="4">FIRST PRELIMINARY</option>');
                    $("#ddlsemester").append('<option value="2">SECOND PRELIMINARY</option>');


                }
                else {
                    $("#ddlsemester option[value='2']").remove();
                    $("#ddlsemester option[value='4']").remove();

                    $("#ddlsemester").append('<option value="4">SECOND UNIT TEST</option>');
                    $("#ddlsemester").append('<option value="2">SECOND TERM</option>');
                }


            });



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
       
        function GetcourseDetail() {
           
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
            $('#wait').show();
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
                                addTableRow('#ExamTable', msg);
                                $('#wait').hide();                                
                                $('#btndownload').prop('disabled', null);
                            } 
                            else 
                            {
                                jAlert('Record not found.', 'Information Message', function(r) 
                                {
                                    $('#ddlbatch').focus();
                                    $('#wait').hide();
                                   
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
                    $('#wait').hide();
                    });
                }
            });
        }  

    function addTableRow(jQtable, msg) 
        {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for(var z=0;z< msg.d.length;z++)
            {   
				var count = table.rows.length;
				jQtable.each(function()
				{
					var $table = $(this);        
					var n = $('tr:last td', this).length + 1;
					var tds;
					if (((count) % 2) === 0)
						tds = "<tr class='odd'>";
					else
						tds = "<tr class='even'>";                 
					for (var i = 0; i < n; i++) 
					{
						switch (i) 
						{
							case 0:
								tds += "<td style='width:5%;'align='center' >";
								tds += count;
								tds += "</td>";
								break;
//							case 1:
//								tds += "<td style='width:20%;'align='center' >";
//								tds += msg.d[z].BatchCode;
//								tds += "</td>";
//								break;    
							//case 1:
							//	tds += "<td style='width:20%;'align='left' >";
							//	tds += msg.d[z].SubjectCode;
							//	tds += "</td>";
							    //	break;
						    case 1:
						        tds += "<td style='width:20%;'align='left' >";
						        tds += msg.d[z].Title;
						        tds += "</td>";
						        break;
							case 2:
								tds += "<td style='width:20%;'align='left' >";
								tds += msg.d[z].Date;
								tds += "</td>";
								break;
							case 3:
								tds += "<td style='width:15%;'align='left' >";
								tds += msg.d[z].Time;
								tds+="</td>";
								  
								break;
							case 4:
								tds += "<td style='width:15%;'align='left' >";
								tds += msg.d[z].Blood_Gr;
								tds+="</td>";
								  
								break;
						}
					}
							tds += '</tr>';              
							if ($('tbody', this).length > 0) 
							{
								$('tbody', this).append(tds);
							}
							else 
							{
								$(this).append(tds);
							}
				});
			}
        }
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
        
        function CreateTimeTable() {
            $('#wait').show();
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
                     $('#wait').hide();
                },
                error: function(msg) {
                     jAlert('Error while creating file.', 'Error Message', function(r) {
                         $('#btnsubmit').focus();
                         $('#wait').hide();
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
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
   EXAMINATION >> TIME TABLE REPORT FOR EXAM</span>
    <div class="header" style=" display:none; padding-left: 38%;">
        <table style="font-size: 16px;">
            <tr>
            
               <td id="Td1" <%--style="display: none;"--%>>
                    <a href="../Document/Examtimetable.aspx">
                        <input type="radio" checked="checked" value="3" id="Radio1" class="inputRadio"
                            name="menu" onclick="window.open('../Document/Examtimetable.aspx','_self');" />&nbsp;&nbsp;EXAM
                        </a>
                </td>
            </tr>
        </table>
    </div>
    <div class="form">
        <table style="width: 100%;" class="data-table" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 15%;">
                    Date&nbsp;&nbsp;
                </td>  
                <td class="Label" style="width: 15%;">
                 <input id="txtdate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
           
                                <td class="Label" align="right"style="width: 7%;">
                    Section &nbsp;&nbsp;
                </td>
                <td align="left"style="width: 15%;">
                    <select id="ddlbatch" style="width: 150px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>




            </tr>
            <tr>

             
           
                <td class="Label" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 7%;">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>


                <td class="Label" align="right"style="width: 7%;">
                    Semester&nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;">
                       <option value="3">First Unit Test</option>
                        <option value="1">First Term</option>
                      <%--  <option value="4">Second Unit Test</option>
                        <option value="2">Second Term</option>--%>
                        
                        
                    </select>
                </td>

            </tr>
            <tr>
                <td colspan="4" style="height: 20px">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="GetcourseDetail();" />
                    <input class="button" id="btndownload" value="Display" type="button" onclick="CreateTimeTable();" disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input id="btnexit" type="button" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="ExamTable" class="data-table" style="width: 80%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="center">
            <tr align="center">
                <td style="width: 5%;" >
                    <b>Sr No</b>
                </td>
                <%--<td style="width: 20%;">
                    Batch Code
                </td>--%>
                <%--<td style="width: 20%;" align="left">
                    <b> Subject Code</b>
                </td>--%>
                <td style="width: 20%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="left">
                     <b>Subject</b>
                </td>
                <td style="width: 15%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="left">
                    <b> Exam Date</b>
                </td>
                <td style="width: 15%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="left">
                    <b> Exam Time</b>
                </td>
                <td style="width: 15%;font-weight:bold; font-family: Book Antiqua; color: Blue;" align="left">
                    <b> Block Number</b>
                </td>
            </tr>
        </table>
    </div>
       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>
