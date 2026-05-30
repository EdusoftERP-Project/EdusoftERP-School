<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ClientServiceReport.aspx.cs" Inherits="Document_StudentGRRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <style>
        .cancel {
          background-color: #f19ea0;
       }
        </style>
    <script type="text/javascript">
        $(document).ready(function () {
            fnGetClient();
            FunGetPerson();
            $('#autocompleteTable').hide();
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });
            jQuery('.back-to-top').click(function (event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });


            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function (event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });
            array = new Array("MALE", "FEMALE");
            autocomplete($('#txtsex'), array);
            $('#ddlbatch').focus();
            //$("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            //$("#txtstartdate")[0].value = fngetDate();

            //$("#txtstartdate").blur(function () {
            //    if ($("#txtstartdate")[0].value == "") {
            //        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
            //            $("#txtstartdate").focus();
            //        });
            //    }
            //    else {
            //        return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            //    }
            //});
        });

        function FunGetPerson() {
            debugger;
            $.ajax({
                type: "post",
                url: "ClientServiceReport.aspx/getpersons",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                     $('#txtjobofcompany').empty();
                    $('#txtjobofcompany').append("<option value='0'>--Select--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $('#txtjobofcompany').append("<option value='" + obj.Id + "'>" + obj.Class_Name + "</option>");
                    });

                },
                Error: function () {
                }
            });

        } 

        function fnGetClient() {
            debugger;
            $.ajax({
                type: "POST",
                url: "ClientServiceReport.aspx/GetClientDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlclientname').get(0).options.length = 0
                        $('#ddlclientname').get(0).options[0] = new Option("YYY", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlclientname').get(0).options[$('#ddlclientname').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddlclientname').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclientname').focus();
                    });
                    return;
                }
            });
        }










        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        $(FieldName).focus();
                    });
                }
            }
        }
         function ClearForm()
        {
           $('#txtdate')[0].innerHTML = fngetTodaysDate();
           $("#txtstartdate")[0].value="";
           $("#txtstartdate")[0].value = fngetDate();
           fngetbatchcode("1");
           $('#ddlbatch').val("0");
           deleteRow('autocompleteTable');
           $('#ddlclass').get(0).options.length=0
           $('#ddlclass').get(0).options[0] = new Option("YYY", "0"); 
           $('#ddldivision option:selected').val("0");
            $('#ddlbatch').focus();
           $('#btndisplay').attr('disabled', null);
           $('#ddlbatch').focus();
           $('#txtsex')[0].value="";
           $('#txtsex')[0].value="YYY";
           $('#hiddenBatchID')[0].value="";
        }
        function fngetdata() {
            debugger;
	         $('#wait').show();
            var strcheck = "";
            $('#tablecheckbox input:checkbox').each(function(index) 
            {
                var checkbox = $(this)[0];
                if (checkbox.checked) 
                {
                    $('#' + checkbox.value).show();
                    if (strcheck == "")
                        strcheck = checkbox.value;
                    else
                        strcheck += "," + checkbox.value;
                } else
                    $('#' + checkbox.value).hide();
            });

            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlclientname option:selected').val() + "',checkbox:'" + strcheck + "',Id:'" + $('#txtjobofcompany option:selected').val() + "',status:'" + $('#txtactiv option:selected').val() + "'}",
                url: "ClientServiceReport.aspx/Getstudentstatus",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                               // addTableRow('#autocompleteTable', msg, strcheck);
                            $('#autocompleteTable').empty();
                           $('#autocompleteTable').show();
                            $('#autocompleteTable').append(msg.d);
                                $('#btndownload').attr('disabled', null);
                                $('#btndisplay').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#wait').hide();
                                $('#autocompleteTable').show();

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btndisplay').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                deleteRow('autocompleteTable');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                });
                                $('#wait').hide();
                            }
                        }
                        else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            deleteRow('autocompleteTable');
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#ddlbatch').focus();
                            });
                            $('#wait').hide();
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    deleteRow('autocompleteTable');
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function addTableRow(jQtable, msg, strcheck) 
        {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var array = strcheck.split(",");
          
              
            for(var k=0;k < 24;k++)
            {
            var b=true;
                  for (var p= 0; p < array.length; p++)
                  {
                      if(k==array[p])
                      {
                           b=false;
                           var id="#g"+k;
                           $(id).show();
                      }
                  }
                  if(b)
                  {
                     var id="#g"+k;
                     $(id).hide();
                  }
             }
            
            for (var z = 0; z < msg.d.length; z++)
             {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    debugger;
                     if(msg.d[z].OW==1){
                        tds = "<tr class='cancel'>";
                      }
                 else{
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                  }
                    tds += "<td style='width:5%;'align='center'>";
                    tds += count;
                    tds += "</td>"

                    for (var i = 0; i < array.length; i++) {
                        debugger;
                        switch (array[i]) {
                            
                            case "1":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>"; 
                                break;
                            case "2":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>"; 
                                break;
                            case "3":
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Caste;
                                tds += "</td>"; 
                                break;
                            case "4":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].BirthPlace;
                                tds += "</td>"; 
                                break;
                            case "5":
                                if ((msg.d[z].BirthDate).toLowerCase() == "null" || (msg.d[z].BirthDate).toLowerCase() == null || msg.d[z].BirthDate == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].BirthDate = "-"; 
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].BirthDate;
                                tds += "</td>";
                                break;
                            case "6":
                                if (msg.d[z].MotherName == "null" || msg.d[z].MotherName == null || msg.d[z].MotherName == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].MotherName = "-"; 
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].MotherName;
                                tds += "</td>";
                                break;
                            case "7":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Board;
                                tds += "</td>"; 
                                break;
                            case "8":
                                if (msg.d[z].Date == "null" || (msg.d[z].Date) == null || msg.d[z].Date == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].Date = "-"; 
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case "9":
                                if (msg.d[z].strClass == "null" || (msg.d[z].strClass) == null || msg.d[z].strClass == "") {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].strClass = "-"; 
                                }
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case "10":
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>"; 
                                break;

                            case "11":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>"; 
                                break;
                            case "12":
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;
                            case "13":
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].uniform;
                                tds += "</td>"; 
                                break;
                            case "14":
                                if (msg.d[z].Title != '-') {
                                    tds += "<td style='width:5%;' align='left'><a style='color: blue;' href='https://" + msg.d[z].Title + "' target='_blank''>" + msg.d[z].Title + "</a></td>";
                                }
                                else {
                                    tds += "<td style='width:5%;'align='left'  >";
                                    tds += msg.d[z].Title;
                                    tds += "</td>";
                                }
                                break;
                            
                              
                        }
                    }
                    // tds += '</tr>';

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
        function fnReport()
        { 
            //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
             document.body.style.cursor = "wait";
                    
            $('#btndownload').attr('disabled', 'disabled');
            var strcheck="";
		    $('#tablecheckbox input:checkbox').each(function(index) {
                var checkbox = $(this)[0];
                if(checkbox.checked)
                {
                    $('#'+checkbox.value).show();
                    if(strcheck=="")
                        strcheck=checkbox.value;
                    else
                        strcheck+=","+checkbox.value;    
                }else $('#'+checkbox.value).show();
                    
            });
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "'}",
                url: "ClientReport.aspx/CreateReport",  
               // data:"{checkbox:'"+strcheck+"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    //getExcelFile(0);
                     document.body.style.cursor = "default";
                     if(msg!=null){
                        if(msg.d!=null && msg.d!=""){
                            if(msg.d =="Success"){
                                jAlert('Report File Created.', 'Information Message', function(r) {
                                    getExcelFile(0);
                                     $('#btndownload').attr('disabled', null);
                                     $('#btnclear').focus();
                                 });
                            }
                            else{
                                jAlert('Error while creating file.', 'Information Message', function(r) {
                                     $('#btndownload').attr('disabled', null);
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

            fileName.value = 0; //encodeURI(FileId);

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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=studentgrreport.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function ShowmodaldialogueBox() 
        {
            $.ajax({
                type: "POST",
                url: "ClientServiceReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() 
                {
                    window.open('../reports/ReportViewer.aspx?FileName=StudentGRReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function()
                {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function getdeatils() {
            window.location = '../Document/ClientServiceReport.aspx/NormalExcelFileGr?Heading=GR Register&Name=GRRegister';
        }
        function fnBatchDisplay() {
            $.ajax({
                type: "POST",
                url: "SalesPaymentReport.aspx/createhtml",
                data: JSON.stringify({ dtsb: ($('#autocompleteTable').html()), FileName: 'ClientServiceReport', HearderName: 'Client Service Report' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=ClientServiceReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fnBatchExcel() {
            $.ajax({
                type: "POST",
                url: "SalesPaymentReport.aspx/createExcel",
                data: JSON.stringify({ dtsb: ($('#autocompleteTable').html()), FileName: 'ClientServiceReport', HearderName: 'Client Service Report' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () { window.open('../reportfiles/ClientServiceReport.xls', '_blank'); },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        SALES >> CLIENTS SERVICE REPORT</span>    
    <div class="form">
        <table width="100%" id="table1" class="data-table" style=" font-family:Book Antiqua">
            <tr>
                <td class="Label" align="right" style="width: 26%">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="4">
                </td>
                <td rowspan="8" align="left" style="width: 60%;">
                    <table class="summary-sky-color" id="tablecheckbox">
                        <tr>
                            <td class="Label">
                                Company Name
                            </td>
                            <td>
                                <input type="checkbox" id="chkrn" class="inputCheckbox" checked="checked" value="1"
                                    disabled="disabled" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Address
                            </td>
                            <td align="left">
                                <input type="checkbox" id="chkgrnumber" class="inputCheckbox" <%--checked="checked"--%> value="2" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Mobile No.1
                            </td>
                            <td>
                                <input type="checkbox" id="chkname" class="inputCheckbox" checked="checked" value="3"
                                    disabled="disabled" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Mobile No.2
                            </td>
                            <td>
                                <input type="checkbox" id="chkmothername" class="inputCheckbox" <%--checked="checked"--%>
                                    value="4" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Email ID
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox3" class="inputCheckbox" <%--checked="checked"--%> value="5" />
                            </td>
                        </tr>
                        <tr style="display:none;">
                            <td class="Label">
                                Products
                            </td>
                            <td>
                                <input type="checkbox" id="chkplaceofbirth" class="inputCheckbox" <%--checked="checked"--%>
                                    value="6" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Proprietor Name
                            </td>
                            <td>
                                <input type="checkbox" id="chkbirthdate" class="inputCheckbox" <%--checked="checked"--%>
                                    value="7" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                              Proprietor Address
                            </td>
                            <td>
                                <input type="checkbox" id="chkschoolname" class="inputCheckbox" <%--checked="checked"--%>
                                    value="8" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                               Proprietor MobileNo
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox1" class="inputCheckbox" <%--checked="checked"--%> value="9" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                               Proprietor Email ID 
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox2" class="inputCheckbox" <%--checked="checked"--%> value="10" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                               Proprietor Pan Card
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox4" class="inputCheckbox" <%--checked="checked"--%> value="11" />
                            </td>
                        </tr>
                        <tr style="display:none;"> 
                            <td class="Label">
                               Contract Date
                            </td>
                            <td>
                                <input type="checkbox" id="chkcode" class="inputCheckbox" value="12" />
                            </td>
                        </tr>
                        
                        <tr style="display:none;"> 
                            <td class="Label">
                               Contract Due Date
                            </td>
                            <td>
                                <input type="checkbox" id="Checkbox5" class="inputCheckbox" value="13" />
                            </td>
                        </tr>
                           
                         <tr style="display:none;">
                            <td class="Label">
                                School URL
                            </td>
                            <td>
                                <input type="checkbox" id="SchoolURL" class="inputCheckbox" value="14"
                                    disabled="disabled" />
                            </td>
                        </tr>                 
                                             
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Client's Name &nbsp;&nbsp;
                </td>
                <td align="left">
                    <select id="ddlclientname" style="width: 140px;" name="D1">
                        <option value="0">YYY</option>
                    </select>
                </td>

                <%--<td class="Label" id="txtbatchfor" colspan="2">
                </td>--%>
            </tr>
            <tr style="display:none;"> <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Products &nbsp;&nbsp;
                </td>
                <td align="left">
                    <select id="txtjobofcompany" style="width: 140px;" name="D1">
                        <option value="0">--select--</option>
                    </select>
                </td></tr>

            <tr> <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Active/Left &nbsp;&nbsp;
                </td>
                <td align="left">
                    <select id="txtactiv" style="width: 140px;" name="D1">
                        <option value="2">All</option>
                         <option value="0">Active</option>
                         <option value="1">left</option>
                       <%--  <option value="3">Own</option>--%>
                    </select>
                </td></tr>
            <%--<tr>
                <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 132px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%; font-family:Book Antiqua">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2" style="width: 268435488px">
                    <select id="ddldivision" style="width: 120px;">
                    <option>YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    For Gender&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtsex" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 133px"/>
                </td>
                <td align="left" colspan="3">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Birth Date To&nbsp;&nbsp;
                </td>
                <td align="left" colspan="4">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 133px"/>
                </td>
            </tr>--%>
            <tr>
                <td colspan="4" align="CENTER">
                    <input class="button" id="btnsubmit" value="Get Details" type="button" onclick="fngetdata();" />
                           <input class="btn btn-primary" id="btnview" value="Display" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                         <input class="btn btn-primary" id="btndownload" value="Excel" type="button" onclick="fnBatchExcel();" disabled="disabled"/>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
        <div style="font-size:13px;overflow:auto">
        <table id="autocompleteTable" class="styled-table" style="width: 100%; font-family:Book Antiqua" border="1">
            <tr style="background-color: #2bb9b9; text-transform: uppercase;">
                <%--<td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>--%>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <%--  <td style="width: 5%;" >
                    Batch
                </td>--%>
                <td style="width: 5%;" id="g1">
                   <b> Company Name</b>
                </td>
                <td style="width: 5%;" id="g2">
                    <b>Address</b>
                </td>
                <td style="width: 10%;" id="g3">
                    <b>Mobile No.1</b>
                </td>
                <td style="width: 10%;" id="g4">
                    <b>Mobile No.2</b>
                </td>
                <td style="width: 10%;" id="g5">
                    <b>Email ID	</b>
                </td>
                <td style="width: 10%;display:none;" id="g6">
                    <b>Products</b>
                </td>
                <td style="width: 10%;" id="g7">
                   <b> Proprietor Name</b>
                </td>
                <td style="width: 10%;" id="g8">
                    <b>Last Proprietor Address</b>
                </td>
                <td style="width: 10%;" id="g9">
                    <b>Proprietor MobileNo</b>
                </td>
                <td style="width: 10%;" id="g10">
                    <b>Proprietor Email ID</b>
                </td>
                <td style="width: 5%;" id="g11">
                    <b>Proprietor Pan Card</b>
                </td>
                <td style="width: 5%;display:none;" id="g12">
                   <b>Contract Date</b>
                </td>                
                <td style="width: 5%;display:none;" id="g13">
                   <b>Contract Due Date</b>
                </td>
                <td style="width: 5%;display:none;" id="g14">
                   <b> School URL</b>
                </td>
             
            </tr>
        </table>
        </div>
    </div>

<%--    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>--%>

</asp:Content>
