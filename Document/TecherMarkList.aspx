<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="TecherMarkList.aspx.cs" Inherits="Document_TecherMarkList"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript">
        $(document).ready(function() 
        {
            $('#txtbatchno').bind('keyup', function(e) {
                if ($('#txtbatchno')[0].value.length > 1) {
                    if ($('#txtbatchno')[0].value != "") {
                        fngetBatchCodeOnKeyPress($('#txtbatchno')[0].value);
                    }
                }
            });

            $('#ddlclass').focus();

            $('#ddlclass').bind("change", function() {
            if ($(this).val() != "0") {
                    fngetSubjectCode($('#txtsubjectCode'));
                    fngetDivison($('#txtbatchno')[0].value, $('#ddlclass option:selected')[0].text);
                }
            });
                                                   
        });
        function fngetBatchCodeOnKeyPress(control) 
        {
            if (control != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + control + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $('#txtbatchno').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = $('#txtbatchno')[0].value.split('|');
                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[0]));
                                fngetStandard($('#txtbatchno')[0].value);
                                return false;
                            }
                        });
                    },
                    error: function(msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
        function fngetSubjectCode(txtsubjectCode) 
        {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetSubjectCodewithbatchidsemester",
                data: "{batch:'" + $('#txtbatchno')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'"+$('#ddlclass option:selected').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtsubjectCode').autocomplete({ source: msg.d,
                    select: function(event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $('#txtsubjectCode')[0].value = LTrim(RTrim(loc_array[1]));
                        $('#hiddenSubjectCode')[0].value = LTrim(RTrim(loc_array[0]));
                        return false;
                    }
                });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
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
            //get examid
            var ExamID = "",semester="0";
            if ($('input[name=radiobutton]:checked').val() == "1") {
                 semester = $('#ddlsemester option:selected').val();
                for (var i = 8; i < 18; i++) {
                    var checkbox = $('#Checkbox' + i)[0];
                    if(checkbox!=null){
                        if (checkbox.checked == true) {
                            if (ExamID == "") {
                                ExamID = i;
                            }
                            else {
                                ExamID = ExamID + ","+i;
                            }
                        }
                    }    
                }            
            }
            else{
                for (var i = 1; i < 8; i++) {
                    checkbox = $('#Checkbox' + i)[0];
                    if(checkbox!=null){
                        if (checkbox.checked == true) {
                            if (ExamID == "") {
                                ExamID = i;
                            }
                            else {
                                ExamID = ExamID + ","+i;
                            }
                        }
                    }    
                }
            }
           
            if($('#txtsubjectCode')[0].value==""){
                jAlert('Please enter course code', 'Information Message', function(r) {
                      $('#txtsubjectCode').focus(); 
                });
                return;
            }
            if (ExamID == "") {
                jAlert('Please select exam to update', 'Information Message', function(r) {
                if ($('input[name=radiobutton]:checked').val() == "3") {
                        $('#Checkbox18').focus();
                    }else{
                        $('#Checkbox19').focus();
                    } 
                });
                return;
            }                
            var url,data;
            if($('input[name=radiobutton]:checked').val()=="1"){
                url= "TecherMarkList.aspx/GetStudentDetailsBatchwise";
                data = "{BatchCode:'" + $('#txtbatchno')[0].value + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}";
            }    
            else{
                url= "TecherMarkList.aspx/GetStudentDetailsBatchwiseOnUpdation" ;
                data = "{BatchCode:'" + $('#txtbatchno')[0].value + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',CourseCode:'" + $('#txtsubjectCode')[0].value + "',ExamID:'" + ExamID + "',semester:'" + semester + "'}"
            }    
            $('#btnsubmit').attr('disabled', 'disabled');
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
                                document.body.style.cursor = "default";            
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchno').focus();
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
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].Name;   
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                                
                             case 4:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;    
                            case 5:
                                tds += "<td style='width:2%;' align='center' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;    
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
        function OnRadioClick(radio)
		{
            $('#autocompleteTable').hide();
            $('#txtcolumn')[0].value="1";
            $('#ddldivision').val("0");
            if ($('input[name=radiobutton]:checked').val() == "1") 
			{               
                for (var i = 8; i <= 18; i++) 
				{
                    var checkbox = $('#Checkbox' + i)[0];
                    if(checkbox!=null)
					{
                       checkbox.checked =false;
                    }    
                }            
            }
            else
			{
                for (var i = 1; i < 8; i++) 
				{
                    var checkbox = $('#Checkbox' + i)[0];
                    if(checkbox!=null)
					{
                        checkbox.checked =false;
                    }    
                }
            } 
            $('#Checkbox18').prop('checked',null);
            $('#Checkbox19').prop('checked',null);
            $('#Checkbox18').prop('disabled',null);
            $('#Checkbox19').prop('disabled',null);

            if ($('input[name=radiobutton]:checked').val() == "1") 
			{
                $('#Checkbox18').focus();
            }else
			{
                $('#Checkbox19').focus();
            } 
                            
            if (radio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
            }
            else 
			{
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
            }
				$('#btnsubmit').prop('disabled',null);
				$('#btndownload').attr('disabled', 'disabled');
             
				$('#txtbatchfor')[0].innerHTML="";
				$('#txtbatchno')[0].value="";
				$('#txtsubjectCode')[0].value="";
            if ($('input[name=radiobutton]:checked').val() == "1") {
                $('#rbtprimary').attr('checked', 'checked');
                $('#rbtsecondary').prop('checked', null);
                $('#trprimaryexam').show(); 
                $('#trsecondaryexam').hide();
            }
            else
			{
                $('#rbtsecondary').attr('checked', 'checked');
                $('#rbtprimary').prop('checked', null);
                $('#trprimaryexam').hide(); 
                $('#trsecondaryexam').show();
            }
            $('#txtsubjectCode').focus();        
        }
        //CHECK ALL CHECKBOXES    
        function funcheckall(control)
        {
            //$('#trcolumn').hide();
            if ($('input[name=radiobutton]:checked').val() == "1") {
               for (var i = 8; i < 18; i++) {
                   var checkbox = $('#Checkbox' + i)[0];
                   if(checkbox!=null)
                      if(control.checked==true)
                        checkbox.checked=true; 
                      else
                        checkbox.checked=false;    
                }
             }
             else{
               for (var i = 1; i < 8; i++) {
                   var checkbox = $('#Checkbox' + i)[0];
                   if(checkbox!=null)
                      if(control.checked==true)
                        checkbox.checked=true; 
                      else
                        checkbox.checked=false;    
                }             
             }   
        }
        
        function fnCreateMarksheet()
        { 
             document.body.style.cursor = "wait";
            //get examid
            var ExamID = "",semester="0";
            semester = $('#ddlsemester option:selected').val();
            if ($('input[name=radiobutton]:checked').val() == "1") {
                
                for (var i = 8; i < 18; i++) 
                {
                    var checkbox = $('#Checkbox' + i)[0];
                    if(checkbox!=null){
                        if (checkbox.checked == true) {
                            if (ExamID == "") {
                                ExamID = i;
                            }
                            else {
                                ExamID = ExamID + ","+i;
                            }
                        }
                    }    
                }            
            }
            else
            {
                for (var i = 1; i < 8; i++) {
                    var checkbox = $('#Checkbox' + i)[0];
                    if(checkbox!=null){
                        if (checkbox.checked == true) {
                            if (ExamID == "") {
                                ExamID = i;
                            }
                            else {
                                ExamID = ExamID + ","+i;
                            }
                        }
                    }    
                }
            }  
            if (ExamID == "") {
                jAlert('Please select exam to update', 'Information Message', function(r) {
                    $('#Checkbox5').focus();
                });
                return;
            }                     
           // $('#btndownload').attr('disabled', 'disabled');
            
            $.ajax({
                type: "POST",
                url: "TecherMarkList.aspx/CreateMarksheet",
                data: "{CourseCode:'" + $('#hiddenSubjectCode')[0].value + "',Title:'" + $('#txtsubjectCode')[0].value + "',ExamID:'" + ExamID + "',semester:'" + semester + "',AddUpdate:" + $('input[name=radiobutton]:checked').val() + ",column:" + $('#txtcolumn')[0].value + ",ClassID:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    //getExcelFile(0);
                     document.body.style.cursor = "default";
                     if(msg!=null){
                        if(msg.d!=null && msg.d!=""){
                            if(msg.d =="Success"){
                                jAlert('File Created.', 'Information Message', function(r) {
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=teachermarklist.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }   
        
        function fnClearsubjectocde(){
            $('#txtsubjectCode')[0].value="";
            //$('#hiddenSubjectCode')[0].value="";            
            fngetSubjectCode($('#txtsubjectCode'));
            
            if($('#txtbatchno')[0].value!="")
               $('#ddlclass').focus();
            else
                $('#txtbatchno').focus();  
        }                     
    </script>

    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Documents >> Teacher Marklidt</span>
    <div class="header" style="background-color:#060613;color:FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table id="table2" style="width: 100%;">
   
            <tr>
                <td class="Label" align="right">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select class="inputText" id="ddlsemester" style="width: 130px;" onchange="fnClearsubjectocde();">
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                        <option value="3">First Unit Test</option>
                        <option value="4">Second Unit Test</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Section Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                      style="width: 130px;"  />
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 130px;">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 120px;">
                    <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Subject&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtsubjectCode" onfocus="DoFocus(this);" style="width: 130px;" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr id="trprimaryexam">
                <td colspan="4">
                    <table class="data-table" style="width: 100%;">
                        <tr>
                            <td style="background: silver; color: Navy;" align="right">
                                SELECT EXAM TO ENTRY OF MARKS
                            </td>
                            <td align="left" style="background: silver; color: Navy;">
                                <input type="checkbox" id="Checkbox18" onclick="funcheckall(this);" />
                            </td>
                            <td colspan="2" style="background: silver; color: Navy;">
                                ALL EXAMS
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right" style="width: 45%;">
                                Day To Day Observation
                            </td>
                            <td align="left" style="width: 5px;">
                                <input type="checkbox" id="Checkbox8" />
                            </td>
                            <td class="Label" align="right" style="width: 25%;">
                                Oral Work
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox9" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Practical Experiance
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox10" />
                            </td>
                            <td class="Label" align="right">
                                Activity
                            </td>
                            <td colspan="3">
                                <input type="checkbox" id="Checkbox11" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Projects
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox12" />
                            </td>
                            <td class="Label" align="right">
                                Test/Open Book
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox13" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Home/Class Work
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox14" />
                            </td>
                            <td class="Label" align="right">
                                Others
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox15" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Theory
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox16" />
                            </td>
                            <td class="Label" align="right">
                                Oral Practical
                            </td>
                            <td colspan="3" align="left">
                                <input type="checkbox" id="Checkbox17" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="trsecondaryexam" style="display: none;">
                <td colspan="4" align="center">
                    <table class="data-table" style="width: 100%;">
                        <tr>
                            <td style="background: silver; color: Navy;" align="right">
                                SELECT EXAM TO ENTRY OF MARKS
                            </td>
                            <td align="left" style="background: silver; color: Navy;">
                                <input type="checkbox" id="Checkbox19" onclick="funcheckall(this);" />
                            </td>
                            <td colspan="2" style="background: silver; color: Navy;">
                                ALL EXAMS
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right" style="width: 45%;">
                                Day To Day Observation
                            </td>
                            <td align="left" style="width: 5px;">
                                <input type="checkbox" id="Checkbox1" />
                            </td>
                            <td class="Label" align="right" style="width: 25%;">
                                Self Study
                            </td>
                            <td align="left">
                                <input type="checkbox" id="Checkbox2"  />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Unit Test
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox3" />
                            </td>
                            <td class="Label" align="right">
                                Projects
                            </td>
                            <td colspan="3" align="left">
                                <input type="checkbox" id="Checkbox4"  />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Practical
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox5" />
                            </td>
                            <td class="Label" align="right">
                                Written
                            </td>
                            <td align="left">
                                <input type="checkbox" id="Checkbox6" align="left" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="right">
                                Oral
                            </td>
                            <td colspan="3" align="left">
                                <input type="checkbox" id="Checkbox7" align="left" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="trcolumn" style="display: none;">
                <td class="Label" align="right">
                    No of Columns in Report
                </td>
                <td align="left" colspan="2">
                    <input id="txtcolumn" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="1" maxlength="1" />
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Generate" type="button" onclick="fngetdataforEntry();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnCreateMarksheet();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr align="center">
                <td style="width: 5%;">
                    Sr No
                </td>
                <%-- <td style="width: 10%;">
                    Batch Code
                </td>--%>
                <td style="width: 5%;">
                    RNO
                </td>
                <td style="width: 20%;">
                    Name
                </td>
                <td style="width: 5%;">
                    GR No
                </td>
                <td style="width: 5%;">
                    Class
                </td>
                <td style="width: 2%;">
                    Division
                </td>
                <td style="width: 15%;">
                    Contact
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
