<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ReceiptDelete.aspx.cs" Inherits="Entry_ReceiptDelete" %>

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
        a
        {
            color: WHITE;
    text-decoration: none
            }
    </style>
    <script type="text/javascript">


      $('#chkselectall').bind('change', function (e) {
                var a;
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#Checkbox1").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
            });


           


        function fnComputerReceipt() {
            debugger;
            if ($('#txtreason')[0].value == "") {
                jAlert('Please Enter Reason of Deletion', 'Information Message', function (r) {
                    $('#txtreason').focus();
                });
                return;
            }


         var ListDetails = [$('#txtReceiptNo')[0].value];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax
            ({
                type: "POST",
                url: "ReceiptDelete.aspx/ViewReceipt",
                data: "{code: '" + $('#txtReceiptNo').val() + "',receiptType:'" + $('#ddlType option:selected').val() + "',reason: '" + $('#txtreason').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "null" && msg.d != null && msg.d.length > 0) {
                        debugger;
                       $('#displaydetail').show();
                        addTableRow('#displaydetail', msg);
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#txtReceiptNo').focus();
                        });
                        return;
                    }
                },
                error: function (msg) {
                }
            });
   }

        


        function addTableRow(jQtable, msg) {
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
//                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
//                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:13%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:14%;'align='center' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:14%;'align='center' >";
                                tds += msg.d[z].Applicant;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:23%;' align='center' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                                case 5: 
                                tds += "<td style='width:15%;'align='center' >";
                                tds += msg.d[z].FeeType;
                                tds += "</td>";
                                break;
                           case 6:
                                tds += "<td style='width:15%;'align='center' >";
                                tds += msg.d[z].Amount;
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

        function confirmdelete() {
            debugger;
            //Code NK
            jConfirm('Do you want to delete Selected Receipt', 'Information Message', function (r) {
                if (r == true) {
                    jConfirm('Receipt Will be removed from this acadmic year across the application', 'Information Message', function (r) {
                        if (r) {
                            DeleteData1();
                        }
                    });
                }
            });
        }

//        function DeleteData() {
//            debugger;


//            $.ajax
//            ({

//                type: "POST",

//                url: "ReceiptDelete.aspx/deleteConfirm",

//                 data:"{code: '" + $('#txtReceiptNo').val() + "',type: '" + $('#ddlType option:selected').val() + "'}",

//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    jAlert("Recored has been deleted successfully.", 'Information Message', function (r) {
//                    });
//                }
//                
//            });
//        }

//        function DeleteData1() {
//            debugger;
//            var ListDetails = [$('#txtReceiptNo')[0].value];
//            var jsonText = JSON.stringify({ ilist: ListDetails });

//            $.ajax
//            ({

//                type: "POST",
//                data: "{code: '" + $('#txtReceiptNo').val() + "' ,type: '" + $('#ddlType option:selected').val() + "'}",
//                url: "ReceiptDelete.aspx/deleteConfirm",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    jAlert(' Receipt Deleted...', 'Information Message', function (r) {
//                        $('#txtReceiptNo').focus();
//                    });
//                },
//            });
        //        }

        function DeleteData1() {
            debugger;
            var ListDetails = [$('#txtReceiptNo')[0].value];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax
            ({

                type: "POST",
                data: "{code: '" + $('#txtReceiptNo').val() + "' ,type: '" + $('#ddlType option:selected').val() + "',reason: '" + $('#txtreason').val() + "'}",
                url: "ReceiptDelete.aspx/deleteConfirm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "100") {
                        jAlert('Record Found', 'Information Message', function (r) {
                            //  $('#txtReceiptNo').focus();
                        });
                        return;
                    }
                    else {

                        jAlert(' Receipt Deleted...', 'Information Message', function (r) {
                            location.reload();
                            $('#txtReceiptNo').focus();
                        });
                    }
                }


            });
        }





        function selectall() {
           
            $('input[class="checkbox1"]').prop("checked", true);
        }
    </script>
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Administrator >>Delete Receipt</span>--%>

    <div style="padding-left: 5%; background-color: #060613; height: 30px; display:none;">
        <table style="width: 80%; font-size: 16px;">
            <tr align="center">
          <td id="g6" style="width:50%; text-align:right; color:White; " >
                    <a href="AdmissionReceiptdelete.aspx">
                        <input type="radio" value="1" id="rbtcomputer"  class="inputRadio"
                            name="menu" onclick="window.open('AdmissionReceiptdelete.aspx','_self');" />&nbsp;&nbsp;Admission Fees&nbsp;&nbsp;</a>
                </td>
                <td id="g6"  style="width:50%; text-align:left; color:White; ">
                    <a href="ReceiptDelete.aspx">
                        <input type="radio" value="2" id="rbtadditional" checked  class="inputRadio" name="menu" onclick="window.open('ReceiptDelete.aspx','_self');" />&nbsp;&nbsp;Installment Fees</a>&nbsp;&nbsp;
                </td>
              
              
            </tr>
        </table>
    </div>
     <div class="form">
        <table class="data-table" style="width: 100%;" id="table3">
            <tr>
                <td class="Label" align="right" style="width: 25%;">
                   Enter Receipt No:&nbsp;
                </td>
                <td style="width: 25%;" >
                     <input id="txtReceiptNo" type="text" placeholder="Receipt No" style="width:237px; text-align: center;" required />
                        </td>


                         <td class="Label" align="right" style="width: 17%;">
                  Select Fee Type:&nbsp;
                </td>
                <td style="width: 25%;">
                  <select class="form-control input-md" id="ddlType" style="width: 237px" >
                 <%-- <option value="9" selected >Tutions fees</option>
                    <option value="3">Computer Fee</option>
                    <option value="7">Additional Fee</option>
                    <option value="14">Other Fees</option>
                    <option value="6">Book Fees</option>
                    <option value="5">Uniform Fees</option>
                    <option value="11">Bus Fees</option>
                    <option value="10">Day Boarding</option>--%>      
                      <option value="9">MONTHLY FEE</option>               
                        <option value="20">SCHOOL FEE</option>
                        <option value="7">MISCELLANEOUS FEE</option>
                        <option value="11">TRANSPORT FEE</option>
                        <option value="5">UNIFORM FEE</option>
                        <option value="6">BOOK FEE</option>
                        <option value="10">DAY BOARDING FEE</option>
                        <option value="14">OTHER FEE</option>                        
                        <option value="3">COMPUTER FEE</option>
               
                </select>
                        </td>
                
            </tr>

             <tr>
                <td class="Label" align="right" style="width: 25%;">
                  Reason of Deletion:&nbsp;
                </td>
                <td colspan="3" style="width: 25%;">
                     <input id="txtreason" type="text"  style="width:49%; " required />
                        </td>
                   
         
            </tr>

            <tr>
                <td align="center" colspan="4">
                    <br />
                    <input class="button btn-success" id="btnsubmit" value="View" type="button"  onclick="fnComputerReceipt()" />
                    <input  class="button "  style=" background-color:Red;" id="btndelete" value="Delete" type="button" onclick="confirmdelete();" />
                    <input   class="button"  style="background-color:blue;" id="btnclear" value="Clear" type="button" onclick="window.location='../Home/ReceiptDelete.aspx'"  />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <br />
                    <br />
                    <table class="nav-justified" id="displaydetail">
                        <tr style=" Color:Blue; font-weight:bold;">
                        <%-- <td style="width: 5%;">
                    <input id="Checkbox1" type="checkbox" onclick='selectall();' />
                </td>--%>
                        <td align="center">
                               Sr No</td>
                                <td align="center" style="width:13%;">
                              Date</td>
                                <td align="center" style="width:13%;">
                              Receipt No</td>
                           <td align="center" style="width:13%;">
                               Student Code</td>
                             
                            <td align="center" >
                              Standard</td>
                               <td align="center" style="width:20%;">
                              Fee Type</td>
                            <td align="center" style="width:20%;">
                              Amount</td>
                       </tr>
                    </table>
                    <br />
                    <table class="nav-justified" >
                        <tr >
                            <td align="left">
                           <span style="color:Red; font-size:medium;"><strong>Note:</strong></span> <span style="color:Green;" font-size:medium;" > <strong>If you will delete the Receipt then it will not show anywhere in application.</strong></span> </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>

        </div>

</asp:Content>


