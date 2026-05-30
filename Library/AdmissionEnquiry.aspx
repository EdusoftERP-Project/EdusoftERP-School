<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="AdmissionEnquiry.aspx.cs" Inherits="Library_AuthorMaster" %>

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
            debugger;
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#Autotable").hide();
        });

        function OnRadioClick(control) {
            $("#btnsubmit").attr("disabled", false);
            $("#txtName")[0].value = "";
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
            debugger;
            if ($("#txtName")[0].value == "") {
                jAlert("Please Enter Author Name", "Message", function (r) {
                });
                return false;
            }

            $.ajax({
                type: "POST",
                data: "{Name:'" + $("#txtName")[0].value + "',Enquiry_Id:'" + $("#hiddenID")[0].value + "',Radioval:'" + $("input[name='radiobutton']:checked").val() + "',Mobile:'" + $("#txtcontact")[0].value + "',Enquiryfor:'" + $("#txtregarding")[0].value + "'}",
                url: "AdmissionEnquiry.aspx/Insertupdate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Author Name saved successfully", "Message", function (r) {
                            $("#btnsubmit").attr("disabled", "disabled");
                        });
                    }
                    else if (msg.d == "-100") {
                        jAlert("Author Already Exists", "Message", function (r) {
                        });
                    }
                    else if (msg.d == "200") {
                        $("#btnsubmit").attr("disabled", "disabled");
                        jAlert("Author Name Updated successfully", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "-200") {
                        jAlert("Author Name Could not be updated", "Message", function (r) {
                        });
                    }
                    else {
                        jAlert("Error Occured,Please try again", "Message", function (r) {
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
                url: "AdmissionEnquiry.aspx/GetEnquiryList",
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
                            $("#Autotable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='text-align:left;'>" + obj.Author + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick='Edit(this)' id='" + obj.ID + "_" + obj.Author + "'  class='btn btn-primary'>UPDATE</a></td></tr>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }


        function Edit(control) {
            debugger;
            var string = control.id.split('_');
            $("#Autotable").hide();
            $("#table2").show();
            $("#hiddenID")[0].value = string[0];
            $("#txtName")[0].value = string[1];    
        }

     </script>
<%--===============================================================HTML==========================================================================--%>

    <input type="hidden" id="hiddenID" enableviewstate="true" value='0'/>
    <input type="hidden" value="Library" class="pageHead" />
    <div class="RightColumn">
        <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Enquiry >> Admission Enquiry </span>--%>
        <table class="data-table" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION&nbsp;
                </td>
            </tr>
        </table>



        <table class="data-table" id="table2">
            <tr>
                <td class="Label" align="right" colspan="1">
                    Date
                </td>
                <td>
                    <input id="txtdate" class="form-control input-sm inputText" placeholder="dd/mm/yyyy" style="width:150px; display:none;" />
                    </td>
                                                                                              
                    </tr>
                    <tr>
                    <td class="Label" align="right" colspan="1">
                    Name
                     <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
                    </td>
                    <td>
                    <input type="text" id="txtName" class="form-control input-sm inputText" style="width:60%" />
                    </td>
                    
                    </tr>
                    <tr>
                    <td class="Label" align="right" colspan="1">
                    Contact No.
                     <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
                    
                    </td>
                    <td>
                    <input type="text" id="txtcontact" class="form-control input-sm inputText" style="width:50%"
                    maxlength="10" onkeydown="fnNumericvalidation(this);" onfocus="DoFocus(this);"  onblur="DoBlur(this);" />
                    </td>
                    </tr>
                   
                    <tr>
                    <td class="Label" align="right" colspan="1">
                    Enquiry For
                     <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
                    </td>
                    <td>
                        <textarea id="txtregarding" cols="20" rows="2" style="width:50%" class="form-control input-sm inputText"></textarea>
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


        <table class="data-table" id="Autotable">
        <tr>
        <td style="width:5%; font-weight: bold;color: blue;">
           Sr.No.
        </td>
        <td style="width:10%; font-weight: bold;color: blue;">
        Date
        </td>
        
        <td style="width:20%; font-weight: bold;color: blue;">
        Name
        </td>
        <td style="width:20%; font-weight: bold;color: blue;">
        Contact No.
        </td>
        
        <td style="width:15%; font-weight: bold;color: blue;">
        Enquiry For
        </td>
            <td style="width:5%; font-weight: bold;color: blue;">
        Update
        </td>
     </tr>
        
        </table>

    </div>


</asp:Content>
