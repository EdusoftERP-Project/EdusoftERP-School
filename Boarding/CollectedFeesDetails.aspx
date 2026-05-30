<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CollectedFeesDetails.aspx.cs" Inherits="Boarding_CollectedFeesDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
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

    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
           
            $('#txtStartDate')[0].value = fngetDate();
            $('#txtStartDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtEndDate')[0].value = fngetDate();
            $('#txtEndDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

          

        });

        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "CollectedFeesDetails.aspx/ViewFile",
                data: "{StartDate: '" + $("#txtStartDate")[0].value + "',EndDate: '" + $("#txtEndDate")[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=CollectedFeeList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function displayrecord() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{StartDate: '" + $("#txtStartDate")[0].value + "',EndDate: '" + $("#txtEndDate")[0].value + "'}",
                url: "CollectedFeesDetails.aspx/DisplayData",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                deleteRow('tableUpdation');
                                addTableRow('#tableUpdation', msg);
                                $('#tableUpdation').show();
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error unable to add product type', 'Information Message', function (r) {

                    });
                    return;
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
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='left'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;' align='left'>";
                                if (z == 0) {
                                    tds += msg.d[z].StudentCode;
                                }
                                else
                                    if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode) {
                                        tds += msg.d[z].StudentCode;
                                    }
                                    else {

                                        tds += "-";
                                    }


                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;' align='left'>";
                                if (z == 0) {
                                    tds += msg.d[z].Name;
                                }
                                else
                                    if (msg.d[z].Name != msg.d[z - 1].Name) {
                                        tds += msg.d[z].Name;
                                    }
                                    else {

                                        tds += "-";
                                    }
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                               
                      
                           
                            case 6:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Amount;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].TransMode;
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
                debugger;
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 1:
                            tds += "<td colspan='6' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='left' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='left'>";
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
                            tds += "<td colspan='3' align='center' style='font-weight:bold'>By Cheque&emsp;&emsp;" + msg.d[msg.d.length - 1].ComputerFee + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td colspan='3' align='center' style='font-weight:bold'>By Cash&emsp;&emsp;" + msg.d[msg.d.length - 1].calenderfee + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td colspan='1' align='left' style='font-weight:bold'>Total&emsp;&emsp;" + msg.d[msg.d.length - 1].GrandTotal + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='left'>";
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


            </script>
             <input type="hidden" id="HiddenCode" enableviewstate="true" />

        <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
Hostel >>Collected Fees Details</span> 
    
    
    <table style="width: 100%;" class="table table-bordered" id="tableAddition" align="center"
        border="0">
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 95px ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width: 120px;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
          <td style="vertical-align: middle; text-align: right; width: 95px ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width:120px;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
       
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" onclick="displayrecord();"/>
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button"
                   onclick="ShowmodaldialogueBox();" />
                <input type="button"style="background-color:red" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" style="background-color:lightgrey"class="btn btn-primary btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%; display:none;" class="table table-bordered" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr>
                <td>
                    Sr.No
                </td>
                <td>
                   Date
                </td>
                <td>
                    Receipt No
                </td>
                <td>
                 Student Code
                </td>
                <td>
                   Name
                </td>
                 <td>
                   Room No
                </td>
                 <td>
                 Amount Paid
                </td>
                <td>
                   Cash/Cheque
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
   
     
</asp:Content>

