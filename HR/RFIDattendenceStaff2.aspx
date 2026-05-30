<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RFIDattendenceStaff2.aspx.cs" Inherits="HR_RFIDattendenceStaff2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <%-- <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>--%>
        <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            debugger;

            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtdate')[0].value = fngetDate();
            $('#btnaddmobile').css('display', 'none');
            //            var datetoday = fngetDate();
            //                var arr = datetoday.split('/');
            //                if (arr.length > 0) {
            //                    debugger;
            //                    var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
            //                    var date = parseInt(arr[1]);
            //                    var datee = date;
            //                }



            //            window.setInterval(function () {
            //                //alert('Hell');
            //                fnSaveRecords();
            //            }, 5000);


        });
        function fnSaveRecords() {
            debugger;
            // var date = fngetDate();
            $.ajax({
                type: "POST",
                url: "RFIDattendenceStaff2.aspx/GetStudentDetails",
                data: "{date:'" + $('#txtdate')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null) {
                        debugger;
                        //                    $('#txtprevDate')[0].innerHTML = msg.d.Date;
                        if (msg.d == "") {
                            jAlert('Record not found or already exist.', 'Information Message', function (r) {
                            });

                        }
                        else {
                            debugger;
                            //$('#btnaddmobile').css('display', 'inline');
                            //$('#hiddenphone')[0].value = msg.d;
                            addmobile(msg.d)
                            jAlert('Record inserted successfully.', 'Information Message', function (r) {
                            });
                        }
                    } else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                        });
                    }
                },
                error: function () {
                    alert('Error occured.')
                }
            });
        }

//        function addmobile(phn) {
//            debugger;
//            try {
//                //phn = $('#hiddenphone')[0].value;
//                if (phn == "" || phn == "0") {
//                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
//                    });
//                }
//                else {
//                    debugger;
//                    $.ajax({
//                        type: "POST",
        //                        url: "RFIDattendenceStaff2.aspx/addTOSessionMobile",
//                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
//                        contentType: "application/json; charset=utf-8",
//                        dataType: "json",
//                        success: function (msg) {
//                            debugger;
//                            if (msg.d[0] == "100")
//                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
//                                });
//                            else
//                                fnGetPage();
//                        },
//                        error: function () {
//                            debugger;
//                            jAlert('Loading Error', 'Error Message', function (r) {
//                            });
//                        }
//                    });
//                }

//            } catch (e) {
//                alert(e);
//            }
//        }
        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function myfunction(me) {
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }
    </script>
    <input type="hidden" id="hiddenphone" enableviewstate="true" />
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
<%--<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       HR >> Staff Attendance (RFID)</span>--%>
<table cellpadding="1" cellspacing="1" width="100%" id="table1" class="table table-striped table-condensed data-table">

<tr>
<td class="Label" align="right">
                    Date&nbsp;&nbsp;
                </td><td><input id="txtdate" class="form-control input-sm" onblur="DoBlur(this);" disabled="disabled"
        onfocus="DoFocus(this);" style="width: 145px;" /></td>
<td></td>
</tr>
<tr style="height:50px">
<td class="Label"></td>
<td id="tdname">
<input class="button" id="btnSave" value="Save" type="button" onclick="fnSaveRecords();" style="width:100px" /></td>
<td>
</td>
</tr>
<tr style="height:50px">
<td class="Label"></td>
<td id="tdid"><input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile();" />
</td>
<td>
</td>
</tr>
</table>






</asp:Content>

