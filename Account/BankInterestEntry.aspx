<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BankInterestEntry.aspx.cs" Inherits="Account_BankInterestEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />   
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>  
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery.maskedinput/1.4.1/jquery.maskedinput.js"></script>  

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

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $('#txtAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });

            GetExpanditureType();
            GetBankList();


            $("#ddlBranch").on("change", function () {
                debugger;
                if ($("#ddlBranch").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $("#ddlbankname").val() + "', Branch: '" + $("#ddlBranch").val() + "'}",
                        url: "BankInterestEntry.aspx/GetAccountNumbers",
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


            $("#ddlbankname").on("change", function () {
                debugger;
                if ($("#ddlbankname").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbankname").val() + "'}",
                        url: "BankInterestEntry.aspx/GetBranchList1",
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




            $(".rowChequeInfo").hide();
            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $(".rowRegular").hide();
            $(".rowChequeInfo").hide();
            $("#txtChequeDate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            fnGetExistingReceiptDetails();
            // $('#txtexpenditurecode')[0].value = "0";
            $("#txtChequeDate").blur(function () {
                if ($("#txtChequeDate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtChequeDate").focus();
            });
            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

//            $("#txtChequeDate")[0].value = fngetDate();
//            $("#txtChequeDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

//            $("#txtdate").click(function () {
//                return validateDate($("#txtdate")[0].value, "#txtdate");
//            });
//            $("#txtdate").blur(function () {
//                if ($("#txtdate")[0].value != "")
//                    return validateDate($("#txtdate")[0].value, "#txtdate");
//                else
//                    $("#txtdate").focus();
//            });



            $('#txtexpenditurename').focus();
            $('#txtexpenditurecode').bind('keydown', function (e) {
                if ($('input[name=radiobutton]:checked').val() == "2") {
                    if ($('#txtexpenditurecode')[0].value != "") {

                        fnGetExistingReceiptDetails();

                    }
                }
            });

        });

        //        function OnRadioClick(ratio) {
        //            debugger;
        //            if (ratio.value == "2") {
        //                // rowRegularnewname
        //                $(".rowRegular").hide();
        //                $("#newname").hide();
        //                $("#idd").hide();
        //            }
        //            else {
        //                // $(".rowRegular").show();
        //                $("#idd").hide();
        //                $("#newname").hide();
        //                $(".rowRegular").hide();
        //            }
        //        }

        function ShowmodaldialogueBox() {
            $('#btndisplay').attr('disabled', 'disabled');
            $('#btnsubmit').attr('disabled', 'disabled');
            debugger;
            $.ajax({
                type: "POST",
                url: "BankInterestEntry.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtexpenditurecode')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Reports/ReportViewer.aspx?FileName=ExpanditureEntryRecord.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
                    jAlert('Please 5555', 'Warning Message', function (r) {
                        $('#txtAmount').focus();
                    });
                    return;
                    // alert(msg.d);
                    $('#btndisplay').attr('disabled', 'disabled')
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }

        function fnGetExistingReceiptAtferSubmit() {
            debugger;
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankInterestEntry.aspx/fnGetExistingReceiptAtferSubmit",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#txtexpenditurecode").find("option").empty();
                    //  $("#txtexpenditurecode").find("option").append("<option value='0'>--SELECT--</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#txtexpenditurecode").append("<option value='" + obj.ID + "'>" + obj.ID + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function fnGetExistingReceiptDetails() {
            debugger;
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankInterestEntry.aspx/fnGetExistingReceiptDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#txtexpenditurecode").find("option").empty();
                    //  $("#txtexpenditurecode").find("option").append("<option value='0'>--SELECT--</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        // $("#txtexpenditurecode").append("<option value='" + obj.ID + "'>" + obj.ID + "</option>");
                        $("#txtexpenditurecode")[0].value = obj.ID;
                        // $('#txtexpenditurecode')[0].value = "0";
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
        function GetExpanditureType() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankInterestEntry.aspx/GetBranchList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#ddlBank").find("option").empty();
                    $("#ddlBank").find("option").append("<option value='0'>--SELECT--</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.Expenditure_code + "'>" + obj.Expenditure_Name + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankInterestEntry.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlbankname").find("option").empty();
                    $("#ddlbankname").find("option").append("<option value='0'>--SELECT--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        // $("#ddlbankname").append("<option >" + obj.BankName + "</option>");
                        $("#ddlbankname").append("<option value='" + obj.Id + "'>" + obj.BankName + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };



        function OnRadioClick1(ratio) {
            debugger;
            if (ratio.value == "11") {
                //                // rowRegularnewname
                $(".rowRegular").hide();
                $(".rowChequeInfo").hide();
                $('#Radio11').attr('checked', 'checked');
                $('#Radio21').prop('checked', null);
                $('#Radio1').prop('checked', null);
                //                $(".rowChequeInfo").show();
                //                $(".rowRegular").hide();
                //                $("#idd").show();
            }
            else if (ratio.value == "31") {
                //                // rowRegularnewname

                $(".rowRegular").hide();
                $(".rowChequeInfo").show();
                $("#tdcheque").hide();
                $("#tdref").show();
                $('#Radio1').attr('checked', 'checked');
                $('#Radio21').prop('checked', null);
                $('#Radio11').prop('checked', null);
                //                $(".rowChequeInfo").show();
                //                $(".rowRegular").hide();
                //                $("#idd").show();
            }
            else if (ratio.value == "21") {
                // $(".rowRegular").show();
                //                $("#idd").show();
                //                $("#newname").hide();

                $(".rowRegular").hide();
                $(".rowChequeInfo").show();
                $("#tdcheque").show();
                $("#tdref").hide();
                $('#Radio21').attr('checked', 'checked');
                $('#Radio11').prop('checked', null);
                $('#Radio1').prop('checked', null);
                $('#txtChequeNo').attr('maxlength', '6');

                //                $(".rowRegular").show();
                //                $(".rowChequeInfo").hide();
            }
        }

        function fninsertexpendituredetails() {
            $('#btnsubmit').attr('disabled', 'disabled');
            //$('#btnview').attr('disabled', 'disabled');
            debugger;


           if ($('#txtAmount')[0].value == "") {
                jAlert('Please enter Amount Type', 'Warning Message', function (r) {
                    $('#txtAmount').focus();
                });
                return;
            }





            var ListDetails = [
       
               $('input[name=radiobutton]:checked').val(),
               $('#txtdate')[0].value,
               $('#ddlbankname option:selected').val(),
               $('#ddlBranch option:selected').val(),
               $('#ddlAccountNumber option:selected').val(),                        
               $('#txtAmount')[0].value,
               $('#hiddenIntrestId')[0].value                          
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BankInterestEntry.aspx/InsertupdateExpenditureDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                           
                                case "150":
                                    jAlert('Bank Intrest details already exists.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "100":
                                    jAlert('Bank Intrest details inserted.', 'Information Message', function (r) {
                                        //$('#btnsubmit').prop('disabled', 'disabled');
                                    });
                                    break;
                                case "50":
                                    jAlert('Bank Intrest details updated.', 'Information Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Bank Intrest details not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting expenditure details', 'Error Message', function (r) {
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Your MaineBalance is Insufficient ..', 'Error Message', function (r) {
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                   // $('#btnsubmit').attr('disabled', 'disabled');
                    $('#btndisplay').attr('disabled', 'disabled');
                }
            });
            // $('#btnsubmit').prop('disabled', 'disabled');

        }
        function fngetExpenditureName(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetExpenditure_NamewithDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[1]));
                            $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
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

//                            case 1:
//                                tds += "<td style='width:5%;'align='center'>";
//                                tds += msg.d[z].CollgCode;
//                                tds += "</td>";
//                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            case 2:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;  

                            case 5:
                                tds += "<td style='width:5%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                tds += "<a href='#' onclick='Update(" + msg.d[z].CollgCode + "," + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Update</b>&emsp;<span class='glyphicon glyphicon-Update'></span></a>"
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
        function fnGetExistingExpenditureDetails() {
            debugger;
            $('#autocompleteTable').show();
            //deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "BankInterestEntry.aspx/GetExistingExpenditureDetailsforAddtable",

                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        // $('#div1').hide();
                        $('#autocompleteTable').show();
                        // assignmentvalue(msg.d[0]);
                        deleteRow('autocompleteTable');
                        addTableRow('#autocompleteTable', msg);

                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtname').focus(); });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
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
        function assignmentvalue(item) {
            debugger;

             $('#hiddenIntrestId')[0].value = item.CollgCode; 
       
            $('#txtdate')[0].value = item.Name;                          
         
            $('#ddlAccountNumber')[0].value = item.FatherName;
            $('#txtAmount')[0].value = item.CreatedDate;         

            $("#ddlbankname").empty();
            $("#ddlbankname").append("<option value='" + item.Access + "'>" + (item.BankName) + "</option>").attr("selected", "selected");

            $("#ddlBranch").empty();
            $("#ddlBranch").append("<option value='" + item.AgencyName + "'>" + (item.BranchName) + "</option>").attr("selected", "selected");

            $("#ddlAccountNumber").empty();
            $("#ddlAccountNumber").append("<option value='" + item.Author + "'>" + (item.FatherName) + "</option>").attr("selected", "selected");

            //$('#txtBankVoucher')[0].value = item.MotherMail;

            $('#ddlbankname').attr('disabled', 'disabled');
            $('#ddlBranch').attr('disabled', 'disabled');
            $('#ddlAccountNumber').attr('disabled', 'disabled');
            $('#txtAmount').attr('disabled', null);


            //            $('#ddlbankname')
            //            $('#ddlBranch')
            //            $('#ddlAccountNumber')

            if (item.FormNumber == 21) {
                $(".rowChequeInfo").show();
                $("#tdcheque").show();
                $("#tdref").hide();
                $('#Radio21')[0].checked = true;
                $('#txtChequeNo')[0].value = item.ChequeDate;
                $('#txtChequeNo').attr('maxlength', '6');             //7
                //$('#txtChequeDate')[0].value = item.DueDate;                 //8
                //                                //9
                // $('#ddlBranch')[0].value = item.BranchName;
                //                
                //                $('#txtBankVoucher')[0].value = item.MotherMail;
                $('#txtChequeNo')[0].value = item.ChequeDate;
            }
            else if (item.FormNumber == 31) {
                $(".rowChequeInfo").show();
                $("#tdcheque").show();
                $("#tdref").hide();
                $('#Radio1')[0].checked = true;
                $('#txtChequeNo')[0].value = item.ChequeDate;                //7
                //$('#txtChequeDate')[0].value = item.DueDate;                 //8
                // $('#ddlbankname')[0].value = item.BankName;                    //9
                // $('#ddlBranch')[0].value = item.BranchName;
                //                $('#ddlAccountNumber')[0].value = item.FatherMail;
                //                
            }
            else if (item.FormNumber == 11) {
                $(".rowChequeInfo").hide();
                $('#Radio11')[0].checked = true;
            }

        }

        function Update(CollgCode) {
            // $('#btnsubmit').attr('disabled', 'disabled');
            $('#btndisplay').attr('disabled', 'disabled');
            debugger;
            $.ajax({
                type: "POST",
                url: "BankInterestEntry.aspx/GetExistingExpenditureDetails",
                data: "{Id:'" + CollgCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#autocompleteTable').hide();
                        $('#table1').show();
                        assignmentvalue(msg.d[0]);

                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtname').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
                }

            });
        }

        function Clear() {
            location.reload();
        }
        function AssignvalueTextBoxes(item) {
            $('#hiddenExpenditureCode')[0].value = item.ID;
            $('#txtexpenditurecode')[0].value = item.ID;
            $('#txtexpenditurename')[0].value = item.Name;
            $('#chkisselected')[0].value = item.ISBN;
            $('#txtAmount')[0].value = item.CreatedDate.toFixed(2);
            $('#ddlbankname')[0].value = item.BankName;
            $('#ddlBranch')[0].value = item.BranchName;
            $('#ddlAccountNumber')[0].value = item.FatherName;

           // $('#txtBankVoucher')[0].value = item.MotherMail;
//            if (item.ISBN == 1) {
//                $('#chkisselected')[0].checked = true;
//            }
//            else {
//                $('#chkisselected')[0].checked = false;
//            }
        }
        function OnRadioClick(ratio) {
            debugger;

            if (ratio.value == "2") {
                $('#table1').hide();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);

                $('#btnsubmit')[0].value = "UPDATE";
                fnGetExistingExpenditureDetails("0");

                if (ratio.value == "11") {
                    //                // rowRegularnewname
                    $(".rowRegular").hide();
                    $(".rowChequeInfo").hide();
                    $('#Radio11').attr('checked', 'checked');
                    $('#Radio21').prop('checked', null);
                    $('#Radio1').prop('checked', null);
                    //                $(".rowChequeInfo").show();
                    //                $(".rowRegular").hide();
                    //                $("#idd").show();
                }
                else if (ratio.value == "31") {
                    //                // rowRegularnewname

                    $(".rowRegular").hide();
                    $(".rowChequeInfo").show();
                    $("#tdcheque").hide();
                    $("#tdref").show();
                    $('#Radio1').attr('checked', 'checked');
                    $('#Radio21').prop('checked', null);
                    $('#Radio11').prop('checked', null);
                    //                $(".rowChequeInfo").show();
                    //                $(".rowRegular").hide();
                    //                $("#idd").show();
                }
                else {
                    // $(".rowRegular").show();
                    //                $("#idd").show();
                    //                $("#newname").hide();

                    $(".rowRegular").hide();
                    $(".rowChequeInfo").show();
                    $("#tdcheque").show();
                    $("#tdref").hide();
                    $('#Radio21').attr('checked', 'checked');
                    $('#Radio11').prop('checked', null);
                    $('#Radio1').prop('checked', null);
                    //                $(".rowRegular").show();
                    //                $(".rowChequeInfo").hide();
                }
            }


            if (ratio.value == "1") {
                $('#btnsubmit')[0].value = "SUBMIT";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                window.location = '../Account/BankInterestEntry.aspx'


            }
            //$('#txtCompanyExpenseCode')[0].value="";
            // $('#hiddenExpenditureCode')[0].value = "";
            $('#txtexpenditurename').focus();
            // $('#txtexpenditurecode')[0].value = "0";

        }

    </script>
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />  
        <input type="hidden" id="hiddenIntrestId" enableviewstate="true" />    
    <input type="hidden" value="Master" class="pageHead" /> 
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Bank Intrest Entry </span>
    <div id="div1">
        <table class="data-table">
            <tr>
                <td style="color: black;" align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">ADD</span>&nbsp&nbsp<input type="radio"
                            value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;"> UPDATE</span>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">

               <%-- <td  style="width:25%;padding-left: 5%; text-align: right; text-transform:capitalize;">
                      Expenditure ID&nbsp;&nbsp;
                </td>
                <td >
                    <input id="txtexpenditurecode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 10%;" value="0" readonly="readonly" />
                </td>--%>
                <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize;" >
                 Date
            </td>
            <td colspan="2">
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtdate" />
            </td>
            <td >
                    <input id="txtexpenditurecode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 10%; display:none;" value="0" readonly="readonly" />
                </td>

            </tr>
 
            <tr >
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Bank Name
            </td>
            <td>
                <select class="form-control input-sm" id="ddlbankname" style="width: 150px;  text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
             </tr>
              <tr >
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Branch
            </td>
            <td>
                <select class="form-control input-sm" id="ddlBranch" style="width: 150px;  text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Account Number
            </td>
            <td>
                <select class="form-control input-sm" id="ddlAccountNumber" style="width: 150px; text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Amount (Rs.)
                 </td>
                <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtAmount" placeholder="0.00" onkeydown="fnNumericvalidation1(this);" autocomplete="off"/>
            </td>

        </tr>


            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertexpendituredetails();" />
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="Clear()" />
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                     <input class="btn btn-yellow" id="btndisplay" value="Generate" type="button" onclick="ShowmodaldialogueBox();" style="display:none"; />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 90%; display: none;">
            <tr style="width: 70%; color:Blue;">
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Sr No
                </td>
<%--            <td style="width: 5%;  text-transform:capitalize;" align="center">
                   Intrest Id
                </td>--%>

               <td style="width: 5%;  text-transform:capitalize;" align="center">
                   Date
                </td>

                 <td style="width: 5%;  text-transform:capitalize;" align="center">
                   Account No
                </td>
                <%--<td style="width: 5%;  text-transform:capitalize;" align="center">
                    Expenditure ID
                </td>--%>
                 <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Discriptions
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Amount
                </td>


<td style="width: 5%;  text-transform:capitalize;" align="center">
                    Update
                </td>
               
            </tr>
        </table>
     </div>
</asp:Content>



