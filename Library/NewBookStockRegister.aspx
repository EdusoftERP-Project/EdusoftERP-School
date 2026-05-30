<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="NewBookStockRegister.aspx.cs" Inherits="Library_BookStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
  <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>
    <%--============================================javascript========================================--%>
     <script type="text/javascript">
         $(document).ready(function () {
             debugger;
             $("#txtbooktitle").bind("keyup", function (e) {
                 debugger;
                 fnTitleAutoComplete();
             });
         });

         function fnTitleAutoComplete() {
             debugger;
                 $.ajax({
                     type: "POST",
                     url: "NewBookStockRegister.aspx/TitleAutoComple",
                     data: "{BookTitle:'" + $("#txtbooktitle")[0].value + "'}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;

                         $("#txtbooktitle").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtbooktitle')[0].value = LTrim(RTrim(loc_array[0]));
                            fngetAuthor();
                            return false;
                            
                        }
                    });
                     },
                     error: function (msg) {
                         jAlert('Error Occured', 'Error MEssage', function () {
                         });
                     }
                 });
        }

        function fngetAuthor() {
            debugger;
            $.ajax({
                type: "POST",
                url: "NewBookStockRegister.aspx/GetAuthorDetails",
                data: "{BookTitle:'" + $("#txtbooktitle")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#txtauthor').get(0).options.length = 0
                        $('#txtauthor').get(0).options[0] = new Option("Select", "0");
                        $('#txtauthor').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#txtauthor').get(0).options[$('#txtauthor').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create Author Namer', 'Information Message', function (r) {
                            $('#txtauthor').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                      
                    });
                    return;
                }
            });
        }

        function fninsert() {
            $.ajax({
                type: "POST",
                url: "NewBookStockRegister.aspx/OnInsetMethod",
                data: "{BookTitle:'" + $("#txtbooktitle")[0].value + "',AuthorName:'" + $('#txtauthor option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //$("#btnsubmit").attr('disabled', true);
                    
                    if (msg.d.length > 0) {
                        deleteRow('autocompleteTable1');
                        addTableRow('#autocompleteTable1', msg); $("#btnview").attr('disabled', false);
                    }
                    else {
                        jAlert('Record not found.', 'Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Message', function (r) {
                    });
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
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i <= n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BookName;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Status;
                                tds += "</td>";
                                break;
                            case 4:
                                
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].subject1;
                                tds += "</td>";
                                tds += "<td style='width:8%;'align='center' >";
                                tds += msg.d[z].SS;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].subject2;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].subject3;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].subject4;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].subject5;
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


        function ShowmodaldialogueBox() {
            //window.open('../reports/ReportViewer.aspx?FileName=BookStatus.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            window.open('../reports/ReportViewer.aspx?FileName=BookStock.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        }


     </script>

    <%--====================================================================HTMl============================================--%>
   <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >>Book Stock Register  </span>--%>
    <div>
       <table style="width: 90%; font-family: Book Antiqua;" class="table table-bordered" id="table1" align="center" border="0" >
              <tr>
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 5px;">
              Book Title
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
             <td>
                <input type="text" class="form-control input-sm" style="width: 80%;" id="txtbooktitle" value="YYY"  />
            </td>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 5px;">
                   Author Name:&nbsp;&nbsp;
                </td>
                <td align="left">
                        <select id='txtauthor'class ="form-control input-sm" style='width:200px;'>
                        <option>YYY</option>
                        </select>
                </td> 
                </tr>
                  <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="btn btn-primary" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location.reload()='../Library/LiabraryManagement.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </table>

        <table id="autocompleteTable1" class="data-table" style="width: 90%;font-family: Book Antiqua;">
           <tr style="color:Blue;">
                <td style="width: 1%; font-weight: bold; font-size: small;">
                    Sr No
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Book Title
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Author
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Quantity
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Availabel
                </td>
                <td style="width: 6%;text-align:center; font-weight: bold; font-size: small;">
                    Rack No.
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Borrowed
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Good
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Damaged
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Lost
                </td>
            </tr>
        </table>


            </div>






</asp:Content>

