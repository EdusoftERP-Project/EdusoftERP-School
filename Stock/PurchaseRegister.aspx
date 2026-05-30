<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PurchaseRegister.aspx.cs" Inherits="Stock_PurchaseRegister" %>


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
         .even{background-color:#E5E4E2}
    </style>
  <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
//            var elementName = $('.pageHead').val();
//            $('#pageHead').text(elementName).attr("href", "../Menus/StockMenu.aspx");
//            $('#subHead').text('PURCHASE REGISTER');
            $('#txtStartDate')[0].value = fngetDate();
            $('#btnview').attr('disabled', 'disabled');
           // $('#btnSubmit').attr('disabled', 'disabled');
            $('#txtStartDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtEndDate')[0].value = fngetDate();
            $('#txtEndDate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#ddlVendorName').on('change', function () {
                debugger;
                GetProductName();
            });

            $("#btnSubmit").click(function () {
                debugger;
                $('#btnview').attr('disabled', null);
                $('#btnSubmit').attr('disabled', 'disabled');
                $.ajax({
                    type: "POST",
                    data: "{StartDate: '" + $("#txtStartDate").val() + "',EndDate: '" + $("#txtEndDate").val() + "',VendorName: '" + $("#ddlVendorName").val() + "',ProductName: '" + $("#ddlProductName").val() + "'}",
                    url: "PurchaseRegister.aspx/DisplayData",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $('#tableUpdation').find("tbody").empty();
                        var Data = JSON.parse(msg.d);
                        $.each(Data, function (index, obj) {
                            $('#tableUpdation').show();
                            $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + (obj.Product).toUpperCase() + "</td><td >" + obj.Quantity + "</td><td style='text-align:right'>" + obj.Amount + ".00</td><td>" + (obj.Vender_Name).toUpperCase() + "</td><td>" + obj.Invoiceno + "</td></tr>");
                        });
                    },
                    error: function (msg) {
                        jAlert('Error unable to add product type', 'Information Message', function (r) {
                            $("#ddlProductName").focus();
                        });
                        return;
                    }
                });
            });

        });

      
        function GetVendorName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "PurchaseRegister.aspx/GetVendorName1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#ddlVendorName').empty();
                    $('#ddlVendorName').append("<option value='0'>--YYY--</option>")
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $('#ddlVendorName').append("<option value='" + obj.ID + "'> " + obj.Vender_Name + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Vendors Cannot Be Added', 'Error Message', function (r) {

                    });
                }
            });
        }

        function GetProductName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id:'" + $('#ddlVendorName').val() + "'}",
                url: "PurchaseRegister.aspx/GetProductName1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlProductName").empty();
                    $("#ddlProductName").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlProductName").append("<option value='" + obj.Id + "'>" + obj.ProductName + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Product cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function ShowmodaldialogueBox() {
            $('#btnview').attr('disabled', 'disabled');
            $('#btnSubmit').attr('disabled', 'disabled');
            debugger;
            $.ajax({
                type: "POST",
                url: "PurchaseRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=PurchaseRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        GetVendorName();
     </script>
       <input type="hidden" value="STOCK" class="pageHead"  />
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Stock >> Purchase Report </span>--%><br />
    <table style="width: 90%;" class="data-table" id="tableAddition" align="center"
        border="0">
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 20px ;">
             Start Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:25px;">
              <input type="text" class="form-control input-sm" style="width: 100px;" id="txtStartDate"
                    placeholder="DD/MM/YYYY" />
              </td>

                <td style="vertical-align: middle; text-align: right; width: 20px ;">
             End Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:25px;">
              <input type="text" class="form-control input-sm" style="width: 100px;" id="txtEndDate"
                    placeholder="DD/MM/YYYY" />
              </td>
        </tr>
        <tr>
       <td style="vertical-align: middle; text-align: right; width:18px;">
               Vendor Name :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width:20px;">
                     <select class="form-control input-sm" id="ddlVendorName" style="width:150px;">
                    <option value="0" selected>--YYY--</option>
                </select>
                <input type="text" readonly = "readonly" style="width: 250px; display: none;" id="txtVendorID" class = "form-control input-sm" />
            </td>

            <td style="vertical-align: middle; text-align: right; width:18px;">
               Product Type :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width:20px;">
                     <select class="form-control input-sm" id="ddlProductName" style="width:150px;">
                    <option value="0" selected>--YYY--</option>
                </select>
                <input type="text" readonly = "readonly" style="width: 250px; display: none;" id="txtProductID" class = "form-control input-sm" />
            </td>

              
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success" id="btnSubmit" value="Submit" />
                <input class="btn btn-primary" id="btnview" value="Display File" type="button"
                   onclick="ShowmodaldialogueBox();" />
                <input type="button" class="btn btn-primary" id="btnClear" value="Clear" onclick="location.reload();" />
                <input type="button" class="btn btn-danger" id="btnExit" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 90%;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                <td>
                    Sr No
                </td>
                 <td>
                    Date
                </td>
                <td>
                    Product 
                </td>
               
                <td>
                    Quantity
                </td>
                 <td>
                    Amount
                </td>
                 <td>
                    Vender Name
                </td>
                 <td>
                    Invoice Number
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>

