<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffAppliedLeave.aspx.cs" Inherits="HR_StaffAppliedLeave" %>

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
<%--   <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
   </style>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
  
<%--===============================================================JavaScript=============================================================================--%>

<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        debugger;
          getdetails();
    });


   function chechChange() {
       debugger;
        getdetails();
    }

    function getdetails() {
    debugger;
    var radioval=0;
    if ($("#rbtAddition").is(":checked")) {
            radioval=1;
        }
        else if ($("#rbtUpdation").is(":checked")) {
            radioval=2;
        }

        $.ajax({
            type: "POST",
            dataType: "json",
            contentType: "application/json;charset=utf-8",
            data: "{Radioval:'" + radioval + "'}",
            url: "StaffAppliedLeave.aspx/GetData",
            success: function (msg) {
                deleteRow('tblApplied');
                if (msg.d.length > 0) {
                    addTableRow('#tblApplied', msg);
                }
                else {
                    jAlert('Record Not Found', 'Error Message', function (r) {
                    });
                    return;
                }
            },
            error: function (msg) {
                jAlert('Record Not Found', 'Error Message', function (r) {
                });
                return;
            }
        });
    }


    function addTableRow(jQtable, msg) {
        deleteRow('tblApplied');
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
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;'align='center' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].MotherName;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].CreatedDate;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].Datenew;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].FatherName;
                            tds += "</td>";
                            break;
//                        case 8:
//                            tds += "<td style='width:10%;'align='center' >";
//                            if (msg.d[z].FatherName == "Pending")
//                            {
//                                // tds += "<input type='submit' value='Grant' id='Grant_" + msg.d[z].Applicant + "' class='btn btn-primary' onclick='UpdateData(this);'>";
//                                tds += "<a href='#' onclick='UpdateData(this);' id='Grant_" + msg.d[z].Applicant + "' class='btn btn-primary'><b>GRANT</b></a>"
//                            }
//                            else
//                            {
//                                //tds += "<input type='submit' value='Revoke' id='Revoke_" + msg.d[z].Applicant + "' class='btn btn-primary' onclick='UpdateData(this);'>";
//                                tds += "<a href='#' onclick='UpdateData(this);' id='Revoke_" + msg.d[z].Applicant + "' class='btn btn-primary'><b>REVOKE</b></a>"
//                            }
//                            tds += "</td>";
//                            break;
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

    function UpdateData(control) {
        debugger;
        // alert(control.id);
        var string = control.id;
        var string1 = string.split('_');
        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{Type:'" + string1[0] + "',ID:'" + string1[1] + "'}",
            url: "StaffAppliedLeave.aspx/UpdateData",
            contentType: "application/json;charset=utf-8",
            success: function (msg) {
                debugger;
                                if (msg.d == "-10") {
                                    jAlert('Error Occured.Contact Administrator', 'Error Message', function (r) {
                                    });
                                }
                                else if (msg.d == "-100") {
                                    jAlert('Error Occured.Please try Again', 'Error Message', function (r) {
                                    });
                                }
                                else if (msg.d == "100") {
                                    jAlert('Leave Granted SuccessFully', 'Success Message', function (r) {
                                        return false;
                                    });
                                }
                                else if (msg.d == "200") {
                                    jAlert('Leave Request has been Canceled', 'Success Message', function (r) {
                                    });
                                    return;
                                }
                                else if (msg.d == "-200") {
                                    jAlert('Error Occured.Please try Again', 'Error Message', function (r) {
                                    });
                                }
                                else {
                                    jAlert('Error Occured.Please try again', 'Error Message', function (r) {
                                    });
                                }
            },
            error: function (msg) {
                jAlert('Error Occured.Please try again', 'Error Message', function (r) {
                });
                return;
            }
        });
    }
</script>

<%--===============================================================HTML=============================================================================--%>

 <input type="hidden" value="HR" class="pageHead" />
   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> HR Staff Leave Status</span>
   <table style="width: 70%;" class="data-table" id="table1" align="center"
      border="0">
      <tr>
         <td colspan="4" align="center" >
            <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" onclick='chechChange();'
               name="Chknewupdate" />
            PENDING &nbsp;&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate"  onclick='chechChange();'/>GRANTED
         </td>
      </tr>
   </table>
  

   <table style="width: 100%;" class="data-table" id="tblApplied" align="center"
      border="0">
      <tr>
      <td>
      Sr. No
      </td>
      <td>
      Staff ID
      </td>
      <td>
      Staff Name
      </td>
      <td>
      Leave Type
      </td>
      <td>
      Leave Applied On
      </td>
      <td>
      Leave From
      </td>
      <td>
      Leave Till
      </td>
      <td>
      Status
      </td>
    <%--  <td>
        </td>  --%> 
      </tr>
  </table>

</asp:Content>

