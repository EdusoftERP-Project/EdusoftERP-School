<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="LeaveApplicantEntry.aspx.cs" Inherits="Reports_LeaveApplicantEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <style>
  .NewDiv{  position: absolute;
            top: 50% ;
            left: 25%
            }
</style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            getexistingnews();
            $('#txtapproveddate1')[0].value = fngetDate();
            $("#txtapproveddate1").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            var elementName = $('.pageHead').val();
            $('#pageHead').text(elementName).attr("href", "../MENUS/MasterMenu.aspx");
            $('#subHead').text('News Announcement');
            debugger;
        });
        function getexistingnews() {
            debugger;                                 
            $.ajax({
                type: "POST",
                url: "LeaveApplicantEntry.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {             
                    debugger;
                    if (msg.d.length > 0) {
                        deleteRow("newsupdation");
                        addTableRowDetails('#newsupdation', msg);
                    }
                    else
                    {
                        jAlert("😞 No Data Found 😞", "Information Message", function () {
                           // window.location.reload();
                            return false;
                        });
                    }
                },
                error: function () {
                    jAlert("Error Occured.Please try again", "Error Message", function () {
                         window.location.reload();
                        return false;
                    });
                }
            });
        }

        function addTableRowDetails(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            //            var Access = '<%= Session["Access"] %>';
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        var Access = msg.d[z].Name;
                        // var link =  msg.d[z].Level;
                        var filename = msg.d[z].FilledDate;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:12%;' align='center' >";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                  
                                case 2:
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += msg.d[z].Time;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].Subject;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].School;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].AgencyName;
                                    tds += "</td>";
                                    break;
                                case 6:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 7:                                    
                                    tds += "<td style='width:10%; align='left' >";
                                    tds += msg.d[z].Classname;
                                    tds += "</td>";                               
                                    break;
                                case 8:
                                    if (msg.d[z].Status == 0) {
                                        tds += "<td style='width:10%;color:red;' align='left' >";
                                        tds += msg.d[z]._Confirm;
                                        tds += "</td>";
                                        break;
                                    }
                                    else if (msg.d[z].Status == 1) {
                                        tds += "<td style='width:10%; color:green;' align='left' >";
                                        tds += msg.d[z]._Confirm;
                                        tds += "</td>";
                                        break;
                                    }
                                    else {
                                        tds += "<td style='width:10%; color:#9d00ff;' align='left' >";
                                        tds += msg.d[z]._Confirm;
                                        tds += "</td>";
                                        break;
                                    }
                                case 9:
                                    debugger;
                                    tds += "<td style='width:5%;' align='center'>";
                                    //tds += "<a href='#'  onclick='Editmoti("+ msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='btn btn-default'></span></a>"                                   
                                    tds += "<input type='button' class='btn btn-success glow-on-hover' data-toggle='modal' id='Arvind' data-target='#Myheart' value='EDIT' onclick='Editmoti(" + msg.d[z].ID + ")'/>";
                                    tds += "</td>";
                                    break;
                                case 10:
                                    debugger;
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += "<a href='#' class='btn btn-primary' onclick='PrintApplication(" + msg.d[z].ID + ")' >Print</a>";
                                    tds += "</td>";
                                    break;
                            }
                        }
                        tds += '</tr>';
                        if ($('tbody', this).length > 0)
                            $('tbody', this).append(tds);
                        else
                            $(this).append(tds);
                    });
                }
            }

        function Editmoti(Time) {
                debugger;                
                $('#Myheart').show();
               // $('#M_Anu').show();
                $("#Text3")[0].value = Time;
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
            function getmoticlose() {
                debugger;             
                $('#Myheart').HIDE();

            }
            function chalnikal() {
                debugger;               
                $.ajax({
                    type: "POST",
                    url: "LeaveApplicantEntry.aspx/Insertmoti",
                    data: "{Staffcode:'" + $('#Text3')[0].value + "',Status: '" + $("#done").val() + "',date: '" + $("#txtapproveddate1")[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "100") {
                            jAlert("Record Saved successfully ", "Information Message", function () {
                                $('#M_Anu').hide();
                                getexistingnews();
                                return false;
                            });
                        }
                        else {
                            jAlert("Something Went Wrong", "Error Message", function () {
                                 window.location.reload();
                                return false;
                            });
                        }
                        
                    },
                    error: function (msg) {
                        jAlert("Error Occured.Please try again", "Error Message", function () {
                            window.location.reload();
                            return false;
                        });
                    }
                });
            }              
        function fnDelete(control) {
            debugger;
      
            $.ajax({
                type: "POST",
                data: "{ID:" + control + "}",
                url: "LeaveApplicantEntry.aspx/DeleteMssg",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Record deleted Successfully", "Message", function () {
                            window.location.reload();
                            getexistingnews();
                        });
                    }
                    else {
                        jAlert("Error Occured.Please try again", "Message", function () {
                            window.location.reload();
                            getexistingnews();
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Sorry", "Please try again", function () {
                    });
                }
            });
        }
        function PrintApplication(Moti) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID:" + Moti + "}",
                url: "LeaveApplicantEntry.aspx/viewfile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Reports/ReportViewer.aspx?FileName=LeaveApplication.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {

                }

            });

        }
    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >> Leave Application </span>
<div class="header" style="color:FloralWhite; font-family:Book Antiqua">
    </div>

    <table id="newsupdation" class="table table-bordered" style="font-family:Book Antiqua">  
        <tr>                
            <td style="width: 2%; color: Blue; font-weight: bold;" align="center">Sr.No.
            </td>
            <td style="width: 12%; color: Blue; font-weight: bold;" align="center">Leave From-Leave To
            </td>
            <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Name
            </td>
            <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Total Day Leave
            </td>
            <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Reporting To
            </td>
            <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Task Handover To
            </td>
            <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Subject
            </td>
            <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Description
            </td>
               <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Status
            </td>
            <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Update
            </td>
                 <td style="width: 5%; color: Blue; font-weight: bold;" align="center">Print
            </td>
          
        </tr>
    </table>

<div align="center" id="M_Anu" class="NewDiv" style="background: #20b2aa; width: 50%; display:none; margin-top:7%;"> 
</div>
    <!-- Modal -->
    <div class="modal fade" id="Myheart" role="dialog">
        <div class="modal-dialog modal-sm">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title">Leave Application</h4>
                </div>
                <div class="modal-body">
                    <p>
                       Staff Code
                    <input type="text" class="form-control input-md" id="Text3" disabled="disabled"/>    </p>               
                    <p>
                       Approved 
                   <select  id='done'  style="width: 197px;">
             <option value="0" style="color:red;"  selected>PENDING</option>
            <option value="1" style="color:green;"  selected>APPROVED</option>
            <option value="2" style="color:yellow;"  selected>REJECTED</option>            
            </select> </p>
                    <p>
                        Approved Date&nbsp;<span style="color:red">*</span>
                    <input id="txtapproveddate1" style="width: 145px;" class="form-control input-sm"  />                  
                    </p>
                </div>
                <div style="padding:5px;text-align:center;border-top:1px solid #e5e5e5">
                    <button type="button" id="btnSubmit" class="btn btn-success" data-dismiss="modal" align="left" onclick="chalnikal();" >Submit</button>                                                               
                    <button type="button" id="Button6" class="btn btn-warning" data-dismiss="modal" align="left" onclick="getmoticlose();" >Close</button>   
            </div>
        </div>
    </div>
       <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>

</asp:Content>
