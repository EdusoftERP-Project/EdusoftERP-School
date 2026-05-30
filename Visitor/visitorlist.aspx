<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" 
 AutoEventWireup="true" CodeFile="VisitorList.aspx.cs" Inherits="Visitor_visitorlist" %>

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
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
<script type="text/javascript">
    $(document).ready(function () {
        var elementName = $('.pageHead').val();
        $('#pageHead').text(elementName).attr("href", "../MENUS/VisitorMenu.aspx");
        $('#subHead').text('VISITOR LIST');
        $('#wait').hide();

        $('#txtstartdate')[0].value = fngetDate();

        $("#txtstartdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#txtenddate')[0].value = fngetDate();

        $("#txtenddate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
    });



    function fnGetExistingdetails() {
        debugger;
        $.ajax({
            type: "post",
            url: "visitorlist.aspx/GetExistingDetails",
            data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            deleteRow('table2');
                            addTableRow('#table2', msg);
                            $('#table2').show();
                            $('#btnclear').prop('disabled', null);
                        } else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnclear').prop('disabled', 'disabled');
                            });
                        }
                    }
                }

            },
            error: function (msg) {
                alert(msg.d);
                $('#table2').hide();
                $('#txtdate').focus();
                $('#btnclear').prop('disabled', 'disabled');
            }

        });
    }


    function deleteRow(tableID) {
        debugger;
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
                    tds = "<tr class='odd' style=backgruond-color:#E5E4E2;>";
                else
                    tds = "<tr class='even' style=background-color:#FFFFFF;>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:6%;' align='left'>";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
//                        case 2:
//                            tds += "<td style='width:10%;' align='left'>";
//                            tds += msg.d[z].ID;
//                            tds += "</td>";
//                            break;
                        case 2:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].ContactNo;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].LocalAddress;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].Publication;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:12%;' align='left'>";
                            tds += msg.d[z].Quantity;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += msg.d[z].admissionstd;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].StartTime;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:15%;' align='left'>";
                            tds += msg.d[z].EndTime;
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
    function fnclear() {
        $('#txtstartdate')[0].value = "";
        $('#txtenddate')[0].value = "";
        $('#table2').hide(); ;


    }

    function fndisplay() {
        debugger;
        $.ajax({
            type: "post",
            url: "visitorlist.aspx/viewfile",
           
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                window.open('../Reports/ReportViewer.aspx?filename=visitorlist.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error: function (msg) { 
            
            }

        });
    
    }
</script>
<%--<input type="hidden" value="VISITOR" class="pageHead" />e="c <span stylolor: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">--%>

        <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Visitor>> Visitor Report In Details</span>--%>

 <input type="hidden" value="VISITOR" class="pageHead" />
  <div class="form">
        <table id="table1" class="table table-condensed table-bordered" style="width: 100%; margin: 0px auto" align="center">
           <tr>
<td class="Label" align="right" style="width: 37%;">
Start Date
</td>
<%--<td align="left" style="width: 354px">
<input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm inputText" placeholder="dd/mm/yyyy" 
                        style="width: 133px" />
</td>--%>

  <td align="left" style="width:190px">
     <input id="txtstartdate" class="form-control input-sm inputText" onfocus="DoFocus(this);" onblur="DoBlur(this);" placeholder="dd/mm/yyyy" style="width:133px"/>
     </td>


<td class="Label" align="right" style="width: 5%;">
End Date
</td>
<td align="left">
<input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm inputText"  placeholder="dd/mm/yyyy" 
                        style="width: 133px" />
</td>
</tr>
                    <tr>
                    <td colspan="4" align="center">
                   <input class="btn btn-primary btn-sm" id="btnsubmit" value="SUBMIT" type="button" onclick="fnGetExistingdetails();"/>
                   <input class="btn btn-primary btn-sm" id="btnclear" disabled="disabled" value="DOWNLOAD" type="button"  style="background-color: #5CB85A;" onclick="fndisplay();"/>
                   <input class="btn btn-primary btn-sm" id="btnprint" value="CLEAR" type="button" style="background-color: #ff0000;" onclick="window.location='../Visitor/VisitorList.aspx'"/>
                   
                   <input class="btn btn-primary btn-sm" id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomeDashboard'" />
                   </td>
                   </tr>
                    </table>
                    </div>
                    <br />
                    <div>
                    <table id="table2" class="table table-condensed table-bordered data-table" style="width: 100%; display: none;">
    <tr>
        <td style="width:5%;color:Blue;">
           Sr.No.
        </td>
        <td style="width:5%;color:Blue;">
        Date
        </td>
       <%-- <td style="width:10%">
        ID
        </td>--%>
        <td style="width:15%;color:Blue;">
        Name
        </td>
        <td style="width:5%;color:Blue;">
        Contact No.
        </td>
        <td style="width:15%;color:Blue;">
        From
        </td>
        <td style="width:15%;color:Blue;">
        Regarding
        </td>
         <td style="width:12%;color:Blue;">
        Meet To
        </td>
      <td style="width:5%;color:Blue;">
        Card No
        </td>
        <td style="width:10%;color:Blue;">
        InTime
        </td>
        <td style="width:15%;color:Blue;">
        OutTime
        </td>       
     </tr>
        </table>
</div>



</asp:Content>

