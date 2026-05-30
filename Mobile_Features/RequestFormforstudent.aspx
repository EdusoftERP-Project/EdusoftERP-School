<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="RequestFormforstudent.aspx.cs" Inherits="Reports_RequestFormforstudent" %>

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
                url: "RequestFormforstudent.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {             
                    debugger;
                    if (msg.d != "" && msg.d != null) {
                        if (msg.d.length > 0) {
                            deleteRow("newsupdation");
                            addTableRowDetails('#newsupdation', msg);
                        }
                        else {
                            jAlert("😞 No Data Found 😞", "Information Message", function () {
                                // window.location.reload();
                                return false;
                            });
                        }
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
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                  
                                case 2:
                                    tds += "<td style='width:5%;' align='center' >";
                                    tds += msg.d[z].Classname;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].BatchCode;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].Subject;
                                    tds += "</td>";
                                    break;
                                case 6:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].School;
                                    tds += "</td>";
                                    break;
                                case 7:
                                    if (msg.d[z]._Confirm == 2)
                                    {
                                        tds += "<td style='width:10%;color:red;' align='left' >";
                                        tds += msg.d[z].AgencyName;
                                        tds += "</td>";
                                    }
                                    else if(msg.d[z]._Confirm == 1)
                                    {
                                        tds += "<td style='width:10%; color:green;' align='left' >";
                                        tds += msg.d[z].AgencyName;
                                        tds += "</td>";
                                    }
                                    else {
                                        tds += "<td style='width:10%; color:yellow;' align='left' >";
                                        tds += msg.d[z].AgencyName;
                                        tds += "</td>";
                                    }
                                    break;
                                case 8:
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].Status;
                                    tds += "</td>";
                                    break;
                                case 9:
                                    debugger;
                                    tds += "<td style='width:5%;' align='center'>";
                                    //tds += "<a href='#'  onclick='Editmoti(" + msg.d[z].Time + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='btn btn-default'></span></a>"                                   
                                    tds += "<input type='button' class='btn btn-success glow-on-hover' data-toggle='modal' id='Arvind' data-target='#Myheart' value='EDIT' onclick='Editmoti(" + msg.d[z].Time + ")'/>";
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
                    url: "RequestFormforstudent.aspx/Insertmoti",
                    data: "{Studentcode:'" + $('#Text3')[0].value + "',Status: '" + $("#done").val() + "',date: '" + $("#txtapproveddate1")[0].value + "'}",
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
                url: "RequestFormforstudent.aspx/DeleteMssg",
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
    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >>Request Information </span>
<div class="header" style="color:FloralWhite; font-family:Book Antiqua">
    </div>

    <table id="newsupdation" class="table table-bordered" style="font-family:Book Antiqua">  
        <tr>                
<td style="width:2%;color:Blue; font-weight:bold;" align="center">
SR.NO
</td>
 <td style="width:2%;color:Blue; font-weight:bold;" align="center">
DATE
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 STANDARD/DIV
</td>
 <td style="width:5%;color:Blue; font-weight:bold;" align="center">
 SECTION
 </td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 STUDENT'S NAME
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 REQUEST FOR
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
  REQUEST DESCRIPTION
</td>
 <td style="width:5%;color:Blue; font-weight:bold;" align="center">
 FEEDBACK BY INSTITUTE
</td>
 <td style="width:5%;color:Blue; font-weight:bold;" align="center">
 STATUS
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
  BUTTON COLUMN
</td>

        </tr>
    </table>

<div align="center" id="M_Anu" class="NewDiv" style="background: #20b2aa; width: 50%; display:none; margin-top:7%;">
  <%-- <table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%;font-family:Book Antiqua">
          <tr>
            <td >Student Code</td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="Text3" disabled="disabled" /></td>
            </tr>
            <tr>
             <td>Approved</td>
            <td>
            <select  id='done' >
            <option value="Approved" style="color:green;"  selected>APPROVED</option>
            <option value="Rejected" style="color:red;"  selected>REJECTED</option>            
            </select>
            </td>
            </tr>
            <tr>
            <td>Approved Date&nbsp;<span style="color:red">*</span></td>
            <td><input id="txtapproveddate1" style="width: 145px;" class="form-control input-sm"  /></td>
            </tr>
            <tr>
             <td align="right">
                  <input class="btn btn-primary" id="Button4" type="button" value="Submit" onclick="chalnikal();" />&nbsp; 
             </td>                                            
        <td align="left">    
    <input class="btn btn-warning" id="Button6" value="Close" type="button" onclick="getmoticlose();" />
 

 </td>
</tr>
          </table>--%>
</div>
    <!-- Modal -->
    <div class="modal fade" id="Myheart" role="dialog">
        <div class="modal-dialog modal-sm">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title">Request Information</h4>
                </div>
                <div class="modal-body">
                    <p>
                       Student Code
                    <input type="text" class="form-control input-md" id="Text3" disabled="disabled"/>    </p>               
                    <p>
                       Approved 
                   <select  id='done'  style="width: 197px;">
            <option value="Approved" style="color:green;"  selected>APPROVED</option>
            <option value="Rejected" style="color:red;"  selected>REJECTED</option>            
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
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>
