<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="NewBankMaster.aspx.cs" Inherits="BankDetails_NewBankMaster" %>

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
    <%--  <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>--%>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            //            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $("#txtTransDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $("#txtChequeDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $('#ddlAccBank').blur(function () {
            //                debugger;
            //                if ($(this).val() != "0")
            //                    fnGetBranch();
            //            });
            //            $("#txtdate").datepicker({ dateFormat: 'dd/mm/yy',
            //                showOn: "button",
            //                buttonImage: "../images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date"

            //            });
            //            $("#txtTransDate").datepicker({ dateFormat: 'dd/mm/yy',
            //                showOn: "button",
            //                buttonImage: "../images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date"

            //            });
            //            $("#txtChequeDate").datepicker({ dateFormat: 'dd/mm/yy',
            //                showOn: "button",
            //                buttonImage: "../images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date"
            //            });
            //            $('#txtTransDate')[0].value = fngetDate();
            //            $("#txtChequeDate").blur(function () {
            //                return validateDate($("#txtChequeDate")[0].value, $("#txtChequeDate"));
            //            });
            //            $("#txtTransDate").blur(function () {
            //                return validateDate($("#txtTransDate")[0].value, $("#txtTransDate"));
            //            });
            //            $("#txtdate").blur(function () {
            //                return validateDate($("#txtdate")[0].value, $("#txtdate"));
            //            });

            $('#txtName').focus();
            $('#tabs li a:not(:first)').addClass('inactive');
            $('#tabs li a').click(function () {
                var t = $(this).attr('href');
                $('#tabs li a').addClass('inactive');
                $(this).removeClass('inactive');
                $('.tab-section:visible').hide();
                $(this.hash).show();

                switch (t) {
                    case "#BankEntry":
                        clearform(2);
                        clearform(3);
                        clearform(4);
                        clearform(5);
                        clearform(7);
                        $('#bankEntry').show();
                        $('#txtName').focus();
                        break;
                    case "#AccountEntry":
                        $('#AccountEntry').show();

                        clearform(1);
                        clearform(3);
                        clearform(4);
                        clearform(5);
                        clearform(7);
                        bindBankddl($('#ddlAccBank'), 0);
                        break;
                    case "#Details":
                        $('#Details').show();

                        clearform(1);
                        clearform(2);
                        clearform(4);
                        clearform(5);
                        clearform(7);
                        bindBankddl($('#ddlBankBalance'), 3);
                        break;
                    case "#TransEntry":
                        $('#TransEntry').show();

                        clearform(1);
                        clearform(2);
                        clearform(3);
                        clearform(5);
                        clearform(7);
                        bindBankddl($('#ddlTransBank'), 0);
                        break;
                    case "#AccountLink":
                        $('#AccountLink').show();
                        clearform(1);
                        clearform(2);
                        clearform(3);
                        clearform(4);
                        clearform(7);
                        bindBankddl($('#ddlbanklink'), 0);
                        break;
                    case "#TransDetails":
                        clearform(1);
                        clearform(2);
                        clearform(3);
                        clearform(4);
                        clearform(5);
                        $('#TransDetails').show();

                        fnbindYear();
                        $('#ddlTransDetailsYear').focus();
                        break;
                }
                return false;
            });

        });
        function clearform(tab) {

            $('#hiddenBankId')[0].value = "";
            $('#btnsubmit').prop('disabled', null);
            $('#ddlAccBranch').val("0");
            deleteRow('BankTable');
            $('#ddlTransAcc').get(0).options.length = 0;
            $('#ddlTransAcc').get(0).options[0] = new Option("Select", "0");

            $('#ddlbanklink').get(0).options.length = 0;
            $('#ddlbanklink').get(0).options[0] = new Option("Select", "0");

            $('#ddlBankBalance').get(0).options.length = 0;
            $('#ddlBankBalance').get(0).options[0] = new Option("Select", "0");


            $('#ddlbanklinkaccount').get(0).options.length = 0;
            $('#ddlbanklinkaccount').get(0).options[0] = new Option("Select", "0");

            $('#ddlTransDetailsBank').get(0).options.length = 0;
            $('#ddlTransDetailsBank').get(0).options[0] = new Option("Select", "0");

            $('#ddlTransDetailsAcc').get(0).options.length = 0;
            $('#ddlTransDetailsAcc').get(0).options[0] = new Option("Select", "0");

            $('#ddlAccBank').get(0).options.length = 0;
            $('#ddlAccBank').get(0).options[0] = new Option("Select", "0");
            $('#ddlAcctype')[0].value = "Select";
            $('#chkActive').attr('checked', false);
            $('#ddlTransType')[0].value = "WITHDRAWAL";
            $('#ddlTransMode')[0].value = "CASH";
            $('#ddlTransBank').get(0).options.length = 0;
            $('#ddlTransBank').get(0).options[0] = new Option("Select", "0");

            $('#ddlTransAcc').get(0).options.length = 0;
            $('#ddlTransAcc').get(0).options[0] = new Option("Select", "0");

            $("#tbllink").hide();
            $("#ddlAccBank").unbind("change");
            $("#ddlBankBalance").unbind("change");
            $("#ddlTransBank").unbind("change");
            $("#ddlbanklink").unbind("change");
            $("#ddlbanklinkaccount").unbind("change");
            $("#ddlTransDetailsBank").unbind("change");
            $("#ddlTransDetailsAcc").unbind("change");
            $('#dvform input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#txtTransDate')[0].value = fngetDate();
            if (tab == 1) {
                $('#txtName').focus();
                $('#tablebank2').hide();
            }
            else if (tab == 2) {
                $('#ddlAccBank').focus();
                $('#tableAcc2').hide();
            }
            else if (tab == 3) {
                $('#ddlTransBank').focus();
                $('#trcheque').hide();
                $('#trcheque1').hide();
            }
            else if (tab == 4) {
                $('#BankTable').hide();
                $('#ddlBankBalance').focus();
            }
            else if (tab == 5) {
                $('#tbllink').hide();
                $('#ddlbanklink').focus();
            }
            else if (tab == 6) {
                $('#tbllink').hide();
                bindBankddl($('#ddlbanklink'), 0);
                $('#ddlbanklink').focus();
            }
            else if (tab == 7) {
                $('#TransDetails').hide();
                deleteRow('TransDetailsTable');

            }
            $('#ddlTransMode').val("cash"); $('#ddlTransType').val("withdraw");
            //  $('#txtName').focus();
        }
        function fnGetBank() {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/GetExistingBankDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlbank').get(0).options.length = 0
                        $('#ddlbank').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlbank').get(0).options[$('#ddlbank').get(0).options.length] = new Option(item.BankName, item.ID);
                        });
                        //                        $('#ddlbank').val(selectedval);
                        $('#ddlbank').focus();
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#ddlbatch').focus(); });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                }
            });
        }
        function fnSubmitBank() {
            if ($('input[name=menu]:checked').val() == "1") {
                if ($('#txtName')[0].value == "") {
                    jAlert('Please enter the Bank name', 'Information Message', function (r) {
                        $('#txtName').focus();
                    });
                    return;
                }
            }
            else if ($('input[name=menu]:checked').val() == "2") {
                if ($('#txtBranch')[0].value == "") {
                    jAlert('Please enter the Bank Branch Name', 'Information Message', function (r) {
                        $('#txtBranch').focus();
                    });
                    return;
                }
            }
            var details = [
            $('#txtName')[0].value,
            $('#txtBranch')[0].value, //1
            $('#txtphone')[0].value,
            $('#txtemail')[0].value, //3
            $('#txtaddress')[0].value,
                            $('input[name=check]:checked').val(), //5
                            $('input[name=menu]:checked').val(),
                            $('#hiddenBankId')[0].value, //7
                            $('#ddlbank option:selected').val(),
                            $('#hiddenBankId')[0].value,
                            ];
            
            var jsontext = JSON.stringify({ ilists: details });
            $.ajax({
                type: "POST",
                url: "NewBankMaster.aspx/SubmitBankDetails",
                data: jsontext,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "" && msg.d != null) {
                        if (msg.d == 100) {
                            jAlert('Record inserted', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', 'disabled');
                            });
                        }
                        else if (msg.d == 150) {
                            jAlert('Record Updated', 'Information Message', function (r) {
                                $('#radioBankNew').attr('checked', 'checked');
                                $('#radioBankUpdate').prop('checked', null);
                                $('#btnsubmit')[0].value = "Submit";
                                $('#btnsubmit').prop('disabled', 'disabled');
                            });
                        }
                        else if (msg.d == -100) {
                            jAlert('Record Already Exists', 'Warnning Message', function (r) {

                            });
                        }
                    }
                    else
                        jAlert('Error Inserting The Data', 'Warnning Message', function (r) {

                        });
                },
                error: function (msg) {
                    jAlert('Error Inserting The Data', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fnGetexisting_bankDetails() {
            deleteRow('tablebank2');
            $.ajax({
                type: "POST",
                url: "NewBankMaster.aspx/getAllBankDetails",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length != 0) {
                        addTableRow_bankDetails('#tablebank2', msg);
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('tablebank2');
                            $('#tablebank2').hide()
                        });
                    }
                },
                error: function () {
                    deleteRow('Table2');
                }
            });

        }

        function addTableRow_bankDetails(jQtable, msg) {

            deleteRow('tablebank2');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='fnUpdate_bankDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>";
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
                }
            });
        }
        function fnUpdate_bankDetails(bankid) {
            $.ajax({
                type: "POST",
                url: "NewBankMaster.aspx/getExistingDetails",
                data: "{bankid:'" + bankid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#hiddenIsUpdate')[0].value = msg.d[0].ID;
                        $('#txtName')[0].value = msg.d[0].BankName;
                        $('#txtName').focus();
                        $('#tablebank1').show()
                        $('#tablebank2').hide()
                    }
                    else {
                        jAlert('Error Getting the Details', 'Warnning Message', function (r) {

                        });
                    }
                },

                error: function () {
                    jAlert('Error Getting the Details', 'Warnning Message', function (r) {

                    });
                }
            });
        }
        function checkRadioBank(radio) {
            if (radio == 1) {
                $('#tablebank2').hide()
                $('#tablebank1').show()
            }
            else if (radio == 2) {
                $('#tablebank1').hide()
                $('#tablebank2').show()
                $('#btnsubmit')[0].value = "Update";

                fnGetexisting_bankDetails()
            }
        }
        function RadioClick(ratio) {
            if (ratio.value == 1) {
                $('#trbank').show();
                $('#trbranch').hide();
                $('#trphone').hide();
                $('#tremail').hide();
                $('#traddress').hide();
                $('#ddlbanks').hide();
            }
            else if (ratio.value == 2) {
                fnGetBank();
                $('#trbank').hide();
                $('#trbranch').show();
                $('#trphone').show();
                $('#tremail').show();
                $('#traddress').show();
                $('#ddlbanks').show();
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
                alert("Deletion of row");
            }
        }
    </script>
    <input id="hiddenBankId" type="hidden" />
    <input id="hiddenBranchId" type="hidden" /><%--hiddenIsUpdate--%>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
              Account >> Bank Account Management</span>
    <div class="form" id="dvform">
        <ul id="tabs">
            <li><a href="#BankEntry">Bank Master Entry</a></li>
            <li><a href="#AccountEntry">Account Master Entry</a></li>
            <li><a href="#Details">Bank Details </a></li>
            <li><a href="#TransEntry">Transaction Details </a></li>
            <li><a href="#AccountLink">Account Linking</a></li>
            <li><a href="#TransDetails">Bank Statement </a></li>
        </ul>
    </div>
    <br />
    <div id="BankEntry" class="tab-section">
        <div class="header" style="padding-left: 40%; background-color: #70C0C8;">
            <table style="font-size: 16px;">
                <tr>
                    <td id="g43">
                        <input type="radio" value="1" checked="checked" id="rbtbank" class="inputRadio" name="menu"
                            onclick="RadioClick(this);" />&nbsp;&nbsp;BANK &nbsp;&nbsp;
                    </td>
                    <td id="g44">
                        <input type="radio" value="2" id="rbtbranch" class="inputRadio" name="menu" onclick="RadioClick(this);" />&nbsp;&nbsp;BRANCH
                    </td>
                </tr>
            </table>
        </div>
        <table width="100%">
            <tr>
                <td class="header" align="center" style="height: 10px; background-color: #060613;
                    color: FloralWhite;">
                    <input id="radioBankNew" type="radio" checked="checked" name="check" onclick="checkRadioBank(1)"
                        value="1" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;
                    <input id="radioBankUpdate" type="radio" name="check" onclick="checkRadioBank(2)"
                        value="2" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" id="tablebank1" class="data-table">
                        <tr id="trbank">
                            <td align="right" class="Label" style="width: 35%">
                                Name of the Bank&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtName" style="width: 40%" type="text" class="form-control input-sm"
                                    onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                            </td>
                        </tr>
                        <tr id="ddlbanks" style="display: none;">
                            <td align="right" class="Label" style="width: 35%">
                                Name of the Bank&nbsp;&nbsp;
                            </td>
                            <td>
                                <select id="ddlbank" style="width: 300px;" class="form-control input-sm">
                                    <option value="0">Select</option>
                                </select>
                            </td>
                        </tr>
                        <tr id="trbranch" style="display: none;">
                            <td align="right" class="Label" style="width: 35%">
                                Branch&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtBranch" type="text" style="width: 40%" class="form-control input-sm"
                                    onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                            </td>
                        </tr>
                        <tr id="trphone" style="display: none;">
                            <td align="right" class="Label" style="width: 35%">
                                Phone No.&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtphone" type="text" style="width: 40%" class="form-control input-sm"
                                    onkeydown="fnNumericvalidation(this);" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                            </td>
                        </tr>
                        <tr id="tremail" style="display: none;">
                            <td align="right" class="Label" style="width: 35%">
                                Email ID&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtemail" type="text" style="width: 40%" class="form-control input-sm"
                                    onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                            </td>
                        </tr>
                        <tr id="traddress" style="display: none;">
                            <td align="right" class="Label" style="width: 35%">
                                Address&nbsp;&nbsp;
                            </td>
                            <td>
                                <input id="txtaddress" type="text" style="width: 75%" class="form-control input-sm"
                                    onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2">
                                <input type="button" value="Submit" id="btnsubmit" onclick="fnSubmitBank()" class="button" />
                                <input type="button" value="Clear" onclick="RadioClick(rbtbank)" class="button" />
                                <input class="button" id="Button3" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table id="tablebank2" class="data-table" style="width: 100%; display: none">
                        <tr align="center" style="font-weight: bold;">
                            <td>
                                Sr.no
                            </td>
                            <td style="width: 15%; font-weight: bold;">
                                Bank Name
                            </td>
                            <td style="width: 15%; font-weight: bold;">
                                Branch
                            </td>
                            <td style="width: 25%; font-weight: bold;">
                                Address
                            </td>
                            <td>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
