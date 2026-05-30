<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PeriodicalReport.aspx.cs" Inherits="Reports_PeriodicalReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" >
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
 <%--   ===========================================================JAvaScript============================================================--%>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            fngetPublication();

        });
        
        fngetBoottype();
        fngetSubscription();
        fnGetCategory();
        $('#rbtnew').prop('checked', 'checked');
        $('#txtbooktitle').bind('keyup', function (e) {
            debugger;
            if ($('#txtbooktitle')[0].value != "") {
                if ($('#txtbooktitle')[0].value.length >= 1) {
                    //                        fngetBookcode($('#txtbooktitle'));
                }
            }
        });

        function fngetdata() {
            debugger;
            deleteRow('autocompleteTable');
             $.ajax({
              type: "POST",
              data: "{Category:'" + $('#ddlcategory option:selected').val() + "', Title:'" + $('#ddltitle option:selected').text() + "' , JournalType:'" + $('#ddljournalType option:selected').val() + "',Subscription:'" + $('#ddlsubscription option:selected').text() + "',Publishers:'" + $('#ddlPublishers option:selected').val() + "'}",
                url: "PeriodicalReport.aspx/GetDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);

                                $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";

                                $('#btldisplay').prop('disabled', null);

                            } else{
                                jAlert('Record not found.', 'Information Message', function (r) {
                                
                                });
                            }
                        }
                        else {

                            jAlert('Record not found.', 'Information Message', function (r) {
                              
                            });
                        }
                    }
                },

                error: function (msg) {
                    alert(msg.d);
                   
                }
            });

        }


        function fngetPublication() {
            debugger;
            $.ajax({
                type: "POST",
                url: "PeriodicalReport.aspx/GetpublicationDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
            
                    if (msg.d.length > 0) {
                        $('#ddlPublishers').get(0).options.length = 0
                        $('#ddlPublishers').get(0).options[0] = new Option("Select", "0");
                        $('#ddlPublishers').get(0).options[0] = new Option("YYY", "YYY");
                        
                        $.each(msg.d, function (index, item) {
                            $('#ddlPublishers').get(0).options[$('#ddlPublishers').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create publication category master', 'Information Message', function (r) {
                            $('#ddlPublishers').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlPublishers').focus();
                    });
                    return;
                }
            });
        }

        function fnGetCategory() {
            debugger;
            $.ajax({
                type: "POST",
                url: "PeriodicalReport.aspx/GetCategoryDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                

                    if (msg.d.length > 0) {
                        $('#ddlcategory').get(0).options.length = 0
                        $('#ddlcategory').get(0).options[0] = new Option("Select", "0");
                        $('#ddlcategory').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#ddlcategory').get(0).options[$('#ddlcategory').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddlcategory').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {y
                        $('#ddlcategory').focus();
                    });
                    return;
                }
            });
        }

        function fngetBoottype() {
            debugger;
            $.ajax({
                type: "POST",
                url: "PeriodicalReport.aspx/GetBooktypeDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                  
                    if (msg.d.length > 0) {
                        $('#ddltitle').get(0).options.length = 0
                        $('#ddltitle').get(0).options[0] = new Option("Select", "0");
                        $('#ddltitle').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#ddltitle').get(0).options[$('#ddltitle').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddltitle').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddltitle').focus();
                    });
                    return;
                }
            });
        }

        function fngetSubscription(){
            debugger;
            $.ajax({
                type: "POST",
                url: "PeriodicalReport.aspx/GetSubscription",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                   
                    if (msg.d.length > 0) {
                        $('#ddlsubscription').get(0).options.length = 0
                        $('#ddlsubscription').get(0).options[0] = new Option("Select", "0");
                        $('#ddlsubscription').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#ddlsubscription').get(0).options[$('#ddlsubscription').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddlsubscription').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlsubscription').focus();
                    });
                    return;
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
            }
            catch (e) {
                alert(e);
            }
        }


        function fndisplay() { 
        debugger;
            var data = "";
            var url = "";
            if ($('#ddlcategory option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
               // data = "{Category:'" +$('#ddlcategory option:selected').text() + "',Title:'" + $('#ddltitle option:selected').text() + "',Journal Type'" + $('#ddljournalType option:selected').val() + "',	Publishers:'" + $('#ddlsubscription option:selected').text() + "',Subscription:'" + $('#ddlPublishers option:selected').text() + "'}",
                url = "PeriodicalReport.aspx/ViewFile";
            }
            else {
//                data = "{pament:'" + $('input[name="Chknewupdate"]:checked').val() + "'}";
                url = "PeriodicalReport.aspx/ViewFile";
            }


            $.ajax({
                type: "POST",
                url: url,
                data:data,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=PeriodicalReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                  
                    $('#wait').hide();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                   
                }
            });
        }
        function addTableRow(jQtable, msg) {
            debugger;
            // deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].SurName
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Subject
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Category
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].BookName
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject1
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject10
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject2
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject3
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject5
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject6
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
        Libary >> Periodical Reports </span>--%>
<%--    <div class="header" style="background-color: #060613; color: FloralWhite; font-family:Book Antiqua;">
     </div>--%>

     <div  class="form">
    <table  id="table1" class="data-table" style="width: 99%; font-family:Book Antiqua;">
     
     
     <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Category: &nbsp;
                </td>
                <td>
                    <select id="ddlcategory" style="width: 145px;" class="form-control input-sm">
                     <option>YYY</option>
                    </select>
                </td>

                <td class="col-sm-2" align="right" style="width: 6%;">
                    Title:&nbsp;&nbsp;
                </td>


                 <td>
                    <select id="ddltitle" style="width: 145px;" class="form-control input-sm">
                    <option>YYY</option>
                    </select>
                </td>
               
              
          </tr>


            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Journal Type:&nbsp;&nbsp;
                </td>


                 <td>
                    <select id="ddljournalType" style="width: 145px;" class="form-control input-sm">
                   <%-- <select id="txtjournaltype" style="width: auto;">--%>
                        <option value="0">YYY</option>
                        <option value="1">Journal</option>
                         <option value="2">Magazine</option>
                          <option value="3">NewsPaper</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 6%;">
                    Subscription:&nbsp;&nbsp;
                </td>


                 <td>
                    <select id="ddlsubscription" style="width: 145px;" class="form-control input-sm">
                   <option>YYY</option>
                    </select>
                </td>
               
            </tr>


            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Publishers:&nbsp;&nbsp;
                </td>


                 <td>
                    <select id="ddlPublishers" style="width: 145px;" class="form-control input-sm">
                   <option>YYY</option>
                    </select>
                </td>
                 <td class="col-sm-2" align="right" style="width: 6%;">
                    &nbsp;&nbsp;
                </td>
                <td class="col-sm-2" align="right" style="width: 43%;">
                   &nbsp;&nbsp;
                </td>
                
            </tr>

     
     </table>
     </div>
     <div>
    <table style="width: 100%; font-family:Book Antiqua;" id="tblbutton">
            <tr>
                <td align="center" colspan="4">
                    <input class="button btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                     <input class="button" id="btldisplay" value="Display" type="button" onclick="fndisplay();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" style="background-color:lightgrey; color:Black" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                  
                </td>
            </tr>
        </table>
     </div>
     <table id="autocompleteTable" align="center" class="data-table" style="width: 100%; font-family:Book Antiqua;">

     <tr style="color:blue;">
                <td style="width: 2%; text-align: center;">
                    <b>SR.NO</b>
                </td>
                <td style="width: 7%; text-align: center;">
                    <b>Category</b>
                </td>
                <td style="width: 6%; text-align: center;">
                    <b>BookTitle</b>
                </td>
                <td style="width: 7px; text-align: center;">
                    <b>JournalType</b>
                </td>
                <td style="width: 7px; text-align: center;">
                    <b>Subscription</b>
                </td>
            <%--    <td style="width: 5%; text-align: center;">
                    <b>Status</b>
                </td>--%>
                <td style="width: 7px; text-align: center;">
                    <b>Publication</b>
                </td>
                <td style="width: 7%; text-align: center;">
                    <b>Foundation</b>
                </td>
                <td style="width: 3%; text-align: center;">
                    <b>Bill.No</b>
                </td>
                <td style="width: 3%; text-align: center;">
                    <b>Amount</b>
                </td>
                <td style="width: 3%; text-align: center;">
                    <b>No.ofCD</b>
                </td>
                <td style="width: 5%; text-align: center;">
                    <b>CD facility</b>
                </td>
              <td style="width: 3%; text-align: center;">
                    <b>Rack Number</b>
                </td>
                <td style="width: 3%; text-align: center;">
                    <b>Order No</b>
                </td>

              
            </tr>
     </table>

</asp:Content>













