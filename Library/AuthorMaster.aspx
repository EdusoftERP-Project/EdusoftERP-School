<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="AuthorMaster.aspx.cs" Inherits="Library_AuthorMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
<script src="../Javascript/json2.js" type="text/javascript"></script>
<script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
<script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
<script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
<script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
<script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
<link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
<link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>

<%--===============================================================JavaScript==========================================================================--%>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            //$("#Autotable").hide();
            $("#Autotable").show();
            $("#table2").hide();
            $("#btnsubmit")[0].value = "UPDATE";
            fnGetAllAuthor();
        });

        function OnRadioClick(control) {
            $("#btnsubmit").attr("disabled", false);
            $("#txtAuthor")[0].value = "";
            $("#hiddenID")[0].value = "0";

            if (control.value == "1") {
                $("#Autotable").hide();
                $("#table2").show();
                $("#btnsubmit")[0].value = "SUBMIT";
            }
            else {
                $("#Autotable").show();
                $("#table2").hide();
                $("#btnsubmit")[0].value = "UPDATE";
                fnGetAllAuthor();
            }
        }

        function fninsert() {
            if ($("#txtAuthor")[0].value == "") {
                jAlert("Please Enter Author Name", "Message", function (r) {
                });
                return false;
            }

            $.ajax({
                type: "POST",
                data: "{Author:'" + $("#txtAuthor")[0].value + "',ID:'" + $("#hiddenID")[0].value + "',Radioval:'" + $("input[name='radiobutton']:checked").val() + "'}",
                url: "AuthorMaster.aspx/Insertupdate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Author Name saved successfully", "Message", function (r) {
                            window.location.reload();
                            $("#btnsubmit").attr("disabled", "disabled");
                        });
                    }
                    else if (msg.d == "-100") {
                        jAlert("Author Already Exists", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "200") {
                        $("#btnsubmit").attr("disabled", "disabled");
                        jAlert("Author Name Updated Successfully", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "-200") {
                        jAlert("Author Name Could not be updated", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else {
                        jAlert("Sorry,Please try again", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Loading Error", "Message", function (r) {
                    });
                }
            });


        }


        function fnGetAllAuthor() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AuthorMaster.aspx/GetAuthorList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "[]") {
                        jAlert("Record Not Found", "Message", function (r) {
                        });
                    }
                    else {
                        $("#Autotable").find("tbody").empty();
                        var data = JSON.parse(msg.d);
                        $.each(data, function (index, obj) {
                            $("#Autotable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='text-align:left;'>" + obj.Author + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick='Edit(this)' id='" + obj.ID + "_" + obj.Author + "'  class='btn btn-primary'>Edit</a></td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=PromptAlert('" + obj.ID + "') class='btn btn-danger'>Delete</a></td></tr>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }
        function PromptAlert(ID) {
            jConfirm('Are u sure, wants to delete this Author', 'Alert', function (r) {
                if (r) {
                    fndeleteauthor(ID);
                }
            });
        }
        function fndeleteauthor(ID) {
            debugger;
            $.ajax(
               {
                   type: "POST",
                   url: "AuthorMaster.aspx/DeleteAuthor",
                   data: "{AuthorID:'" + ID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "100":
                               jAlert('Author deleted successfully', 'Record deleted', function (r) {
                                   window.location.href = "AuthorMaster.aspx";
                               });
                               break;
                           case "50":
                               jAlert('Author not deleted,Author not exists.', 'Record not deleted', function (r) { });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Author not deleted.', 'Record not deleted', function (r) { window.location.href = "AuthorMaster.aspx"; });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }

        function Edit(control) {
            debugger;
            var string = control.id.split('_');
            $("#Autotable").hide();
            $("#table2").show();
            $("#hiddenID")[0].value = string[0];
            $("#txtAuthor")[0].value = string[1];    
        }

    </script>
<%--===============================================================HTML==========================================================================--%>

    <input type="hidden" id="hiddenID" enableviewstate="true" value='0'/>
    <input type="hidden" value="Library" class="pageHead" />
    <div class="RightColumn">
<%--        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Library >> Author Master </span>--%>


            <div class="header" style="color:White; font-family: Book Antiqua;padding-left:0px; ">
            <center>
        <table id="table1" >
            <tr>
                <td colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;
                    <input type="radio" value="2" id="rbtexisting" style="display:none;" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE&nbsp;--%>
                </td>
            </tr>
        </table>    
            </center>
            </div>
        



        <table class="data-table" id="table2" style="font-family:Book Antiqua">
            <tr>
                <td align="right" id="RAck" style="width: 40%;">
                    Author Name&nbsp;&nbsp
                </td>
                <td align="left">
                    <input type="text" id="txtAuthor" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 40%" />
                </td>
            </tr>
            <tr id="trbutton">
                <td colspan="2" align="center">
                    <input type="button" id="btnsubmit" class="btn btn-primary" value="Submit" onclick="fninsert();"/>
                    <input type="button" id="btnClear" class="btn btn-info" value="Clear" onclick="window.location.reload();"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>


        <table class="data-table" id="Autotable" style="     width: 78%; font-family:Book Antiqua">
        <thead>
        <tr style="text-align:center; color:Blue;">
        <td style="width:8%;">Sr No</td>
        <td style="text-align:left;">Author Name</td>
        <td style="width: 7%;">Update</td>
        <td style="width: 10%;">Delete</td>
        </tr>
        </thead>
        <tbody style="text-align:center;">
        </tbody>
        </table>

    </div>


</asp:Content>
