<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="LeavingRequestForm.aspx.cs" Inherits="Document_LeavingRequestForm"
     %>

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
    <script type="text/javascript" language="javascript">
        $(document).ready(function() {
            $('#wait').hide();
             BindAcadmicYear();      
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            
          $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            fngetbatchcode("1");
            $('#txtstudent').bind('keyup', function(e) {
                if($('#txtstudent')[0].value!="" && $('#txtstudent')[0].value.toLowerCase()!="yyy"){
                   if($('#ddlbatch option:selected').val() !="0"){
                       if($('#txtstudent')[0].value.length  >=1 ){
                            fngetStudentCode($('#txtstudent'));
                       }
                   }    
                }
            });
            $('#txtstudent').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase()!="yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }   
                }
            });
            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function() 
		    {
			    deleteRow('autocompleteTable'); 
			    if ($(this).val() != "0") 
			    { 
				    fngetStandard($('#ddlbatch option:selected').text());
			    }
		    });
        });
         function fngetStudentCodeOnEnter(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'"+$(control)[0].value+"',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   if(msg!=null)
                        if(msg.d!="" && msg.d!=null){
                            if(msg.d.length>0){
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML=msg.d[0].Name+' '+msg.d[0].FatherName+' '+msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;                            
                                $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                $('#txtbatchfor')[0].innerHTML =msg.d[0].BatchFor;
//                                fnGetClass(msg.d[0].Class);
//                                $('#txtdivision')[0].value=msg.d[0].Division;
                                
                            }
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
         }
         function fngetStudentCode(control) {
             debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByBatched",
                data: "{surname:'"+$(control)[0].value+"',Batch:'"+$('#hiddenBatchID')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML=LTrim(RTrim(loc_array[2]))+' '+LTrim(RTrim(loc_array[3]))+' '+LTrim(RTrim(loc_array[1]));
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));                            
                            $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));
//                            fnGetClass(LTrim(RTrim(loc_array[7])));
//                            $('#txtdivision')[0].value=LTrim(RTrim(loc_array[8]));
//                            fngetSubjectCode($('#txtsubjectCode'));
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }        
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnkeyupwithyear",
                data: "{BatchCode:'"+$(control)[0].value+"',year:'"+$('#ddlyear option:selected').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                                $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
                               // fnGetClass(0);
                               $('#ddlclass').focus();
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

        function fnGreesheet() {
            debugger;
            $('#wait').show();
            if ($('#IsType option:selected').val() == "2") {
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please enter batch code', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                        $('#btnsubmit').prop('disabled', null);
                    });
                    return;
                }

                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select class', 'Information Message', function (r) {

                        $('#ddlclass').focus();
                        $('#btnsubmit').prop('disabled', null);
                    });
                    return;
                }
                //call ajax methode tom update
                $('#autocompleteTable').show();
                //delete row from table
                // $('#d')[0].value=0;
                deleteRow('autocompleteTable');
            }
            else if ($('#IsType option:selected').val() == "1") {
                fndownload("0");
                return false;
            }

            else if ($('#IsType option:selected').val() == "0") {
                jAlert('Please select Type', 'Information Message', function (r) {

                   // $('#IsType').focus();
                });
                return;
            }

            $.ajax({
                type: "POST",
                url: "LeavingRequestForm.aspx/GetstudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'"+$('#ddlclass option:selected').val()+"',Division:'"+ $('#ddldivision option:selected').text() +"',student:'"+ $('#txtstudent')[0].value+"',year:'"+$('#ddlyear option:selected').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if(msg!=null){
                        if(msg.d!=null){
                            if(msg.d.length>0){
                                addTableRow('#autocompleteTable',msg);
                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                $('#wait').hide();
                              jAlert('Record not found.', 'Information Message', function(r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                              
                              });return; 
                            }
                        }
                    else {
                        $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function(r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');

                            });return; 
                        }
                    }
                    else{
                       jAlert('Record not found.', 'Information Message', function(r)
                       {
                            //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#wait').hide();
                       });return; 
                    }
                },
                error:function(msg) {
                    $('#wait').hide();
                     jAlert('Error while generating result.', 'Error generation','Error Message', function(r) 
                     {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');
                      
                    });
                    return;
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
                 
                    for (var i = 0; i < n+1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                          case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BalanceFee;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                               tds += "<a href='#' onclick='fndownload("+msg.d[z].StudentCode+");' class='table-edits' title='Download File'></a>"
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
     
        function ClearForm() {
           
            $('#btndownload').attr('disabled', 'disabled');
           fngetbatchcode("1");
            deleteRow('autocompleteTable');
         $('#ddlbatch').val("0");
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");   
             
            $('#ddldivision').get(0).options.length=0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#ddlbatch').focus();
           
        }
        function fndownload(studentcode){ 
            //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
           // getExcelFile(0);
            $.ajax({
                type: "POST",
                url: "LeavingRequestForm.aspx/CreateBonafiedRequestForm",
                data: "{studentcode:'" + studentcode + "',year:'" + $('#ddlyear option:selected').val() + "',IsType:" + $('#IsType option:selected').val() + "}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != "") {
                            if (msg.d == "Success") {
                             if ($('#IsType option:selected').val() == "2") {
                                jAlert('  File Created.', 'Information Message', function (r) {
                                    //                                    window.open("LeavingRequestCrystalReport.aspx");
                                    
                                        window.open('../reports/ReportViewer.aspx?FileName=LeavingRequest.html', null, 'status:no;dialogWidth:720px;dialogHeight:840px;dialogHide:true;help:no;scroll:yes');
                                        //fnGreesheet();
                                    });
                                    }
                                   else if ($('#IsType option:selected').val() == "1") {
                                       jAlert('  File Created.', 'Information Message', function (r) {
                                    //                                    window.open("LeavingRequestCrystalReport.aspx");
                                    
                                        window.open('../reports/ReportViewer.aspx?FileName=Blank_LeavingRequest.html', null, 'status:no;dialogWidth:720px;dialogHeight:840px;dialogHide:true;help:no;scroll:yes');
                                    });
                                    
                                    }
                                
                                //                                getExcelFile(0);
                               
                            }
                            else {
                                jAlert('Error Occured', 'Information Message', function (r) {
                                });
                            }
                        }
                        else {
                            jAlert('Error Occured', 'Information Message', function (r) {
                            });
                        }
                    }
                    else {
                        jAlert('Error Occured', 'Information Message', function (r) {
                        });
                    }
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=LeavingRequestForm.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
    
        function OnChangecheckbox(checkbox){
            if(checkbox.value == "3") {
                $('#rbtprimary').attr('checked', 'checked');
                $('#rbtsecondary').prop('checked', null);
                fngetBatchCode($('#ddlbatch'),"3,4,5,6",$('#ddlyear option:selected').val());
            }
            else{
                $('#rbtsecondary').attr('checked', 'checked');
                $('#rbtprimary').prop('checked', null);

                fngetBatchCode($('#ddlbatch'),"7,8,9,10,11,12",$('#ddlyear option:selected').val());
            }
            $('#ddlclass').focus();
        }
        //bind year
        function BindAcadmicYear(){
            $.ajax({
                type: "POST",
               url: "../MasterPage/Default.aspx/GetAcadmicYear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#ddlyear').get(0).options.length = 0;
                                 $('#ddlyear').get(0).options[0] = new Option("Select", "-1");
                                 $.each(msg.d, function(index, item) {
                                     $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                                 });
                                 $('#ddlyear').bind("change", function() {
                                     //$('#txtbatchno')[0].value="";
                                     $('#txtstudent')[0].value="";
                                     $('#autocompleteTable').hide();
                                     deleteRow('autocompleteTable');
                                
                                     $('#ddlbatch').focus();
                                     //$('input[name=radiobutton]:checked').val()
//                                     if($('input[name=degreejunior]:checked').val() == "3") {
//                                        $('#rbtprimary').attr('checked', 'checked');
//                                        $('#rbtsecondary').prop('checked', null);
//                                        fngetBatchCode($('#txtbatchno'),"3,4,5,6",$('#ddlyear option:selected').val());
//                                    }
//                                    else{
//                                        $('#rbtsecondary').attr('checked', 'checked');
//                                        $('#rbtprimary').prop('checked', null);

//                                        fngetBatchCode($('#txtbatchno'),"7,8,9,10,11,12",$('#ddlyear option:selected').val());
//                                    }
                                 })
                                 
                                 for(var i=0;i<msg.d.length;i++){
                                    if(msg.d[i].Isselected){
                                        $('#ddlyear').val(msg.d[i].ID);
                                          
                                    }    
                                 }
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    document.body.style.cursor = "default";
                }
            });                                    
        }        
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
  Documents >> Leaving Request Form</span>
   <div class="header" style="padding-left: 38%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="LeavingRequestForm.aspx">
                        <input type="radio" checked="checked" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('LeavingRequestForm.aspx','_self');" />&nbsp;&nbsp;Leaving Request Form
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="LeavingCertificate.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('LeavingCertificate.aspx','_self');" />&nbsp;&nbsp;Leaving Certificate
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g45">
                <a href="LcReport.aspx">
                <input type="radio" value="10" id="rbtlcreport" class="inputRadio" name="menu" onclick="window.open('LcReport.aspx','_self');" />&nbsp;&nbsp;LC Report
                </a>
                </td>
            </tr>
        </table>
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td class="Label" align="right">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="3">
                </td>
            </tr>
            <%-- <tr>
                <td align="justify" colspan="4" valign="middle" style="padding-left: 300px;">
                    <input name="degreejunior" type="checkbox" id="rbtprimary" checked="checked" value="3"
                        onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;PRIMARY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                            type="checkbox" name="degreejunior" id="rbtsecondary" value="4" onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;SECONDARY
                </td>
            </tr>--%>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlyear" class="form-control input-sm" style="width: 140px;">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Section &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" style="width:140px" onblur="DoBlur(this);" class="form-control input-sm" value="YYY" />
                </td>
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" style="height: 10px; text-align:right;">
                Is Blank
                </td>
                <td >
                <select  style="width: 140px;" class="form-control input-sm" id="IsType">
                <option value="0">Select</option>
                <option value="1">Yes</option>
                <option value="2">No</option>
                </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <%-- <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />--%>
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fndownload();" />--%>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%;">
            <tr>
                <td class="Label" style="text-align:center;color:#2A11CB ;">
                    Sr No
                </td>
                
                <td class="Label" style="width: 122px;text-align:center;color:#2A11CB ;">
                   Student Code
                </td>
                <td class="Label" align="center" style="width: 122px;text-align:center;color:#2A11CB ;">
                   Student Name
                </td>
                <td class="Label" style="text-align:center;color:#2A11CB ;">
                    Roll No
                </td>
                <td class="Label" align="center" style="text-align:center;color:#2A11CB ;">
                    Standard
                </td>
                <td class="Label" align="center" style="text-align:center;color:#2A11CB ;">
                    Balance Fee
                </td>
                <td class="Label" style="text-align:center;color:#2A11CB ;">
                Download
                </td>
            </tr>
        </table>
    </div>
       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
