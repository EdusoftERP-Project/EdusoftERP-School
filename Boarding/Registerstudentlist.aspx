<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Registerstudentlist.aspx.cs" Inherits="Boarding_Registerstudentlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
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

    <script type="text/javascript">
        $(document).ready(function () {
            debugger;

            //  $('#subHead').text('REGISTER STUDENT LIST');

            $('#txtStartDate')[0].value = fngetDate();
            $('#txtStartDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtEndDate')[0].value = fngetDate();
            $('#txtEndDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#btnSubmit").click(function () {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "'}",
                    url: "Registerstudentlist.aspx/DisplayData",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $('#tableUpdation').find("tbody").empty();
                        var Data = JSON.parse(msg.d);
                        $.each(Data, function (index, obj) {
                            $('#tableUpdation').show();
                            $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Student_Code + "</td><td>" + obj.RoomNo + "</td><td>" + obj.Name + "</td><td>" + obj.Joining_Date + "</td><td>" + obj.Contact_No + "</td> <td> " + obj.DOB + "</td></tr>");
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
                url: "Registerstudentlist.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=StudentList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

            </script>
                    <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
Hostel >>Student Register List</span> 
            
    <table style="width:100%;" class="table table-bordered" id="tableAddition" align="center"
        border="0">
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 95px ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width:120px;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
          <td style="vertical-align: middle; text-align: right; width: 95px ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:50px;">
              <input type="text" class="form-control input-sm" style="width:120px;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
       
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                  <input class="btn btn-primary btn-sm" id="btnview" value="Display File" type="button"
                   onclick="ShowmodaldialogueBox();" />
                <input type="button"style="background-color:red" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" style="background-color:lightgrey"class="btn btn-primary btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="table table-bordered" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr>
                <td>
                    Sr.No
                </td>
                <td>
                   Student Code
                </td>
                <td>
                   Room No.
                </td>
                <td>
                   Name
                </td>
                 <td>
                    Joining Date
                </td>
                 <td>
                   Contact No.
                </td>
                <td>
                   DOB
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

</asp:Content>

