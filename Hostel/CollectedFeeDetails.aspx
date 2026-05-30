<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CollectedFeeDetails.aspx.cs" Inherits="HOSTEL_CollectedFeeDetails" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
 <%--<link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />--%>
     <script type="text/javascript">
         $(document).ready(function () {
             debugger;
             $('#tableUpdation').hide();

             $('#txtStartDate')[0].value = fngetDate();
             $('#txtStartDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

             $('#txtEndDate')[0].value = fngetDate();
             $('#txtEndDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

             $("#btnSubmit").click(function () {
                 debugger;
                 $.ajax({
                     type: "POST",
                     data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "',Val:'" + ($('input[name=Fees]:checked').val()) + "'}",
                     url: "CollectedFeeDetails.aspx/DisplayData",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;
                         $('#tableUpdation').find("tbody").empty();
                         var Data = JSON.parse(msg.d);
                         $.each(Data, function (index, obj) {
                             $('#tableUpdation').show();

                             if ($('input[name=Fees]:checked').val() == "1") {
                                 $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.Name + "</td><td>" + obj.StudentCode + "</td><td>" + obj.ReceiptNo + "</td><td>" + obj.RoomNo + "</td><td>" + obj.Concession + ".00" + "</td><td>" + obj.hostelpaid + ".00" + "</td></tr>");
                             }
                             else {
                                 $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + obj.Name + "</td><td>" + obj.StudentCode + "</td><td>" + obj.ReceiptNo + "</td><td>" + obj.RoomNo + "</td><td>" + obj.Concession + ".00" + "</td><td>" + obj.messpaid + ".00" + "</td></tr>"); 
                             }



                         });
                     },
                     error: function (msg) {
                         jAlert('Error unable to add product type', 'Information Message', function (r) {

                         });
                         return;
                     }
                 });
             });

         });

         function ShowmodaldialogueBox() {
             debugger;
             $.ajax({
                 type: "POST",
                 url: "CollectedFeeDetails.aspx/ViewFile",
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function () {
                     window.open('../reports/ReportViewer.aspx?FileName=CollectedFee.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                 },
                 error: function () {
                     $('#btnview').attr('disabled', 'disabled');
                 }
             });
         }

            </script>
      <input type="hidden" value="HOSTEL" class="pageHead"  />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel>> Collection Report </span>
    
    <div class="header" style="padding-left:0px;color:White;font-family: Book Antiqua;">
    <center><table id="table1">
    
            <tr>
                       <td colspan="4">
                <input type="radio" value="1" id="radiohostel" checked="checked" class="inputRadio"
                    name="Fees" />
                <label for="radioAddition">
                   <span style=" font-family:Book Antiqua;">HOSTEL</span> </label>
                <input type="radio" value="2" id="radiomess" class="inputRadio"
                    name="Fees" />
                <label for="radioAddition">
                  <span style=" font-family:Book Antiqua;">MESS</span>  </label>
                    </td>
           
         </tr>
    </table></center>
    </div>
    
    
    <table style="width: 90%;font-family: Book Antiqua;" class="data-table" id="tableAddition" align="center"
        border="0">


        <tr>
         <td style="vertical-align: middle; text-align: right; width: 95px ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:115px;">
              <input type="text" class="form-control input-sm" style="width: 35%;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
          <td style="vertical-align: middle; text-align: right; width: 95px ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:115px;">
              <input type="text" class="form-control input-sm" style="width:35%;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
       
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button" 
                   onclick="ShowmodaldialogueBox();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" style="background:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'"/>
            </td>
        </tr>
    </table>
    <table style="width: 90%;font-family: Book Antiqua;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr>
                <td style="color:Blue;">
                    Sr.No
                </td>
                 <td style="color:Blue;">
                   Date
                </td>
                <td style="color:Blue;">
                  Student Name
                </td>
                <td style="color:Blue;">
                 Student Code
                </td>
                <td style="color:Blue;">
                    Receipt No
                </td>
                 <td style="color:Blue;">
                   Room No
                </td>
                 <td style="color:Blue;">
                Concession 
                </td>
                <td style="color:Blue;">
                Total Paid
                </td>
           <%--    <td style="color:Blue;">
              Mess Paid
                </td>--%>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>


