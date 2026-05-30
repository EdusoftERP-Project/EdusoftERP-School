<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BookLostOrDamageReport.aspx.cs" Inherits="Library_BookLostOrDamageReport" %>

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

    <%--===========================================================JAvascript===================================================================--%>
    <script type="text/javascript">

    $(document).ready(function () {
        debugger;
        $('#wait').hide();
        $('#txtfrom')[0].value = fngetDate();
        $("#txtfrom").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#txtto')[0].value = fngetDate();
        $("#txtto").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $("#txtaccess").bind("keyup", function (e) {
            debugger;
            fnAccessionAutoComplete();
        });

    });

   
   

        function fninsert()
        {
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "BookLostOrDamageReport.aspx/InsetMethod",
                data: "{AccessionNo:'" + $("#txtaccess")[0].value + "',FromDate:'" + $("#txtfrom")[0].value + "',ToDate:'" + $("#txtto")[0].value + "',RadioButton:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;                   
                    if (msg.d.length > 0) {
                        deleteRow('autocompleteTable1');
                        addTableRow('#autocompleteTable1', msg);
                        $('#wait').hide();
                        $("#btnview").attr('disabled', false);
                    }
                    else {
                        jAlert('Record not found.', 'Message', function (r) {
                            deleteRow('autocompleteTable1');
                            $("#btnview").attr('disabled', true);
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Message', function (r) {
                        $('#wait').hide();
                    });
                }
            });
        }

        //Autocomplete
        function fnAccessionAutoComplete() {
            $.ajax({
                type: "POST",
                url: "BookLostOrDamageReport.aspx/AccessAutoComple",
                data: "{AccessionNo:'" + $("#txtaccess")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtaccess").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtaccess')[0].value = LTrim(RTrim(loc_array[0]));
                          
                           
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


        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var total = 0;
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
                                tds += msg.d[z].SrNo;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Access;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BookType;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].NoteBook_quantity;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].Tele_No;
                                total += parseFloat(msg.d[z].Tele_No);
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
            jQtable.each(function () {
                var $table = $(this);
                var tds = '';
                var n = $('tr:last td', this).length + 1;
                tds += "<tr>";
                tds += "<td style='font-weight:bold;color:red' colspan='9' align='right'>Total</td>";
                tds += "<td style='font-weight:bold;color:red' align='right'>" + total.toFixed(2) + "</td>";
                tds += "</tr>";
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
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

        function ShowmodaldialogueBox() {
            window.open('../reports/ReportViewer.aspx?FileName=BookLostOrDamageReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        }

    </script>
    <%--=========================================================HTML============================================================================--%>

    <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> BookLostOrDamageReport </span>--%>
    <div>
       <table style="width: 90%; font-family:Book Antiqua;" class="table table-bordered" id="table1" align="center" border="0" >
              <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;width:35%">
              From
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td style="width:13%;">
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtfrom"
                    placeholder="DD/MM/YYYY" />
            </td>
   
            <td class="style1" style="vertical-align: middle; text-align: center; padding-right: 10px;width:4%;">
               TO
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtto"
                    placeholder="DD/MM/YYYY" />
            </td>

            </tr>
              <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Accession No.
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
             <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtaccess" value="YYY" />
            </td>
             <td align="left" colspan="2" style="color:Red;">
             
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL
                   
                </td>
                       
            </tr>
             <tr style="display:none;">
                <td colspan="5" align="center" >
                <input type="radio" value="1" id="rbtAddition" class="inputRadio" name="Chknewupdate"   />All Purchesh &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />Book Issued &nbsp;&nbsp;&nbsp;
                <input type="radio" value="3" id="rbtreturm" class="inputRadio" name="Chknewupdate"  />Book Returned
                <input type="radio" value="4" id="rbtlost" class="inputRadio" name="Chknewupdate" checked="checked" />Book Lost Or Damage
            </td>
            </tr>
     
            <tr>
            <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="btn btn-primary" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>
                    
            </div>

             <table id="autocompleteTable1" class="data-table" style="width: 90%; font-family:Book Antiqua;">
           <tr style="color:Blue;">
                <td style="width: 5%; display :none;">
                    <input id="Checkbox1" type="checkbox" />
                </td>
                <td style="width: 1%; font-weight: bold; font-size: small;">
                    Sr No
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Date
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    Accession No.
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Book Title
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                  Author
                </td>
                 <td style="width: 6%; font-weight: bold; font-size: small;">
                   Name 
                </td>            
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    ID No.
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    Fine Amount
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    Lost/Damage Amount
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    Total
                </td>
            </tr>
        </table>
           <div align="center" id="wait" style="display: none;">     
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>

