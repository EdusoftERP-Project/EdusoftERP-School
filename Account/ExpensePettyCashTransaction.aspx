<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ExpensePettyCashTransaction.aspx.cs" Inherits="Account_ExpensePettyCashTransaction" %>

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

         //   GetExpList();
            $("#rbtnew").attr("selected", true);
            $("#rbtexisting").attr("selected", false);
            $(".rowRegular").hide();
            $(".rowChequeInfo").hide();

            //fnGetExistingReceiptDetails();

            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });

            GetTypeList();

            $("#ddlcashtype").on("change", function () 
            {
                $.ajax({
                    type: "POST",
                    data: "{paymenttype: '" + $("#ddlcashtype").val() + "'}",
                    url: "ExpensePettyCashTransaction.aspx/GetExpList",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#ddlpayment").find("option").empty();
                        $("#ddlpayment").find("option").append("<option value='0'>--select--</option>");
                        var banks = JSON.parse(msg.d);
                        $.each(banks, function (index, obj) {
                            $("#ddlpayment").append("<option value='" + obj.Expenditure_Code + "'>" + obj.Expenditure_Name + "</option>");
                        });
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });


            });
        });

        function fnGetExistingReceiptAtferSubmit() {
            debugger;
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "ExpensePettyCashTransaction.aspx/fnGetExistingReceiptAtferSubmit",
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


        function fninsertexpendituredetails() {
            $('#btnsubmit').attr('disabled', false);
            debugger;

            if ($('#txtAmount')[0].value == "") {
                jAlert('Please enter Amount', 'Warning Message', function (r) {
                    $('#txtAmount').focus();
                });
                return;
            }

            if ($('#ddlcashtype')[0].value == "" || $('#ddlcashtype')[0].value == "0") {
                jAlert('Please Select From Cash A/C ', 'Warning Message', function (r) {
                    $('#ddlcashtype').focus();
                });
                return;
            }

           if ($('#txtDescription')[0].value == "") {
                jAlert('Please enter Description', 'Warning Message', function (r) {
                    $('#txtDescription').focus();
                });
                return;
            }

            if ($('#ddlpayment')[0].value == "0" || $('#ddlpayment')[0].value == "") {
                jAlert('Please select payment type', 'Warning Message', function (r) {
                    $('#ddlpayment').focus();
                });
                return;
            }

            var ListDetails = [
     
               $('input[name=radiobutton]:checked').val(),           //0  addtion/up
               $('#txtdate')[0].value,                              //1 date
               $('#txtAmount')[0].value,                           //2
               $('#txtDescription')[0].value,                     //3
               $('#txtexpenditurecode')[0].value,                //4  
               $('#ddlpayment')[0].value,               //5  
               $('#ddlpayment option:selected').val(),        //6 
               $('#ddlcashtype')[0].value                     //7
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "ExpensePettyCashTransaction.aspx/InsertupdateExpenditureDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Expenditure details already exists.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                case "100":
                                    jAlert('Data Added Sucessfully.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        window.location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Data updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('details not updated.', 'Information Message', function (r) {
                                        window.location.reload();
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
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                    $('#btnsubmit').attr('disabled', 'disabled');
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
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%; display:none;'align='center'>";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:3%;'align='right' >";
                                tds += msg.d[z].SurName;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:3%;'align='left'>";
                                tds += msg.d[z].Period;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].MotherMail;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:4%; 'align='right' >";
                                var Access = '<%= Session["Access"] %>';
                                tds += "<a href='#' onclick='Update(" + msg.d[z].CollgCode + "," + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-Update'></span></a>"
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
            $.ajax({
                type: "POST",
                url: "ExpensePettyCashTransaction.aspx/GetExistingExpenditureDetailsforAddtable",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#autocompleteTable').show();
                        deleteRow('autocompleteTable');
                        addTableRow('#autocompleteTable', msg);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { });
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
            $('#txtexpenditurecode')[0].value = item.CollgCode;
            $('#txtdate')[0].value = item.FatherName;                           
            $('#txtAmount')[0].value = item.SurName;            
            $('#txtDescription')[0].value = item.GRNumber; 

            //$('#ddlpayment')[0].value = item.MotherMail;
           // $('#ddlcashtype')[0].value = item.Period;  
           // $('#ddlpayment option:selected').text() = item.MotherMail;



           $("#ddlpayment").empty();
           $("#ddlpayment").append("<option value='" + item.FatherMobile + "'>" + (item.MotherMail) + "</option>").attr("selected", "selected");

          $("#ddlcashtype").empty();
          $("#ddlcashtype").append("<option value='" + item.Name + "'>" + (item.Period) + "</option>").attr("selected", "selected");
        }

        function Update(CollgCode, ID) {
            debugger;
            $.ajax({
                type: "POST",
                url: "ExpensePettyCashTransaction.aspx/GetExistingExpenditureDetails",
                data: "{ReceptNo:'" + CollgCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#autocompleteTable').hide();
                        $('#table1').show();
                        assignmentvalue(msg.d[0]);

                        GetTypeList1(CollgCode);
                        GetExpenseTypeList(CollgCode);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
                }

            });
        }

        function AssignvalueTextBoxes(item) {
            $('#hiddenExpenditureCode')[0].value = item.ID;
            $('#txtexpenditurecode')[0].value = item.ID;
            $('#txtAmount')[0].value = item.SurName;
        }
        function OnRadioClick(ratio) {
            debugger;

            if (ratio.value == "2") {
                $('#table1').hide();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "UPDATE";
       
                fnGetExistingExpenditureDetails("0");
            }
            if (ratio.value == "1") {
                $('#table1').show();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', 'checked');

                $('#btnsubmit')[0].value = "UPDATE";
                $('#autocompleteTable').hide();
//                fnGetExistingExpenditureDetails("0");
             
            }
            else {
                //$('#btnsubmit')[0].value = "SUBMIT";
                //$('#rbtnew').attr('checked', 'checked');
               // $('#rbtexisting').prop('checked', null);

            }

        }





        function GetTypeList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "ExpensePettyCashTransaction.aspx/GetTypeList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    debugger;
                    $("#ddlcashtype").empty();
                    $("#ddlcashtype").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlcashtype").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function GetTypeList1(CollgCode) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{std:'" + CollgCode + "'}",
               // data: "{ReceptNo:'" + CollgCode + "'}",
                url: "ExpensePettyCashTransaction.aspx/GetTypeList1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    debugger;
//                    $("#ddlcashtype").empty();
//                    $("#ddlcashtype").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlcashtype").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function GetExpenseTypeList(CollgCode) {
            debugger;

            $.ajax({
                type: "POST",
                data: "{std:'" + CollgCode + "'}",
                url: "ExpensePettyCashTransaction.aspx/GetExpenseTypeList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
//                    $("#ddlpayment").find("option").empty();
//                    $("#ddlpayment").find("option").append("<option value='0'>--select--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#ddlpayment").append("<option value='" + obj.Expenditure_Code + "'>" + obj.Expenditure_Name + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        // GetTypeList();

//        function GetExpenseTypeList(CollgCode) {
//            debugger;
//            $.ajax({
//                type: "POST",
//                data: "{std:'" + CollgCode + "'}",
//                // data: "{ReceptNo:'" + CollgCode + "'}",
//                url: "ExpensePettyCashTransaction.aspx/GetExpenseTypeList",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function (msg) {

//                    debugger;
//                    //                    $("#ddlcashtype").empty();
//                    //                    $("#ddlcashtype").append("<option value='0'>--SELECT--</option>");
//                    $.each(JSON.parse(msg.d), function (index, obj) {
//                        debugger;
//                        $("#ddlcashtype").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
//                    });
//                },
//                error: function (msg) {
//                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
//                    });
//                }
//            });
//        }















    </script>
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" /> 
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Petty Cash Transaction </span>
    <div id="div1">

    <table class="data-table" width="90%" id="rbttable">
   <tr>
    <td align="center">
    <input type="radio" id="rbtjunior" name="radio" value="99" onclick="window.location='../Account/DepositPettycashtransaction.aspx'"/>&nbsp;&nbsp;Deposit
     &nbsp;&nbsp;<input type="radio" id="rbtdegree" name="radio" value="100" checked="checked" onclick="window.location='../Account/ExpensePettyCashTransaction.aspx'"/>&nbsp;&nbsp;Expense
    </td>
   </tr>
   </table>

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
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize;" >
                Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtdate" />
            </td>

            <td>
                    <input id="txtexpenditurecode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 10%; display:none;" value="0" readonly="readonly" />
                </td>

            </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Amount (Rs.)
                 </td>
                <td>
                <input type="text" class="form-control input-sm" style="width: 150px; display:inline;" id="txtAmount" placeholder="0.00" onkeydown="fnNumericvalidation1(this);" autocomplete="off"/>
                </td>
                 </tr>
                                    <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Account Holder
                <%-- <label style="color:Red; font-size:small; vertical-align:middle;">*</label>--%>
            </td>
            <td ">
                <select id="ddlcashtype" class="form-control input-sm" style="width: 200px;">
                <option value="0">SELECT</option>
                </select>
            </td>
        </tr>

                  <tr>
                 <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Payment Type
                 </td>
                <td>
                <select id="ddlpayment" class="form-control input-sm" style="width: 150px; display:inline;">
                        <option value="0">SELECT</option>
                    </select>

                </td>
                </tr>
            <tr>
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Description
            </td>
            <td>
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtDescription"></textarea>
            </td>
            </tr>
        
            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertexpendituredetails();" />
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 90%; display: none;">
            <tr style="width: 70%; color:Blue;">
                <td style="width: 2%;  text-transform:capitalize;" align="center">
                    Sr No
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Date
                </td>
                <td style="width: 3%;  text-transform:capitalize;" align="center">
                    Amount
                </td>
                  <td style="width: 3%;  text-transform:capitalize;" align="center">
                    Account Holder Name
                </td>
                 <td style="width: 10%;  text-transform:capitalize;" align="center">
                    Description
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Expense Type
                </td>
                <td style="width: 4%;  text-transform:capitalize;" align="center">
                    Update
                </td>
            </tr>
        </table>
     </div>

</asp:Content>

