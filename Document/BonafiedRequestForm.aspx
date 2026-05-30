<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BonafiedRequestForm.aspx.cs" Inherits="Document_BonafiedRequestForm"  %>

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
            $('#ddlbatch').focus();
            fngetbatchcode("1");           
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function() 
		    {
			    deleteRow('autocompleteTable'); 
			    if ($(this).val() != "0") 
			    { 
				    fngetStandard($('#ddlbatch option:selected').text());
			    }
		    });
             $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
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
                url: "BonafiedRequestForm.aspx/GetstudentCodeByBatch",
                data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#ddlbatch option:selected').text() + "',std:'" + $('#ddlclass option:selected').text() + "'}",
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

        function fnGreesheet() {
            
            debugger;
            if ($('#IsType option:selected').val() == "2") {
                //if ($('#ddlbatch option:selected').val() == "0") {
                //    jAlert('Please enter batch code', 'Information Message', function (r) {

                //        $('#ddlbatch').focus();
                //        $('#btnsubmit').prop('disabled', null);
                //    });
                //    return;
                //}
                if ($('#IsType option:selected').val() == "0") {
                    jAlert('Please Select Bonafide Type', 'Information Message', function (r) {
                        $('#IsType').focus();
                        $('#btnsubmit').prop('disabled', null);
                    });
                    return;
                }
                //if ($('#ddlclass option:selected').val() == "0") {
                //    jAlert('Please select class', 'Information Message', function (r) {

                //        $('#ddlclass').focus();
                //        $('#btnsubmit').prop('disabled', null);
                //    });
                //    return;
                //}
            }
            if ($('#IsType option:selected').val() == "0") {
                jAlert('Please Select Bonafide Type', 'Information Message', function (r) {
                    $('#IsType').focus();
                    $('#btnsubmit').prop('disabled', null);
                });
                return;
            }
            else if ($('#IsType option:selected').val() == "1") {
                fndownload("0")
                return false;
            }
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "BonafiedRequestForm.aspx/GetstudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "', IsType:" + $('#IsType option:selected').val() + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                $('#wait').hide();
                                jAlert('Record is not there..', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');

                                }); return;
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record is not there..', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                            
                            }); return;
                        }
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record is not there..', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                         
                        }); return;
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');
                    
                    });
                    return;
                }
            });   
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
        debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function() {
            debugger;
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
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
//                            case 2:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].StudentCode;
//                                tds += "</td>";
//                                break;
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
//                            case 5:
//                                tds += "<td style='width:5%;'align='right' >";
//                                tds += msg.d[z].BalanceFee+".00";
//                                tds += "</td>";
//                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                               tds += "<a href='#' onclick='fndownload("+msg.d[z].StudentCode+","+count+");' class='table-edits' title='Download File'></a>"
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
            $('#IsType').val("0");
            $('#btndownload').attr('disabled', 'disabled');
            $('#ddldivision').val("0");
            fngetbatchcode("1");
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddlbooktype').val("1");
            deleteRow('autocompleteTable');
            $('#txtname')[0].innerHTML = "";
            $('#txtstudent')[0].value = "YYY";
            $('#ddlbatch').focus();
            
        }
        function fndownload(studentcode, count) {
            debugger;
            $.ajax({
                type: "POST",
                url: "BonafiedRequestForm.aspx/CreateBonafiedRequestForm",
                data: "{studentcode:'" + studentcode + "',type:'" + $('#ddlbooktype option:selected').val() + "', IsType:" + $('#IsType option:selected').val() + ",count:'" + count + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null && msg.d != "") {
                        if (msg.d == "Success") {
                            jAlert('  File Created.', 'Information Message', function (r) {
                                //                            window.open("BonafideCrystalReportViewer.aspx");
                                if ($('#IsType option:selected').val() == "2") {
                                    window.open('../reports/ReportViewer.aspx?FileName=BonafiedRequest.html', null, 'status:no;dialogWidth:720px;dialogHeight:840px;dialogHide:true;help:no;scroll:yes');
                                    $('#wait').hide();
                               }
                                else if ($('#IsType option:selected').val() == "1") {
                                    window.open('../reports/ReportViewer.aspx?FileName=Balnk_BonafiedRequest.html', null, 'status:no;dialogWidth:720px;dialogHeight:840px;dialogHide:true;help:no;scroll:yes');
                                    $('#wait').hide();
                                }
                                //                                window.open('../reports/ReportViewer.aspx?FileName=BonafiedRequest.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                            });
                        }
                        else {
                            jAlert('Error while creating file.', 'Information Message', function (r) {

                            });
                        }
                    }
                },
                error: function () {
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
            //var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=BonafiedRequestForm.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

        function fnGetClass(selectedval) {
                $.ajax({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetClasswithBatchCode",
                    data: "{BatchCode:'" +$('#ddlbatch option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        if (msg.d.length > 0) {
                            $('#ddlclass').get(0).options.length=0
                            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                            $('#hiddenBatchID')[0].value=msg.d[0].BatchID;
                            $.each(msg.d, function(index, item) {
                                $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
                            });
                            $('#ddlclass').bind("change",function(){
                               
                                $('#txtdivision').focus();
                            });
                            $('#ddlclass').val(selectedval);
                            $('#ddlclass').focus();
                        }
                        else {
                            jAlert('Please create class master', 'Information Message', function(r) {
                                $('#ddlclass').focus();
                            });
                        }
                    },
                    error: function(msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                            $('#ddlclass').focus();
                        });
                        return;
                    }
                });
     
        }
     

    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Documents >> Bonafide Request Form  </span>
    <div class="header" style="padding-left: 36%;  display:none; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="BonafiedRequestForm.aspx">
                        <input type="radio" value="9" checked="checked" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('BonafiedRequestForm.aspx','_self');" />&nbsp;&nbsp;Bonafide Request Form
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="BonafiedCertificate.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('BonafiedCertificate.aspx','_self');" />&nbsp;&nbsp;Bonafide Certificate
                       &nbsp;&nbsp;</a>
                </td>
                <td id="g45" <%--style="display: none;"--%>>
                    <a href="BonafiedReport.aspx">
                        <input type="radio" value="13" id="Radio3" class="inputRadio"
                            name="menu" onclick="window.open('BonafiedReport.aspx','_self');" />&nbsp;&nbsp;Bonafide Report
                        &nbsp;&nbsp;</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr style=" display:none;">
                <td class="Label" align="right" style="width: 507px">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="3">
                </td>
            </tr>
          
            <tr>
                <td class="Label" align="right" style="width: 507px">
                    Section &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" style=" display:none;" colspan="1">
                </td>

                <td class="Label" align="right" style="width: 507px">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

            </tr>
           
                <tr>
                <td class="Label" align="right" style="width: 507px">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

                  <td class="Label" align="right" style="width: 507px">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width:140px"/>
                </td>

            </tr>


            <tr style=" display:none;">

              
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr style="display:none;">
                <td class="Label" align="right" style="width: 507px">
                    Bonafied Type&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <select id="ddlbooktype" style="width: 140px;">
                        <option value="1">Normal Bonafied</option>
                        <%--<option value="2">FeeType Bonafied</option>--%>
                    </select>
                </td>
            </tr>


            <tr>
                <td  class="Label" align="right" style="width: 507px">
                <%--<label style="font-style:normal;">--%>
                Is Blank
                <%--</label>--%>
                </td>
                <td>
                <select  style="width: 140px;" class="form-control input-sm" id="IsType" onclick="return IsType_onclick()">
                <option value="0">Select</option>
                <option value="1">Yes</option>
                <option value="2">No</option>
                </select>
                </td>
                <td colspan="2" style="color: red;" >

                Please Select Bonafide Type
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
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td  class="Label" style="width: 5px; text-align:center;color:#2A11CB;font-weight: bold ;">
                    Sr No
                </td>
                <td class="Label" style="width: 30px;text-align:center;color:#2A11CB ;font-weight: bold;">
                     Student Code
                </td>
                <td class="Label" style="width: 20px;text-align:center;color:#2A11CB ;font-weight: bold;">
                    Student Name
                </td>
                <td class="Label" style=" width: 5px ;text-align:center; color:#2A11CB ;font-weight: bold;">
                    Roll No
                </td>
                <td class="Label" style=" width: 5px ;text-align:center;color:#2A11CB ;font-weight: bold;">
                    Standard/div
                </td>
               <%-- <td class="Label" style=" width: 10px ;text-align:center;color:#2A11CB ;font-weight: bold;">
                Balance Fee
                </td>--%>
                <td class="Label" style=" width: 10px ;text-align:center;color:#2A11CB ;font-weight: bold;">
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
