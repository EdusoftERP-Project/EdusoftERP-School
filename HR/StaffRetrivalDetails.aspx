<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffRetrivalDetails.aspx.cs" Inherits="HR_StaffRetrivalDetails" %>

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
  <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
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
       .even{background-color:#E5E4E2}
       a:active
       {
       	color:Red;
       	}
   </style>

<%--==================================================================================JavaScript============================================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        debugger;
        $("#tableDetails").show();
        $("#tableSalary").hide();
        $("#tableLeave").hide();
        $("#Attendencedetails").hide();
        $("#AttendenceAbsenttt").hide();
        $("#AttendenceTotal").hide();
        $("#get").hide();
        $("#tablePayslip").hide();
        getDetail();
    });

    function DisplayRecord(control)
    {
        debugger;
        //alert(control.id);
        if (control.id == 1) {
            $("#tableDetails").show();
            $("#tableSalary").hide();
            $("#tableLeave").hide();
            $("#Attendencedetails").hide();
            $("#AttendenceAbsenttt").hide();
            $("#AttendenceTotal").hide();
            $("#get").hide();
            $("#tablePayslip").hide();
            getDetail();
        }
        else if (control.id == 2) {
            $("#tableDetails").hide();
            $("#tableSalary").show();
            $("#tableLeave").hide();
            $("#Attendencedetails").hide();
            $("#AttendenceAbsenttt").hide();
            $("#AttendenceTotal").hide();
            $("#get").hide();
            $("#tablePayslip").hide();
            GetSalary();
        }
        else if (control.id == 3) {
            $("#tableDetails").hide();
            $("#tableSalary").hide();
            $("#tableLeave").show();
            $("#Attendencedetails").hide();
            $("#AttendenceAbsenttt").hide();
            $("#AttendenceTotal").hide();
            $("#get").hide();
            $("#tablePayslip").hide();
            GetLeave();
        }
        else if (control.id == 4) {
            $("#tableDetails").hide();
            $("#tableSalary").hide();
            $("#tableLeave").hide();
            $("#Attendencedetails").hide();
            $("#AttendenceAbsenttt").hide();
            $("#AttendenceTotal").hide();
            $("#get").hide();
            $("#tablePayslip").show();
            PaySlipDetails();
        }
        else if (control.id == 5) {
            $("#Attendencedetails").show();
            $("#AttendenceAbsenttt").show();
            $("#AttendenceTotal").show();
            $("#get").show();
            $("#tableDetails").hide();
            $("#tableSalary").hide();
            $("#tableLeave").hide();
            $("#tablePayslip").hide();
            Attendence();
        }
    }

    function getDetail() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{StaffID:'" + $("#hiddenStaffID")[0].value + "'}",
            url: "StaffRetrivalDetails.aspx/GetDetails",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#txtName").val(JSON.parse(msg.d)[0].Name);
                $("#txtDOB").val(JSON.parse(msg.d)[0].DOB);
                $("#txtAddr").val(JSON.parse(msg.d)[0].Address);
                $("#txtContact").val(JSON.parse(msg.d)[0].ContactNo);
                $("#txtMail").val(JSON.parse(msg.d)[0].Email);
                $("#txtGender").val(JSON.parse(msg.d)[0].Gender);
                $("#txtMar").val(JSON.parse(msg.d)[0].MarritalStatus);
                $("#txtEdu").val(JSON.parse(msg.d)[0].Education);
                $("#txtBlood").val(JSON.parse(msg.d)[0].bloodgroup);
                $("#txtRef").val(JSON.parse(msg.d)[0].Reference);
                $("#txtAP").val(JSON.parse(msg.d)[0].Appointmentmode);
                if (JSON.parse(msg.d)[0].iscancelled == "0") {
                    $("#detailstatus").html('ACTIVE');
                    $("#detailstatus").css("color", "GREEN");
                }
                else {
                    $("#detailstatus").html('INACTIVE');
                    $("#detailstatus").css("color", "RED");
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;
            }

        });
    }

    function GetSalary() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{StaffID:'" + $("#hiddenStaffID")[0].value + "'}",
            url: "StaffRetrivalDetails.aspx/GetSalary",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "[0]") {
                    jAlert('Record not found', 'Error Message', function (r) {
                    });
                    return;
                }
                else {
                    $("#anumsal").val(JSON.parse(msg.d)[0].AnumSalary);

                    $("#txtBasic").val(JSON.parse(msg.d)[0].Basic);
                    $("#txthra").val(JSON.parse(msg.d)[0].HRA);
                    $("#txtConveyance").val(JSON.parse(msg.d)[0].Conveyance);
                    $("#txtspecial").val(JSON.parse(msg.d)[0].Special);
                    $("#txttravel").val(JSON.parse(msg.d)[0].Travel);
                    $("#txtMedical").val(JSON.parse(msg.d)[0].Medical);
                    $("#txtPhone").val(JSON.parse(msg.d)[0].Phone);
                    $("#txtAddOther").val(JSON.parse(msg.d)[0].AddOther);


                    $("#txtpf").val(JSON.parse(msg.d)[0].PF);
                    $("#txtesi").val(JSON.parse(msg.d)[0].ESI);
                    $("#txtprotax").val(JSON.parse(msg.d)[0].ProTax);
                    $("#txttds").val(JSON.parse(msg.d)[0].TDSIT);
                    $("#txtlic").val(JSON.parse(msg.d)[0].LIC);
                    $("#txtSubOther").val(JSON.parse(msg.d)[0].SubOther);


                    $("#txtTotal").val(JSON.parse(msg.d)[0].GrossSalary);
                    $("#txtless").val(JSON.parse(msg.d)[0].TotalLess);
                    $("#txtnet").val(JSON.parse(msg.d)[0].NetSal);
                }
            },
            error: function (msg) {
            }
        });
     }


     function GetLeave() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{StaffID:'" + $("#hiddenStaffID")[0].value + "'}",
             url: "StaffRetrivalDetails.aspx/GetLeave",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d == "[0]") {
                     jAlert('Record not found', 'Error Message', function (r) {
                     });
                     return;
                 }
                 else {
                     $("#PrevEL").val(JSON.parse(msg.d)[0].EL);
                     $("#PrevCL").val(JSON.parse(msg.d)[0].CL);
                     $("#PrevML").val(JSON.parse(msg.d)[0].ML);
                     $("#PrevSL").val(JSON.parse(msg.d)[0].SL);
                     $("#PrevDL").val(JSON.parse(msg.d)[0].DL);
                     $("#PrevOL").val(JSON.parse(msg.d)[0].OL);
                     $("#PrevTotalLeave").val(JSON.parse(msg.d)[0].TotalLeave);

                     $("#NewEL").val(JSON.parse(msg.d)[0].BalEL);
                     $("#NewCL").val(JSON.parse(msg.d)[0].BalCL);
                     $("#NewML").val(JSON.parse(msg.d)[0].BalML);
                     $("#NewSL").val(JSON.parse(msg.d)[0].BalSL);
                     $("#NewDL").val(JSON.parse(msg.d)[0].BalDL);
                     $("#NewOL").val(JSON.parse(msg.d)[0].BalOL);
                     $("#NewTotalLeave").val(JSON.parse(msg.d)[0].BalTotalLeave);
                 }
             },
             error: function (msg) {
             }
         });
     }

     function PaySlipDetails() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{StaffID:'" + $("#hiddenStaffID")[0].value + "'}",
             url: "StaffRetrivalDetails.aspx/GetPaySlip",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     debugger;
                     deleteRow('tablePayslip');
                     addTableRow('#tablePayslip', msg);
                 }
                 else {
                     jAlert('Record Not Found', 'Error Message', function (r) {
                     });
                 }
             },
             error: function (msg) {
                 jAlert('Error Occured', 'Error Message', function (r) {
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
                             tds += "<td style='width:10%;'align='left' >";
                             tds += msg.d[z].ContactNo;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:10%;'align='left' >";
                             tds += msg.d[z].MotherOccupation;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td style='width:10%;'align='center' >";
                             tds += msg.d[z].MotherName;
                             tds += "</td>";
                             break;
                         case 4:
                             tds += "<td style='width:10%;'align='center' >";
                             tds += msg.d[z].AccountNo;
                             tds += "</td>";
                             break;
                         case 5:
                             tds += "<td style='width:10%;'align='center' >";
                             tds += msg.d[z].StudentCode;
                             tds += "</td>";
                             break;
                         case 6:
                             tds += "<td style='width:10%;'align='center' >";
                             tds += msg.d[z].calenderfee;
                             tds += "</td>";
                             break;
                         case 7:
                             tds += "<td style='width:10%;'align='center' >";
                             tds += msg.d[z].monthfee;
                             tds += "</td>";
                             break;
                         case 8:
                             tds += "<td style='width:10%;'align='center' >";
                             tds += msg.d[z].FatherName;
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
     function Attendence() {
            debugger;
            $.ajax({
                type: "POST",
               data: "{StaffID:'" + $("#hiddenStaffID")[0].value + "'}",
                url: "StaffRetrivalDetails.aspx/AttendenceDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        Assignattendence(msg);
                        //  addTableRow('#Attendencedetails', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    //  $('#Attendencedetails').hide();
                }
            });
        }

        function Assignattendence(msg) {
            debugger;
            $('#TJan').html(JSON.parse(msg.d)[0].Total);
            $('#PJan').html(JSON.parse(msg.d)[0].Present);
            $('#AJan').html(JSON.parse(msg.d)[0].Absent);
            var AvgJan = 0;
            if (JSON.parse(msg.d)[0].Total != 0) {
                AvgJan = Math.round(parseFloat(JSON.parse(msg.d)[0].Present / JSON.parse(msg.d)[0].Total) * 100)
            }
            $('#AvgJan').html(AvgJan + '%');
            //$('#AvgJan').html(JSON.parse(msg.d)[0].Absent);

            $('#TFeb').html(JSON.parse(msg.d)[1].Total);
            $('#PFeb').html(JSON.parse(msg.d)[1].Present);
            $('#AFeb').html(JSON.parse(msg.d)[1].Absent);
            var AvgFeb = 0;
            if (JSON.parse(msg.d)[1].Total != 0) {
                AvgFeb = Math.round(parseFloat(JSON.parse(msg.d)[1].Present / JSON.parse(msg.d)[1].Total) * 100)
            }
            $('#AvgFeb').html(AvgFeb + '%');
            //$('#AvgFeb').html(JSON.parse(msg.d)[1].Absent);

            $('#TMar').html(JSON.parse(msg.d)[2].Total);
            $('#PMar').html(JSON.parse(msg.d)[2].Present);
            $('#AMar').html(JSON.parse(msg.d)[2].Absent);
            var AvgMar = 0;
            if (JSON.parse(msg.d)[2].Total != 0) {
                AvgMar = Math.round(parseFloat(JSON.parse(msg.d)[2].Present / JSON.parse(msg.d)[2].Total) * 100)
            }
            $('#AvgMar').html(AvgMar + '%');
            //$('#AvgMar').html(JSON.parse(msg.d)[2].Absent);

            $('#TApri').html(JSON.parse(msg.d)[3].Total);
            $('#PApri').html(JSON.parse(msg.d)[3].Present);
            $('#AApri').html(JSON.parse(msg.d)[3].Absent);
            var AvgApr = 0;
            if (JSON.parse(msg.d)[3].Total != 0) {
                AvgApr = Math.round(parseFloat(JSON.parse(msg.d)[3].Present / JSON.parse(msg.d)[3].Total) * 100)
            }
            $('#AvgApri').html(AvgApr + '%');
            //$('#AvgApri').html(JSON.parse(msg.d)[3].Absent);

            $('#TMay').html(JSON.parse(msg.d)[4].Total);
            $('#PMay').html(JSON.parse(msg.d)[4].Present);
            $('#AMay').html(JSON.parse(msg.d)[4].Absent);
            var AvgMay = 0;
            if (JSON.parse(msg.d)[4].Total != 0) {
                AvgMay = Math.round(parseFloat(JSON.parse(msg.d)[4].Present / JSON.parse(msg.d)[4].Total) * 100)
            }
            $('#AvgMay').html(AvgMay + '%');
            //$('#AvgMay').html(JSON.parse(msg.d)[4].Absent);

            $('#TJun').html(JSON.parse(msg.d)[5].Total);
            $('#PJun').html(JSON.parse(msg.d)[5].Present);
            $('#AJun').html(JSON.parse(msg.d)[5].Absent);
            var AvgJun = 0;
            if (JSON.parse(msg.d)[5].Total != 0) {
                AvgJun = Math.round(parseFloat(JSON.parse(msg.d)[5].Present / JSON.parse(msg.d)[5].Total) * 100)
            }
            $('#AvgJun').html(AvgJun + '%');
            //$('#AvgJun').html(JSON.parse(msg.d)[5].Absent);

            $('#TJul').html(JSON.parse(msg.d)[6].Total);
            $('#PJul').html(JSON.parse(msg.d)[6].Present);
            $('#AJul').html(JSON.parse(msg.d)[6].Absent);
            var Avgjul = 0;
            if (JSON.parse(msg.d)[6].Total != 0) {
                Avgjul = Math.round(parseFloat(JSON.parse(msg.d)[6].Present / JSON.parse(msg.d)[6].Total) * 100)
            }
            $('#AvgJul').html(Avgjul + '%');
            //$('#AvgJul').html(JSON.parse(msg.d)[6].Absent);

            $('#TAug').html(JSON.parse(msg.d)[7].Total);
            $('#PAug').html(JSON.parse(msg.d)[7].Present);
            $('#AAug').html(JSON.parse(msg.d)[7].Absent);
            var AvgAug = 0;
            if (JSON.parse(msg.d)[7].Total != 0) {
                AvgAug = Math.round(parseFloat(JSON.parse(msg.d)[7].Present / JSON.parse(msg.d)[7].Total) * 100)
            }
            $('#AvgAug').html(AvgAug + '%');
            //$('#AvgAug').html(JSON.parse(msg.d)[7].Absent);

            $('#TSep').html(JSON.parse(msg.d)[8].Total);
            $('#PSep').html(JSON.parse(msg.d)[8].Present);
            $('#ASep').html(JSON.parse(msg.d)[8].Absent);
            var AvgSep = 0;
            if (JSON.parse(msg.d)[8].Total != 0) {
                AvgSep = Math.round(parseFloat(JSON.parse(msg.d)[8].Present / JSON.parse(msg.d)[8].Total) * 100)
            }
            $('#AvgSep').html(AvgSep + '%');
            //$('#AvgSep').html(JSON.parse(msg.d)[8].Absent);

            $('#TOct').html(JSON.parse(msg.d)[9].Total);
            $('#POct').html(JSON.parse(msg.d)[9].Present);
            $('#AOct').html(JSON.parse(msg.d)[9].Absent);
            var AvgOct = 0;
            if (JSON.parse(msg.d)[9].Total != 0) {
                AvgOct = Math.round(parseFloat(JSON.parse(msg.d)[9].Present / JSON.parse(msg.d)[9].Total) * 100)
            }
            $('#AvgOct').html(AvgOct + '%');


            $('#TNov').html(JSON.parse(msg.d)[10].Total);
            $('#PNov').html(JSON.parse(msg.d)[10].Present);
            $('#ANov').html(JSON.parse(msg.d)[10].Absent);
            var AvgNov = 0;
            if (JSON.parse(msg.d)[10].Total != 0) {
                AvgNov = Math.round(parseFloat(JSON.parse(msg.d)[10].Present / JSON.parse(msg.d)[10].Total) * 100)
            }
            $('#AvgNov').html(AvgNov + '%');
            //$('#AvgNov').html(JSON.parse(msg.d)[10].Absent);

            $('#TDec').html(JSON.parse(msg.d)[11].Total);
            $('#PDec').html(JSON.parse(msg.d)[11].Present);
            $('#ADec').html(JSON.parse(msg.d)[11].Absent);
            var AvgDec = 0;
            if (JSON.parse(msg.d)[11].Total != 0) {
                AvgDec = Math.round(parseFloat(JSON.parse(msg.d)[11].Present / JSON.parse(msg.d)[11].Total) * 100)
            }
            //$('#AvgDec').html(JSON.parse(msg.d)[11].Absent);
            $('#AvgDec').html(AvgDec + '%');

        }


      // ---------- Attendence Present  ---------------
        function GetRecord(control) {
            debugger;
            deleteRow('AttendencePresent');
            deleteRow('AttendenceAbsent');
            deleteRow('Attendencetotal');
            var abc = control.id;
            //var a=0 , b=0 , c=0, d=0, e=0, f=0, g=0, h=0 ,i=0 ,j=0;
            var a = 0;
            if (abc == "PJan") {
                a = 1;
            }
            else if (abc == 'PFeb') {
                a = 2;
            }
            else if (abc == 'PMar') {
                a = 3;
            }
            else if (abc == 'PApri') {
                a = 4;
            }
            else if (abc == 'PMay') {
                a = 5;
            }
            else if (abc == 'PJun') {
                a = 6;
            }
            else if (abc == 'PJul') {
                a = 7;
            }
            else if (abc == 'PAug') {
                a = 8;
            }
            else if (abc == 'PSep') {
                a = 9;
            }
            else if (abc == 'POct') {
                a = 10;
            }
            else if (abc == 'PNov') {
                a = 11;
            }
            else if (abc == 'PDec') {
                a = 12;
            }


            $.ajax({
                type: "POST",
               data: "{StaffID:'" + $("#hiddenStaffID")[0].value + "'}",
                url: "StaffRetrivalDetails.aspx/getPresent",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        // deleteRow('AttendencePresent');
                        $('#AttendenceAbsent ').hide();
                        $('#Attendencetotal ').hide();

                        $('#AttendencePresent ').show();
                        addTableRowPresent('#AttendencePresent', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    $('#AttendencePresent').hide();
                }
            });
        }

        function addTableRowPresent(jQtable, msg) {
            // deleteRow('AttendencePresent');
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                debugger;
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i <= n; i++) {
                        //                    for (var i = 1; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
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


        function GetRecord1(control) {
            debugger;
            deleteRow('AttendencePresent');
            deleteRow('AttendenceAbsent');
            deleteRow('Attendencetotal');
            var abc = control.id;
            var b = 0;
            if (abc == "AJan") {
                b = 1;
            }
            else if (abc == 'AFeb') {
                b = 2;
            }
            else if (abc == 'AMar') {
                b = 3;
            }
            else if (abc == 'AApri') {
                b = 4;
            }
            else if (abc == 'AMay') {
                b = 5;
            }
            else if (abc == 'AJun') {
                b = 6;
            }
            else if (abc == 'AJul') {
                b = 7;
            }
            else if (abc == 'AAug') {
                b = 8;
            }
            else if (abc == 'ASep') {
                b = 9;
            }
            else if (abc == 'AOct') {
                b = 10;
            }
            else if (abc == 'ANov') {
                b = 11;
            }
            else if (abc == 'ADec') {
                b = 12;
            }

            $.ajax({
                type: "POST",
                 data: "{StaffID:'" + $("#hiddenStaffID")[0].value + "'}",
                url: "StaffRetrivalDetails/getAbsent",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        // deleteRow('AttendenceAbsent');
                        $('#AttendencePresent').hide();
                        $('#Attendencetotal').hide();

                        $('#AttendenceAbsent').show();
                        addTableRowPresent('#AttendenceAbsent', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    $('#AttendenceAbsent').hide();
                }
            });

            function addTableRowPresent(jQtable, msg) {
                // deleteRow('AttendenceAbsent');
                debugger;
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    debugger;
                    var count = table.rows.length;
                    jQtable.each(function () {
                        debugger;
                        var $table = $(this);
                        // Number of td's in the last table row         
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i <= n; i++) {
                            //                    for (var i = 1; i < n; i++) {
                            debugger;
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += z + 1;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Name;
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
        }


        // ---------- Attendence Total  ---------------

        function GetRecord2(control) {
            debugger;
            deleteRow('AttendencePresent');
            deleteRow('AttendenceAbsent');
            deleteRow('Attendencetotal');
            var abc = control.id;
            var c = 0;
            if (abc == "TJan") {
                c = 1;
            }
            else if (abc == 'TFeb') {
                c = 2;
            }
            else if (abc == 'TMar') {
                c = 3;
            }
            else if (abc == 'TApri') {
                c = 4;
            }
            else if (abc == 'TMay') {
                c = 5;
            }
            else if (abc == 'TJun') {
                c = 6;
            }
            else if (abc == 'TJul') {
                c = 7;
            }
            else if (abc == 'TAug') {
                c = 8;
            }
            else if (abc == 'TSep') {
                c = 9;
            }
            else if (abc == 'TOct') {
                c = 10;
            }
            else if (abc == 'TNov') {
                c = 11;
            }
            else if (abc == 'TDec') {
                c = 12;
            }

            $.ajax({
                type: "POST",
                data: "{StaffID:'" + $("#hiddenStaffID")[0].value + "'}",
                url: "StaffRetrivalDetails/getTotalAttendence",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        //                        deleteRow('Attendencetotal');
                        $('#AttendencePresent').hide();
                        $('#AttendenceAbsent').hide();

                        $('#Attendencetotal').show();
                        addTableRowTotal('#Attendencetotal', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    $('#Attendencetotal').hide();
                }
            });

            function addTableRowTotal(jQtable, msg) {
                // deleteRow('AttendenceAbsent');
                debugger;
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    debugger;
                    var count = table.rows.length;
                    jQtable.each(function () {
                        debugger;
                        var $table = $(this);
                        // Number of td's in the last table row         
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i <= n; i++) {
                            //                    for (var i = 1; i < n; i++) {
                            debugger;
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += z + 1;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Name;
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
        }



</script>
<%--==================================================================================HTML============================================================================--%>
<input type="hidden" id="hiddenStaffID" value="<%= Session["StaffDetailsID"]%>"/>
<%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator >> Staff Retrival </span>--%>
     <table style="width: 70%;background: #ffeb3ba8;" class="data-table" id="table1" align="center" border="0">
        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;"><a href="#" onclick="DisplayRecord(this);" id='1'>Personal Information</a></td>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;"><a href="#" onclick="DisplayRecord(this);" id='5'>Attendance Details</a></td>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;"><a href="#" onclick="DisplayRecord(this);" id='2'>Salary Details</a></td>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;"><a href="#" onclick="DisplayRecord(this);" id='3'>Leave Details</a></td>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;"><a href="#" onclick="DisplayRecord(this);" id='4'>Pay Slip</a></td>
        </tr>
    </table>

     <table style="width: 80%;color:Black;font-weight:bold;margin-top:20px;" class="data-table" id="tableDetails" align="center" border="0">
      <tr>
      <td align="right">Name</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtName" readonly="readonly" /></td>
      <td align="right">DOB</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtDOB" readonly="readonly" /></td>      
      </tr>

      <tr>
      <td align="right">Address</td>
      <td><textarea rows="4" style="width: 350px;" class="form-control input-sm" id="txtAddr" readonly="readonly" ></textarea></td>
      <td align="right">Status</td>
      <td align="left" id="detailstatus"></td>
      </tr>

      <tr>
      <td align="right">ContactNo</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtContact" readonly="readonly" /></td>
      <td align="right">Email</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtMail" readonly="readonly" /></td>      
      </tr>

      <tr>
      <td align="right">Gender</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtGender" readonly="readonly" /></td>
      <td align="right">Marritial Status</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtMar" readonly="readonly" /></td>      
      </tr>

      <tr>
      <td align="right">Education</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtEdu" readonly="readonly" /></td>
      <td align="right">Blood Group</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtBlood" readonly="readonly" /></td>      
      </tr>

      <tr>
      <td align="right">Refrence</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtRef" readonly="readonly" /></td>
      <td align="right">Appointment Mode</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtAP" readonly="readonly" /></td>      
      </tr>

    </table>

<%--==================================================================================Attendance Table============================================================================--%>   
       <%-- <table class="style1" border="1" width="100%" id="Attendencedetails">--%>

         <table style="width: 70%;color:Black;font-weight:bold;" class="data-table"  id="Attendencedetails"  align="center"   border="1" >
            <tr>
                <td colspan="5" style="font-weight: 700; text-align: center">
                    ATTENDENCE DETAILS</td>
            </tr>
             <tr style="background-color:yellow">
                <td style="font-weight: 700; text-align: center">
                    Month</td>
                <td style="font-weight: 700; text-align: center">
                    Total Days</td>
                <td style="font-weight: 700; text-align: center">
                    Present</td>
                <td style="font-weight: 700; text-align: center">
                    Absent</td>
                <td style="font-weight: 700; text-align: center">
                    Average</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    June</td>
                <td style="font-weight: 700; text-align: center; " id="TJun" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PJun" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AJun" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgJun"> 
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    July</td>
                <td style="font-weight: 700; text-align: center; " id="TJul" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PJul" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AJul" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgJul">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    August</td>
                <td style="font-weight: 700; text-align: center;" id="TAug" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PAug" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AAug" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgAug">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    September</td>
                <td style="font-weight: 700; text-align: center;" id="TSep" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PSep" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700;text-align: center; background-color:red" id="ASep" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgSep">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    October</td>
                <td style="font-weight: 700; text-align: center; " id="TOct" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="POct" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AOct" onclick="GetRecord1(this);"> 
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgOct">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    November</td>
                <td style="font-weight: 700; text-align: center;" id="TNov" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PNov" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="ANov" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgNov">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    December</td>
                <td style="font-weight: 700; text-align: center; " id="TDec" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PDec" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700;text-align: center; background-color:red" id="ADec" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgDec">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    January</td>
                <td style="font-weight: 700; text-align: center; " id="TJan" onclick="GetRecord2(this);">
                    &nbsp;</td>
                <td style="font-weight: 700;text-align: center; background-color:#0aab59" id="PJan" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AJan" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgJan">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    Feburary</td>
                <td style="font-weight: 700; text-align: center; " id="TFeb" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PFeb" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AFeb" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgFeb">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    March</td>
                <td style="font-weight: 700; text-align: center; " id="TMar" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PMar" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AMar" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgMar">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    April</td>
                <td  style="font-weight: 700; text-align: center; " id="TApri" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PApri" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AApri" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgApri">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    May</td>
                <td style="font-weight: 700; text-align: center; " id="TMay" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:#0aab59" id="PMay" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; background-color:red" id="AMay" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgMay">
                    &nbsp;</td>
            </tr>
        </table>
    <span style="color: red;font-size: 14pt;" id="get">&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;  Select the number to get reprot  </span>
  
   <div id="AttendenceAbsenttt">
     <table style="width: 40%;color:Black;font-weight:bold;margin-top:50px; display:none;" class="data-table" id="AttendenceAbsent" align="center" border="0">  
      <tr><td colspan="3" style="width: 40%;color:Black;font-weight:bold;text-align: center;">Absent</td></tr>
      <tr>
      <td>Sr No.</td>
      <td>Date</td>
      <td>Absent</td>
      </tr>
       </table>
    </div>

    <div id="AttendenceTotal">
     <table style="width: 40%;color:Black;font-weight:bold;margin-top:50px; display:none;" class="data-table" id="Attendencetotal" align="center" border="0">  
      <tr><td colspan="3" style="width: 40%;color:Black;font-weight:bold;text-align: center;">Total Days</td></tr>
      <tr>
      <td>Sr No.</td>
      <td>Date</td>
      <td>Status</td>
      </tr>
       </table>
    </div>

 
<%--==================================================================================Salary Table============================================================================--%>    
<table style="width: 70%;color:Black;font-weight:bold;" class="data-table" id="tableSalary" align="center"
      border="0">
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Salary Per Anum
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="anumsal" value="0" disabled="disabled"/>
         </td>
         <td>
         </td>
         <td colspan="3">
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Basic
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtBasic" value="0" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Provident Fund
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtpf" value="0" disabled="disabled"/>
         </td>
      </tr>
       <tr>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            HRA
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txthra" value="0" disabled="disabled" />
         </td>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            E.S.I
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtesi" value="0" disabled="disabled" />
         </td>
      </tr>
     
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Conveyance
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtConveyance" value="0" disabled="disabled" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Professional Tax
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtprotax" value="0" disabled="disabled"/>
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Special
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtspecial" value="0" disabled="disabled" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            TDS/IT
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txttds" value="0" disabled="disabled"/>
         </td>
      </tr>
       <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Travel
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txttravel" value="0" disabled="disabled" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            LIC
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtlic" value="0" disabled="disabled" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Medical
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtMedical" value="0" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Other
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtSubOther" value="0" disabled="disabled" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Phone
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtPhone" value="0" disabled="disabled" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Other
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtAddOther" value="0" disabled="disabled" />
         </td>
      </tr>
     
      <tr>
      <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Gross Salary
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtTotal" value="0" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Total Less
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtless" value="0" disabled="disabled"/>
            </td>
      </tr>
       <tr>
      <td>
           </td>
         <td>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Net Salary
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtnet" value="0" disabled="disabled" />
            </td>
      </tr>
     </table>


<%--==================================================================================Salary Leave============================================================================--%>    
<table style="width: 70%;color:Black;font-weight:bold;" class="data-table" id="tableLeave" align="center" border="0">

        <tr>
            <td colspan='2'></td>
            <td >Alloted</td>
            <td >Balance</td>
            </tr>
        <tr>
            <td colspan='2'>EL :</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="PrevEL" disabled="disabled"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewEL" disabled="disabled"/></td>
        </tr>
        <tr>
            <td colspan='2'>CL :</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="PrevCL" disabled="disabled"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewCL" disabled="disabled"/></td>
        </tr>
        <tr>
            <td colspan='2'>ML :</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="PrevML" disabled="disabled"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewML" disabled="disabled"/></td>
        </tr>
        <tr>
            <td colspan='2'>SL :</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="PrevSL" disabled="disabled"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewSL" disabled="disabled"/></td>
        </tr>
        <tr>
            <td colspan='2'>DL :</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="PrevDL" disabled="disabled"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewDL" disabled="disabled"/></td>
        </tr>
        <tr>
            <td colspan='2'>OL :</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="PrevOL" disabled="disabled"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewOL" disabled="disabled"/></td>
        </tr>
        <tr>
            <td colspan='2' align="right">Total Leave :</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="PrevTotalLeave" disabled="disabled"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewTotalLeave" disabled="disabled"/></td>
        </tr>
</table>

<%--==================================================================================Salary Leave============================================================================--%>    
<table style="width: 70%;color:Black;font-weight:bold;" class="data-table" id="tablePayslip" align="center" border="0">
<tr>
    <td>Sr No</td>
    <td>Total Days</td>
    <td>Present</td>
    <td>Absent</td>
    <td>Granted</td>
    <td>Payble</td>
    <td>Grosss</td>
    <td>Net Payble</td>
    <td>Salary Month</td>
</tr>
</table>
</asp:Content>

