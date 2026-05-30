<%@ Page Language="C#" MasterPageFile="~/masterpage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BankMaster.aspx.cs" Inherits="BankDetails_BankMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            //            onclickMenu(60);
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtTransDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtChequeDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtCashDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //$("#txtstartdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            //$("#txtenddate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            fngetbatchcode("3");
            $('#txtstartdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtendate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#tblcash').hide();
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtendate")[0].value = fngetDate();
            $("#ddlbatchcode")[0].value = fngetbatchcode("3");


            //             $('#ddlAccBank').focusin(function () {
            $('#ddlAccBank').blur(function () {
                debugger;
                if ($(this).val() != "0")
                    fnGetBranch("0", "0");
            });
            // txttransactiondate
            $("#txtdate").datepicker({ dateFormat: 'dd/mm/yy',
                showOn: "button",
                buttonImage: "../images/calendar.gif",
                buttonImageOnly: true,
                buttonText: "Select date"

            });
            $("#txtTransDate").datepicker({ dateFormat: 'dd/mm/yy',
                showOn: "button",
                buttonImage: "../images/calendar.gif",
                buttonImageOnly: true,
                buttonText: "Select date"

            });
            $("#txtCashDate").datepicker({ dateFormat: 'dd/mm/yy',
                showOn: "button",
                buttonImage: "../images/calendar.gif",
                buttonImageOnly: true,
                buttonText: "Select date"
            });
            $("#txtChequeDate").datepicker({ dateFormat: 'dd/mm/yy',
                showOn: "button",
                buttonImage: "../images/calendar.gif",
                buttonImageOnly: true,
                buttonText: "Select date"

            });
            $('#txtTransDate')[0].value = fngetDate();
            $('#txtCashDate')[0].value = fngetDate();
            $("#txtChequeDate").blur(function () {
                return validateDate($("#txtChequeDate")[0].value, $("#txtChequeDate"));
            });

            $("#txtTransDate").blur(function () {
                return validateDate($("#txtTransDate")[0].value, $("#txtTransDate"));
            });
            $("#txtdate").blur(function () {
                return validateDate($("#txtdate")[0].value, $("#txtdate"));
            });
            $('#CashEntry').hide();
            $('#txtName').focus();
            //li click event
            $('#tabs li a:not(:first)').addClass('inactive');
            $('#tabs li a').click(function () {

                var t = $(this).attr('href');

                // if ($(this).hasClass('inactive')) { //added to not animate when active
                //alert(t);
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
                        $('#CashEntry').hide();
                        $('#txtName').focus();
                        break;
                    case "#CashEntry":
                        clearform(2);
                        clearform(3);
                        clearform(4);
                        clearform(5);
                        clearform(7);
                        $('#CashEntry').show();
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
                        fnbindbatchcode(3);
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

                    case "#collectionstatement":
                        clearform(1);
                        clearform(2);
                        clearform(3);
                        clearform(4);
                        clearform(5);
                        clearform(7);
                        $('#collectionstatement').show();
                        deleteRow('collectionstatementdetails');
                        fnbindYearcollection();
                        //fnbindbatchcode(3);
                        //                        bindBankddl($('#ddlbankname'), 0);
                        $('#txtacadmic').focus();
                        break;
                    case "#cashstatement":
                        fnbindYear();
                        fnGetexisting_CashType();
                        break;
                }
                //}
                return false;
            }); //end click  

        });
        function fnGetBranch(ID, Branch) {
            if ($('input[name=check]:checked').val() == "1") {
                ID = $('#ddlAccBank option:selected')[0].value;
            }
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/GetExistingBranchDetails",
                data: "{ID:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlAccBranch').get(0).options.length = 0
                        $('#ddlAccBranch').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlAccBranch').get(0).options[$('#ddlAccBranch').get(0).options.length] = new Option(item.BranchName, item.BranchName);
                        });
                        if ($('input[name=check]:checked').val() == "2") {
                            $('#ddlAccBranch').val(Branch);
                        }
                        $('#ddlAccBranch').focus();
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
        function clearform(tab) {

            $('#hiddenIsUpdate')[0].value = "";
            $('#txtaddress')[0].value = "";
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
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function bindBankddl(control, MenuId) {
            $('#ddlTransDetailsAcc').unbind("change");
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/BindBankDetails",
                data: "{MenuID:" + MenuId + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).get(0).options.length = 0;
                    $(control).get(0).options[0] = new Option("YYY", "0");
                    $.each(msg.d, function (index, item) {
                        $(control).get(0).options[$(control).get(0).options.length] = new Option(item.BankName, item.ID);
                    });

                    $(control).bind("change", function () {
                        if ($(this).val() == "0") {
                            jAlert('Please Select The Bank', 'Loading error', function (r) {
                                $(control).focus()
                            });
                        }
                        else {
                            if ($(this)[0].id == "ddlAccBank") {
                                $('#ddlAccBranch').focus();
                            }
                            else if ($(this)[0].id == "ddlTransBank") {
                                $('#ddlTransAcc').get(0).options.length = 0;
                                $('#ddlTransAcc').get(0).options[0] = new Option("Select", "0");
                                bindAccountddl($(this).val(), $('#ddlTransAcc'));
                                $('#ddlTransAcc').focus();
                            }
                            else if ($(this)[0].id == "ddlBankBalance") {
                                ddlBankAcc_change();
                            }
                            else if ($(this)[0].id == "ddlbanklink") {
                                //ddlBankLink_change();                    

                                $('#ddlbanklinkaccount').get(0).options.length = 0;
                                $('#ddlbanklinkaccount').get(0).options[0] = new Option("Select", "0");
                                bindAccountddl($(this).val(), $('#ddlbanklinkaccount'));
                                $('#ddlbanklinkaccount').focus();
                            }

                            else if ($(this)[0].id == "ddlTransDetailsBank") {
                                //ddlBankLink_change();                    

                                $('#ddlTransDetailsAcc').get(0).options.length = 0;
                                $('#ddlTransDetailsAcc').get(0).options[0] = new Option("Select", "0");
                                bindAccountddl($(this).val(), $('#ddlTransDetailsAcc'));
                                $('#ddlTransDetailsAcc').focus();
                            }

                            else if ($(this)[0].id == "ddlbankname") {
                                //ddlBankLink_change();                    

                                $('#ddlaccount').get(0).options.length = 0;
                                $('#ddlaccount').get(0).options[0] = new Option("YYY", "0");
                                bindAccountddl($(this).val(), $('#ddlaccount'));
                                $('#ddlaccount').focus();
                            }
                        }
                    })

                    $(control).focus();
                },
                error: function () {
                    jAlert('Record not load', 'Loading error', function (r) { });
                }
            });
        }
        function bindAccountddl(name, control) {
            $(control).get(0).options.length = 0;
            $(control).get(0).options[0] = new Option("YYY", "0");
            if (name == "0") {
                $(control).focus();
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "BankMaster.aspx/BindAccountDetails",
                    data: "{bankid:'" + name + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != "" && msg.d != null) {
                            debugger;
                            $('#hiddenBranch')[0].value = msg.d[0].BranchName;

                            $.each(msg.d, function (index, item) {
                                $(control).get(0).options[$(control).get(0).options.length] = new Option(item.AccountNo, item.ID);
                            });
                            $(control).bind("change", function () {
                                if ($(this).val() == "0") {
                                    jAlert('Please Select The Bank', 'Loading error', function (r) {
                                        $(control).focus()
                                    });
                                }
                                else {
                                    if ($(this)[0].id == "ddlbanklinkaccount") {
                                        ddlBankLinkAccount_change(0);
                                    }
                                }
                            })
                        }
                        else {
                            jAlert('No Account Details Found..Please Add account Details', 'Warnning Message', function (r) {
                                $(control).get(0).options.length = 0;
                                $(control).get(0).options[0] = new Option("Select", "0");
                            });
                        }

                    },
                    error: function () {
                        jAlert('Data not load', 'Loading error', function (r) { });
                    }
                });
            }
        }

        function checkRadioBank(radio) {
            if (radio == 1) {
                $('#tablebank2').hide()
                $('#tablebank1').show()
                $('#btnsubmit')[0].value = "Submit";
            }
            else if (radio == 2) {
                $('#tablebank1').hide()
                $('#tablebank2').show()
                $('#btnsubmit')[0].value = "Update";

                fnGetexisting_bankDetails()
            }
        }
        function checkRadioCash(radio) {
            if (radio == 1) {
                $('#tablecash2').hide()
                $('#tablecash1').show()
                $('#btnCashAccount')[0].value = "Submit";
            }
            else if (radio == 2) {
                $('#tablecash1').hide()
                $('#tablecash2').show()
                $('#btnCashAccount')[0].value = "Update";
                fnGetexisting_cashDetails()
            }
        }
        function checkRadioAcc(radio) {
            if (radio == 1) {
                $('#tableAcc2').hide()
                $('#tableAcc1').show()
            }
            else if (radio == 2) {
                $('#tableAcc1').hide()
                $('#tableAcc2').show()
                $('#btnsubmitacc')[0].value = "Update";
                fnGetexisting_AccDetails()
            }
        }
        function checkRadioTrans(radio) {
            if (radio == 1) {
                $('#tblTrans').show()
                $('#tblcash').hide()
            }
            else if (radio == 2) {
                $('#tblTrans').hide()
                $('#tblcash').show()
                $('#txtCashDate')[0].value = fngetDate();
                fnGetexisting_CashType()
            }
        }
        //methods for inserting,updating and getting the Bank details

        function fnSubmitBank() {
            debugger;
            if ($('#txtName')[0].value == "") {
                jAlert('Please enter the Bank name', 'Information Message', function (r) {
                    $('#txtName').focus();
                });
                return;
            }
            else if ($('#txtBranch')[0].value == "") {
                jAlert('Please enter the Bank Branch Name', 'Information Message', function (r) {
                    $('#txtBranch').focus();
                });
                return;
            }
            var details = [
                            $('input[name=check]:checked').val(), //0
                            $('#txtName')[0].value, $('#txtBranch')[0].value, ///2
                            $('#txtaddress')[0].value, $('#hiddenIsUpdate')[0].value, //4
                            $('#txtphoneno')[0].value
                            ];
            debugger;
            var jsontext = JSON.stringify({ BankDetails: details });
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/SubmitBankDetails",
                data: jsontext,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "" && msg.d != null) {
                        debugger;
                        if (msg.d == 100) {
                            jAlert('Record inserted', 'Information Message', function (r) {
                                clearform(1);

                            });
                        }
                        else if (msg.d == 150) {
                            jAlert('Record Updated', 'Information Message', function (r) {
                                $('#radioBankNew').attr('checked', 'checked');
                                $('#radioBankUpdate').prop('checked', null);
                                $('#btnsubmit')[0].value = "Submit";
                                clearform(1);
                            });
                        }
                        else if (msg.d == -100) {
                            jAlert('Record Already Exists', 'Warnning Message', function (r) {

                            });
                        }
                    }
                    else {
                        debugger;
                        jAlert('Error Inserting The Data', 'Warnning Message', function (r) {

                        });
                    }
                },
                error: function (msg) {
                    debugger;
                    jAlert('Error Inserting The Data', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fnSubmitCash() {
            debugger;
            if ($('#txtcashaccount')[0].value == "") {
                jAlert('Please enter the Type name', 'Information Message', function (r) {
                    $('#txtcashaccount').focus();
                });
                return;
            }
            var details = [
                            $('input[name=cashcheck]:checked').val(), //0
                            $('#txtcashaccount')[0].value,
                            $('#hiddenCashIsUpdate')[0].value
                            ];
            debugger;
            var jsontext = JSON.stringify({ CashDetails: details });
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/SubmitCashDetails",
                data: jsontext,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "" && msg.d != null) {
                        debugger;
                        if (msg.d == 100) {
                            jAlert('Record inserted', 'Information Message', function (r) {
                                clearform(1);

                            });
                        }
                        else if (msg.d == 150) {
                            jAlert('Record Updated', 'Information Message', function (r) {
                                //                                $('#radioBankNew').attr('checked', 'checked');
                                //                                $('#radioBankUpdate').prop('checked', null);
                                $('#btnCashAccount')[0].value = "Submit";
                                clearform(1);
                            });
                        }
                        else if (msg.d == -100) {
                            jAlert('Record Already Exists', 'Warnning Message', function (r) {
                            });
                        }
                    }
                    else {
                        debugger;
                        jAlert('Error Inserting The Data', 'Warnning Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Inserting The Data', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fnGetexisting_bankDetails() {
            debugger;
            deleteRow('tablebank2');
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getAllBankDetails",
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

        function fnGetexisting_cashDetails() {
            deleteRow('tablecash2');
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getAllCashDetails",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length != 0) {
                        addTableRow_cashDetails('#tablecash2', msg);
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('tablecash2');
                            $('#tablecash2').hide()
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
                            case 2:
                                tds += "<td style='width:15%;'align='center' >";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].Address;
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

        function addTableRow_cashDetails(jQtable, msg) {
            deleteRow('tablecash2');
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
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='fnUpdate_cashDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>";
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

        function fnUpdate_cashDetails(cashid) {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getExistingCashDetails",
                data: "{cashid:'" + cashid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        debugger;
                        $('#hiddenCashIsUpdate')[0].value = msg.d[0].ID;
                        $('#txtcashaccount')[0].value = msg.d[0].BankName;
                        $('#txtcashaccount').focus();
                        $('#tablecash1').show()
                        $('#tablecash2').hide()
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

        function fnUpdate_bankDetails(bankid) {
            debugger;
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getExistingDetails",
                data: "{bankid:'" + bankid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        debugger;
                        $('#hiddenIsUpdate')[0].value = msg.d[0].ID;
                        $('#txtName')[0].value = msg.d[0].BankName;
                        $('#txtBranch')[0].value = msg.d[0].BranchName;
                        $('#txtaddress')[0].value = msg.d[0].Address;
                        $('#txtphoneno')[0].value = msg.d[0].ATD;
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

        function fnSubmitAcc() {
            debugger;
            if ($('#ddlAccBank option:selected').text() == "Select") {
                jAlert('Please Select The Bank', 'Information Message', function (r) {
                    $('#ddlAccBank').focus();
                });
                return;
            }
            else if ($('#txtAccno')[0].value == "") {
                jAlert('Please enter the Acount number', 'Information Message', function (r) {
                    $('#txtAccno').focus();
                });
                return;
            }
            var details = [$('input[name="checkAccount"]:checked').val(),
             $('#ddlAccBank option:selected').val(),
             $('#txtAccno')[0].value, //2
                           $('#txtHolder')[0].value,
                           $('#txtcode')[0].value,
                           $('#ddlAcctype option:selected').val(), //5
                           $('#txtbalance')[0].value,
                           $('#txtdate')[0].value,
                           $('input[name="chkActive"]:checked').val(), //8
                            $('#hiddenIsUpdate')[0].value,
                           $('#txtmobileno')[0].value,
                           $('#txtemailid')[0].value, //11
                           ];
            debugger;
            var jsontext = JSON.stringify({ AccDetails: details });
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/SubmitAccDetails",
                data: jsontext,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "" && msg.d != null) {
                        if (msg.d.length > 0) {
                            if (msg.d == "-10") {
                                jAlert('Record Updated ', 'Information Message', function (r) {
                                    $('#radioAccountNew').attr('checked', 'checked');
                                    $('#radioAccountUpdate').prop('checked', null);
                                    $('#btnsubmitacc')[0].value = "Submit";
                                    clearform(2);
                                });
                                return;
                            }


                            if (msg.d == "-100") {
                                jAlert('Record Already Exists', 'Warnning Message', function (r) {
                                    clearform(1);
                                });
                            }

                            else {
                                jAlert('Record Inserted', 'Information Message', function (r) {
                                    $('#btnsubmit').attr('disabled', 'disabled');
                                });
                                return;

                            }
                        }
                    }
                    else {
                        debugger;
                        jAlert('Error Inserting The Data', 'Warnning Message', function (r) {

                        });
                    }
                },
                error: function (msg) {
                    debugger;
                    jAlert('Error Inserting The Data', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function fnGetexisting_CashType() {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getCashToType",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#dropCashto").empty().append('<option selected value="0">Select</option>');
                    $("#ddlcashtypestate").empty().append('<option selected value="0">Select</option>');
                    $("#ddlcashtypestate").append('<option value="1">YYY</option>');
                    $.each(msg.d, function (key, value) {
                        debugger;
                        $("#dropCashto").append("<option value='" + value.ID + "'>" + value.Monday + "</option>")
                        $("#ddlcashtypestate").append("<option value='" + value.ID + "'>" + value.Monday + "</option>")
                        //                    

                    });
                },
                error: function () {

                }
            });
        }

        function fnGetexisting_AccDetails() {
            debugger;
            deleteRow('tablebank2');
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getAllAccDetails",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length != 0) {
                        debugger;
                        addTableRow_AccDetails('#tableAcc2', msg);
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('tablebank2');
                            $('#tableAcc2').hide()
                        });
                    }
                },
                error: function () {
                    deleteRow('tableAcc2');
                }
            });

        }

        function addTableRow_AccDetails(jQtable, msg) {
            debugger;
            deleteRow('tableAcc2');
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
                            case 2:
                                tds += "<td style='width:15%;'align='center' >";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].AccountNo;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].IFSC; //ifsccode
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].Date; //acc opening date
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].Opening; //acc opening balance.
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='fnUpdate_AccDetails(" + msg.d[z].AccountId + ")' class='glyphicon glyphicon-edit'></a>";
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

        function fnUpdate_AccDetails(accID) {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getExistingAccDetails",
                data: "{accID:'" + accID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length != 0) {
                        $('#hiddenIsUpdate')[0].value = msg.d[0].AccountId;
                        $('#ddlAccBank').val(msg.d[0].ID);
                        $('#ddlAcctype').val(msg.d[0].AccountType);
                        fnGetBranch(msg.d[0].ID, msg.d[0].Monday);
                        $('#txtAccno')[0].value = msg.d[0].AccountNo;
                        $('#txtHolder')[0].value = msg.d[0].Name;
                        $('#txtcode')[0].value = msg.d[0].IFSC;
                        $('#txtbalance')[0].value = msg.d[0].Opening;
                        $('#txtdate')[0].value = msg.d[0].Date;
                        if (msg.d[0]["IsCencelled"] == 1) {
                            $('#chkActive').attr('checked', 'checked');
                        }
                        else {
                            $('#chkActive').prop('checked', null);
                        }
                        $('#txtmobileno')[0].value = msg.d[0].MotherMobile;
                        $('#txtemailid')[0].value = msg.d[0].Mother_Email_Address;
                        $('#tableAcc1').show();
                        $('#tableAcc2').hide();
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
        //methods for inserting,updating and getting the Transaction details

        function fnModechange() {
            if ($('#ddlTransMode option:selected').text() == "CHEQUE") {
                $('#trcheque1').show();
                $('#trcheque').show();
                $('#txtChequeNo').focus();
                $('#trheader')[0].innerHTML = "Enter Cheque Details";
            }
            else {
                $('#txtTransAmount').focus();
                $('#trcheque').hide();
                $('#trcheque1').hide();
                $('#trheader')[0].innerHTML = "";
            }
        }
        function fnDisplayCheque() {
            debugger;
            if ($('#ddlTransType option:selected').text() == "WITHDRAWAL") {
                $('#txtBankName').prop('disabled', 'disabled');
                $('#txtBranchName').prop('disabled', 'disabled');
                $('#txtBankName')[0].value = $('#ddlTransBank option:selected').text();
                $('#txtBranchName')[0].value = $('#hiddenBranch')[0].value;
            }

            else {
                $('#txtBankName')[0].value = "";
                $('#txtBranchName')[0].value = "";
                $('#txtBankName').prop('disabled', null);
                $('#txtBranchName').prop('disabled', null);
            }
            $('#txtTransAmount').focus();
        }

        function fnSubmitCollection() {
            debugger;

            if ($('#fnSubmitTrans option:selected').text() == "Select") {
                jAlert('Please Select The Account number', 'Information Message', function (r) {
                    $('#fnSubmitTrans').focus();
                });
                return;
            }

            //            else if ($('#txtTransAmount')[0].value == "") {
            //                jAlert('Please enter the Amount', 'Information Message', function (r) {
            //                    $('#txtTransAmount').focus();
            //                });
            //                return;
            //            }
            var details = [
                            $('#ddlaccount option:selected').val(), $('#ddlTransType  option:selected').val(), $('#ddlTransMode  option:selected').val(),
                            $('#txtTransDescp')[0].value, $('#txtTransAmount')[0].value,
                            $('#txtChequeNo')[0].value, $('#txtChequeDate')[0].value,
                            $('#txtBankName')[0].value, $('#txtBranchName')[0].value, $('#txtTransDate')[0].value,
                            $("#txtstartdate")[0].value,
            $("#txtendate")[0].value,
            $("#ddlbankname")[0].value, $('#ddlbatch option:selected').val()
            ];
            debugger;
            var jsontext = JSON.stringify({ TransDetails: details });

            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/SubmitCollection",
                data: jsontext,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AddCollectionDetailsTable('#collectionstatementdetails', msg);
                        $('#btndownload').show();
                        $('#btnclearstat').show();
                        $('#btnexitstat').show();
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('collectionstatementdetails');
                            $('#collectionstatementdetails').hide()
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Inserting The Data', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fnSubmitTrans() {
            debugger;
            if ($('#fnSubmitTrans option:selected').text() == "Select") {
                jAlert('Please Select The Account number', 'Information Message', function (r) {
                    $('#fnSubmitTrans').focus();
                });
                return;
            }

            //            else if ($('#txtTransAmount')[0].value == "") {
            //                jAlert('Please enter the Amount', 'Information Message', function (r) {
            //                    $('#txtTransAmount').focus();
            //                });
            //                return;
            //            }
            var details = [
                            $('#ddlTransAcc  option:selected').val(), $('#ddlTransType  option:selected').val(), $('#ddlTransMode  option:selected').val(),
                            $('#txtTransDescp')[0].value, $('#txtTransAmount')[0].value,
                            $('#txtChequeNo')[0].value, $('#txtChequeDate')[0].value,
                            $('#txtBankName')[0].value, $('#txtBranchName')[0].value, $('#txtTransDate')[0].value,
                            $('#ddlbatchcode')[0].value
            ];
            debugger;
            var jsontext = JSON.stringify({ TransDetails: details });

            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/SubmitTransaction",
                data: jsontext,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "" && msg.d != null) {
                        if (msg.d > 0) {
                            jAlert('Record inserted ', 'Information Message', function (r) {
                                clearform(3);
                            });
                        }
                        else if (msg.d < 100) {
                            jAlert('Error Inserting The Data', 'Warnning Message', function (r) {
                            });
                            //                              clearform(3);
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

        function fnSubmitNewCash() {

            if ($('#dropCashto option:selected').text() == "Select") {
                jAlert('Please Select The Cash To.', 'Information Message', function (r) {
                    $('#dropCashto').focus();
                });
                return;
            }
            else if ($('#txtcashamount')[0].value == "" || $('#txtcashamount')[0].value == "0") {
                jAlert('Please enter the Amount', 'Information Message', function (r) {
                    $('#txtcashamount').focus();
                });
                return;
            }
            var details = [
                            $('#dropcashtranstype  option:selected').val(), $('#dropCashto  option:selected').val(), $('#dropCashto  option:selected').text(),
                            $('#txtCashDate')[0].value, $('#txtcashamount')[0].value,
                            $('#txtDescCash')[0].value
            ];
            debugger;
            var jsontext = JSON.stringify({ CashTransDetails: details });

            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/SubmitCashTransaction",
                data: jsontext,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "" && msg.d != null) {
                        if (msg.d == 1) {
                            jAlert('Record inserted ', 'Information Message', function (r) {
                            });
                            $('#btndisplaycash').prop('disabled', null);
                        }
                        else if (msg.d == 100) {
                            jAlert('Error Inserting The Data', 'Warnning Message', function (r) {
                            });
                        }
                        else if (msg.d == 120) {
                            jAlert('Withdrawal Amount Should be less then Balance Amount.', 'Warnning Message', function (r) {
                                CashBalance();
                            });

                        }
                    }
                    else {
                        jAlert('Error Inserting The Data', 'Warnning Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Inserting The Data', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function CashBalance() {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/CheckCashBalance",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    jAlert('Your Balance is ' + msg.d, 'Information Message', function (r) {
                        $('#txtcashamount').focus();
                    });
                },
                error: function (msg) {
                    jAlert('Error While Getting Balance Amoun', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function downloadcash() {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/downloadCashTransaction",
                data: "{CashTo:'" + $('#dropCashto  option:selected').text() + "',Date:'" + $('#txtCashDate')[0].value + "',Amount:'" + $('#txtcashamount')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    jAlert('File Created.', 'Information Message', function (r) {
                        window.open('../reports/ReportViewer.aspx?FileName=CashPaidReceipt.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    });
                },
                error: function (msg) {
                    jAlert('Error While Generating Receipt', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function ddlBankAcc_change() {
            debugger;
            deleteRow('BankTable');
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getBankAccountBalance",
                data: "{BankID:'" + $('#ddlBankBalance option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length != 0) {
                        debugger;
                        addTableRow('#BankTable', msg);
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('BankTable');
                            $('#BankTable').hide()
                        });
                    }
                },

                error: function () {
                    deleteRow('BankTable');
                }
            });
        }

        function addTableRow(jQtable, msg) {

            $('#BankTable').show()
            deleteRow('BankTable');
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
                            case 2:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].AccountNo;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].AccountType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='center' >";

                                tds += msg.d[z].IFSC;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='right' >";
                                tds += msg.d[z].Opening;
                                tds += "</td>";
                                break;
                            case 7:
                                debugger;
                                tds += "<td style='width:20%;'align='right' >";

                                tds += msg.d[z].Amount;
                                tds += "</td>";
                                break;
                            case 8:
                                debugger;
                                tds += "<td style='width:20%;'align='right' >";
                                tds += msg.d[z].AdditionalFee;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:20%;'align='right' >";
                                tds += parseFloat(msg.d[z].Closing) - parseFloat(msg.d[z].AdditionalFee);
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
        function fnchangeAccounttype() { $('#txtcode').focus(); }

        //methode bank linking starts
        function ddlBankLinkAccount_change(count) {
            if (count == 0)
                deleteRow('tbllink');

            if ($('#ddlbanklink option:selected').val() == "0") {
                jAlert('Please select bank name', 'Warnning Message', function (r) {
                    $('#ddlbanklink').focus();
                });
                return;
            }
            if ($('#ddlbanklinkaccount option:selected').val() == "0") {
                jAlert('Please select bank account', 'Warnning Message', function (r) {
                    $('#ddlbanklinkaccount').focus();
                });
                return;
            }

            if ($('input[name=checkAccountLink]:checked').val() == "2") {
                fnGetexisting_AccLinnkingDetails();
                return;
            }
            //ddlbanklinkaccount
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getBankAccountDetails",
                data: "{BankID:'" + $('#ddlbanklink option:selected').val() + "',AccountID:'" + $('#ddlbanklinkaccount option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length != 0) {
                        addTableRowAccountDetails('#tbllink', msg);
                    }
                    else {
                        jAlert('No Account Details found', 'Warnning Message', function (r) {
                            deleteRow('tbllink');
                            $('#tbllink').hide()
                        });
                    }
                },
                error: function () {
                    deleteRow('tbllink');
                }
            });
        }

        function addTableRowAccountDetails(jQtable, msg) {

            $('#tbllink').show()
            //  deleteRow('tbllink');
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += createcheckBox(count, "_" + count);
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='center' >";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].AccountNo;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += "<select id=" + msg.d[z].ID + "_1>";
                                var item = fnGetFeetypes("1,2");
                                tds += "<option value='0'>";
                                tds += "Select";
                                tds += "</option>";
                                for (var c = 0; c < item.length; c++) {

                                    tds += "<option>";
                                    tds += item[c].Remarks;
                                    tds += "</option>";
                                }
                                tds += "</select></td>";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += "<select id=" + msg.d[z].ID + "_2>";
                                var item = fnGetFeetypes("3,4,5,6");
                                tds += "<option value='0'>";
                                tds += "Select";
                                tds += "</option>";
                                for (var c = 0; c < item.length; c++) {

                                    tds += "<option>";
                                    tds += item[c].Remarks;
                                    tds += "</option>";
                                }
                                tds += "</select></td>";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += "<select id=" + msg.d[z].ID + "_3>";
                                var item = fnGetFeetypes("7,8,9,10,11,12");
                                tds += "<option value='0'>";
                                tds += "Select";
                                tds += "</option>";
                                for (var c = 0; c < item.length; c++) {

                                    tds += "<option>";
                                    tds += item[c].Remarks;
                                    tds += "</option>";
                                }
                                tds += "</select></td>";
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
        function fnGetFeetypes(classid) {
            var item;
            $.ajax({
                type: "POST",
                url: "../masterpage/Default.aspx/GetFeetypewithClass",
                data: "{classid:'" + classid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    if (msg.d.length > 0) {
                        item = msg.d;
                    }
                    else {
                        jAlert('No Account Details found', 'Warnning Message', function (r) {

                        });
                    }
                },

                error: function () {
                    //deleteRow('tbllink');
                }
            });
            return item;
        }

        function deleteRow_(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }

                //replace text
                CheckCellValue(tableID);

            } catch (e) {
                alert(e);
            }
        }
        function CheckCellValue(tableID) {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var rowNumber = 0;
            for (var i = 0; i < rowCount; i++) {
                var row = table.rows[i];
                var srno = row.childNodes[1];
                if (null != srno) {
                    if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                        srno.innerText = parseInt(rowNumber) + 1;
                        rowNumber++;
                    }
                }
            }
        }

        function FunctionDelete() {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/FunctionDelete",
                data: "{BankID:'" + $('#ddlbanklink option:selected').val() + "',AccountID:'" + $('#ddlbanklinkaccount option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {

                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { //$('#txtbatchcode').focus();
                    });
                }
            });
        }
        function fnInsertAccountLinkingDetails() {
            var result = "";
            var table = document.getElementById('tbllink');
            if (table.rows.length == 1) {
                jAlert('Please account linking details', 'Warnning Message', function (r) { });
                return;
            }
            //if update then delete the record
            if ($('input[name=checkAccountLink]:checked').val() == "2")
                FunctionDelete();

            var rows = $('#tbllink tr:gt(0)');
            rows.each(function (index) {
                var Account_ID = "", BatchID = "", Preprimary = "", Primary = "", Secondary = "";
                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "select-one") {
                            var array = this.childNodes[0].id.split("_");
                            Account_ID = array[0];
                            BatchID = LTrim(RTrim(array[1])).toLowerCase();

                            switch (BatchID) {
                                case "1":
                                    Preprimary = $('#' + this.childNodes[0].id + ' option:selected').val();
                                    break;
                                case "2":
                                    Primary = $('#' + this.childNodes[0].id + ' option:selected').val();
                                    break;
                                case "3":
                                    Secondary = $('#' + this.childNodes[0].id + ' option:selected').val();
                                    break;
                            }
                        }
                    }
                    if (Account_ID != "" && Preprimary != "" && Primary != "" && Secondary != "") {
                        var ListDetails = [
                                Account_ID, Preprimary, Primary, Secondary,
                                $('input[name=checkAccountLink]:checked').val()
                            ];
                        var jsonText = JSON.stringify({ ilist: ListDetails });
                        $.ajax({
                            type: "POST",
                            data: jsonText,
                            url: "BankMaster.aspx/SubmitAccountLinkingDetails",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            async: false,
                            success: function (msg) {
                                result = msg.d;
                            },
                            error: function (msg) {
                                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                                });
                                return;
                            }
                        });
                    }

                    if (result != "") {
                        switch (result) {
                            case "-1":
                                break;
                            case "-2":
                                break;
                            default:
                                switch ($('input[name=checkAccountLink]:checked').val()) {
                                    case "1":
                                        jAlert('Record inserted.', 'Information Message', function (r) {
                                            clearform(4);
                                        });
                                        break;
                                    case "2":
                                        jAlert('Record updated.', 'Information Message', function (r) {
                                            clearform(4);
                                        });
                                        break;
                                }
                                break;

                        }
                    }
                })
            });
        }
        function checkRadioAccLink(radio) {
            debugger;
            deleteRow('tbllink');
            if (radio == 2) {
                fnGetexisting_AccLinnkingDetails()

            }
            else {
                $('#tbllink').hide();
                ddlBankLinkAccount_change(0);
                $('#ddlbanklink').focus();
            }
        }
        function fnGetexisting_AccLinnkingDetails() {
            debugger;
            if ($('#ddlbanklink option:selected').val() == "0") {
                jAlert('Please select bank.', 'Information Message', function (r) {
                    $('#ddlbanklink').focus();
                });
                return;
            }
            if ($('#ddlbanklinkaccount option:selected').val() == "0") {
                jAlert('Please select account number.', 'Information Message', function (r) {
                    $('#ddlbanklink').focus();
                });
                return;
            }
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getBankAccountLinkDetails",
                data: "{BankID:'" + $('#ddlbanklink option:selected').val() + "',AccountID:'" + $('#ddlbanklinkaccount option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length != 0) {
                        addTableRowAccountDetailsExisting('#tbllink', msg);
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('tbllink');
                        });
                    }
                },
                error: function () {
                    deleteRow('tbllink');
                }
            });
        }
        function addTableRowAccountDetailsExisting(jQtable, msg) {

            $('#tbllink').show()
            //  deleteRow('tbllink');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            jQtable.each(function () {
                var $table = $(this);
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += createcheckBox(count, "_" + count);
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='center' >";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].AccountNo;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += "<select id=" + msg.d[z].ID + "_1>";
                                var item = fnGetFeetypes("1,2");
                                tds += "<option value='0'>";
                                tds += "Select";
                                tds += "</option>";
                                var Feetype = msg.d[z].Remark1;
                                for (var c = 0; c < item.length; c++) {
                                    if (item[c].Remarks == Feetype)
                                        tds += "<option selected='selected'>";
                                    else
                                        tds += "<option>";

                                    tds += item[c].Remarks;
                                    tds += "</option>";
                                }
                                tds += "</select></td>";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += "<select id=" + msg.d[z].ID + "_2>";
                                var item = fnGetFeetypes("3,4,5,6");
                                tds += "<option value='0'>";
                                tds += "Select";
                                tds += "</option>";
                                var Feetype = msg.d[z].Remark2;
                                for (var c = 0; c < item.length; c++) {
                                    if (item[c].Remarks == Feetype) {
                                        tds += "<option selected='selected'>";
                                    }
                                    else
                                        tds += "<option>";
                                    tds += item[c].Remarks;
                                    tds += "</option>";
                                }
                                tds += "</select></td>";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += "<select id=" + msg.d[z].ID + "_3>";
                                var item = fnGetFeetypes("7,8,9,10,11,12");
                                tds += "<option value='0'>";
                                tds += "Select";
                                tds += "</option>";
                                var Feetype = msg.d[z].Remark3;
                                for (var c = 0; c < item.length; c++) {
                                    if (item[c].Remarks == Feetype) {
                                        tds += "<option selected='selected'>";
                                    }
                                    else
                                        tds += "<option>";
                                    tds += item[c].Remarks;
                                    tds += "</option>";
                                }
                                tds += "</select></td>";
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
        function fnbindYear() {
            $("#ddlTransDetailsBank").unbind("change");
            $("#ddlTransDetailsAcc").unbind("change");
            $("#ddlTransDetailsYear").unbind("change");

            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/bindYear",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#ddlTransDetailsYear').get(0).options.length = 0;
                    $('#ddlTransDetailsYear').get(0).options[0] = new Option("Select", "0");

                    $('#ddlTransDetailsAcc').get(0).options.length = 0;
                    $('#ddlTransDetailsAcc').get(0).options[0] = new Option("Select", "0");
                    $('#dropdowncashyear').get(0).options.length = 0;
                    $('#dropdowncashyear').get(0).options[0] = new Option("Select", "0");
                    $.each(msg.d, function (index, item) {
                        $('#ddlTransDetailsYear').get(0).options[$('#ddlTransDetailsYear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                        $('#dropdowncashyear').get(0).options[$('#dropdowncashyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                    });
                    $('#ddlTransDetailsYear').bind("change", function () {
                        $('#ddlTransDetailsBank').get(0).options.length = 0;
                        $('#ddlTransDetailsBank').get(0).options[0] = new Option("Select", "0");
                        $('#ddlTransDetailsAcc').get(0).options.length = 0;
                        $('#ddlTransDetailsAcc').get(0).options[0] = new Option("Select", "0");

                        deleteRow('TransDetailsTable');
                        if ($(this).val() == "0") {
                            jAlert('Please Select acadmic year', 'Loading error', function (r) {
                                $(control).focus()
                            });
                        }
                        else {
                            bindBankddl($('#ddlTransDetailsBank'), 3);
                            $('#ddlTransDetailsBank').focus();
                        }
                    });
                },
                error: function () {
                    jAlert('Record not load', 'Loading error', function (r) { });
                }
            });
        }
        function fnbindYearcollection() {
            debugger;
            //            $('#txtstartdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $('#txtendate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtendate")[0].value = fngetDate();

            $("#ddlbankname").unbind("change");
            $("#ddlaccount").unbind("change");
            $("#txtacadmicyear").unbind("change");
            deleteRow('collectionstatementdetails');
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/bindYear",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtacadmicyear').get(0).options.length = 0;
                    $('#txtacadmicyear').get(0).options[0] = new Option("Select", "0");

                    $('#ddlaccount').get(0).options.length = 0;
                    $('#ddlaccount').get(0).options[0] = new Option("YYY", "0");

                    $.each(msg.d, function (index, item) {
                        $('#txtacadmicyear').get(0).options[$('#txtacadmicyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                    });
                    $('#txtacadmicyear').bind("change", function () {

                        $('#ddlbankname').get(0).options.length = 0;
                        $('#ddlbankname').get(0).options[0] = new Option("YYY", "0");
                        $('#ddlaccount').get(0).options.length = 0;
                        $('#ddlaccount').get(0).options[0] = new Option("YYY", "0");

                        deleteRow('TransDetailsTable');
                        if ($(this).val() == "0") {
                            jAlert('Please Select acadmic year', 'Loading error', function (r) {
                                $(control).focus()
                            });
                        }
                        else {
                            bindBankddl($('#ddlbankname'), 3);
                            $('#ddlbankname').focus();
                        }
                    });
                },
                error: function () {
                    jAlert('Record not load', 'Loading error', function (r) { });
                }
            });
        }
        function getcashstatement() {
            deleteRow('CashTransTable');
            if ($('#dropdowncashyear option:selected').val() == "0") {
                jAlert('Please select year.', 'Warnning Message', function (r) {
                    $('#dropdowncashyear').focus();
                });
                return;
            }
            if ($('#ddlcashtypestate option:selected').val() == "0") {
                jAlert('Please select Cash Type.', 'Warnning Message', function (r) {
                    $('#ddlcashtypestate').focus();
                });
                return;
            }
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getCashTransDetails",
                data: "{Year:'" + $('#dropdowncashyear option:selected').val() + "',CashType:'" + $('#ddlcashtypestate option:selected').val() + "',CashTypeName:'" + $('#ddlcashtypestate option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        deleteRow('CashTransTable');
                        $('#CashTransTable').show();
                        deleteRow('CashTransTable');
                        AddCashTransDetailsTable('#CashTransTable', msg);
                        $('#btncashdowntransstate').show();
                        $('#btncashcleartransstate').show();
                        $('#btncashexittransstate').show();
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('CashTransTable');
                            $('#CashTransTable').hide()
                        });
                        return;
                    }
                },
                error: function () {
                    deleteRow('CashTransTable');
                }
            });
        }


        function ddlTransDetailsAcc_change() {
            debugger;
            deleteRow('TransDetailsTable');
            if ($('#ddlTransDetailsYear option:selected').val() == "0") {
                jAlert('Please select year.', 'Warnning Message', function (r) {
                    $('#ddlTransDetailsYear').focus();
                });
                return;
            }
            if ($('#ddlTransDetailsAcc option:selected').val() == "0") {
                jAlert('Please select account number.', 'Warnning Message', function (r) {
                    $('#ddlTransDetailsAcc').focus();
                });
                return;
            }
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/getTransDetails",
                data: "{accno:'" + $('#ddlTransDetailsAcc option:selected').val() + "',Year:'" + $('#ddlTransDetailsYear option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AddTransDetailsTable('#TransDetailsTable', msg);
                        $('#btndownload').show();
                        $('#btnclearstat').show();
                        $('#btnexitstat').show();
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('TransDetailsTable');
                            $('#TransDetailsTable').hide()
                        });
                        return;
                    }
                },
                error: function () {
                    deleteRow('TransDetailsTable');
                }
            });
        }
        //        function AddTransDetailsTable(jQtable, msg)
        //       {
        //      
        //        $('#TransDetailsTable').show()
        //         deleteRow('TransDetailsTable');
        //            var table = document.getElementById(jQtable.replace('#', ''));
        //            jQtable = $(jQtable);
        //            jQtable.each(function() {
        //                var $table = $(this);
        //                // Number of td's in the last table row         
        //                var n = $('tr:last td', this).length + 1;

        //                for (var z = 0; z < msg.d.length; z++) {
        //                    var count = table.rows.length;
        //                    var tds;
        ////                    if (((z + 1) % 2) === 0)
        ////                        tds = "<tr class='odd'>";
        ////                    else
        ////                        tds = "<tr class='even'>";
        //                    if (((z + 1) % 2) === 0)
        //                         tds = "<tr style='background-color:White;'>";
        //                    else
        //                        tds = "<tr style='background-color:White;'>";
        //                    for (var i = 0; i < n+1; i++) {
        //                        switch (i) {
        //                            case 0:
        //                                tds += "<td style='width:5%;'align='center' >";
        //                                tds += count;
        //                                tds += "</td>";
        //                                break;
        //                            case 1:
        //                                tds += "<td style='width:5%;'align='center' >";
        //                                if(msg.d[z].TransType.toLowerCase()=="withdraw")
        //                                    tds += msg.d[z].Date;
        //                                else
        //                                 tds += "</td>";
        //                                break;    
        //                            case 2:
        //                                tds += "<td style='width:15%;'align='center' >";
        //                                if(msg.d[z].TransType.toLowerCase()=="withdraw"){
        //                                        if(msg.d[z].TransMode.toLowerCase()=="cheque")
        //                                        {
        //                                            tds += "By Cheque "+  msg.d[z].ChequeNo+" - "+ msg.d[z].BankName;
        //                                            
        //                                            }
        //                                            else    
        //                                                tds += "By cash ";
        //                                }
        //                                else
        //                                 tds += "</td>";
        //                                break;
        //                            case 3:
        //                                tds += "<td style='width:10%;'align='center' >";
        //                                if(msg.d[z].TransType.toLowerCase()=="withdraw")
        //                                    tds += msg.d[z].Amount;
        //                                else
        //                                tds += "</td>";
        //                                break;
        //                            case 4:
        //                                tds += "<td style='width:5%;'align='center' >";
        //                                if(msg.d[z].TransType.toLowerCase()=="withdraw")
        //                                    tds += msg.d[z].Opening;
        //                                else
        //                                 tds += "</td>";
        //                                break;
        //                            case 5:
        //                                tds += "<td style='width:5%;'align='center' >";
        //                                if(msg.d[z].TransType.toLowerCase()=="deposit")
        //                                    tds += msg.d[z].Date;
        //                                else
        //                                 tds += "</td>";
        //                                break;
        //                             case 6:
        //                                tds += "<td style='width:15%;'align='center' >";
        //                                if(msg.d[z].TransType.toLowerCase()=="deposit"){
        //                                    if(msg.d[z].TransMode=="cheque"){
        //                                            tds += "By Cheque "+ "<br/>" +  msg.d[z].ChequeNo+" | "+ msg.d[z].BankName;
        //                                    }
        //                                    else
        //                                     tds +="By cash ";
        //                                }
        //                                else
        //                                tds += "</td>";
        //                                break;
        //                             case 7:
        //                                tds += "<td style='width:10%;'align='center' >";
        //                                 if(msg.d[z].TransType.toLowerCase()=="deposit")
        //                                    tds += msg.d[z].Amount;
        //                                else
        //                                tds += "</td>";
        //                            break;
        //                            case 8:
        //                                tds += "<td style='width:10%;'align='center' >";
        //                                 if(msg.d[z].TransType.toLowerCase()=="deposit")
        //                                    tds += msg.d[z].Opening;
        //                                else
        //                                tds += "</td>";
        //                            break;
        //                        }
        //                    }
        //                    tds += '</tr>';

        //                    if ($('tbody', this).length > 0) {
        //                        $('tbody', this).append(tds);
        //                    }
        //                    else {
        //                        $(this).append(tds);
        //                    }
        //                }
        //            });
        //        }
        function cashtransdetstatement() {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/CreateCashstatementdetailsinHTML",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=CashStatement.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Information', function (r) {

                    });
                    return;
                }
            });
        }

        function bankstatement() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/CreatebankstatementdetailsinHTML",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=Statement.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Information', function (r) {

                    });
                    return;
                }
            });
        }
        function collectionstatement() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/CreatecollectionstatementdetailsinHTML",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=CollectionStatement.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Information', function (r) {

                    });
                    return;
                }
            });
        }

        function AddCashTransDetailsTable(jQtable, msg) {
//            $('#CashTransTable').show()
            deleteRow('CashTransTable');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr style='background-color:White;'>";
                    else
                        tds = "<tr style='background-color:White;'>";
                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;' align='center'>" + msg.d[z].AccountType + "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left'>" + msg.d[z].Destination + "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;' align='center'>" + msg.d[z].NewAmount + ".00</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;' align='center'>" + msg.d[z].Amount + ".00</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].balanceamount;
                                tds += ".00</td>";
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

        function AddTransDetailsTable(jQtable, msg) {

            $('#TransDetailsTable').show()
            deleteRow('TransDetailsTable');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    var tds;
                    //                    if (((z + 1) % 2) === 0)
                    //                        tds = "<tr class='odd'>";
                    //                    else
                    //                        tds = "<tr class='even'>";
                    if (((z + 1) % 2) === 0)
                        tds = "<tr style='background-color:White;'>";
                    else
                        tds = "<tr style='background-color:White;'>";
                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                //if (msg.d[z].TransType.toLowerCase() == "withdraw")
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                //                                else
                                //                                    tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;' align='center'>" + msg.d[z].Remark1 + "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:15%;'align='center' >";
                                //if (msg.d[z].TransType.toLowerCase() == "withdraw") {
                                if (msg.d[z].TransMode.toLowerCase() == "cheque") {
                                    tds += "By Cheque " + msg.d[z].ChequeNo + " - " + msg.d[z].BankName;

                                }
                                else
                                    tds += "By Cash ";
                                //}
                                //                                else
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='center' >";
                                debugger;
                                if (msg.d[z].TransType.toLowerCase() == "withdraw") {
                                    tds += msg.d[z].ORAL;
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                //tds += msg.d[z].Amount;

                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='center' >";
                                debugger;
                                if (msg.d[z].TransType.toLowerCase() == "deposit") {
                                    tds += msg.d[z].ORAL;
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                //tds += msg.d[z].Amount;

                                break;

                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                //if (msg.d[z].TransType.toLowerCase() == "withdraw")
                                tds += msg.d[z].Occupation;
                                //                                else
                                tds += "</td>";
                                break;
                            //                            case 5:                                                                                                                    
                            //                                tds += "<td style='width:5%;'align='center' >";                                                                                                                    
                            //                                if (msg.d[z].TransType.toLowerCase() == "deposit")                                                                                                                    
                            //                                    tds += msg.d[z].Date;                                                                                                                    
                            //                                else                                                                                                                    
                            //                                    tds += "</td>";                                                                                                                    
                            //                                break;                                                                                                                    
                            //                            case 6:                                                                                                                    
                            //                                tds += "<td style='width:15%;'align='center' >";                                                                                                                    
                            //                                if (msg.d[z].TransType.toLowerCase() == "deposit") {                                                                                                                    
                            //                                    if (msg.d[z].TransMode == "cheque") {                                                                                                                    
                            //                                        tds += "By Cheque " + "<br/>" + msg.d[z].ChequeNo + " | " + msg.d[z].BankName;                                                                                                                    
                            //                                    }                                                                                                                    
                            //                                    else                                                                                                                    
                            //                                        tds += "By cash ";                                                                                                                    
                            //                                }                                                                                                                    
                            //                                else                                                                                                                    
                            //                                    tds += "</td>";                                                                                                                    
                            //                                break;                                                                                                                    
                            //                            case 5:                                                                                                                    
                            //                                tds += "<td style='width:10%;'align='center' >";                                                                                                                    
                            //                                if (msg.d[z].TransType.toLowerCase() == "deposit")                                                                                                                    
                            //                                    tds += msg.d[z].Amount;                                                                                                                    
                            //                                else                                                                                                                    
                            //                                    tds += "</td>";                                                                                                                    
                            //                                break;                                                                                                                    
                            //                            case 8:                                                                                                                    
                            //                                tds += "<td style='width:10%;'align='center' >";                                                                                                                    
                            //                                if (msg.d[z].TransType.toLowerCase() == "deposit")                                                                                                                    
                            //                                    tds += msg.d[z].Opening;                                                                                                                    
                            //                                else                                                                                                                    
                            //                                    tds += "</td>";                                                                                                                    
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
                }
            });
        }

        function AddCollectionDetailsTable(jQtable, msg) {

            $('#collectionstatementdetails').show()
            deleteRow('collectionstatementdetails');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;

                    //                for (var z = 0; z < msg.d.length; z++) {
                    //                    var count = table.rows.length;
                    var tds;
                    //                    if (((z + 1) % 2) === 0)
                    //                        tds = "<tr class='odd'>";
                    //                    else
                    //                        tds = "<tr class='even'>";
                    if (((z + 1) % 2) === 0)
                        tds = "<tr style='background-color:White;'>";
                    else
                        tds = "<tr style='background-color:White;'>";
                    for (var i = 0; i < n - 2; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='center' >";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].Amount;
                            case 6:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].Occupation;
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
            jQtable.each(function () {
                debugger;
                var chash = 0;
                var cheque = 0;
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                if (msg.d[z].TransMode.toUpperCase() == "CASH") {
                                    chash += parseInt(msg.d[z].Amount);
                                    tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;";
                                    tds += "<b>" + chash + "</b>";

                                }
                                else {
                                    chash += parseInt(0.00);
                                    tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;";
                                    tds += "<b>" + chash + "</b>";
                                }
                                tds += "</td>";
                                break;
                            case 1:
                                if (msg.d[z].TransMode.toUpperCase() == "CHEQUE") {
                                    cheque += parseInt(msg.d[z].Amount);
                                    tds += "<td style='font-weight:bold;' colspan='2' align='center'>CHEQUE&emsp;&nbsp;";
                                    tds += "<b>" + cheque + "</b>";
                                }
                                else {
                                    cheque += parseInt(0.00);
                                    tds += "<td style='font-weight:bold;' colspan='2' align='center'>CHEQUE&emsp;&nbsp;" + 0.00;
                                    tds += "<b>" + cheque + "</b>";
                                }
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;";
                                tds += "<b>" + parseInt(parseInt(chash) + parseInt(cheque)) + "</b>";
                                tds += "</td>";
                                break;
                        }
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

        function btnclearstat1() {
            debugger;
            $('#TransDetailsTable').children().remove();
            $('#ddlTransDetailsBank').children().remove();
            $('#ddlTransDetailsBank').append("<option value='0'>Select</option>");
            $('#ddlTransDetailsAcc').children().remove();
            $('#ddlTransDetailsAcc').append("<option value='0'>Select</option>");
            $('#CashTransTable').children().remove();
            $('#dropdowncashyear').children().remove();
            $('#dropdowncashyear').append("<option value='0'>Select</option>");
            $('#ddlcashtypestate').children().remove();
            $('#ddlcashtypestate').append("<option value='0'>Select</option>");
            fnbindYear();
            fnGetexisting_CashType();
            $('#ddlTransDetailsYear').focus();
            $('#btncashdowntransstate').hide();
            $('#btncashcleartransstate').hide();
            $('#btncashexittransstate').hide();
        }

        function getBankDetailshtml() {
            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/ViewFile",
                data: "{}",
                dataType: "json",
                contentType: "application/json; charset/utf-8",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=BankDetails.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (r) {
                    jAlert("Error Message", "Erro message")
                }
            });
        }
        function fnbindbatchcode(radio) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            $("#ddlbatchcode").append('<option value="0">Select</option>');
                            $("#ddlbatchcode").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }

        function clearcashtrans() {
            $('#txtCashDate')[0].value = fngetDate();
            $('#txtcashamount')[0].value = 0.00;
            $('#txtDescCash')[0].value = "";
            fnGetexisting_CashType();
            $('#btndisplaycash').prop('disabled', 'disabled');
        }
        function txtaddress_onclick() {

        }

    </script>
    <input id="hiddenBranch" type="hidden" />
    <input id="hiddenIsUpdate" type="hidden" />
    <input id="hiddenCashIsUpdate" type="hidden" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Account >> Bank Account Management</span>
    <div class="form" id="dvform">
        <ul id="tabs">
            <li><a href="#BankEntry">Bank Master Entry</a></li>
            <li><a href="#CashEntry">Cash Account</a></li>
            <li><a href="#AccountEntry">Account Master Entry</a></li>
            <li><a href="#Details">Bank Details </a></li>
            <li><a href="#TransEntry">Transaction Details </a></li>
            <li><a href="#TransDetails">Bank Statement </a></li>
            <li><a href="#cashstatement">Cash Statement</a></li>
            <li><a href="#collectionstatement">Collection Statement</a></li>
            <li><a href="#AccountLink" style="display: none;">Account Linking</a></li>
        </ul>
        <div id="BankEntry" class="tab-section">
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
                            <tr>
                                <td align="right" class="Label" style="width: 35%">
                                    Name of the Bank&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtName" style="width: 40%" type="text" class="form-control input-sm"
                                        onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label" style="width: 35%">
                                    Branch&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtBranch" type="text" style="width: 40%" class="form-control input-sm"
                                        onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label" style="width: 35%">
                                    Address&nbsp;&nbsp;
                                </td>
                                <td>
                                    <textarea id="txtaddress" rows="3" cols="150" type="text" style="width: 300px" class="form-control input-sm"
                                        onfocus="DoFocus(this);" onblur="DoBlur(this);" onclick="return txtaddress_onclick()"></textarea>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label" style="width: 35%">
                                    Phone NO&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtphoneno" type="text" style="width: 300px" class="form-control input-sm"
                                        maxlength="10" onkeydown="fnNumericvalidation(this);" onfocus="DoFocus(this);"
                                        onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2">
                                    <input type="button" value="Submit" id="btnsubmit" onclick="fnSubmitBank()" class="button" />
                                    <input type="button" value="Clear" onclick="clearform(1)" class="button" />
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
        <div id="CashEntry" class="tab-section">
            <table width="100%">
                <tr>
                    <td class="header" align="center" style="height: 10px; background-color: #060613;
                        color: FloralWhite;">
                        <input id="radio3" type="radio" checked="checked" name="cashcheck" onclick="checkRadioCash(1)"
                            value="1" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;
                        <input id="radio4" type="radio" name="cashcheck" onclick="checkRadioCash(2)" value="2" />&nbsp;&nbsp;UPDATION
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%" id="tablecash1" class="data-table">
                            <tr>
                                <td align="right" class="Label" style="width: 35%">
                                    Name of Type&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtcashaccount" style="width: 40%" type="text" class="form-control input-sm"
                                        onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2">
                                    <input type="button" value="Submit" id="btnCashAccount" onclick="fnSubmitCash()"
                                        class="button" />
                                    <input type="button" value="Clear" onclick="clearform(1)" class="button" />
                                    <input class="button" id="Button10" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table id="tablecash2" class="data-table" style="width: 100%; display: none">
                            <tr align="center" style="font-weight: bold;">
                                <td style="width: 15%; font-weight: bold;">
                                    Sr.no
                                </td>
                                <td style="width: 30%; font-weight: bold;">
                                    Name Type
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <div id="AccountEntry" class="tab-section" style="display: none;">
            <table width="100%">
                <tr>
                    <td class="header" align="center" style="height: 10px;">
                        <input id="radioAccountNew" type="radio" checked="checked" name="checkAccount" value="1"
                            onclick="checkRadioAcc(1)" />&nbsp;ADDITION&nbsp;&nbsp;
                        <input id="radioAccountUpdate" type="radio" name="checkAccount" onclick="checkRadioAcc(2)"
                            value="2" />&nbsp;UPDATION
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%" id="tableAcc1" class="data-table">
                            <tr>
                                <td align="right" class="Label" style="width: 38%">
                                    Bank&nbsp;&nbsp;
                                </td>
                                <td>
                                    <select id="ddlAccBank" style="width: 200px;" class="form-control input-sm">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label" style="width: 38%">
                                    Branch&nbsp;&nbsp;
                                </td>
                                <td>
                                    <select id="ddlAccBranch" style="width: 200px;" class="form-control input-sm">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Account number&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtAccno" type="text" maxlength="16" style="width: 200px;" class="form-control input-sm"
                                        onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Account Holder Name&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtHolder" type="text" class="form-control input-sm" onfocus="DoFocus(this);"
                                        onblur="DoBlur(this);" style="width: 200px;" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Mobile No.&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtmobileno" type="text" maxlength="10" class="form-control input-sm text-lowercase"
                                        onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 200px;" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Email ID&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtemailid" type="text" class="form-control input-sm text-lowercase" onfocus="DoFocus(this);"
                                        onblur="DoBlur(this);" style="width: 200px;" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Type of account&nbsp;&nbsp;
                                </td>
                                <td>
                                    <select id="ddlAcctype" style="width: 200px" onchange="fnchangeAccounttype();" class="form-control input-sm">
                                        <option value="Select">Select</option>
                                        <option value="Current">CURRENT</option>
                                        <option value="Saving">SAVING</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    IFSC code&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtcode" type="text" maxlength="11" style="width: 200px" onfocus="DoFocus(this);"
                                        class="form-control input-sm" onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Date of Opening&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtdate" type="text" onfocus="DoFocus(this);" style="width: 200px" class="form-control input-sm"
                                        onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Opening Balance&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtbalance" type="text" onfocus="DoFocus(this);" style="width: 200px"
                                        onblur="DoBlur(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Is Active&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="chkActive" name="chkActive" type="checkbox" value="1" checked="checked" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2">
                                    <input type="button" value="Submit" id="btnsubmitacc" onclick="fnSubmitAcc()" class="button" />
                                    <input type="button" value="Clear" id="Button2" onclick="clearform(2)" class="button" />
                                    <input class="button" id="Button4" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table id="tableAcc2" class="data-table" style="width: 100%; display: none">
                            <tr align="center">
                                <td>
                                    Sr.no
                                </td>
                                <td style="width: 15%;">
                                    Bank Name
                                </td>
                                <td style="width: 15%;">
                                    Branch
                                </td>
                                <td style="width: 20%;">
                                    Account Number
                                </td>
                                <td style="width: 20%;">
                                    IFSC Code
                                </td>
                                <td style="width: 20%;">
                                    Acc. Opening Date
                                </td>
                                <td style="width: 20%;">
                                    Acc. Opening Balance
                                </td>
                                <td>
                                    Edit
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <div id="Details" class="tab-section" style="display: none;">
            <table width="100%" class="data-table">
                <tr>
                    <td align="center" class="header" colspan="2" style="height: 10px;">
                        Select The Bank To View The Details
                    </td>
                </tr>
                <tr>
                    <td class="Label" style="width: 10%" align="right">
                        Bank Name
                    </td>
                    <td style="width: 10%">
                        <select id="ddlBankBalance" style="width: 150px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <%--<td class="Label" style="width: 20%" align="right">
                        Account Number
                    </td>
                    <td>
                        <select id="ddlBankAcc" style="width: 140px" onchange="ddlBankAcc_change()">
                            <option value="0">Select</option>
                        </select>
                    </td>--%>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;">
                        <button onclick="getBankDetailshtml();" class="btn btn-primary button">
                            Download</button>
                    </td>
                </tr>
            </table>
            <table id="BankTable" class="data-table" style="width: 100%; display: none">
                <tr align="center">
                    <td>
                        Sr.no
                    </td>
                    <td style="width: 15%;">
                        Bank Name
                    </td>
                    <td style="width: 15%;">
                        Branch
                    </td>
                    <td style="width: 10%;">
                        Account Number
                    </td>
                    <td style="width: 10%;">
                        Account Type
                    </td>
                    <td style="width: 10%;">
                        IFSC Code
                    </td>
                    <td style="width: 10%;">
                        Opening Amount
                    </td>
                    <td style="width: 10%;">
                        Credit
                    </td>
                    <td style="width: 10%;">
                        Debit
                    </td>
                    <td style="width: 10%;">
                        Closing Amount
                    </td>
                </tr>
            </table>
        </div>
        <div id="TransEntry" class="tab-section" style="display: none;">
            <table width="100%">
                <tr>
                    <td class="header" align="center" style="height: 10px;">
                        <input id="radio5" type="radio" checked="checked" name="checkTrans" value="1" onclick="checkRadioTrans(1)" />&nbsp;Bank&nbsp;&nbsp;
                        <input id="radio6" type="radio" name="checkTrans" onclick="checkRadioTrans(2)" value="2" />&nbsp;Cash
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%" class="data-table" id="tblTrans">
                            <tr>
                                <td class="Label" align="right">
                                    Date&nbsp;&nbsp;
                                </td>
                                <td style="height: 5px;">
                                    <input id="txtTransDate" style="width: 100px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                                <td align="left" colspan="2" class="header">
                                    Enter transaction date.
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Transaction Type&nbsp;&nbsp;
                                </td>
                                <td align="left" style="width: 10%;">
                                    <select id="ddlTransType" style="width: 140px">
                                        <option value="withdraw">WITHDRAWAL</option>
                                        <option value="deposit">DEPOSIT</option>
                                        <%--<option value="cheque">CHEQUE BOUNCE</option>--%>
                                    </select>
                                </td>
                                <td align="right" class="Label" style="width: 25%;">
                                    Transaction Mode&nbsp;&nbsp;
                                </td>
                                <td>
                                    <select id="ddlTransMode" style="width: 150px;" onchange="fnModechange()">
                                        <option value="cash">CASH</option>
                                        <option value="cheque">CHEQUE</option>
                                        <option value="bounce">BOUNCE</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Bank Name&nbsp;&nbsp;
                                </td>
                                <td>
                                    <select id="ddlTransBank" style="width: 140px">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                                <td align="right" class="Label" style="width: 25%;">
                                    Account Number&nbsp;&nbsp;
                                </td>
                                <td>
                                    <select id="ddlTransAcc" style="width: 140px" onchange="fnDisplayCheque()">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" class="header" id="trheader">
                                </td>
                            </tr>
                            <tr id="trcheque1" style="display: none">
                                <td align="right" class="Label">
                                    Cheque Number&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtChequeNo" type="text" maxlength="6" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                                <td align="right" class="Label">
                                    Cheque Date&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtChequeDate" type="text" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr id="trcheque" style="display: none">
                                <td align="right" class="Label">
                                    Bank Name&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtBankName" type="text" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                                <td align="right" class="Label">
                                    Branch Name&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtBranchName" type="text" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Amount&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtTransAmount" type="text" onkeydown="fnNumericvalidation(this);" onblur="DoBlur(this);"
                                        onfocus="DoFocus(this);" />
                                </td>
                                <td align="right" class="Label" style="width: 25%;">
                                    Batch&nbsp;&nbsp;
                                </td>
                                <td>
                                    <select id="ddlbatchcode" style="width: 150px;" onchange="fnModechange()">
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Description&nbsp;&nbsp;
                                </td>
                                <td colspan="3">
                                    <input id="txtTransDescp" type="text" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                        style="width: 80%; height: 25px;" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="4">
                                    <input type="button" value="Submit" onclick="fnSubmitTrans()" class="button" />
                                    <input type="button" value="Clear" id="Button1" onclick="clearform(3)" class="button" />
                                    <input class="button" id="Button5" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%" class="data-table" id="tblcash">
                            <tr>
                                <td class="Label" align="right">
                                    Date&nbsp;&nbsp;
                                </td>
                                <td style="height: 5px;" colspan="2">
                                    <input id="txtCashDate" style="width: 100px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                                <%--<td align="left" colspan="2" class="header">
                                    Enter transaction date.
                                </td>--%>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Transaction Type&nbsp;&nbsp;
                                </td>
                                <td align="left" style="width: 10%;">
                                    <select id="dropcashtranstype" style="width: 140px">
                                        <option value="withdraw">WITHDRAWAL</option>
                                        <option value="deposit">DEPOSIT</option>
                                        <%--<option value="cheque">CHEQUE BOUNCE</option>--%>
                                    </select>
                                </td>
                                <td align="right" class="Label" style="width: 25%;">
                                    Amount&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtcashamount" onfocus="DoFocus(this);" onblur="DoBlur(this);" onkeydown="fnNumericvalidation(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="Label">
                                    Cash To&nbsp;&nbsp;
                                </td>
                                <td>
                                    <select id="dropCashto" style="width: 140px">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                                <td align="right" class="Label" style="width: 25%;">
                                    Description&nbsp;&nbsp;
                                </td>
                                <td>
                                    <input id="txtDescCash" type="text" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="4">
                                    <input type="button" value="Submit" onclick="fnSubmitNewCash()" class="button" />
                                    <input type="button" value="Display" id="btndisplaycash" class="button" onclick="downloadcash()"
                                        disabled="disabled" />
                                    <input type="button" value="Clear" id="Button9" onclick="clearcashtrans()" class="button" />
                                    <input class="button" id="Button11" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <div id="TransDetails" class="tab-section" style="display: none;">
            <table width="100%" class="data-table">
                <tr>
                    <td align="center" class="header" colspan="6" style="height: 10px;">
                        Select The Year for Ledger Account Details
                    </td>
                </tr>
                <tr>
                    <td class="Label" style="width: 5%" align="right" colspan="2">
                        Academic Year&nbsp;&nbsp;
                    </td>
                    <td style="width: 10%" colspan="2">
                        <select id="ddlTransDetailsYear" style="width: 150px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 15%">
                        Bank Name&nbsp;&nbsp;
                    </td>
                    <td style="width: 1%">
                        <select id="ddlTransDetailsBank" style="width: 150px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <td class="Label" style="width: 10%" align="right">
                        Account Number&nbsp;&nbsp;
                    </td>
                    <td style="width: 15%">
                        <select id="ddlTransDetailsAcc" style="width: 140px" onchange="ddlTransDetailsAcc_change()">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
            </table>
            <table id="TransDetailsTable" class="data-table" style="width: 100%; display: none">
                <%--<tr align="center" style="background: navy; color: White;">
                    <td>
                        Sr.no
                    </td>
                    <td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 10%;">
                        Particular
                    </td>
                    <td style="width: 10%;">
                        Debit
                    </td>
                    <td style="width: 10%;">
                        Closing Amount
                    </td>
                    <td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 10%;">
                        Particular
                    </td>
                    <td style="width: 10%;">
                        Credit
                    </td>
                    <td style="width: 10%;">
                        Closing Amount
                    </td>
                </tr>--%>
                <tr align="center" style="background: navy; color: White;">
                    <td>
                        Sr.no
                    </td>
                    <td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 10%;">
                        Batch
                    </td>
                    <td style="width: 10%;">
                        Particular
                    </td>
                    <td style="width: 10%;">
                        Debit
                    </td>
                    <td style="width: 10%;">
                        Credit
                    </td>
                    <td style="width: 10%;">
                        Closing Amount
                    </td>
                </tr>
            </table>
            <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
                <table style="width: 100%;">
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td class="Label" align="center" style="width: 40%; height: 25px; vertical-align: bottom;">
                            <input class="button" style="display: none;" id="btndownload" value="Download" type="button"
                                onclick="bankstatement();" />
                            <input class="button" style="display: none;" id="btnclearstat" value="Clear" type="button"
                                onclick="btnclearstat1();" />
                            <input class="button" style="display: none;" id="btnexitstat" value="Exit" type="button"
                                onclick="window.location='../Home/HomeDashboard'" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <%--cashcollection--%>
        <div id="cashstatement" class="tab-section" style="display: none;">
            <table width="100%" class="data-table">
                <tr>
                    <td align="center" class="header" colspan="6" style="height: 10px;">
                        Select The Year for Cash Account Details
                    </td>
                </tr>
                <tr>
                    <td class="Label" style="width: 5%" align="right" colspan="2">
                        Academic Year&nbsp;&nbsp;
                    </td>
                    <td style="width: 10%" colspan="2">
                        <select id="dropdowncashyear" style="width: 150px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td class="Label" align="right" style="width: 15%" colspan="2">
                        Cash Type&nbsp;&nbsp;
                    </td>
                    <td style="width: 1%" colspan="2">
                        <select id="ddlcashtypestate" style="width: 150px;" onchange="getcashstatement()">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <%--<td class="Label" style="width: 10%" align="right">
                        Account Number&nbsp;&nbsp;
                    </td>
                    <td style="width: 15%">
                        <select id="Select3" style="width: 140px" onchange="ddlTransDetailsAcc_change()">
                            <option value="0">Select</option>
                        </select>
                    </td>--%>
                </tr>
            </table>
            <table id="CashTransTable" class="data-table" style="width: 100%; display: none">
                <tr align="center" style="background: navy; color: White;">
                    <td style="width: 5%;">
                        Sr.no
                    </td>
                    <td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 10%;">
                        Cash To
                    </td>
                    <td style="width: 10%;">
                        Description
                    </td>
                    <td style="width: 10%;">
                        Debit
                    </td>
                    <td style="width: 10%;">
                        Credit
                    </td>
                    <td style="width: 10%;">
                        Balance Amount
                    </td>
                </tr>
            </table>
            <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
                <table style="width: 100%;">
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td class="Label" align="center" style="width: 40%; height: 25px; vertical-align: bottom;">
                            <input class="button" style="display: none;" id="btncashdowntransstate" value="Download"
                                type="button" onclick="cashtransdetstatement();" />
                            <input class="button" style="display: none;" id="btncashcleartransstate" value="Clear"
                                type="button" onclick="btnclearstat1();" />
                            <input class="button" style="display: none;" id="btncashexittransstate" value="Exit"
                                type="button" onclick="window.location='../Home/HomeDashboard'" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div id="collectionstatement" class="tab-section" style="display: none;">
            <table width="100%" class="data-table">
                <tr>
                    <td align="right" class="Label">
                        Acadmic Year&nbsp;&nbsp;
                    </td>
                    <td align="left" style="width: 10%;">
                        <select id="txtacadmicyear" style="width: 140px">
                            <%-- <option value="withdraw">2015-2016</option>
                            <option value="deposit">2016-2017</option>--%>
                        </select>
                    </td>
                    <td align="right" class="Label" style="width: 25%;">
                        Batch&nbsp;&nbsp;
                    </td>
                    <td>
                        <select id="ddlbatch" style="width: 150px;" onchange="fnModechange()">
                        </select>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="Label">
                        Start Date&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 145px" />
                    </td>
                    <td align="right" class="Label">
                        End Date&nbsp;&nbsp;
                    </td>
                    <td colspan="2">
                        <input id="txtendate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 145px">
                    </td>
                </tr>
                <tr>
                    <td align="right" class="Label">
                        Bank Name&nbsp;&nbsp;
                    </td>
                    <td>
                        <select id="ddlbankname" style="width: 140px">
                            <option value="0">YYY</option>
                        </select>
                    </td>
                    <td align="right" class="Label" style="width: 25%;">
                        Account Number&nbsp;&nbsp;
                    </td>
                    <td>
                        <select id="ddlaccount" style="width: 140px" onchange="fnDisplayCheque()">
                            <%--<option value="0">Select</option>--%>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="4">
                        <input type="button" value="Submit" onclick="fnSubmitCollection()" class="button" />
                        <input type="button" value="display" class="button" onclick="collectionstatement()" />
                        <input type="button" value="Clear" id="Button7" onclick="clearform(3)" class="button" />
                        <input class="button" id="Button8" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    </td>
                </tr>
            </table>
            <table id="collectionstatementdetails" class="data-table" style="width: 100%; display: none">
                <%--<tr align="center" style="background: navy; color: White;">
                    <td>
                        Sr.no
                    </td>
                    <td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 10%;">
                        Particular
                    </td>
                    <td style="width: 10%;">
                        Debit
                    </td>
                    <td style="width: 10%;">
                        Closing Amount
                    </td>
                    <td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 10%;">
                        Particular
                    </td>
                    <td style="width: 10%;">
                        Credit
                    </td>
                    <td style="width: 10%;">
                        Closing Amount
                    </td>
                </tr>--%>
                <tr align="center" style="background: navy; color: White;">
                    <td>
                        Sr.no
                    </td>
                    <td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 10%;">
                        Bank Name
                    </td>
                    <td style="width: 10%;">
                        Account Number
                    </td>
                    <td style="width: 10%;">
                        Batch
                    </td>
                    <td style="width: 10%;">
                        Credit
                    </td>
                    <td style="width: 10%;">
                        Balance
                    </td>
                    <%--<td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 10%;">
                        Particular
                    </td>
                   
                    <td style="width: 10%;">
                        Closing Amount
                    </td>--%>
                </tr>
            </table>
        </div>
        <div id="AccountLink" class="tab-section" style="display: none;">
            <table width="100%" class="data-table">
                <tr>
                    <td align="center" class="header" colspan="4" style="height: 10px;">
                        <input id="radio1" type="radio" checked="checked" name="checkAccountLink" onclick="checkRadioAccLink(1)"
                            value="1" />ADDITION
                        <input id="radio2" type="radio" name="checkAccountLink" onclick="checkRadioAccLink(2)"
                            value="2" />UPDATION
                    </td>
                </tr>
                <tr>
                    <td class="Label" style="width: 20%" align="right">
                        Bank Name
                    </td>
                    <td style="width: 10%">
                        <select id="ddlbanklink" style="width: 150px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <td class="Label" style="width: 20%" align="right">
                        Account Number
                    </td>
                    <td>
                        <select id="ddlbanklinkaccount" style="width: 140px">
                            <option value="0">Select</option>
                        </select>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="Label" align="left">
                        <input id="plus" type="button" value="+&nbsp;" onclick="ddlBankLinkAccount_change(1);"
                            style="height: 20px; width: 30px; text-align: center;" title='Add bank link details'
                            onmouseover='this.tiltle' />
                        <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow_('tbllink',1)"
                            style="height: 20px; width: 30px; text-align: center;" title='Remove checked enter details'
                            onmouseover='this.tiltle' />
                    </td>
                </tr>
            </table>
            <table id="tbllink" class="data-table" style="width: 100%; display: none">
                <tr align="center">
                    <td class="Label" style="width: 1%;" align="center">
                    </td>
                    <td>
                        Sr
                    </td>
                    <%--<td style="width: 15%;">
                        Bank Name
                    </td>--%>
                    <td style="width: 15%;">
                        Branch
                    </td>
                    <td style="width: 10%;">
                        Account Number
                    </td>
                    <td style="width: 10%;">
                        Pre Primary
                    </td>
                    <td style="width: 10%;">
                        Primary
                    </td>
                    <td style="width: 10%;">
                        Secondary
                    </td>
                </tr>
            </table>
            <table style="width: 100%;">
                <tr>
                    <td align="center">
                        <input type="button" value="Submit" onclick="fnInsertAccountLinkingDetails();" class="button" />
                        <input type="button" value="Clear" id="btnclear" onclick="clearform(6)" class="button" />
                        <input class="button" id="Button6" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
