<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RegisterStudentList.aspx.cs" Inherits="HOSTEL_RegisterStudentList" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
           debugger;
           $('#tableUpdation').hide();
           //            var elementName = $('.pageHead').val();
           //            $('#pageHead').text(elementName).attr("href", "../Menus/HostelMenu.aspx");
           //            $('#subHead').text('REGISTER STUDENT LIST');

           $('#txtStartDate')[0].value = fngetDate();
           $('#txtStartDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

           $('#txtEndDate')[0].value = fngetDate();
           $('#txtEndDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

           $("#btnSubmit").click(function () {
               $.ajax({
                   type: "POST",
                   //                    data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "'}",
                   data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "' ,RoomNo: '" + $("#ddlRoomNo option:selected").text() + "'}",
                   url: "RegisterStudentList.aspx/DisplayData",
                   contentType: "application/json;charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       debugger;
                       $('#tableUpdation').find("tbody").empty();
                       if (msg.d != "[]") {
                           var Data = JSON.parse(msg.d);
                           $.each(Data, function (index, obj) {
                               debugger;
                               //                        var Data = JSON.parse(msg.d);
                               //                        $.each(Data, function (index, obj) {
                               $('#tableUpdation').show();
                               $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.RegistrationDate + "</td><td>" + obj.StudentName + "</td><td>" + obj.StudentCode + "</td><td>" + obj.RoomNo + "</td><td> " + obj.HostelFees + ".00" + "</td></tr>");
                           });
                           if (msg.d.length > 0) {
                               $.each(Data, function (index, obj) {
                                   debugger;
                                   $('#tabletotal').show();
                                   $('#tdamount')[0].innerHTML = obj.Total1;

                               });
                           }
                       }
                       else {
                           jAlert("No Room Inserted", "Information Message", function (r) {
                           });

                       }


                   },
                   error: function (msg) {
                       jAlert('Record Not FounD', 'Information Message', function (r) {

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
               url: "RegisterStudentList.aspx/ViewFile",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function () {
                   window.open('../reports/ReportViewer.aspx?FileName=StudentListhostel.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
               },
               error: function () {
                   $('#btnview').attr('disabled', 'disabled');
               }
           });
       }


       function GetRoomNo() {
           debugger;
           $.ajax({
               type: "POST",
               data: "{}",
               url: "HostelRegistration.aspx/GetRoomNo1",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   $("#ddlRoomNo").empty();
                   $("#ddlRoomNo").append("<option value='0'>--SELECT--</option>");
                   $("#ddlRoomNo").append("<option value='1'>YYY</option>");
                   $.each(JSON.parse(msg.d), function (index, obj) {
                       $("#ddlRoomNo").append("<option value='" + obj.ID + "'>" + obj.RoomNo + "</option>");
                   });

               },
               error: function (msg) {
                   jAlert('Fess cannot be added. Try again.', 'Information Message', function (r) {
                   });
               }
           });
       }

       GetRoomNo();


            </script>
   <input type="hidden" value="HOSTEL" class="pageHead"  />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel >> Registration Report </span>
    <table style="width: 100%;" class="table table-bordered" id="tableAddition" align="center"
        border="0">
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 5% ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:1%;">
              <input type="text" class="form-control input-sm" style="width: 35%;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>
              <td style="vertical-align: middle; text-align: right; width: 1% ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:5%;">
              <input type="text" class="form-control input-sm" style="width:35%;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
        <td style="vertical-align: middle; text-align: right; width: 5% ;">ROOM NO</td>
        <td style="vertical-align: middle; text-align: right; width: 1% ;">
          <select id="ddlRoomNo" class="form-control input-sm" style="width:200px;" text-align:center;">
              <option value="0" selected="selected">--SELECT ROOM--</option>
              <option value="1" selected="selected">YYY</option></select>
        </td>
        
        <%--<td>
        <input type="checkbox" id="ckhostel"/> HOSTEL &nbsp; &nbsp; &nbsp;
        <input type="checkbox" id="ckmess"/>MESS
        </td>--%>
        </tr>
       
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button"
                   onclick="ShowmodaldialogueBox();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" style="background-color:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%;" class="table table-bordered" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr>
                <td style="color:Blue;">
                    Sr.No
                </td>
                <td style="color:Blue;">
                   Registration Date
                </td>
                <td style="color:Blue;">
                   StudentName 
                </td>
                <td style="color:Blue;">
                         StudentCode 
                </td>
                <td style="color:Blue;">
             Room No.
                </td>
                 
               <td style="color:Blue;">
                 Hostel Fees
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>


