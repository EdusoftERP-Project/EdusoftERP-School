<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="SecurityDepositeRegister.aspx.cs" Inherits="HOSTEL_SecurityDepositeRegister" %>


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

            Year();
            GetRoomNo();

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#txtRoomNo").val() == "0") {
                    debugger;
                    jAlert('Select Room No', 'Information Message', function (r) {
                        $("#txtRoomNo").focus();
                    });
                    return;
                }
                $.ajax({
                    type: "POST",
                    //data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "'}",
                    data: "{AcadymicYear: '" + $("#ddlyear option:selected").val() + "',StudentCode: '" + $("#txtapplicant").val() + "',RoomNo: '" + $("#txtRoomNo option:selected").text() + "'}",
                    url: "SecurityDepositeRegister.aspx/DisplayData",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $('#tableUpdation').find("tbody").empty();
                        var Data = JSON.parse(msg.d);
                        $.each(Data, function (index, obj) {
                            $('#tableUpdation').show();
                            $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td> " + obj.date + "</td> <td>" + obj.StudentName + "</td><td>" + obj.StudentCode + "</td><td>" + obj.SecurityFees + ".00" + "</td><td>" + obj.RoomNo + "</td></tr>");
                        });
                        if (msg.d.length > 0) {
                            debugger;
                            $.each(Data, function (index, obj) {
                                $('#tabletotal').show();
                                $('#tdamount')[0].innerHTML = obj.Total1;
                            });
                        }
                    },
                    error: function (msg) {
                        jAlert('Record Not found', 'Information Message', function (r) {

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
                url: "SecurityDepositeRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=SecurityDeposite.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btnview').attr('disabled', false);
                }
            });
        }


        function GetRoomNo() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "PaidDetails.aspx/GetRoomNo",
                contentType: "application/json;charset=utf-8",
                DataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtRoomNo").empty();
                    $("#txtRoomNo").append("<option value='0'>--SELECT--</option>");
                    $("#txtRoomNo").append("<option value='1'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#txtRoomNo").append("<option value='" + obj.ID + "'>" + obj.RoomNo + "</option>");
                    });

                },
                error: function (msg) {
                    jAlert('RoomNo cannot be added.Try again.', 'Information Message', function (r) {
                    });
                }

            });
        }
        GetRoomNo();

        function Year() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "SecurityDepositeRegister.aspx/GetYear",
                contentType: "application/json;charset=utf-8",
                DataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlyear").empty();
                    $("#ddlyear").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlyear").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                    });

                },
                error: function (msg) {
                    jAlert('Acadymic year cannot be added.Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }
            </script>
<%--===============================================================Html===========================================================--%>
      <input type="hidden" value="HOSTEL" class="pageHead"  />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel>> Security Deposit Report </span>
    <table style="width: 90%; a.RoomNo," class="data-table" id="tableAddition" align="center"
        border="0">
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 35% ;">
             <%--Start Date :--%>
             Acadymic Year :
            </td>
            <td style="vertical-align: middle; text-align: left; width:35%;">
   
                 <select id="ddlyear" style="width: 150px;"  class="form-control input-sm" >
                        <option value="0">Select</option>
              </td>
        </tr>
        <tr>
          <td style="vertical-align: middle; text-align: right; width: 35% ;">
           <%--  End Date :--%>
           For Student:
            </td>
            <td style="vertical-align: middle; text-align: right; width:35%;">
              <%--<input type="text" class="form-control input-sm" style="width:50px;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />--%>
                    <input type="text" class="form-control input-sm" style="width:150px;" id="txtapplicant" value="YYY"/>
              </td>
        </tr>
         <tr>
         <td style="vertical-align: middle; text-align: right; width: 35% ;">
           Room No :
            </td>
          <td style="vertical-align: middle; text-align: right; width: 42% ;">
                <select type="text" class="form-control input-sm" id="txtRoomNo" style="width: 150px; text-align:left;
                    text-transform: uppercase;"></select>
            </td>
        </tr>
       
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button"
                   onclick="ShowmodaldialogueBox();"/>
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" style="background-color:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'"/>
            </td>
        </tr>
    </table>
    <table style="width: 90%; a.RoomNo," class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                <td style="color:Blue;">
                    Sr.No
                </td>
                <td style="color:Blue;">
                  Date
                </td>
                <td style="color:Blue;">
                   StudentName 
                </td>
                
                <td style="color:Blue;">
                  StudentCode
                </td>
                 <td style="color:Blue;">
                Security Amt 
                </td>
                 <td style="color:Blue;">
                   Room No
                </td>
                
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    
</asp:Content>
