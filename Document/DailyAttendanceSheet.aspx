<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="DailyAttendanceSheet.aspx.cs" Inherits="Reports_StudentList" Title="SHRI G P M DEGREE COLLEGE" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript">
        $(document).ready(function() {
//        $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
//        $("#txtdate")[0].value = fngetDate();
            $('#txtbatchcode').bind('keyup', function(e) {
                if($('#txtbatchcode')[0].value!=""){
                   if($('#txtbatchcode')[0].value.length  >=1 ){
                        fngetBatchCode($('#txtbatchcode'));
                    }    
                }
                
            });
            $('#txtbatchcode').focus();                                          
        });
        function OnChangecheckbox(checkbox){
            if(checkbox.value == "3") {
                $('#rbtdegree').attr('checked', 'checked');
                $('#rbtjunior').prop('checked', null);
                $('#trdegreeexam').show(); $('#trjuniorexam').hide();
               
            }
            else{
                $('#rbtjunior').attr('checked', 'checked');
                $('#rbtdegree').prop('checked', null);
                $('#trdegreeexam').hide(); $('#trjuniorexam').show();
                
            }
            $('#txtbatchcode').focus();  
        }
        
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                data: "{BatchCode:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                                $('#txtdivision')[0].innerHTML = LTrim(RTrim(loc_array[3]));
                                $('#hiddenBatchId')[0].value = LTrim(RTrim(loc_array[7]));
                               $('#btnsubmit').focus();
                             }
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                        //$('#trstd').hide();
                    });
                    return;
                }
            });
        } 
              
        //on batchcode enter
        function fngetdataforEntry() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            document.body.style.cursor = "wait";
            var loc_array =$('#txtbatchcode')[0].value.split('|');
            $('#txtbatchcode')[0].value = loc_array[0];
            if(loc_array.length > 1)
                $('#hiddenBatchId')[0].value= loc_array[7];
                
            var url,data;
                url= "DailyAttendanceSheet.aspx/GetStudentDetailsBatchwise";
                data= "{BatchCode:'" + $('#hiddenBatchId')[0].value + "'}";
  
            //$('#btnsubmit').attr('disabled', 'disabled');
            $.ajax({
                type: "POST",
                url: url,
                data: data,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable',msg);   
                                $('#btndownload').prop('disabled', null); 
                                $('#btndownload').focus()            
                                document.body.style.cursor = "default";            
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchcode').focus();
                                    document.body.style.cursor = "default";
                                });
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    document.body.style.cursor = "default";
                    $('#btnsubmit').prop('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#txtbatchcode').focus();    
                }
            });
        }   
        
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function() {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                 
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;   
                                tds += "</td>";
                                break;
//                            case 3:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].GRNumber;
//                                tds += "</td>";
//                                break;
//                             case 4:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].;
//                                tds += "</td>";
//                                break;   
//                             case 5:
//                                tds += "<td style='width:5%;' >";
//                                tds += msg.d[z].Class;
//                                tds += "</td>";
//                                break;    
//                            case 6:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Division;
//                                tds += "</td>";
//                                break;
//                            case 7:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].SelfMobile;
//                                tds += "</td>";
//                                break;    
                        }
                    }
                tds += '</tr>';
              
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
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
            } 
            catch (e) {
                alert(e);
            }
        } 
//        function OnRadioClick(radio){
//            $('#autocompleteTable').hide();
            
//            if($('input[name=degreejunior]:checked').val()=="3"){               
//                for (var i = 1; i < 5; i++) {
//                    var checkbox = $('#Checkbox' + i)[0];
//                    if(checkbox!=null){
//                       checkbox.checked =false;
//                    }    
//                }            
//            }
//            else{
//                for (var i = 5; i < 10; i++) {
//                    var checkbox = $('#Checkbox' + i)[0];
//                    if(checkbox!=null){
//                        checkbox.checked =false;
//                    }    
//                }
//            }    
//            if($('input[name=degreejunior]:checked').val()=="3"){
//                $('#Checkbox10').focus();
//            }else{
//                $('#Checkbox11').focus();
//            } 
                            
//            if (radio.value == "2") {
//                $('#rbtexisting').attr('checked', 'checked');
//                $('#rbtnew').prop('checked', null);
//                //$('#btnsubmit')[0].value = "Update";
//            }
//            else {
//                //$('#btnsubmit')[0].value = "Generate";
//                $('#rbtnew').attr('checked', 'checked');
//                $('#rbtexisting').prop('checked', null);
//            }
//             $('#btnsubmit').prop('disabled',null);
//             $('#btndownload').attr('disabled', 'disabled');
//             
//            $('#txtbatchfor')[0].innerHTML="";
//            //$('#tdcoursetitle')[0].innerHTML="";
//            $('#txtbatchcode')[0].value="";
//            //$('#txtcoursecode')[0].value="";
//            $('#txtbatchcode').focus();        
//        }


        
        function fnCreateMarksheet(){ 
            //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
             document.body.style.cursor = "wait";
                   
           // $('#btndownload').attr('disabled', 'disabled');
            
            $.ajax({
                type: "POST",
                url: "DailyAttendanceSheet.aspx/CreateMarksheet",  
               
                data: "{BatchCode:'"+$('#txtbatchcode')[0].value+"'}", 
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    //getExcelFile(0);
                     document.body.style.cursor = "default";
                     if(msg!=null){
                        if(msg.d!=null && msg.d!=""){
                            if(msg.d =="Success"){
                                jAlert('Student List Created.', 'Information Message', function(r) {
                                    getExcelFile(0);
                                    // $('#btndownload').prop('disabled', null);
                                     $('#btnclear').focus();
                                 });
                            }
                            else{
                                jAlert('Error while creating file.', 'Information Message', function(r) {
                                     $('#btndownload').prop('disabled', null);
                                     $('#btndownload').focus();
                                 });
                            }
                        }
                     }
                     //window.open('../reports/ReportViewer.aspx?FileName=DailyCollectionRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function(msg) {
                     jAlert('Error while creating file.', 'Error Message', function(r) {
                         $('#btnsubmit').focus();
                     });
                     document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
            
        }
        
        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0;//encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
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
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=studentlist.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        } 
        function ClearForm() {
            $('#txtbatchcode')[0].value = "";
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#btnsubmit').prop('disabled',null);
            deleteRow('autocompleteTable');
            $('#txtbatchcode').focus();
        }                 
    </script>

    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>DOCUMENT</a></li>
            <li><a href="#" style="z-index: 8;">DAILY ATTENDANCE SHEET</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td align="center" colspan="4" valign="middle">
                    <input name="degreejunior" type="checkbox" id="rbtdegree" checked="checked" value="3"
                        onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;DEGREE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                            type="checkbox" name="degreejunior" id="rbtjunior" value="4" onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;JUNIOR
                </td>
            </tr>
            <%-- <tr>
                <td colspan="4" align="center">
                    <input name="examtype" type="radio" id="rbtAll" checked="checked" value="1" />ALL
                    STUDENTS
                    <input name="examtype" type="radio" id="rbtReExam" value="2" />RE-EXAM STUDENTS
                    <input name="examtype" type="radio" id="rbtAtkt" value="3" />ATKT-EXAM STUDENTS
                </td>
            </tr>--%>
            <tr>
                <td class="Label" align="right" style="width: 30%;" colspan="1">
                    Batch Code&nbsp;&nbsp;
                </td>
                <td style="width: 20%;">
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td colspan="3">
                    <table>
                        <tr>
                            <td class="Label" id="txtbatchfor" align="left" style="width: 15%;">
                            </td>
                            <td class="Label" id="txtdivision" align="left" style="width: 15%;">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <%--<tr>
                <td class="Label" align="right" style="width: 30%;">
                    SUBJECT&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtSubject" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td>
                    EXAM&nbsp;
                </td>
                <td>
                    <input id="txtExam" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>--%>
            <%--  <tr>
                <td class="Label" align="right" style="width: 30%;">
                    SUPERVISOR'S NAME&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtSuperName" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td>
                    DATE&nbsp;
                </td>
                <td>
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>--%>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Generate" type="button" onclick="fngetdataforEntry();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnCreateMarksheet();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='Reportmenu.aspx'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr align="center">
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 5%;">
                    RNO
                </td>
                <td style="width: 20%;">
                    Name
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
