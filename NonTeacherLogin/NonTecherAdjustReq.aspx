<%@ Page Title="" Language="C#" MasterPageFile="~/NonTeacherLogin/NonTeacherMaster.master" AutoEventWireup="true" CodeFile="NonTecherAdjustReq.aspx.cs" Inherits="NonTeacherLogin_NonTecherAdjustReq" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>


     <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   
    <%--================================================================For JAlert Design============================================================--%>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>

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
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
   <%--================================================================For JAlert Design============================================================--%> 


    <title></title>
    <style type="text/css">
        .btn.outline
        {
            background: none;
            padding: 12px 22px;
        }
        
        .btn-primary.outline
        {
            border: 2px solid #0099cc;
            color: #0099cc;
        }
        .btn-primary.outline:hover, .btn-primary.outline:focus, .btn-primary.outline:active, .btn-primary.outline.active, .open > .dropdown-toggle.btn-primary
        {
            color: #33a6cc;
            border-color: #33a6cc;
        }
        .btn-primary.outline:active, .btn-primary.outline.active
        {
            border-color: #007299;
            color: #007299;
            box-shadow: none;
        }
        .height
        {
            height: 100px;
            width: 200px;
        }
        .container
        {
            height: 10em;
            position: relative;
        }
        .container.p
        {
            position: absolute;
            top: 50%;
            left: 50%;
            margin-right: -50%;
            transform: translate(-50%, -50%);
            bottom: 111px;
            margin-left: 0;
            margin-top: 0;
            margin-bottom: 0;
        }
        .col
        {
            background-color: #E74C3C;
            font-family: "Times New Roman" , Times, serif;
            font-size: 14px;
            font-weight: bold;
            font-variant: normal;
            color: #ffffff;
        }
        .orange-circle-button
        {
            box-shadow: 2px 4px 0 2px rgba(0,0,0,0.1);
            margin: auto;
            border-radius: 20px;
            height: 8em;
            width: 12em;
            position: relative;
        }
        .orange-circle-button:hover
        {
            color: Navy;
            text-decoration: none;
            border-color: #ff7536;
        }
        #btnsubmit
        {
            background-color:#E74C3C;
        }
    </style>

<%--=================================================================JavaScript=================================================================================--%>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            GetAdjustReq();
        });

        function GetAdjustReq() {
            debugger;
            deleteRow('autotable');
            $.ajax({
                type: "POST",
                data: "{IsUpdate:" + $('input[name=Chknewupdate]:checked').val() + "}",
                url: "NonTecherAdjustReq.aspx/GetList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autotable', msg);
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Record not found.', 'Information Message', function (r) {
                    });
                }
            });
        }


        function addTableRow(jQtable, msg) {
            debugger;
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

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].FatherMail;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].MotherMail;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].SelfMail;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ContactNo;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='ConfirmAction(this);' id='App_" + msg.d[z].StudentCode + "' class='btn btn-primary'><b>Approve</b></a>"
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='ConfirmAction(this);' id='Can_" + msg.d[z].StudentCode + "' class='btn btn-primary' style='background-color:red;border-color:red;'><b>Reject</b></a>"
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


        function ConfirmAction(control) {
            debugger;
            var splitval = control.id.split('_');
            if (splitval[0] == "Can") {
                jConfirm('Are you sure you want to Cancel this request?', 'Confirm Cancellation', function (r) {
                    if (r) {
                        UpdateReq(control, 2);
                    }
                });
            }
            else {
                jConfirm('Are you sure you want to Approve this request?', 'Confirm Approval', function (r) {
                    if (r) {
                        $('#UpdateGrant').prop("disabled", true);
                        UpdateReq(control, 0);
                    }
                });
            }


        }


        function UpdateReq(control, val) {
            debugger;
            var splitval = control.id.split('_');
            $.ajax({
                type: "POST",
                data: "{Type:" + val + ",ID:'" + splitval[1] + "'}",
                url: "NonTecherAdjustReq.aspx/UpdateReq",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == 0) {
                        jAlert('Request Approved Succuessfully', 'Information Message', function (r) {
                        });
                    }
                    else if (msg.d == 2) {
                        jAlert('Request Rejected Succuessfully', 'Information Message', function (r) {
                        });
                    }
                    else {
                        jAlert('Error Occured Please Try Again', 'Error Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured PLease Try Again', 'Error Message', function (r) {
                    });
                }
            });
        }


    </script>

<%--=================================================================HTML=================================================================================--%>

    <table style="width: 80%;color:Black;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" onclick='GetAdjustReq();' />
                ADDITION &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick='GetAdjustReq();' />UPDATION
            </td>
        </tr>
    </table>
    
    <table style="width:80%;color:Black;font-weight:bold;" class="data-table" id="autotable" align="center" border="0" ">  
    <tr>
    <td align="center">SR. NO</td>
    <td align="center">Requested By</td>
    <td align="center">Requested On</td>
    <td align="center">Leave From</td>
    <td align="center">Leave Till</td>
    <td align="center">Total Days</td>
    <td align="center"></td>
    <td align="center"></td>
    </tr>
    </table>


</asp:Content>


