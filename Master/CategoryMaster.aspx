<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="CategoryMaster.aspx.cs" Inherits="Master_CategoryMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(function () {

            $("#txtCategory").focus();
            getExistingDetails("0");
            $("#table1").hide();
            $("#table2").show();
        });
       
        function radioClick(control) {
            if (control.value == "1") {
                $("#table1").show();
                $("#table2").hide();
                $('#btnSubmit').html("Submit");
                $("#txtCategory")[0].value = "";
                $("#txtCategory").focus();
            }
            else {
                $("#table1").hide();
                getExistingDetails("0");
                $("#table2").show();
            }
        }

        function fnInsert() {
            debugger;           
            if ($('#txtCategory')[0].value == "" || $("#txtCategory")[0].value == "null" || $("#txtCategory")[0].value == "undefined") {
                jAlert('Please Enter Category Name ', 'Alert', function (r) {
                    $('#txtCategory').focus();
                });
                return;
            }
            $('#btnsubmit').prop('disabled', 'disabled');
            var ListItem = [
                   $("#txtCategory")[0].value,
                   $('input[name=radio]:checked').val(),
                   $("#hiddenReligionid")[0].value
                    ];
            debugger;
            var jsonText = JSON.stringify({ ilist: ListItem });

            $.ajax({
                type: "POST",
                url: "CategoryMaster.aspx/InserUpdate",
                data: jsonText,
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    if (data.d == "10") {
                        jAlert("Record Inserted Successfully", "Information Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (data.d == "-10") {
                        jAlert("Record Already Exists", "Information Message", function (r) {
                            window.location.reload();
                        });

                    }
                    else if (data.d == "20") {
                        jAlert("Record Updated Successfully", "Information Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (data.d == "-20") {
                        jAlert("Record Not Updated", "Information Message", function (r) {
                            window.location.reload();
                        });
                    }
                },
                error: function (r) {
                    jAlert("Error Description", "Information Message", function (r) {
                        window.location.reload();
                    });
                }
            });

        }

        function getExistingDetails(Id) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id:'" + Id + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                url: "CategoryMaster.aspx/GetExistingDetails",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (Id == "0") {
                            $("#table2 tr:not(:first)").remove();
                            $.each(msg.d, function (index, item) {
                                $('#table2').append("<tr><td style='width:10%'>" + parseInt(index + 1) + "</td><td style='width:80%'>" + item.HelperName + "</td><td style='width:20%'><button class='btn btn-info btn-xs' type='button' id='#btn" + item.ID + "' onclick=getExistingDetails(" + item.ID + ")>UPDATE</button></td><td style='width:25%'><button class='btn btn-danger btn-xs' type='button' id='#btn" + item.ID + "' onclick=PromptAlert(" + item.ID + ")>Delete</button></td></tr>");                               
                            });
                        }

                        else {                            
                            $('#table1').show();
                            $('#table2').hide();
                            $('#btnSubmit').html("Update");
                            $('#txtCategory')[0].value = msg.d[0].HelperName;
                            $('#hiddenReligionid')[0].value = msg.d[0].ID;
                        }
                    }
                },
                error: function (r) {

                }

            });
        }
        function PromptAlert(ID) {
            jConfirm('Are you sure, you want to delete this is Category Name', 'Alert', function (r) {
                if (r) {
                    fndeleteBirthState(ID);
                }
            });
        }
        debugger;
        function fndeleteBirthState(ID) {
            $.ajax(
               {
                   type: "POST",
                   url: "CategoryMaster.aspx/DeleteCategorymoti",
                   data: "{ID:'" + ID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "":
                               jAlert('Category Deleted Successfully', 'Record Deleted', function (r) {
                                   window.location.replace('../Master/CategoryMaster.aspx');
                               });
                               break;
                           case "50":
                               jAlert('Category not deleted, Section have students.', 'Record not Deleted', function (r) {
                                   window.location.replace('../Master/CategoryMaster.aspx');
                                   $('#txtbatchcode').focus()
                               });
                               break;
                           case "0":
                               jAlert('Record not found.', 'Information Message', function (r) {
                                   $('#txtbatchcode').focus()
                               });
                           case "-1":
                               jAlert('Category not deleted.', 'Record not Deleted', function (r) {
                                   window.location.replace('../Master/CategoryMaster.aspx');
                               });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { window.location.replace('../Master/CategoryMaster.aspx'); });
                   }
               });
        } 

              
    </script>
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Masters  >> Category Master</span>--%>
    <div class="header" style="font-family:Book Antiqua;padding-left:0px;color: floralwhite;">
    <center>
        <label for="rbtaddition">
            <input type="radio" value="1" name="radio" id="rbtaddition"  onclick="radioClick(this)" />&nbsp;+CREATE</label>
        <label for="rbtupdation">
            <input type="radio" value="2" name="radio" id="rbtupdation" checked="checked" onclick="radioClick(this)" style="display:none;"/><%--&nbsp;UPDATE--%></label>
            </center>
    </div>
    <div>
        <input type="hidden" id="hiddenReligionid" value="0" />
        <table class=" data-table " id="table1" align="center" style="width:90%; font-family:Book Antiqua">
            <tr>
                <td class="col-lg-2" style="height: 53px; width:30%;" align="right">
                    <label for="txtCategory"  >
                       Caste Category Name<span style="color:red">*</span></label>
                </td>
                <td class="col-lg-2" style="height: 53px;  width:70%;">
                    <input style="width:70%;" type="text" class="form-control" id="txtCategory" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" />
                </td>
            </tr>
            <tr>
                 &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;<td colspan="2" align="center">
                    <button type="button" id="btnSubmit" class="btn btn-primary text-capitalize" onclick="fnInsert();">
                        submit</button>
                  <%--  <button type="button" id="btnclear" class="btn btn-danger text-capitalize" onclick="$('#rbtaddition').click();">
                        clear</button>--%>
                          <button type="button" id="btnclear" class="btn btn-danger text-capitalize" onclick="location.reload();">
                        Refresh</button>

                     <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                        
                    <%--<button type="button" id="btnexit" class="btn btn-primary text-capitalize" onclick="window.location='../Home/HomeDashboard'">
                        exit</button>--%>
                </td>
            </tr>
        </table>
        <table class="table table-bordered text-capitalize" id="table2" align="center" style="width: 70%;font-family:Book Antiqua;
            display: none; ">
            <tr>
                <td style="width: 5%; color:blue; " >
                    <b>Sr No</b>
                </td>
                <td style="width: 35%; color:blue; ">
                    <b>Category Name</b>
                </td>
                <td style="width: 5%; color:blue; " align="center">
                <b>Update</b>
                </td>
                 <td style="width: 10%; color:blue; " align="center">
                <b>Delete</b>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
