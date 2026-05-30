<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Cash_Account.aspx.cs" Inherits="Account_Cash_Account" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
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
            $("#hiddendemo").hide();
           
            $("#btnSubmit").hide();
            $("#ddlBank").append("<option value='0'>--SELECT--</option>");

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $("#txtbankname").focus();

            $("#newname").hide();

            $("#txtbranch").hide();
            if ($("#rbtAddition").is(":checked")) {
                $("#btnUpdate").hide();
                $("#btnSubmit").hide();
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
                    $("#btnSubmit").hide();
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
                    $("#btnSubmit").hide();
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
                        data: "{Accountname: '" + $("#txtBankName").val() + "'}",
                        url: "Cash_Account.aspx/NewBankEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d == "-1") {
                                $("#btnSubmit").hide();
                                jAlert('Bank name already exists', 'Warning Message', function (r) {
                                    $("#btnInsertBank").trigger("click");
                                });
                            }
                            else {
                                jAlert('New Bank Added.', 'Information Message', function (r) {
                                    GetBankList();
                                    $("#btnSubmit").hide();
                                });
                            }
                        },
                        error: function (msg) {
                            $("#btnSubmit").hide();
                            jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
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

//            $("#btnSubmit").click(function () {
//                debugger;
//                if ($('#ddlBank').val() == "0" || $('#ddlBank').val() == 0) {
//                    jAlert('Bank name not selected', 'Error Message', function (r) {
//                        $('#ddlBank').focus();
//                    });
//                    return;
//                }
//                else {
//                    debugger;
//                    $.ajax({
//                        type: "POST",
//                        data: "{BankName: '" + $("#ddlBank").val() + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtid").val() + "'}",
//                        url: "Cash_Account.aspx/NewBankMasterEntry",
//                        contentType: "application/json;charset=utf-8",
//                        dataType: "json",
//                        success: function (msg) {

//                            if (msg.d == "-1") {
//                                jAlert('Bank name already exists', 'Error Message', function (r) {
//                                    $('#ddlBank').focus();
//                                });
//                                return;
//                            }
//                            else {
//                                jAlert('New Branch Added', 'Information Message', function (r) {
//                                    Clear();
//                                });
//                                return;
//                            }
//                        },
//                        error: function (msg) {
//                            jAlert('Bank not updated', 'Error Message', function (r) {
//                                $('#ddlBank').focus();
//                            });
//                            // console.log(msg);
//                        }
//                    });
//                }
//            });

            $("#btnUpdate").click(function () {
                debugger;
               
                if ($("#txtbranch").val() == "") {
                    debugger;
                    jAlert('Branch name required.', 'Error Message', function (r) {
                        $('#txtbranch').focus();
                    });
                    return;
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $("#ddlBank").val() + "', Branch: '" + $("#txtbranch").val() + "',val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtid").val() + "'}",
                        url: "Cash_Account.aspx/UpdateBank",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            if (msg.d == "-1") {
                                jAlert('Account already exists', 'Error Message', function (r) {
                                    $('#ddlBank').focus();
                                });
                                return;
                            }
                            else {
                                jAlert('Account updated', 'Information Message', function (r) {
                                    Clear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            debugger;
                            jAlert('Account not updated', 'Error Message', function (r) {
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
            location.reload();
        }



        function DisplayBranchInformation() {

            $.ajax({
                type: "POST",
                data: "{}",
                url: "Cash_Account.aspx/DisplayBranchInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#table3").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {

                        $("#table3").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Id + " </td><td>" + obj.Cash_Account + "</td> <td><a href='javascript:void(0);' style='text-decoration: none; background-color:yellow;' onclick=EditBranch('" + obj.Id + "')>Edit</a></td> <td> <a href='javascript:void(0);' style='text-decoration: none; background-color:red;'onclick=deleteBranch('" + obj.Id + "')>Delete</a>&nbsp; </td> </tr>");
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
            jConfirm('Edit Branch?', 'Confirm Action', function (r) {
                if (r) {
                    EditBranch2(Id);
                }
            });
        }
        function deleteBranch(Id) {
            jConfirm('Delete Account?', 'Confirm Action', function (r) {
                if (r) {
                    deleteBranch1(Id);
                }
            });
        }

        function deleteBranch1(Id) {
            $("#rbtUpdation").attr("checked", true);
            $("#table2").show();
            $("#table3").hide();

            $("#btnsubmit").val('Update');
            $("#ddlBank").focus();
            $("#btnInsertBank").attr("disabled", true);
            deleteBranch1(Id);
        }
        function deleteBranch1(Id) {
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "Cash_Account.aspx/deleteBranch1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        debugger;
                        jAlert('Record Has Deleted', 'Information message', function (r) {
                        });
                       
                    }
                },
                error: function (msg) {
                    console.log(msg);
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
                url: "Cash_Account.aspx/EditBranch2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtbranch").show();
                    $("#ddlBank").val(JSON.parse(msg.d)[0].Cash_Account);
                    $("#ddlBank").hide();
                    $("#name").hide();
                    $("#newname").show();
                    $("#txtbranch").val(JSON.parse(msg.d)[0].Cash_Account);
                    $("#txtid").val(JSON.parse(msg.d)[0].id);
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
                url: "Cash_Account.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").empty();
                    $("#ddlBank").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.Id + "'>" + obj.Cash_Account + "</option>");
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
    <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Cash Account Master </span>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                <span style=" font-family:Book Antiqua;">ADDITION</span> &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" /><span style=" font-family:Book Antiqua;">UPDATION</span>
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="data-table" id="table2" align="center"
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
        <tr id="name">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Name of Type
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <%--<input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtbankname" />--%>
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 200px;">
                            <select id="ddlBank" class="form-control input-sm" style="width: 200px;">
                            </select>
                        </td>
                        <td style="padding-left: 10px; font-size: 1em; font-weight: bold;">
                            <button type="button" class="btn btn-success" data-toggle="modal" id="btnInsertBank"
                                data-target="#myModal">
                                (+ NEW Account)</button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
     <tr id="newname">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                New Name
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtbranch" />
            </td>
        </tr>
     <%--      <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Address
            </td>
            <td>
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtAddress"></textarea>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Contact Number
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="number" style="width: 125px;" class="form-control input-sm" id="txtContact" />
            </td>
        </tr>--%>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-success" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-info" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-warning" id="btnExit" value="EXIT" onclick="window.location='../Home/HomPg.aspx'" />
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="data-table" id="table3" align="center"
        border="0">
        <thead>
            <tr style="width: 70%; color:Blue;">
                <td style="width: 1%;">
                    Sr.No
                </td>
                <td style="width: 2%;">
                   Account ID
                </td>
                <td style="width: 2%;">
                    Account Name
                </td>
             
                <td style="width: 2%;">
                    Edit
                </td>
                <td style="width: 2%;">
                    Delete
                </td>
            </tr>
        </thead>
        <tbody>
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
                    <h4 class="modal-title">
                        Add Account</h4>
                </div>
                <div class="modal-body">
                    <p>
                        Enter Account Name</p>
                    <input type="text" class="form-control input-md" id="txtBankName" />
                    <div id="lblBankError" class="text-danger" style="font-weight: bold; text-transform: uppercase;">
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnAddBank" class="btn btn-success" data-dismiss="modal">
                        Add Account</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

