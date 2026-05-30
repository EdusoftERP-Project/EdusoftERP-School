
<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="AccountMaster.aspx.cs" Inherits="Accounts_AccountMaster" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/Accounts/jquery.min.js" type="text/javascript"></script>
    <script src="../js/Accounts/bootstrap.min.js" type="text/javascript"></script>
    <style type="text/css">
        .style1
        {
            text-transform: capitalize;
            width: 18%;
        }
        .style2
        {
            
   
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
         .even{background-color:#E5E4E2}
    </style>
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

    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {

            FnGetSection();

            $('#txtBalance').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });

            $("#hiddendemo").hide();



            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').attr('placeholder', 'DD/MM/YYYY');
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);

            //$("#ddlBank").append("<option value='0'>--SELECT--</option>");
            $("#txtbankname").focus();
          //  $("#ddlsection").append("<option value='0'>--SELECT--</option>");





            $('#ddlBank').on('change', function () {
                Dropdownlistbind1();
            });


            $('#ddlBranch').on('change', function () {
                Dropdownlistofifsc();
            });





            if ($("#rbtAddition").is(":checked")) {
                $("#btnUpdate").hide();
                $("#btnSubmit").show();
                $("#txtbankname").focus();
                $("#tableUpdate").hide();
                $("#tableAdd").show();
            }
            else {
                $("#btnUpdate").show();
                $("#btnSubmit").hide();
                $("#tableUpdate").show();
                $("#tableAdd").hide();
            }

            $("#rbtAddition").on("click", function () {

                if ($("#rbtAddition").is(":checked")) {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#txtbankname").focus();
                    $("#hiddendemo").hide();
                    $("#tableUpdate").hide();
                    $("#tableAdd").show();
                    window.location.reload(true);
                }
                else {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#txtbankname").focus();
                    $("#tableUpdate").show();
                    $("#tableAdd").hide();
                }
            });

            $("#rbtUpdation").on("click", function () {
                if ($("#rbtUpdation").is(":checked")) {

                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#tableUpdate").show();
                    $("#tableAdd").hide();
                    DisplayAccountInformation();
                }
                else {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#txtbankname").focus();
                    $("#tableUpdate").hide();
                    $("#tableAdd").show();
                    window.location.reload(true);
                }
            });



            $("#btnSubmit").click(function () {
                debugger;

                var Isactive = "0";
                if ($('#isSelected')[0].checked == true) {
                    Isactive = "1";
                }
                else {
                    Isactive = "0";
                }
                if ($('#ddlBank').val() == "0" || $('#ddlBank').val() == 0) {
                    jAlert('Bank not selected', 'Error Message', function (r) {
                        $('#ddlBank').focus();
                    });
                    return;
                }
                if ($("#ddlBranch").val() == "0" || $("#ddlBranch").val() == "-1" || $("#ddlBranch").val() == "0") {
                    jAlert('Branch not selected.', 'Error Message', function (r) {
                        $('#ddlBranch').focus();
                    });
                    return;
                }
                if ($("#txtAccountNo").val() == "") {
                    jAlert('Account number needed.', 'Error Message', function (r) {
                        $('#txtAccountNo').focus();
                    });
                    return;
                }
                if ($("#ddlsection").val() == "") {
                    jAlert('Account holder\'s name needed.', 'Error Message', function (r) {
                        $('#ddlsection').focus();
                    });
                    return;
                }
                if ($("#txtBankMobile").val() == "" || ($("#txtBankMobile").val().length > 10 || $("#txtBankMobile").val().length < 10)) {
                    jAlert('Bank contact number not entered or invalid', 'Error Message', function (r) {
                        $('#txtBankMobile').focus();
                    });
                    return;
                }
                if ($("#txtBankemail").val() == "") {
                    jAlert('Bank email account needed.', 'Error Message', function (r) {
                        $('#txtBankemail').focus();
                    });
                    return;
                }
                if ($("#ddlaccounttype").val() == "" || $("#ddlaccounttype").val() == "-1" || $("#ddlaccounttype").val() == "0") {
                    jAlert('Account type not selected.', 'Error Message', function (r) {
                        $('#ddlaccounttype').focus();
                    });
                    return;
                }
                if ($("#txtIFSC").val() == "") {
                    jAlert('Enter IFSC Code.', 'Error Message', function (r) {
                        $('#txtIFSC').focus();
                    });
                    return;
                }
                if ($("#txtBalance").val() == "") {
                    jAlert('Opening balance needed. Enter \'0\' if theres\' no opening balance.', 'Error Message', function (r) {
                        $('#txtBalance').focus();
                    });
                    return;
                }
                else {
                    debugger; +$('#ddlBank option:selected').text() +
                    $.ajax({
                        type: "POST",
                        data: "{Bankname:'" + $('#ddlBank option:selected').text() + "',BankId: '" + $("#ddlBank").val() + "', Branch: '" + $('#ddlBranch option:selected').text() + "',AccountNo: '" + $("#txtAccountNo").val() + "',Address: '" + $("#txtAddress").val() + "', AccountHolderName: '" + $('#ddlsection option:selected').text() + "' , BankMobile: '" + $("#txtBankMobile").val() + "', BankEmail: '" + $("#txtBankemail").val() + "' ,  AccountType: '" + $("#ddlaccounttype").val() + "',IFSCCode: '" + $('#ddlifsccode option:selected').text() + "',DateOfOpening: '" + $("#txtdate").val() + "',OpeningBalance: '" + $("#txtBalance").val() + "',  IsSelected: '" + Isactive + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "', AccountHolderNameVal: '" + $('#ddlsection option:selected').val() + "'}",
                        url: "AccountMaster.aspx/NewAccountEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Account name already exists', 'Error Message', function (r) {
                                    $('#ddlBank').focus();
                                    window.location.reload(true);
                                });
                                return;
                            }
                            else {

                                debugger;
                                jAlert('New Account Added', 'Information Message', function (r) {
                                    $('#btnSubmit').prop('disabled', 'disabled');
                                    window.location.reload(true);

                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });

            // Update Button

            $("#btnUpdate").click(function () {
                var Isactive = "0";
                if ($('#isSelected')[0].checked == true) {
                    Isactive = "1";
                }
                else {
                    Isactive = "0";
                }
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{Bankname:'" + $('#ddlBank option:selected').text() + "',BankId: '" + $("#ddlBank").val() + "', Branch: '" + $('#ddlBranch option:selected').text() + "',AccountNo: '" + $("#txtAccountNo").val() + "',Address: '" + $("#txtAddress").val() + "', AccountHolderName: '" + $('#ddlsection option:selected').val() + "' , BankMobile: '" + $("#txtBankMobile").val() + "', BankEmail: '" + $("#txtBankemail").val() + "' ,  AccountType: '" + $("#ddlaccounttype").val() + "',IFSCCode: '" + $('#ddlifsccode option:selected').text() + "',DateOfOpening: '" + $("#txtdate").val() + "',OpeningBalance: '" + $("#txtBalance").val() + "',  IsSelected: '" + Isactive + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                    url: "AccountMaster.aspx/UpdateAccount",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d == "-1") {
                            jAlert('Account already exists', 'Error Message', function (r) {
                                $('#ddlBank').focus();
                            });
                            return;
                        }
                        else {

                            jAlert('Account updated', 'Information Message', function (r) {
                                $('#btnUpdate').prop('disabled', 'disabled');
                                window.location.reload(true);
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Account not updated', 'Error Message', function (r) {
                            $('#ddlBank').focus();
                        });
                    }
                });
            });


        });

        function Clear() {
            $('#btnSubmit').prop('disabled', null);
            $('#btnUpdate').prop('disabled', null);
            $("#ddlBank").val("0");
            $("#ddlBranch").val("0");
            $("#txtAccountNo").val('');
            $("#txtAddress").val('');
            $("#ddlsection").val('');
            $("#txtBankMobile").val('');
            $("#txtBankemail").val('');
            $("#ddlaccounttype").val('');
            $("#txtIFSC").val('');
            $("#txtBalance").val('');
            $("#isSelected").val('');
            $("#txtdate").val('');
        }


        function DisplayAccountInformation() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AccountMaster.aspx/DisplayAccountInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //    addTableRow('#tableUpdate', msg);

                    $("#tableUpdate").find("tbody").empty();

                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        debugger;

                        //$("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td style=' text-align:left;'>" + (index + 1) + "</td><td style=' text-align:left;'>" + obj.BankName + "</td> <td style=' text-align:left;'>" + obj.Branch + " </td><td style=' text-align:left;'>" + obj.AccountNo + "</td><td style=' text-align:left;'>" + obj.AccountType + "</td><td style=' text-align:left;'>" + obj.AccountHolderName1 + "</td> <td style=' text-align:right;'>" + obj.OpeningBalance.toFixed(2) + "</td><td style=' text-align:right;'><a href='javascript:void(0);' style='text-decoration: none;background-color:yellow;' onclick=EditAccount('" + obj.Id + "')>Edit<span  class='glyphicon glyphicon-edit'></a></td></tr>");
                        $("#tableUpdate").find("tbody").append(
                            "<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'>" +
                            "<td style='text-align:left;'>" + (index + 1) + "</td>" +
                            "<td style='text-align:left;'>" + obj.BankName + "</td>" +
                            "<td style='text-align:left;'>" + obj.Branch + "</td>" +
                            "<td style='text-align:left;'>" + obj.AccountNo + "</td>" +
                            "<td style='text-align:left;'>" + obj.AccountType + "</td>" +
                            "<td style='text-align:left;'>" + obj.AccountHolderName1 + "</td>" +
                            "<td style='text-align:right;'>" + parseFloat(obj.OpeningBalance).toFixed(2) + "</td>" +
                            "<td style='text-align:right;'>" +
                            "<a href='javascript:void(0);' style='text-decoration:none;background-color:yellow;' onclick=\"EditAccount('" + obj.AccountId + "')\">" +
                            "Edit <span class='glyphicon glyphicon-edit'></span>" +
                            "</a>" +
                            "</td>" +
                            "</tr>"
                        );


                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }


        

        function EditAccount(Id) {
            debugger;
            jConfirm('Edit Account?', 'Confirm Action', function (r) {
                if (r) {
                    EditAccount2(Id);

                }
            });
        }

        function EditAccount2(Id) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAdd").show();
            $("#tableUpdate").hide();
            $("#ddlBank").attr("disabled", true);
            //$("#ddlBranch").attr("disabled", true);
            $("#btnsubmit").val('Update');
            $("#ddlBank").focus();
            EditAccount3(Id);
        }

        //function EditAccount3(Id) {
        //    debugger;
        //    $.ajax({
        //        type: "POST",
        //        data: "{Id: '" + Id + "'}",
        //        url: "AccountMaster.aspx/EditAccount2",
        //        contentType: "application/json;charset=utf-8",
        //        dataType: "json",
        //        success: function (msg) {
        //            debugger;
        //            $("#ddlBank").val(JSON.parse(msg.d)[0].BankId);
        //            $('#ddlBranch').children('option').remove();
        //            $("#ddlBranch").append("<option Selected='Selected'>" + JSON.parse(msg.d)[0].Branch + "</option>");
        //            Dropdownlistofifsc();
        //            $("#ddlifsccode").append("<option Selected='Selected'>" + JSON.parse(msg.d)[0].IFSCCode + "</option>");
        //          //  $("#ddlBranch").val(JSON.parse(msg.d)[0].Branch);
        //            $("#txtAccountNo").val(JSON.parse(msg.d)[0].AccountNo);
        //            debugger;

        //            //$$("#ddlsection").append("<option value='' >"++"");
        //            $("#ddlsection").empty();
        //            $("#ddlsection").append("<option value='" + JSON.parse(msg.d)[0].AccountHolderName + "'>" + JSON.parse(msg.d)[0].PettyCashType + "</option>");


        //            $("#txtAddress").val(JSON.parse(msg.d)[0].Address);
        //            $("#txtBankMobile").val(JSON.parse(msg.d)[0].BankMobile);
        //            $("#txtBankemail").val(JSON.parse(msg.d)[0].BankEmail);
        //            $("#ddlaccounttype").val(JSON.parse(msg.d)[0].AccountType);
        //          //  $("#ddlifsccode ").val(JSON.parse(msg.d)[0].IFSCCode);
        //            $("#txtdate").val(JSON.parse(msg.d)[0].DateOfOpening);
        //            $("#txtBalance").val(JSON.parse(msg.d)[0].MainBalance);
        //            $("#txtid").val(JSON.parse(msg.d)[0].Id);
        //            $('#hiddenCode').val(JSON.parse(msg.d)[0].Id);
        //            if ((JSON.parse(msg.d)[0].IsSelected) == 1) {
        //                debugger;
        //                $('#isSelected').attr('checked', true);
        //            }
        //            else {
        //                debugger;
        //                $('#isSelected').attr('checked', true);
        //            }
        //            debugger;
        //            Dropdownlistbind1();

        //        },
        //        error: function (msg) {
        //            console.log(msg);
        //        }
        //    });
        //}
        function EditAccount3(Id) {
            debugger;
            $.ajax({
                type: "POST",
                url: "AccountMaster.aspx/EditAccount2",
                data: JSON.stringify({ Id: Id }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    const data = JSON.parse(msg.d)[0];

                    // ✅ Keep the existing bank dropdown, just select the value
                    $("#ddlBank").val(data.BankId);

                    // ✅ Load Branch list (if needed)
                    Dropdownlistbind1();

                    // Wait until Branch dropdown is ready
                    setTimeout(() => {
                        // Remove duplicates from Branch dropdown
                        let branchVal = data.Branch;
                        $("#ddlBranch option").each(function () {
                            if ($(this).text().trim() === branchVal) {
                                $(this).prop("selected", true);
                            }
                        });

                        // ✅ Load IFSC list after branch is set
                        Dropdownlistofifsc();

                        // Wait for IFSC dropdown to populate
                        setTimeout(() => {
                            let ifscVal = data.IFSCCode;
                            $("#ddlifsccode option").each(function () {
                                if ($(this).text().trim() === ifscVal) {
                                    $(this).prop("selected", true);
                                }
                            });
                        }, 300);
                    }, 300);

                    // ✅ Set all other fields
                    $("#txtAccountNo").val(data.AccountNo);
                    $("#ddlsection").empty().append(
                        `<option value="${data.AccountHolderName}" selected>${data.PettyCashType}</option>`
                    );
                    $("#txtAddress").val(data.Address);
                    $("#txtBankMobile").val(data.BankMobile);
                    $("#txtBankemail").val(data.BankEmail);
                    $("#ddlaccounttype").val(data.AccountType);
                    $("#txtdate").val(data.DateOfOpening);
                    $("#txtBalance").val(data.MainBalance);
                    $("#txtid").val(data.Id);
                    $("#hiddenCode").val(data.Id);

                    // ✅ Checkbox handling
                    $("#isSelected").prop("checked", data.IsSelected == 1);
                },
                error: function (err) {
                    console.error("Error in EditAccount3:", err);
                }
            });
        }

        function PromptAlert(Id) {
            debugger;
            jConfirm('Are You Sure To delete Account Name :- ' + Id + ' ?', 'Prompt for deletion', function (r) {
                debugger;
                if (r) {
                    debugger;
                    fndeletebatch(Id);
                }
            });
        }
        function fndeletebatch(Id) {
            $("#rbtUpdation").attr("checked", true);
            $("#table2").show();
            $("#table3").hide();

            $("#btnsubmit").val('Update');
            $("#ddlBank").focus();
            $("#btnInsertBank").attr("disabled", true);
            fndeletebatch1(Id);
        }

        function FnGetSection() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AccountMaster.aspx/Getsection",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlsection").empty();

                $("#ddlsection").append("<option value='0'>--SELECT--</option>");


                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlsection").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Section cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }





        function fndeletebatch1(Id) {
            debugger;
            $.ajax(
               {
                   type: "POST",
                   url: "AccountMaster.aspx/Deletebatch",
                   data: "{Id:'" + Id + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {

                       jAlert('Account deleted successfully', 'Record deleted', function (r) {
                           window.location.reload();
                       });

                   },
                   error: function (msg) {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }

        function Dropdownlistbind1() {
            debugger;
            $.ajax({
                type: "POST",
                url: "AccountMaster.aspx/DropdownlistForBranch",
                data: "{Id:'" + $("#ddlBank").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                   // $('#ddlBranch').children('option').remove();
                    $("#ddlBranch").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlBranch").append("<option value='" + obj.id + "'>" + obj.branch + "</option>");

                    });
                    if ($('input[name=rbtUpdation]:checked').val() == 2) {
                        $("#ddlBranch").val(JSON.parse(msg.d)[0].branch);
                    }
                },
                error: function (result) {
                    alert("error");ss
                }
            });
        }

        function Dropdownlistofifsc() {
            debugger;
            $.ajax({
                type: "POST",
                url: "AccountMaster.aspx/Dropdownlistofifsc",
                data: "{ifsc:'" + $("#ddlBranch").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#ddlifsccode').children('option').remove();
                    // $("#ddlBranch").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlifsccode").append("<option value='" + obj.id + "'>" + obj.IFSCCode + "</option>");

                    });
//                    if ($('input[name=rbtUpdation]:checked').val() == 2) {
//                        $("#ddlBranch").val(JSON.parse(msg.d)[0].branch);
//                    }
                },
                error: function (result) {
                    alert("error"); ss
                }
            });
        }

        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankMaster.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").empty();
                    $("#ddlBank").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.ID + "'>" + obj.BANKNAME + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        GetBankList();




    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Account Master </span>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center" style=" background-color: darkcyan;">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
               <span style=" font-family:Book Antiqua; text-transform:capitalize;">ADD</span>  &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" /><span style=" font-family:Book Antiqua;text-transform:capitalize;">UPDATE</span>
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr id="hiddendemo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                    readonly="readonly" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Bank Name
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlBank" class="form-control input-sm" style="width: 200px;">
                     
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Branch
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlBranch" class="form-control input-sm" style="width: 200px;">
                 <%-- <option value="0">--Select--</option>--%>
                </select>
            </td>
        </tr>
          <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                IFSC Code
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlifsccode" class="form-control input-sm" style="width: 200px;">
                <%--   <option selected="selected" value="0">--Select--</option>--%>
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Account No.
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtAccountNo" />
            </td>
        </tr>
          <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Address
            </td>
            <td>
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtAddress"></textarea>
            </td>
        </tr>

                <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Account Holder Name
            </td>
            <td>
                <select class="form-control input-sm" id="ddlsection" style="width: 200px; text-transform: capitalize;">
<%--                    <option value="0">--Select--</option>--%>
                </select>
            </td>
        </tr>


<%--        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 1px;">
                Account Holder Name
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtAccholder" />
            </td>
        </tr>--%>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Bank Mobile No.
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtBankMobile"  maxlength=10/>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Bank Email
            </td>
            <td>
                <input type="text" style="width: 250px; text-transform: lowercase;" class="form-control input-sm"
                    id="txtBankemail" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Account Type
            </td>
            <td>
                <select id="ddlaccounttype" class="form-control input-sm" style="max-width: 30%;
                    float: left; text-transform: capitalize;">
                    <option selected="selected" value="0">--Select--</option>
                    <option value="1">SAVING</option>
                    <option value="2">CURRENT</option>
                </select>
            </td>
        </tr>
        <%--<tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                IFSC Code
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtIFSC" />
            </td>
        </tr>--%>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Opening Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Opening Balance
            </td>
            <td>
             <input type="text"   class="form-control input-sm" id="txtBalance" style="width: 200px;" placeholder="0.00" onkeydown="fnNumericvalidation1(this);"/>
                <%--<input type="text" style="width: 200px;" class="form-control input-sm" id="txtBalance" step=".01" onchange="addZeroes(this)" />--%>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="checkbox" id="isSelected" checked="checked" />
                <label class="style1" for="isSelected">
                    Is Active</label>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" style=" font-family:Book Antiqua;" class="btn btn-success" id="btnSubmit" value="Submit" />
                <input type="button" style=" font-family:Book Antiqua;" class="btn btn-success" id="btnUpdate" value="Update" />
                <input type="button" style=" font-family:Book Antiqua;" class="btn btn-info" id="btnClear" value="Clear" onclick="Clear()" />
                <input type="button" style=" font-family:Book Antiqua;" class="btn btn-warning" id="btnExit" value="Exit" onclick="window.location='../Home/HomeDashboard'"/>
            </td>
        </tr>
    </table>
    <table style="/*width: 100%;*/" class="data-table" id="tableUpdate" align="center"
        border="0">
        <thead>
      <tr style="width: 70%; color:Blue;">
                <td style="width: 1%; text-transform:capitalize; text-align:center;">
                    Sr No.
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center; ">
                    Bank Name
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center;">
                    Branch Name
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center;">
                    Account No.
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center;">
                    Account Type
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center;">
                    Account Holder Name	
                </td>

                <td style="width: 2%;text-transform:capitalize; text-align:right;">
                    Opening Balance
                </td>

                <td style="width: 2%;text-transform:capitalize; text-align:right;">
                    Edit
                </td>
               
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>
