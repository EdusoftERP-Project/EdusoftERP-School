<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BankMaster.aspx.cs" Inherits="Account_BankMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%--==========================================================Javascript====================================================================--%>
 <%--   <!-- Bootstrap CSS -->
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">



    <!-- Bootstrap JS after jQuery -->
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>--%>


    <script type="text/javascript">
        $(document).ready(function () {
            $("#hiddendemo").hide();
            //$("#ddlBank").append("<option value='0'>--SELECT--</option>");

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $("#txtbankname").focus();


            if ($("#rbtAddition").is(":checked")) {
                $("#btnUpdate").hide();
                $("#btnSubmit").show();
                $("#txtbankname").focus();
                $("#table3").hide();
                $("#table2").show();
            }
            else {
                $("#btnUpdate").show();
                $("#btnSubmit").hide();

                $("#table3").show();
                $("#table2").hide();
            }

            $("#rbtAddition").on("click", function () {
                if ($("#rbtAddition").is(":checked")) {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#txtbankname").focus();
                    $("#hiddendemo").hide();
                    $("#table3").hide();
                    $("#table2").show();
                    $("#btnInsertBank").attr("disabled", false);
                }
                else {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#txtbankname").focus();
                    $("#table3").show();
                    $("#table2").hide();
                }
            });

            $("#rbtUpdation").on("click", function () {
                if ($("#rbtUpdation").is(":checked")) {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#hiddendemo").show();
                    $("#table3").show();
                    $("#table2").hide();

                    DisplayBranchInformation();

                }
                else {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#txtbankname").focus();
                    $("#table3").hide();
                    $("#table2").show();
                }
            });

            $("#btnInsertBank").click(function () {
                // Reset the textbox value
                $("#txtBankName").val('');
                $("#txtBankName").focus();
            });

            $("#btnAddBank").click(function () {
                if ($("#txtBankName").val() != "") {
                    debugger;
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $("#txtBankName").val() + "'}",
                        url: "BankMaster.aspx/NewBankEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d == "-1") {
                                jAlert('Bank name already exists', 'Warning Message', function (r) {
                                    $("#btnInsertBank").trigger("click");
                                });
                            }
                            else {
                                jAlert('New Bank Added.', 'Information Message', function (r) {
                                    GetBankList();
                                });
                            }
                        },
                        error: function (msg) {
                            jAlert('Bank cannot be added. Try again.', 'Alert!!', function (r) {
                            });
                        }
                    });
                }
                else {
                    jAlert('Bank name cannot be blank', 'Warning Message', function (r) {
                        $("#btnInsertBank").trigger("click");
                    });
                }
            });

            $("#btnSubmit").click(function () {
                debugger;
                if ($('#ddlBank').val() == "0" || $('#ddlBank').val() == 0) {
                    jAlert('Bank name not selected', 'Alert!!', function (r) {
                        $('#ddlBank').focus();
                    });
                    return;
                }
                if ($("#txtbranch").val() == "") {
                    jAlert('Branch name required.', 'Alert!!', function (r) {
                        $('#txtbranch').focus();
                    });
                    return;
                }
                if ($("#txtifsccode").val() == "") {
                    jAlert('IFSC CODE  required.', 'Alert!!', function (r) {
                        $('#txtifsccode').focus();
                    });
                    return;
                }
                if ($("#txtAddress").val() == "") {
                    jAlert('Branch Address required.', 'Alert!!', function (r) {
                        $('#txtAddress').focus();
                    });
                    return;
                }
                if ($("#txtContact").val() == "" || ($("#txtContact").val().length > 10 || $("#txtContact").val().length < 10)) {
                    debugger;
                    jAlert('Mobile Number missing or invalid.', 'Alert!!', function (r) {
                        $('#txtContact').focus();
                    });
                    return;
                }
                else {
                    //               let val = $(element).val().split('-').join('');   // Remove dash (-) if mistakenly entered.

                    //        let finalVal = val.match(/.{1,3}/g).join('-');    // Add (-) after 3rd every char.
                    //        $(element).val(finalVal);		// Update the input box.
                    debugger;
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $('#ddlBank option:selected').text() + "', Branch: '" + $("#txtbranch").val() + "',IFSC: '" + $("#txtifsccode")[0].value + "' ,Address: '" + $("#txtAddress")[0].value + "', ContactNumber: '" + $("#txtContact")[0].value + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                        url: "BankMaster.aspx/NewBankMasterEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d == "-1") {
                                jAlert('Branch Already Exist', 'Alert!!', function (r) {
                                    $('#ddlBank').focus();
                                });
                                return;
                            }
                            else {
                                jAlert('New Branch Added', 'Information Message', function (r) {
                                    Clear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Branch not updated', 'Alert!!', function (r) {
                                $('#ddlBank').focus();
                            });
                            // console.log(msg);
                        }
                    });
                }
            });

            $("#btnUpdate").click(function () {
                debugger;
                if ($('#ddlBank').val() == "0" || $('#ddlBank').val() == 0) {
                    jAlert('Bank name not selected', 'Alert!!', function (r) {
                        $('#ddlBank').focus();
                    });
                    return;
                }
                if ($("#txtbranch").val() == "") {
                    debugger;
                    jAlert('Branch name required.', 'Alert!!', function (r) {
                        $('#txtbranch').focus();
                    });
                    return;
                }
                if ($("#txtAddress").val() == "") {
                    debugger;
                    jAlert('Branch Address required.', 'Alert!!', function (r) {
                        $('#txtAddress').focus();
                    });
                    return;
                }
                if ($("#txtContact").val() == "" || ($("#txtContact").val().length > 10 || $("#txtContact").val().length < 10)) {
                    debugger;
                    jAlert('Mobile Number missing or invalid.', 'Alert!!', function (r) {
                        $('#txtContact').focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $("#ddlBank").val() + "', Branch: '" + $("#txtbranch").val() + "',Address: '" + $("#txtAddress").val() + "', ContactNumber: '" + $("#txtContact")[0].value + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtid").val() + "'}",
                        url: "BankMaster.aspx/UpdateBank",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d == "-1") {
                                jAlert('Bank already exists', 'Alert!!', function (r) {
                                    $('#ddlBank').focus();
                                });
                                return;
                            }
                            else {
                                jAlert('Bank updated', 'Information Message', function (r) {

                                    $('#btnUpdate').attr('disabled', 'disabled');
                                    Clear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            debugger;
                            jAlert('Bank not updated', 'Alert!!', function (r) {
                                $('#ddlBank').focus();
                            });
                        }
                    });
                }
            });

        });


        // clear command
        function Clear() {
            //            $("#ddlBank").val("0");
            //            $("#txtbranch").val('');
            //            $("#txtAddress").val('');
            //            $("#txtContact").val('');
            //location.reload();
            window.location.href = window.location.pathname;
        }



        function DisplayBranchInformation() {

            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankMaster.aspx/DisplayBranchInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                //success: function (msg) {
                //    console.log(msg);
                //    $("#table3").find("tbody").empty();
                //    var data = JSON.parse(msg.d);
                //    $.each(data, function (index, obj) {

                //        $("#table3").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.BankName + "</td> <td>" + obj.branch + " </td><td>" + obj.address + "</td><td>" + obj.contactnumber + "</td>  <td> <a href='javascript:void(0);' style='text-decoration: none;background-color:red;'onclick=PromptAlert('" + obj.Id + "')>Delete<span  class='glyphicon glyphicon-trash'></a>&nbsp; </td><td><a href='javascript:void(0);' style='text-decoration: none; background-color:yellow;' onclick=EditBranch('" + obj.Id + "')>Edit<span class='glyphicon glyphicon-edit'></a></td></tr>");
                //    });
                //},
                success: function (msg) {
                    console.log(msg);
                    var $table = $("#table3");
                    $table.find("thead").empty();
                    $table.find("tbody").empty();

                    var data = JSON.parse(msg.d);

                    // 👇 Table Header (with Select All)
                    $table.find("thead").append(`
        <tr style="color: Blue;">
            <td style="width: 2%; text-align:center;">
                <input type="checkbox" id="selectAllBanks" />
            </td>
            <td style="width: 1%;">Sr.No</td>
            <td style="width: 2%;">Bank Name</td>
            <td style="width: 2%;">Branch Name</td>
            <td style="width: 5%;">Address</td>
            <td style="width: 2%;">Contact No</td>
            <td style="width: 2%;">Delete</td>
            <td style="width: 2%;">Update</td>
        </tr>
    `);

                    // 👇 Table Rows
                    $.each(data, function (index, obj) {
                        $table.find("tbody").append(
                            "<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'>" +
                            "<td style='text-align:center;'><input type='checkbox' class='bank-checkbox' value='" + obj.Id + "' /></td>" +
                            "<td>" + (index + 1) + "</td>" +
                            "<td>" + obj.BankName + "</td>" +
                            "<td>" + obj.branch + "</td>" +
                            "<td>" + obj.address + "</td>" +
                            "<td>" + obj.contactnumber + "</td>" +
                            "<td><a href='javascript:void(0);' style='text-decoration:none;background-color:red;' onclick=PromptAlert('" + obj.Id + "')>Delete<span class='glyphicon glyphicon-trash'></span></a></td>" +
                            "<td><a href='javascript:void(0);' style='text-decoration:none;background-color:yellow;' onclick=EditBranch('" + obj.Id + "')>Edit<span class='glyphicon glyphicon-edit'></span></a></td>" +
                            "</tr>"
                        );
                    });

                    // 👇 Add Transfer Button Row
                    $table.find("tbody").append(`
        <tr>
            <td colspan="8" style="text-align:center; padding: 10px;">
                <button type="button" id="btnTransferBank" class="btn btn-primary"
                    style="background-color: #007bff; color: white; border: none; padding: 8px 20px; border-radius: 5px; cursor: pointer; font-weight: 500;">
                    Transfer Bank
                </button>
            </td>
        </tr>
    `);

                    // 👇 Select All checkbox behavior
                    $(document).off("change", "#selectAllBanks").on("change", "#selectAllBanks", function () {
                        $(".bank-checkbox").prop("checked", $(this).prop("checked"));
                    });

                    // 👇 Optional: Uncheck "Select All" if one is unchecked
                    $(document).off("change", ".bank-checkbox").on("change", ".bank-checkbox", function () {
                        if (!$(this).prop("checked")) {
                            $("#selectAllBanks").prop("checked", false);
                        } else if ($(".bank-checkbox:checked").length === $(".bank-checkbox").length) {
                            $("#selectAllBanks").prop("checked", true);
                        }
                    });

                    $(document).off("click", "#btnTransferBank").on("click", "#btnTransferBank", function () {
                        transferBanksToNextYear();
                    });


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }

        function EditBranch(Id) {
            jConfirm('Edit Bank?', 'Confirm Action', function (r) {
                if (r) {
                    EditBranch2(Id);
                }
            });
        }


        function EditBranch2(Id) {
            $("#rbtUpdation").attr("checked", true);
            $("#table2").show();
            $("#table3").hide();

            $("#btnsubmit").val('Update');
            $("#ddlBank").focus();
            $("#btnInsertBank").attr("disabled", true);
            EditBranch3(Id);
        }

        //        hiddenCode
        function EditBranch3(Id) {
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "BankMaster.aspx/EditBranch2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    console.log(msg);
                    //$('#ddlBank').children('option').remove();
                    $("#ddlBank").append("<option>" + (JSON.parse(msg.d)[0].bankName) + "</option>");
                    $("#ddlBank").val(JSON.parse(msg.d)[0].bankName);
                    $("#txtbranch").val(JSON.parse(msg.d)[0].branch);
                    $("#txtAddress").val(JSON.parse(msg.d)[0].address);
                    $("#txtContact").val(JSON.parse(msg.d)[0].contactnumber);
                    $("#txtid").val(JSON.parse(msg.d)[0].id);
                    $("#txtifsccode").val(JSON.parse(msg.d)[0].IFSCCode);

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function PromptAlert(Id) {
            debugger;
            jConfirm('Are you sure to delete Bank Name :- ' + Id + ' ?', 'Prompt for deletion', function (r) {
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

        function fndeletebatch1(Id) {
            debugger;
            $.ajax(
                {
                    type: "POST",
                    url: "BankMaster.aspx/Deletebatch",
                    data: "{Id:'" + Id + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d =="1" ) {
                            jAlert('Department deleted successfully', 'Record deleted', function (r) {
                                //window.location.reload();
                                window.location.href = window.location.pathname;
                            });
                        }                       
                        else if (msg.d == "-1")
                        {
                            jAlert('Department can not deleted successfully', 'Record deleted', function (r) {
                                //window.location.reload();
                                window.location.href = window.location.pathname;
                            });
                        }
                        else {
                            jAlert('something went wrong please try again after sometime', 'Record deleted', function (r) {
                                //window.location.reload();
                                window.location.href = window.location.pathname;
                            });
                        }

                    },
                    error: function (msg) {
                        jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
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
                    jAlert('Bank cannot be added. Try again.', 'Alert!!', function (r) {
                    });
                }
            });
        }

        GetBankList();

        function transferBanksToNextYear() {
            var selectedIds = [];
            $(".bank-checkbox:checked").each(function () {
                selectedIds.push($(this).val()); // keep as string
            });

            if (selectedIds.length === 0) {
                alert("Please select at least one bank.");
                return;
            }

            // 🔹 Join IDs as comma-separated string
            var idString = selectedIds.join(',');

            $.ajax({
                type: "POST",
                url: "BankMaster.aspx/TransferBanksToNextYear",
                data: JSON.stringify({ Id: idString }), // <-- match backend parameter name
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    alert(response.d); // success message from backend
                    DisplayBranchInformation(); // refresh table
                },
                error: function (xhr, status, error) {
                    alert("Error: " + error);
                }
            });
        }



    </script>
    <%--================================================================HTML========================================================================--%>
    <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">Account >> Bank Master </span>
    <table style="width: 90%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center" style="background-color: darkcyan; font-size: 16px;">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <span style="font-family: Book Antiqua;">ADD &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" /><span style="font-family: Book Antiqua;"> UPDATE
            </td>
        </tr>
    </table>
    <table style="width: 90%;" class="data-table" id="table2" align="center"
        border="0">
        <tr id="hiddendemo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                    readonly="readonly" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Bank Name
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <%--<input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtbankname" />--%>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 200px;">
                            <select id="ddlBank" class="form-control input-sm" style="width: 200px; padding-right: 10px; padding: 0px;">
                            </select>
                        </td>
                        <td style="padding-left: 10px; font-size: 1em; font-weight: bold;">
                            <button type="button" class="btn btn-success" data-toggle="modal" id="btnInsertBank"
                                data-target="#myModal">
                                (+ NEW BANK)</button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Branch
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtbranch" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">IFSC Code
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtifsccode" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Address
            </td>
            <td>
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtAddress"></textarea>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Mobile Number
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input id="txtContact" style="width: 125px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                    maxlength="10" onkeydown="fnNumericvalidation1(this);" />
                <%-- <input type="number"  style="width: 125px;" class="form-control input-sm" id=""    maxlength="10"/>--%>
            </td>
        </tr>
        <tr>
            <td class="style1" colspan="4" style="text-align: center;">
                <input type="button" style="font-family: Book Antiqua;" class="btn btn-primary" id="btnSubmit" value="Submit" />
                <input type="button" style="font-family: Book Antiqua;" class="btn btn-primary" id="btnUpdate" value="Update" />
                <input type="button" style="font-family: Book Antiqua;" class="btn btn-info" id="btnclear" value="Clear" onclick="Clear()" />
                <input type="button" style="font-family: Book Antiqua;" class="btn btn-warning" id="btnexit" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <%-- <table style="width: 90%;" class="data-table" id="table3" align="center"
        border="0">
        <thead>
            <tr style="color: Blue;">
                <td style="width: 1%;">Sr.No
                </td>
                <td style="width: 2%;">Bank Name
                </td>
                <td style="width: 2%;">Branch Name
                </td>
                <td style="width: 5%;">Address
                </td>
                <td style="width: 2%;">Contact NO
                </td>
                <td style="width: 2%;">Delete
                </td>
                <td style="width: 2%;">Update
                </td>
                <%-- <td style="width: 2%;">
                    Delete
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>--%>
    <table style="width: 90%;" class="data-table" id="table3" align="center" border="0">
        <thead>
            <tr style="color: Blue;">
                <td style="width: 1%;">Sr.No</td>
                <td style="width: 2%;">Bank Name</td>
                <td style="width: 2%;">Branch Name</td>
                <td style="width: 5%;">Address</td>
                <td style="width: 2%;">Contact NO</td>
                <td style="width: 2%;">Delete</td>
                <td style="width: 2%;">Update</td>
            </tr>
        </thead>
        <tbody>
            <!-- dynamically loaded rows go here -->

            <!-- Transfer Bank Button Row -->
            <tr>
                <td colspan="7" style="text-align: right; padding: 10px;">
                    <asp:Button ID="btnTransferBank" runat="server" Text="Transfer Bank"
                        CssClass="btn btn-primary"
                        Style="background-color: #007bff; color: white; border: none; padding: 8px 16px; border-radius: 5px; cursor: pointer;" />
                </td>
            </tr>
        </tbody>
    </table>

    <!-- Modal -->
    <div class="modal fade" id="myModal" role="dialog">
        <div class="modal-dialog modal-sm">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        &times;</button>
                    <h4 class="modal-title">Add Bank</h4>
                </div>
                <div class="modal-body">
                    <p>
                        Enter bank name
                    </p>
                    <input type="text" class="form-control input-md" id="txtBankName" autocomplete="off"/>
                    <div id="lblBankError" class="text-danger" style="font-weight: bold; text-transform: uppercase;" >
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnAddBank" class="btn btn-success" data-dismiss="modal">
                        Add Bank</button>
                </div>
            </div>
        </div>
    </div>

</asp:Content>

