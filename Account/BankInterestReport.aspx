<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BankInterestReport.aspx.cs" Inherits="Account_BankInterestReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        </style>

    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {

            $('#autocompleteTable').hide();

            GetBankList();
            GetExpList();
            $("#ddlBranch").on("change", function () {
                debugger;
                if ($("#ddlBranch").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $("#ddlBank").val() + "', Branch: '" + $("#ddlBranch").val() + "'}",
                        url: "BankInterestReport.aspx/GetAccountNumbers",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $("#ddlAccountNumber").find("option").empty();
                            $("#ddlAccountNumber").find("option").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlAccountNumber").append("<option value='" + obj.Id + "'>" + obj.AccountNo + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });


            $("#ddlBank").on("change", function () {
                debugger;
                if ($("#ddlBank").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlBank").val() + "'}",
                        url: "BankInterestReport.aspx/GetBranchList1",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            $("#ddlBranch").find("option").empty();
                            $("#ddlBranch").find("option").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                /*$("#ddlBranch").append("<option value='" + obj.id + "'>" + obj.Branch + "</option>");*/
                                $("#ddlBranch").append("<option value='" + obj.Branch + "'>" + obj.Branch + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });

            //GetExpanditureType();

            $('#wait').hide();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            // $('#tabletotal').show();


            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            //GetBankList();

            $("#txtstartdate").blur(function () {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            $("#txtstartdate").focus();
        });

        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        //$(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }


        function ClearForm() {
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
            $('#txtbatchcode')[0].value = "YYY";
            $('#txtfeetype')[0].value = "R";
            //$('#autocompleteTable').dataTable().fnClearTable();
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            //window.open('../reports/ReportViewer.aspx?FileName=FeeReceiptRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            $.ajax({
                type: "POST",
                url: "BankInterestReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    //                    window.open('../reports/ReportViewer.aspx?FileName=ExpenditureRegistr.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                    window.open('../reports/ReportViewer.aspx?FileName=BankInterestReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdata() {
            debugger;
            $('#wait').show();
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', BankName:'" + $('#ddlBank')[0].value + "',Branch:'" + $('#ddlBranch')[0].value + "',AccountNo:'" + $('#ddlAccountNumber')[0].value + "'}",
                url: "BankInterestReport.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#autocompleteTable').show();
                                addTableRow('#autocompleteTable', msg);
                                $('#wait').hide();
                                $('#tabletotal').show();
                                $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee.toFixed(2);

                                // $('#tchequedamount')[0].innerHTML = msg.d[msg.d.length - 1].totalchequeAmount;
                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {
                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        } else {
                            $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML = "";

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                            });
                        }
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    alert(msg.d);
                    $('#tabletotal').hide();
                    $('#tdamount')[0].innerHTML = "";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //get data on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',Feetype:'" + $('#txtfeetype')[0].value + "'}",
                url: "BankInterestReport.aspx/GetFeeReceiptOnBatchEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);

                                $('#tabletotal').show();
                                $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].GrandTotalPaidFee;

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {
                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        } else {
                            $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML = "";

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                            });
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#tabletotal').hide();
                    $('#tdamount')[0].innerHTML = "";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }





        //get data on batchcode enter
        function fngetdataOnStudentCodeEnter() {
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',Feetype:'" + $('#txtfeetype')[0].value + "'}",
                url: "BankInterestReport.aspx/GetFeeReceiptOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);

                                $('#tabletotal').show();
                                $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].GrandTotalPaidFee.toFixed(2);

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {
                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        } else {
                            $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML = "";

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                            });
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#tabletotal').hide();
                    $('#tdamount')[0].innerHTML = "";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:3%;'align='center'>";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;
              

                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:4%;'align='center' >";
                                tds += msg.d[z].VoucherNo;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;  text-transform:capitalize;  font-family:Book Antiqua;'align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;


                            case 5:
                                tds += "<td style='width:4%;  text-transform:capitalize;  font-family:Book Antiqua;'align='RIGHT' >";
                                tds += msg.d[z].SurName;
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=studentlist.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();

        }

        function GetBankList1() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankInterestReport.aspx/GetBankList1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank1").empty();
                    $("#ddlBank1").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlBank1").append("<option value='" + obj.ID + "'>" + obj.Cash_Account + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function GetExpList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankInterestReport.aspx/GetExpList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlpayment").find("option").empty();
                    $("#ddlpayment").find("option").append("<option value='0'>--ALL--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#ddlpayment").append("<option value='" + obj.Expenditure_Code + "'>" + obj.Expenditure_Name + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };


        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankInterestReport.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").find("option").empty();
                    $("#ddlBank").find("option").append("<option value='0'>--SELECT--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
     
                        $("#ddlBank").append("<option value='" + obj.Id + "'>" + obj.BankName + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };

  
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <input type="hidden" value="Reports" class="pageHead" /> 
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Bank Intrest Report </span>
    <div class="RightColumn">
            <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
            
            <tr>
                <td align="right" style="text-transform: capitalize; font-family: Book Antiqua;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="" onblur="" class="form-control input-sm" style="width: 150px;" />
                </td>
                <td align="right" style="text-transform: capitalize; font-family: Book Antiqua;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="" onblur="" class="form-control input-sm" style="width: 150px;" />
                </td>
            </tr>
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                    text-transform: capitalize; font-family: Book Antiqua;">
                    Bank Name
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlBank" style="width: 150px; text-transform: capitalize;">
                        <option value="0">ALL</option>
                    </select>
                </td>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                    text-transform: capitalize; font-family: Book Antiqua;">
                    Branch
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlBranch" style="width: 150px; text-transform: capitalize;">
                        <option value="0">--SELECT--</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                    text-transform: capitalize; font-family: Book Antiqua;">
                    Account Number
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlAccountNumber" style="width: 150px;
                        text-transform: capitalize;">
                        <option value="0">--SELECT--</option>
                    </select>
                </td>
      
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="center">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="btn btn-github"  style=" display:none;"id="btnview" value="Display File" type="button" disabled="disabled" onclick="ShowmodaldialogueBox();" />
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 90%;">
             <tr style="width: 70%; color:Blue;">
                <td style="width: 2%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Sr No
                </td>
                <td style="width: 3%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Date
                </td>
         
                <td style="width: 8%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Bank Name
                </td>

                 <td style="width: 4%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                   Account No
                </td>
             
                  <td style="width: 4%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Discription
                </td>

                <td style="width: 4%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="RIGHT">
                    Amount
                </td>

                
            </tr>
        </table>
        <table style="display: none; float: center;" id="tabletotal">
            <tr> <td style=" padding-left: 405px;"></td><td></td><td></td>
                <td style="width: 25%; font-weight: bold; font-size: normal; text-transform:capitalize;  font-family:Book Antiqua;">
                    Total Amount:
                </td>
                <td  id="tdamount">
                </td>
            </tr>
        </table>
    </div>
    <div>
        <table style="width: 100%;">
            <tr>
                <td align="right" style="width: 40%;">
                    <input class="btn btn-github" style="display: none;" id="btnaddmobile" value="SEND SMS"
                        type="button" onclick="addmobile('autocompleteTable',1);" />&nbsp;
                </td>
                <td>
                    <input class="btn btn-github" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
<%--    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>--%>
    <a href="#" class="back-to-top" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-up fa-4x"></i></a>
</asp:Content>



