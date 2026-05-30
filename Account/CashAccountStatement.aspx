<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CashAccountStatement.aspx.cs" Inherits="Account_CashAccountStatement" %>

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
            GetAY();
           // DisplayBranchInformation();
            $("#btnSubmit").show();
            $("#ddlBank").append("<option value='0'>--SELECT--</option>");
            $("#txtbankname").focus();

            $("#newname").show();
            $("#table3").hide();

            $("#btnSubmit").hide();
            $("#txtbankname").focus();
            $("#hiddendemo").hide();
            $("#table3").hide();
            $("#table2").show();
            $("#btnInsertBank").attr("disabled", false);

            $("#txtbranch").hide();
            $("#btnInsertBank").click(function () {
                // Reset the textbox value
                $("#txtBankName").val('');
                $("#txtBankName").focus();
            });

//            $("#btnAddBank").click(function () {
//                if ($("#txtBankName").val() != "") {
//                    debugger;
//                    $.ajax({
//                        type: "POST",
//                        data: "{Accountname: '" + $("#txtBankName").val() + "'}",
//                        url: "CashAccountStatement.aspx/NewBankEntry",
//                        contentType: "application/json;charset=utf-8",
//                        dataType: "json",
//                        success: function (msg) {
//                            if (msg.d == "-1") {
//                                $("#btnSubmit").hide();
//                                jAlert('Bank name already exists', 'Warning Message', function (r) {
//                                    $("#btnInsertBank").trigger("click");
//                                });
//                            }
//                            else {
//                                jAlert('New Bank Added.', 'Information Message', function (r) {
//                                    GetBankList();
//                                    $("#btnSubmit").hide();
//                                });
//                            }
//                        },
//                        error: function (msg) {
//                            $("#btnSubmit").hide();
//                            jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
//                            });
//                        }
//                    });
//                }
//                else {
//                    jAlert('Bank name cannot be blank', 'Warning Message', function (r) {
//                        $("#btnInsertBank").trigger("click");
//                    });
//                }
//            });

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
            //                        url: "CashAccountStatement.aspx/NewBankMasterEntry",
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

           
                
 

        });


        // clear command
        function Clear() {

            location.reload();
        }



        function DisplayBranchInformation() {
            debugger;
            $('#table3').show();
            $.ajax({
                type: "POST",
                data: "{BankName: '" + $("#ddlBank")[0].value + "',Name:'" + $('#ddlBank option:selected').val() + "',AcadmicYear:'" + $('#ddlAcademic').val() + "'}",
                url: "CashAccountStatement.aspx/DisplayBranchInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //$("#table3").find("tbody").empty();
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow($('#table3'), msg);
                            //$('#rbtdaily').attr('disabled', 'disabled');
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                            });
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {

                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }

        function addTableRow(jQtable, msg) {
            debugger;
            deleteRow('table3');
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                for (var z = 0; z < msg.d.length; z++) {
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr class=''>";
                    else
                        tds = "<tr class=''>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='left' >";
                                //tds += msg.d[z].StudentCode;
                                if (z == 0)
                                    tds += msg.d[z].StudentCode;
                                else
                                    if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode)
                                        tds += msg.d[z].StudentCode;
                                    else
                                        tds += "-";
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z == 0)
                                    tds += msg.d[z].GRNumber;
                                else
                                    if (msg.d[z].GRNumber != msg.d[z - 1].GRNumber)
                                        tds += msg.d[z].GRNumber;
                                    else
                                        tds += "-";
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td align='left' >";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td align='left' >";
                                tds += msg.d[z].DueDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td align='left' >";
                                tds += msg.d[z].Applicant;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td align='left' >";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td align='left' >";
                                tds += msg.d[z].MotherName;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td align='left' >";
                                tds += msg.d[z].SurName;
                                tds += "</td>"; 
                                break;
                            case 10:
                                tds += "<td align='left' >";
                                tds += msg.d[z].FatherMail;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td align='left' >";
                                tds += msg.d[z].PRNNumber;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td align='left' >";
                                tds += msg.d[z].PRNNumber;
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
            } catch (e) {
                alert(e);
            }
        }

        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "CashAccountStatement.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").empty();
                    $("#ddlBank").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.ID + "'>" + obj.Cash_Account + "</option>");
                     
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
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
                url: "CashAccountStatement.aspx/deleteBranch1",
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
                url: "CashAccountStatement.aspx/EditBranch2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtbranch").show();
                    $("#ddlBank").val(JSON.parse(msg.d)[0].CashAccountStatement);
                    $("#ddlBank").hide();
                    $("#name").hide();
                    $("#newname").show();
                    $("#txtbranch").val(JSON.parse(msg.d)[0].CashAccountStatement);
                    $("#txtid").val(JSON.parse(msg.d)[0].id);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
        function GetAY() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "CashAccountStatement.aspx/DropdownlistForAcademic",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlAcademic").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Academic year cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "CashAccountStatement.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    $('#wait').hide();
                    window.open('../Reports/ReportViewer.aspx?FileName=Cash_Statement.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                },
                error: function () {

                    $('#btndownload').attr('disabled', 'disabled');
                    //$('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function GetBankList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "CashAccountStatement.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").empty();
                    $("#ddlBank").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlBank").append("<option value='" + obj.ID + "'>" + obj.Cash_Account + "</option>");
                      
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

        Account >> Cash Account Statement </span>

    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
    
                   <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Academic Year
            </td>
            <td style="width: 200px;">
                <select id="ddlAcademic" class="form-control input-sm" style="width: 150px;">
                </select>
            </td>
            <td colspan="2" style="text-align: center; vertical-align: middle;">
            </td>
 
        </tr>
       <%-- <tr id="hiddendemo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                    readonly="readonly" />
            </td>
        </tr>--%>
        <tr id="name">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Cash Type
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
                      <%--  <td style="padding-left: 10px; font-size: 1em; font-weight: bold;">
                            <button type="button" class="btn btn-success" data-toggle="modal" id="btnInsertBank"
                                data-target="#myModal">
                                (+ NEW Account)</button>
                        </td>--%>
                    </tr>
                </table>
            </td>
        </tr>
<%--     <tr id="newname">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                New Name
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtbranch" />
            </td>
        </tr>--%>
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
            <td colspan="3" style="text-align: center;padding-right: 254px;">
               <%-- <input type="button" class="btn btn-success" id="btnSubmit" value="SUBMIT"  onclick="DisplayBranchInformation();" />--%>
                <input class="button is-primary is-rounded" id="btnView" value="GET DETAILS" type="button" onclick="DisplayBranchInformation()" />
                <input type="button" class="btn btn-success" id="btnUpdate" value="DISPLAY RECORDS" onclick="ShowmodaldialogueBox();" />
                <input type="button" class="btn btn-info" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-warning" id="btnExit" value="EXIT" onclick="window.location='../Home/HomPg.aspx'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%;" class="data-table" id="table3" align="center"
        border="0">
        <thead>
            <tr style="width: 70%; color:Blue;">
                <td style="width: 1%;">
                    Account ID
                </td>
                <td style="width: 2%;">
                   Account Name
                </td>
                <td style="width: 2%;">
                   Transaction Date
                </td>
                <td style="width: 2%;">
                    Slip No
                </td>
                <td style="width: 5%;">
                    Cheque No
                </td>
                <td style="width: 2%;">
                    Cheque Date
                </td>
                <td style="width: 2%;">
                    Branch Name
                </td>
                <td style="width: 2%;">
                    Balance Ammount 
                </td>
                    <td style="width: 2%;">
                    Discription
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    <!-- Modal -->
<%--    <div class="modal fade" id="myModal" role="dialog">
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
    </div>--%>
</asp:Content>

