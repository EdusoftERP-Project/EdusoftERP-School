<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" 
AutoEventWireup="true" CodeFile="Relieving.aspx.cs" Inherits="HR_Relieving" %>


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
    </style>

<%--=======================================================================JavaScript=================================================================--%>   
   
    <script type="text/javascript">
     $(document).ready(function () {
         $("#tableReport").hide();
         $("#autotable").hide();

         $('#txtdate')[0].value = fngetDate();
         $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

         $("#txtEndDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

         $('#txtFrom')[0].value = fngetDate();
         $("#txtFrom").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
         $('#txtTill')[0].value = fngetDate();
         $("#txtTill").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

         $('#txtName').bind('keyup', function (e) {
             fnStaffDetails($('#txtName'));
         });

   });

     function OnRadioClick(control) {
         debugger;
         if (control.value == "1") {
             $("#tableAdd").show();

             $("#tableReport").hide();
             $("#autotable").hide();

         }
         else if (control.value == "2") {
             $("#tableAdd").hide();

             $("#tableReport").show();
             $("#autotable").show();
         }
     } 

     function Clear() {
      $("#ddlPost").val('');
      $("#txtName").val('');
      $("#txtdate").val('');
      $("#txtid").val('');
      $("#txtinterviewDate").val('');
      $("#txtPackage").val('');
      $("#txtJoiningDate").val('');
      $("#txtEventTime").val('');
     }

     function fnStaffDetails(control) {
         debugger;
         $.ajax({
             type: "POST",
             url: "Relieving.aspx/GetStaffName",
             data: "{Name:'" + $(control)[0].value + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {

                 $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#StaffID')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtPost')[0].value = LTrim(RTrim(loc_array[8]));
                            return false;
                        }
                    });
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }
         });
     }


     function btngenerate_Click() {
         debugger;
         $.ajax({
             type: "POST",
             url: "Relieving.aspx/NewReleivingEntry",
             data: "{ID:'" + $('#StaffID')[0].value + "',Name:'" + $("#txtName")[0].value + "',Date:'" + $("#txtdate")[0].value + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d == "100") {
                     //window.open('../reports/ReportViewer.aspx?FileName=RelivingLetter.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                     window.open('../reports/ReportViewer.aspx?FileName=RelivingLetter.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                 }
                 else {
                     jAlert('Error Occured.Plaese try again.', 'Error Message', function (r) {
                     });
                     return;
                 }
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }
         });
     }


     //For Report
     function getData() {
         debugger;
         $.ajax({
             type: "POST",
             url: "Relieving.aspx/GetReleavingData",
             data: "{StartDate:'" + $('#txtFrom')[0].value + "',EndDate:'" + $("#txtTill")[0].value + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     deleteRow("autotable");
                     addTableRow($('#autotable'), msg);
                 }
                 else {
                     jAlert('Record Not Found', 'Information Message', function (r) {
                     });
                 }
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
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


     function addTableRow(jQtable, msg) {
         debugger;
         jQtable.each(function () {
             var $table = $(this);
             var n = $('tr:last td', this).length + 1;
             var srno = 1;
             for (var z = 0; z < msg.d.length; z++) {
                 var tds;
                 if (((z + 1) % 2) === 0)
                     tds = "<tr class='odd'>";
                 else
                     tds = "<tr class='even'>";
                 for (var i = 0; i < n; i++) {
                     switch (i) {
                         case 0:
                             tds += "<td style='width:10%;'align='center' >";
                             tds += srno;
                             tds += "</td>";
                             srno++;
                             break;
                         case 1:
                             tds += "<td style='width:15%;'align='center' >";
                             tds += msg.d[z].Date;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:20%;'align='left' >";
                             tds += msg.d[z].Name;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td style='width:15%;'align='left' >";
                             tds += msg.d[z].GroupName;
                             tds += "</td>";
                             break;
                         case 4:
                             tds += "<td style='width:25%;'align='left' >";
                             tds += msg.d[z].Address;
                             tds += "</td>";
                             break;
                         case 5:
                             tds += "<td style='width:15%;'align='left' >";
                             tds += msg.d[z].ColAddress;
                             tds += "</td>";
                             break;
                     }
                 }
                 tds += '</tr>';

                 if ($('tbody', this).length > 0)
                     $('tbody', this).append(tds);
                 else
                     $(this).append(tds);
             }
         });
     }


     function displayFile() {
         //window.open('../reportfiles/Admin/ReportViewer.aspx?FileName=StaffResignationReport.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
         window.open('../reports/ReportViewer.aspx?FileName=StaffResignationReport.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
     }

       
    </script>

<%--===================================================================HTML============================================================================--%>
     <input type="hidden" value="HR" class="pageHead"  />
   <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Relieving Letter </span>--%>
     
     <div class="header" style="color:White;padding-left:0px;">
     <center><table   id="table1" >
        <tr>
            <td colspan="4">
                <input type="radio" value="1" id="Radio1" checked="checked" class="inputRadio" name="EntryUpdate" onclick="OnRadioClick(this);" />ENTRY &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="Radio2" class="inputRadio" name="EntryUpdate" onclick="OnRadioClick(this);" />REPORT
            </td>
        </tr>
    </table></center>
     </div>
   

    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Reveiling Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName" />
            </td>
        </tr>
        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Emp Id
            </td>
            <td>
                <input type="text" style="width: 100px;" class="form-control input-sm" id="StaffID" readonly="readonly"/>
            </td>
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
            </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 225px;" id="txtPost" readonly="readonly" />
            </td>
       </tr>
       <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnGenerate" value="GENERATE" onclick="btngenerate_Click();" />
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
   
   
<table style="width: 70%;" class="data-table" id="tableReport" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                From Date
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="txtFrom"
                    placeholder="DD/MM/YYYY" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                End Date
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="txtTill"
                    placeholder="DD/MM/YYYY" />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnRepSubmit" value="SUBMIT" onclick="getData();"/>
                <input type="button" class="btn btn-primary" id="btnRepGenerate" value="DISPLAY" onclick="displayFile();"/>
                <input type="button" class="btn btn-primary" id="btnRepClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary" id="btnRepExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
   </table>

   <table style="width:100%;" class="data-table" id="autotable" align="center"
        border="0">
        <tr style=" color:blue; ">
        <td>Sr No.</td>
        <td>Relieving Date</td>
        <td>Staff Name</td>
        <td>Designation</td>
        <td>Reason</td>
        <td>Approved By</td>
        </tr>
   </table>
     
</asp:Content>

