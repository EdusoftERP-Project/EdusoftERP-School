<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RemainingFeeDetails.aspx.cs" Inherits="HOSTEL_RemainingFeeDetails" %>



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
            //            $('#subHead').text('REMAINING FEES DETAILS');

            //            $('#txtStartDate')[0].value = fngetDate();
            //            $('#txtStartDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            //            $('#txtEndDate')[0].value = fngetDate();
            //            $('#txtEndDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#txtRoomNo").val() == "0") {
                    debugger;
                    jAlert('Select Room No', 'Information Message', function (r) {
                        $("#txtRoomNo").focus();
                    });
                    return;
                }

                else if ($("#txtstudent").val() == "") {
                    debugger;
                    jAlert('Enter Student Code ', 'Information Message', function (r) {
                        $("#txtstudent").focus();
                    });
                    return;
                }
                $.ajax({
                    type: "POST",
                    data: "{RoomNo:'" + $("#txtRoomNo option:selected").text() + "',StudentCode:'" + $("#txtstudent").val() + "'}",
                    url: "RemainingFeeDetails.aspx/DisplayData",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $('#tableUpdation').find("tbody").empty();

                        if (msg.d != "[]") {
                            var Data = JSON.parse(msg.d);
                            $.each(Data, function (index, obj) {
                                debugger;
                                $('#tableUpdation').show();
                                $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.StudentName + "</td><td>" + obj.StudentCode + "</td><td>" + obj.ReceiptNo + "</td><td>" + obj.Concession + ".00" + "</td><td>" + obj.RoomNo + "</td><td>"+obj.Remaining+ ".00"+ "</td> </tr>");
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
                        debugger;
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
                url: "RemainingFeeDetails.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=RemainingFeeList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
                url: "PaidDetails.aspx/GetRoomNo",
                contentType: "application/json;charset=utf-8",
                DataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtRoomNo").empty();
                    $("#txtRoomNo").append("<option value='0'>--SELECT--</option>");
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

            </script>
       <input type="hidden" value="HOSTEL" class="pageHead"  />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel>> Pending Report </span>
    <table style="width: 90%;font-family: Book Antiqua;" class="table table-bordered" id="tableAddition" align="center"
        border="0">
        <%--<tr>
         <td style="vertical-align: middle; text-align: right; width: 95px ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width: 50px;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
          <td style="vertical-align: middle; text-align: right; width: 95px ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width:50px;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>--%>
       
       <tr>
       <td style="vertical-align: middle; text-align: right; width: 35%;">
               Room  No :
            </td>
            <td>
                <select type="text" class="form-control input-sm" id="txtRoomNo" style="width: 250px; text-align:left;
                    text-transform: uppercase;"></select>
            </td>
            <td></td>
        </tr>
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 35%;">
                    For Student :
                </td>
                <td style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY"  />
                </td>
                <td id="txtname" colspan="2">
                </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button" 
                   onclick="ShowmodaldialogueBox();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" style="background-color:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 90%;font-family: Book Antiqua;" class="table table-bordered" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr>
                <td style="color:Blue;">
                    Sr.No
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
                    Concession
                </td>
                 <td style="color:Blue;">
                  Room No
                </td>
                <td style="color:Blue;">
               Remaining
                </td>
                
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
      

</asp:Content>
