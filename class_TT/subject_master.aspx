<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="subject_master.aspx.cs" Inherits="Master_subject_master" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <script type="text/javascript">
            $(document).ready(function () {
                fngetexistingdetails("0");
                $('#table1').hide();
                $('#table2').show();
                $('#btnsubmit')[0].value = "Update";
                $('#txtsuject')[0].value = "";
            });
            function radioClick(ratio) {
                if (ratio.value == 2) {
                    $('#table1').hide();
                    $('#table2').show();
                    $('#txtsubject').focus();
                    $('#rbtexisting').prop('checked', 'checked');
                    $('#rbtnew').prop('checked', null);
                    $('#btnsubmit')[0].value = "Update";
                    fngetexistingdetails("0");
                }
                else if (ratio.value == 1) {
                    debugger;

                    $('#table1').show();
                    $('#table2').hide();
                    $('#txtsuject').prop('disable', null);
                    $('#btnsubmit')[0].value = "Submit";
                    $('#rbtnew').prop('checked', 'checked');
                    $('#rbtexisting').prop('checked', null);
                    $('#txtsubject').focus();
                    ClearForm();
                }
            }
            function ClearForm() {
                debugger;
                $('#txtsuject')[0].value = "";
            }
            function fninsert() {
                debugger;
                if (!$.trim($("#txtsubject").val())) {
                    jAlert('Please Enter Subject', 'Alert', function (r) {
                        $('#txtsubject').focus();
                    });
                    return;
                }
                var ListDetails = [
                    $('#txtsubject')[0].value,
                    $('input[name=radiobutton]:checked').val(),
                    $('#hidsubjectid')[0].value
                ];
                debugger;
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    $('#btnsubmit').prop('disable', 'disable');
                }
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "subject_master.aspx/InsertSubject",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                switch (msg.d) {
                                    case "100":
                                        jAlert('Subject already exist', 'Information Message', function (r) {
                                            $('#btnsubmit').prop('disable', null);
                                            $('#txtsubject').focus();
                                            $('#txtsubject')[0].value = "";
                                        });
                                        break;
                                    case "105":
                                        jAlert('Subject inserted', 'Information Message', function (r) {
                                            window.location.reload();
                                        });
                                        break;
                                    case "450":
                                        jAlert('&nbsp;&nbsp;&nbsp;subject  updated', 'Information Message', function (r) {
                                            //  window.location.reload();
                                            fngetexistingdetails("0");
                                            $('#table1').hide();
                                            $('#table2').show();
                                        });
                                        break;
                                    case "120":
                                        jAlert('Subject Not updated', 'Information Message', function (r) { });
                                        break;
                                    default:
                                        jAlert('Subject not updated', 'Information Message', function (r) { });
                                        break;
                                }
                            }
                            else {
                                jAlert('Error occured while inserting the Subject details', 'Errror Message', function (r) { });
                                return;
                            }
                        }
                        else {
                            jAlert('Operation not executed,contact to administrator..', 'Error Message', function (r) { });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) { });
                        return;
                    }
                });
            }
            function fngetexistingdetails(class_Id) {
                debugger;
                //            $('#hidsubjectid')[0].value = class_Id;
                $.ajax({
                    type: "POST",
                    url: "subject_master.aspx/GetExistingDetails",
                    data: "{Id:'" + class_Id + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "JSON",
                    success: function (msg) {
                        if (msg != "") {
                            if (msg.d != "" && msg.d != null) {
                                $('#table2').find("tr:gt(0)").remove();
                                $.each(msg.d, function (index, item) {
                                    $('#table2').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + item.Name + "</td><td align='center'><button type='button' class='btn btn-primary' onclick=update(" + item.ID + ")>Edit</button></td><td align='center'><button class='btn btn-danger' type='button' " + item.ID + "' onclick=motiAlert(" + item.ID + ")>Delete</button></td></tr>");
                                });
                            }
                            else {
                                $('#table2').hide();
                                $('#table1').show();
                                $('#btnsubmit')[0].value = "Update";
                                $('#txtsubject')[0].value = msg.d[0].Name;
                            }
                        }
                    },
                    error: function () {
                        jAlert('Loading error', 'Error Message', function (r) { });
                    }
                });
            }
            function update(code) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "subject_master.aspx/UpdateExistingDetails",
                    data: "{Id:'" + code + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "JSON",
                    success: function (msg) {
                        if (msg.d != "" && msg.d != null) {
                            $('#table1').show();
                            $('#table2').hide();
                            $('#hidsubjectid')[0].value = msg.d[0].ID;
                            $('#txtsubject')[0].value = msg.d[0].Name;
                        }
                        else {
                            jAlert('Record not found', 'Information Message', function (r) { });
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { });
                    }
                });
            }
            function motiAlert(ID) {
                jConfirm('Are you sure, you want to delete details', 'Alert', function (r) {
                    if (r) {
                        fndeletesubjectmaster(ID);
                    }
                });
            }
            debugger;
            function fndeletesubjectmaster(ID) {
                $.ajax(
                    {
                        type: "POST",
                        url: "subject_master.aspx/Deletesubjectmastermoti",
                        data: "{ID:'" + ID + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            switch (msg.d) {
                                case "":
                                    jAlert('Subject Deleted Successfully', 'Record Deleted', function (r) {
                                        location.reload("subject_master.aspx");
                                    });
                                    break;
                                case "50":
                                    jAlert('Subject not deleted, Section have students.', 'Record not Deleted', function (r) { $('#txtbatchcode').focus() });
                                    break;
                                case "0":
                                case "-1":
                                    jAlert('Subject not deleted.', 'Record not Deleted', function (r) {
                                        location.reload("subject_master.aspx");
                                    });
                                    break;
                            }
                        },
                        error: function () {
                            jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                        }
                    });
            }
        </script>
        <input type="hidden" id="hidsubjectid" enableviewstate="true" />
        <%-- <span style="color: Maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Class TT&nbsp; >> Subject Master For Class TimeTable</span>--%>

            <div class="header" style="color:White;padding-left:0px;">
                <center><label for="rbtnew" style="text-transform: uppercase; font-family:Book Antiqua">
                        <input type="radio" name="radiobutton" value="1" id="rbtnew" class="inputradio"
                            onclick="radioClick(this);" />&nbsp;+CREATE</label>&nbsp;&nbsp;
                    <label for="rbtexsting" style="text-transform: uppercase; display:none;">
                        <input type="radio" checked="checked" name="radiobutton" value="2" id="rbtexsting"
                            class="inputradio" onclick="radioClick(this);" /><%--&nbsp;UPDATE--%></label>
                </center>
            </div>

            <p>
            </p>
            <div class="Label">
                <table class="data-table table" id="table1" style=" font-family:Book Antiqua">

                    <tr>

                        <td class="Label" align="right" style="padding-left:83px">
                            <label style="text-transform: capitalize;">
                                subject name</label>&nbsp;<span style="color:red;">*</span>
                        </td>
                        <td>
                            <input type="text" id="txtsubject" value=" " class="form-control input-sm inputText"
                                style="width: 250px;" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center">
                            <input type="button" name="submit" value="Submit " onclick="fninsert();"
                                class="btn btn-primary" id="btnsubmit" />
                            &emsp;<input type="reset" name="reset" value="Clear" onclick="location.reload();"
                                class="btn btn-danger" />
                            &emsp; <button type="button" id="btnexit" class="btn btn-primary text-capitalize"
                                onclick="window.location = '../Home/HomPg.aspx'">
                                exit</button>
                        </td>
                    </tr>
                </table>
                <table class="table table-condensed table-bordered data-table" id="table2" align="center"
                    style="width: 80%; display: none; font-family:Book Antiqua">
                    <tr style="color:Blue">
                        <td style="width: 5%" align="center">
                            <b>SR.NO</b>
                        </td>
                        <td style="width: 25%" align="center">
                            <b>Subject Name</b>
                        </td>
                        <td style="width: 5%" align="center">
                            <b>Update</b>
                        </td>
                        <td style="width: 5%" align="center">
                            <b>Delete</b>
                        </td>
                    </tr>
                </table>
            </div>
    </asp:Content>