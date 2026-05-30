<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Holidaylist.aspx.cs" Inherits="HR_Holidaylist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />

<%--=============================================================javascript=======================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        $('#txtDate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtDate')[0].value = fngetDate();

        $("#Autotable").hide();
    });

    function fninsert() {
        debugger;

        if ($('#txtholy')[0].value == "") {
            jAlert('Please enter Holiday Name', 'Warning Message', function (r) {
                $('#txtholy').focus();
            });
            return;
        }

        $.ajax({
            type: "POST",
            data: "{Date:'" + $("#txtDate")[0].value + "',Name:'" + $("#txtholy")[0].value + "',ID:'" + $("#hiddenID")[0].value + "',Radioval:'" + $("input[name='radiobutton']:checked").val() + "'}",
            url: "Holidaylist.aspx/Insert",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    jAlert("Holiday` saved successfully", "Message", function (r) {
                        $("#btnsubmit").attr("disabled", "disabled");
                    });
                }
                else if (msg.d == "-100") {
                    jAlert("Holiday aliready Exists", "Message", function (r) {
                    });
                }
                else if (msg.d == "200") {
                    $("#btnsubmit").attr("disabled", "disabled");
                    jAlert("Holiday Updated successfully", "Message", function (r) {
                        window.location.reload();
                    });
                }
                else if (msg.d == "-200") {
                    jAlert("Holiday Could not be updated", "Message", function (r) {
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

    function OnRadioClick(control) {
        $("#btnsubmit").attr("disabled", false);
        $("#txtholy")[0].value = "";
        $("#hiddenID")[0].value = "0";

        if (control.value == "1") {
            $("#table1").show();
            $("#Autotable").hide();
            $("#btnSubmit")[0].value = "SUBMIT";
        }
        else {
            $("#Autotable").show();
            $("#table1").hide();
            $("#btnSubmit")[0].value = "UPDATE";
            fnGetholiday();
        }
    }

    function fnGetholiday() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "Holidaylist.aspx/GetholidayList",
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
                        $("#Autotable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td> <td style='text-align:center;'>" + obj.Date + "</td><td style='text-align:center;'>" + obj.Name + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=Edit('" + obj.ID + "') class='btn btn-primary'>UPDATE</a></td></tr>");

//                        <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=PromptAlert('" + obj.ID + "') class='btn btn-primary'>DELETE</a></td> 

                    });
                }
            },
            error: function (msg) {
            }
        });
    }

//    function PromptAlert(ID) {
//        debugger;
//        jConfirm('Are you sure to delete Holiday - ' + ID + ' ?', 'Prompt for deletion', function (r) {
//            if (r) {
//                fndeletebatch(ID);
//            }
//        });
//    }

//    function fndeletebatch(ID) {
//        debugger;
//        $.ajax(
//               {
//                   type: "POST",
//                   url: "Holidaylist.aspx/Deletebatch",
//                   data: "{ID:'" + ID + "'}",
//                   contentType: "application/json; charset=utf-8",
//                   dataType: "json",
//                   success: function (msg) {

//                       jAlert('Holiday deleted successfully', 'Record deleted', function (r) {
//                           window.location.reload();
//                       });

//                   },
//                   error: function () {
//                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
//                   }
//               });
//    }

    function Edit(ID) {
        debugger;
        jConfirm('Edit?', 'Confirm Action', function (r) {
            if (r) {
                EditHR3(ID);

                $("#table1").show();
                $("#Autotable").hide();
            }
        });
    }

//    function Edit(control) {
//        debugger;
//        var string = control.id.split('_');
//        $("#Autotable").hide();
//        $("#table1").show();
//        $("#hiddenID")[0].value = string[0];
//        $("#txtholy")[0].value = string[1];
//    }

//    function EditHR2(ID) {
//        debugger;
//        $("#rbtUpdation").attr("checked", true);
//        $("#tableAdd").show();
//        $("#tableUpdate").hide();
//        $("#txtdate").attr("disabled", true);
        //        $("#btnsubmit").val('Update');
//        EditHR3(ID);
//    }

    function EditHR3(ID) {
        // string str=msg.d[0].Post;
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID: '" + ID + "'}",
            url: "Holidaylist.aspx/EditHR2",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#hiddenID').val(JSON.parse(msg.d)[0].ID);
                $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                $("#txtholy").val(JSON.parse(msg.d)[0].Name);
                
            },
            error: function (msg) {
                console.log(msg);
            }
        });
    }
</script>


<%--=============================================================html=======================================================--%>
    <input type="hidden" id="hiddenID" enableviewstate="true" value='0'/>
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >>Holiday List </span>--%><br />
         <table class="data-table" id="table">
            <tr>
                <td align="center" class="pageheader" colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;"><span style=" font-family:Book Antiqua;">ADDITION</span></span>&nbsp;
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;"><span style=" font-family:Book Antiqua;">UPDATION</span></span>&nbsp;
                </td>
            </tr>
        </table>
<table class="data-table" id="table1" style=" width:80%;">
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 45px ;">
          <b>  Holiday Date :</b> 
            </td>
            <td style="vertical-align: middle; text-align: center; width:50px;">
              <input type="text" class="form-control input-sm" style="width: 140px;" id="txtDate" placeholder="DD/MM/YYYY" />
              </td>
                <td style="text-align: center; width: 80px ;">
           <b> Holiday Name :</b>
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width:300px;" id="txtholy" />
              </td>
        </tr>
 
               <tr id="trbutton">
                <td colspan="4" align="center">
                    <input type="button" id="btnSubmit" class="btn btn-primary" value="Submit" onclick="fninsert();"/>
                    <input type="button" id="btnClear" class="btn btn-success" value="Clear" onclick="window.location.reload();"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                     </td>
                      </tr>
                        </table>
                       

                           <table class="data-table" id="Autotable">
        <thead>
        <tr style="text-align:center; Color:Blue;">
        <td>Sr No</td>
       <td>Holiday Date</td>
        <td>Holiday Name</td>
        <td>UPDATE</td>
        <%--<td>DELETE</td>--%>
        </tr>
        </thead>
        <tbody align="center">
        </tbody>
        </table>
</asp:Content>

