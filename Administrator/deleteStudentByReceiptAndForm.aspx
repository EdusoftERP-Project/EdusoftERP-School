<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="deleteStudentByReceiptAndForm.aspx.cs" Inherits="Home_deleteStudentByReceiptAndForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <script language="javascript" type="text/javascript">

        function confirmdelete() {
            debugger;

            jConfirm('Do you want to delete Selected studet', 'Information Message', function (r) {
                if (r == true) {
                    jConfirm('Student Will be removed from this acadmic year across the application', 'Information Message', function (r) {
                        if (r) {
                            DeleteData();
                        }
                    });
                }
            });
        }



        function DeleteData() {
            debugger;


            $.ajax
            ({

                type: "POST",
                //                data: "{code: '" + $('#txtstudentCode').val() + "',formNo: '" + $('#txtformno').val() + "',ReceiptNo: '" + $('#txtreceiptno').val() + "'}",
                data: "{ReceiptNo: '" + $('#txtreceiptno').val() + "',reason: '" + $('#txtreason').val() + "'}",

                url: "deleteStudentByReceiptAndForm.aspx/deleteConfirm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    jAlert("Recored has been deleted successfully.", 'Information Message', function (r) {
                    });
                },
                error: function (msg) {
                }
            });
        }


        function DeleteData1() {
            debugger;
            var ListDetails = [$('#txtreceiptno')[0].value];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax
            ({

                type: "POST",
                //                data: "{code: '" + $('#txtstudentCode').val() + "',formNo: '" + $('#txtformno').val() + "',ReceiptNo: '" + $('#txtreceiptno').val() + "'}",
                data: "{ReceiptNo: '" + $('#txtreceiptno').val() + "'}",
                url: "deleteStudentByReceiptAndForm.aspx/deleteConfirm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    jAlert(' Student Deleted...', 'Information Message', function (r) {
                        $('#txtformno').focus();
                    });
                }
            });


        }

        function viewdata() {
            debugger;

            if ($('#txtreason')[0].value == "") {
                jAlert('Please Enter Reason of Deletion', 'Information Message', function (r) {
                    $('#txtreason').focus();
                });
                return;
            }

            var ListDetails = [$('#txtreceiptno')[0].value];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax
            ({
                type: "POST",
                url: "deleteStudentByReceiptAndForm.aspx/InsertStudent",
                //                data: "{code: '" + $('#txtstudentCode').val() + "',formNo: '" + $('#txtformno').val() + "',ReceiptNo: '" + $('#txtreceiptno').val() + "'}",
                data: "{ReceiptNo: '" + $('#txtreceiptno').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    //                    debugger;
                    //                    if (msg != "null" && msg != null) {
                    //                        debugger;
                    //                        $('#displaydetail').show();
                    //                        addTableRow('#displaydetail', msg);
                    //                    }
                    //                }
                    //            });
                    //        }
                    //        -------------
                    if (msg.d != "null" && msg.d != null && msg.d.length > 0) {
                        debugger;
                        $('#displaydetail').show();
                        addTableRow('#displaydetail', msg);
                    }
                    else {
                        jAlert('Record Not Found', 'Error Message', function (r) {
                            $('#displaydetail').focus();
                        });
                        return;
                    }
                },
                error: function (msg) {
                }
            });
        }

        //        -------------

        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                //                                tds += "<td style='width:5%;'align='center'>";
                                //                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + parseInt(z + 1) + " id='chk_" + parseInt(z + 1) + "' value='' /> ";
                                //                                tds += "<input type='hidden' id='hiddenphn_" + parseInt(z + 1) + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                //                                tds += "<input type='hidden' id='hiddeemail_" + parseInt(z + 1) + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                //                                tds += "</td>";
                                tds += "<td style='width:10%;'align='center'name='studentcode'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Applicant;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:45%;'align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].BatchCode;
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
                });
            }
        }

   </script>
 <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator >> Delete Student  By Receipt </span>--%>
<div style="padding-left: 0px;color:White;" class="header">
        <center><table >
            <tr >
       
                <td id="g3">
                    <a href="DeleteStudent.aspx" style="color:White;">
                        <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                            name="menu" onclick="window.open('DeleteStudent.aspx','_self');" />&nbsp;Confirmed Student(Code)</a>&nbsp;&nbsp;
                </td>
                <td id="g5" >
                    <a href="deleteStudentByReceiptAndForm.aspx" style="color:White;">
                        <input type="radio" value="7" id="rbtadditional" checked="checked" class="inputRadio" name="menu" 
                        onclick="window.open('deleteStudentByReceiptAndForm.aspx','_self');" />&nbsp;Not Confirmed Student(New)</a>&nbsp;&nbsp;
                </td>
                </tr>
                </table></center>
                </div>
     <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
           <%-- <tr>
                <td class="Label" align="right" style="width: 40%;">
                   Enter Student Code:&nbsp;
                </td>
                <td >
                     <input id="txtstudentCode" type="text" placeholder="Student Code" style="width:237px; text-align: center;" required />
                        </td>
                
            </tr>--%>
                  <tr>
                <td class="Label" align="right" style="width: 25%;">
                   Enter Receipt No:&nbsp;
                </td>
                <td >
                     <input id="txtreceiptno" type="text" placeholder="Receipt No" style="width:237px; text-align: center;" required />
                        </td>
             
            </tr>

            
             <tr>
                <td class="Label" align="right" style="width: 25%;">
                  Reason of Deletion:&nbsp;
                </td>
                <td colspan="1" style="width: 25%;">
                     <input id="txtreason" type="text"  style="width:49%; " required />
                        </td>
                   
         
            </tr>



<%--                  <tr>
                <td class="Label" align="right" style="width: 40%;">
                   Enter Form No:&nbsp;
                </td>
                <td >
                     <input id="txtformno" type="text" placeholder="Form No" style="width:237px; text-align: center;" required />
                        </td>
                
            </tr>--%>
            <tr>
                <td align="center" colspan="3">
                    <br />

                    <input class="button btn-success" id="btnsubmit" value="View" type="button"  onclick="viewdata();" />
                    <input  class="button "  style=" background-color:Red;" id="btndelete" value="Delete" type="button" onclick="confirmdelete();" />
                    <input   class="button"  style="background-color:blue;" id="btnclear" value="Clear" type="button" onclick="location.reload();"  />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <br />
                    <br />
                    <table class="nav-justified" id="displaydetail">
                        <tr style="color:Blue; font-weight:bold;">
                   <%-- <td style="width: 5%; height: 32px;">
                    <input id="chkselectall" type="checkbox" />
                          </td>--%>
                          <td align="center">
                               Sr No</td>
                           <td align="center" style="width:13%;">
                               Student Code</td>
                            <td align="center" >
                              Student Name</td>
                            <td align="center" >
                              Section</td>
                         
                            
                        </tr>
                    </table>
                    <br />
                    <table class="nav-justified" >
                        <tr >
                            <td align="left">
                           <span style="color:Red; font-size:medium;"><strong>Note:</strong></span> <span style="color:Green;" font-size:medium;" > <strong>If you will delete the student code then it will erase entire student details and will not show anywhere in application.</strong></span> </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>

        </div>

</asp:Content>

