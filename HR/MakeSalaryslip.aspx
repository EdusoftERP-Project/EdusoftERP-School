<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="MakeSalaryslip.aspx.cs" Inherits="HR_MakeSalaryslip" %>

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
       .even{background-color:#3bb7337a}
       .old{background-color:#a933b740}
       #moti
        {
            animation: color-change 2s infinite;
            font-size: 17px;
        }
        @keyframes color-change {
         0% { color: red; }
         25% { color: green; }
         50% { color: blue; }
         75% { color: purple; }
         100% { color: red; }
   </style>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
  
<%--===============================================================JavaScript=============================================================================--%>

<script type="text/javascript" language="javascript">

    $(document).ready(function () {
        GetStaffList();
        GetPostList();

        $('#txtdate')[0].value = fngetDate();
        $('#txtdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });
    });

    function GetStaffList() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StaffAttendanceRegister.aspx/GetStaffList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $("#ddlStaff").empty();
               // $("#ddlStaff").append("<option value='-1'>Select</option>");
                $("#ddlStaff").append("<option value='0'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $("#ddlStaff").append("<option value='" + obj.Staff_Id + "'>" + obj.Staff_Id + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }   
    function GetPostList() {
        $.ajax({
            type: "POST",
            url: "CreateUser.aspx/GetGroups",
            data: "{}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != null && msg != "") {
                    if (msg.d != null && msg.d != "") {
                        if (msg.d.length > 0) {
                            $('#ddlPost').get(0).options.length = 0;
                            $('#ddlPost').get(0).options[0] = new Option("YYY", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlPost').get(0).options[$('#ddlPost').get(0).options.length] = new Option(item.GroupName, item.GroupId);

                            });
                        }
                    }
                }
            },
            error: function (msg) {
                jAlert('Group cannot be added. Try again.', 'Alert!', function (r) {
                });
            }
        });
    }
    function Clear() {
        $('#ddlmonth').get(0).selectedIndex = 0;
        $('#ddlPost').get(0).selectedIndex = 0;
        $('#ddlStaff').get(0).selectedIndex = 0;
    }


    function getAttendanceRecord() {            
        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{month:'" + $('#ddlmonth option:selected').val() + "',post:'" + $('#ddlPost option:selected').text() + "',Eid:'" + $('#ddlStaff option:selected').text() + "'}",
            url: "MakeSalaryslip.aspx/GetAttendanceRecord",
            contentType: "application/json;charset=utf-8",
            success: function (msg) {
                deleteRow('tblApplied');
                if (msg.d.length > 0) {
                    addTableRow('#tblApplied', msg);
                }
                else {
                    jAlert('Record Not Found', 'Information Message', function (r) {
                    });
                }
            },
            error: function (msg) {
            }
        });
    }

    function addTableRow(jQtable, msg) {
        //deleteRow('tblApplied');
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
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td  style='width:3%;'align='center'>";
                            tds += count;
                            tds += "</td>";                           
                            break;
                        case 1:
                            tds += "<td style='width:3%;' align='center'>";
                            tds += msg.d[z].ID;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;' align='left'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:3%;' align='center'>";
                            tds += msg.d[z].totalcardAmount;
                            tds += "</td>";
                            break;                        
                        case 4:
                            tds += "<td style='width:3%;' align='center'>";
                            tds += msg.d[z].Present;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].admissionstd;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].lateFee;
                            tds += "</td>";
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].NetFee;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:3%;' align='center'>";
                            tds += msg.d[z].PaidFee;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td  id='Td10'  style='width:5%;'align='center'>";
                           // tds += "<a href='#' class='btn btn-primary' onclick='PrintApplication()'>Print</a></td>"
                            tds += "<a href='#' class='btn btn-primary' onclick='PrintApplication(" + msg.d[z].ID + ")' >Print</a>";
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
    function PrintApplication(ID) {
        debugger;
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{ID:'" + ID + "',month:'" + $('#ddlmonth option:selected').val() + "'}",
            url: "MakeSalaryslip.aspx/GetApplicationForm",
            success: function (msg) {
                getExcelFile(0, ID);
            },
            error: function (msg) {
                jAlert("Error Occred. Contact Administartor", "Error Message", function (r) {
                });
            }
        });
    }
    debugger;
    function getExcelFile(FileId) {
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");
        fileName.value = 0; //encodeURI(FileId);
        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }
    debugger;
    function getExcelFile(FileId, DocName) {
        var frmWindow = getIFrameWindow();
        var fileName = frmWindow.document.getElementById("fileId");
        var docName = frmWindow.document.getElementById("docName");
        debugger; fileName.value = encodeURI(FileId);
        docName.value = encodeURI(DocName);

        var frm = frmWindow.document.getElementById("frmFile");
        frm.submit();
    }
    function getIFrameWindow() {
        var ifr = document.getElementById("fileFrame");
        if (!ifr) {
            createFrame();
        }
        var wnd = window.frames["fileFrame"];
        return wnd;
    }
    function createFrame() {
        var frame = document.createElement("iframe");
        frame.name = "fileFrame";
        frame.id = "fileFrame";

        document.body.appendChild(frame);
        generateIFrameContent();
        frame.style.width = "0px";
        frame.style.height = "0px";
        frame.style.border = "0px";
    }
    debugger;
    function generateIFrameContent() {
        var frameWindow = window.frames["fileFrame"];
        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StaffMakeSalarySlip.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }

</script>

<%--===============================================================HTML=============================================================================--%>

 <input type="hidden" value="HR" class="pageHead" />
 <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Staff Make Salary Slip</span>--%>
      
   

   <table style="width: 70%;" class="data-table" id="table1" align="center"
      border="0">
      <tr id="monthrow">
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
<td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Month
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlmonth" style="width: 200px" >
                    <option value="1" selected>January</option>
                    <option value="2">February</option>
                    <option value="3">March</option>
                    <option value="4">April</option>
                    <option value="5">May</option>
                    <option value="6">June</option>
                    <option value="7">July</option>
                    <option value="8">August</option>
                    <option value="9">September</option>
                    <option value="10">October</option>
                    <option value="11">November</option>
                    <option value="12">December</option>
                </select>
            </td>
        </tr>

        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Group
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                    <option>YYY</option>
                </select>
            </td>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Staff ID
            </td>
            <td style="width: 200px;">
                <select id="ddlStaff" class="form-control input-sm" style="width: 200px;">
                <option>YYY</option>
                </select>
            </td>
        </tr>
        <tr>
            <td colspan="5" style="text-align: right;">
                  <input type="button" class="btn btn-primary" id="btnSubmit" value="Submit" onclick="getAttendanceRecord()" />
                  <%--<input type="button" class="btn btn-primary" id="btnDisplay" value="DisplayFile" onclick="displayFile()"/>--%>                  
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                 <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                   <b id="moti" align="right">For Printing <u>Layout Landscape on A5 Size.</u></b>
                   <%--<input type="button" class="btn btn-primary" id="btnSave" value="Save" onclick="makePayble()"  style="background-color: #0aab59;"/>--%>
            </td>
        </tr>
    </table>
   
  

   <table style="width: 100%;" class="data-table" id="tblApplied"    border="0">
      <tr>
      <td align='center'>
      Sr.No
      </td>
      <td align='center'>
      Staff ID
      </td>
      <td align='left'>
    Staff Name
      </td>
      <td align='center'>
 Total Day
      </td>
      <td align='center'>
   Present Day
      </td>
      <td align='center'>
   Absent Day
      </td>
           <td align='center'>
   Late/HD
      </td>
      <td align='center'>
      Granted Day
      </td>
       <td align='center'>
     	Payable Day
      </td>
      <td><center>Print</center> </td> 

      	
    
      
      </tr>
  </table>

</asp:Content>


