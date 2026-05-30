<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PurchaseEntry.aspx.cs" Inherits="Stock_PurchaseEntry" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <%--<link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
            //            $('#subHead').text('PURCHASE ENTRY');

            $('#btnUpdate').hide();
            $('#txtDate')[0].value = fngetDate();
            $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            //$("#radioAddition").attr("checked", true);
            $("#radioUpdation").attr("checked", true);
            if ($("#radioAddition").is(":checked")) {
                $("#tableAddition").show();
                $("#tableUpdation").hide();
                $("#btnSubmit").show();
                $("#btnUpdate").hide();
                btnClear();
            }
            else {
                $('#wait').show();
                $("#tableAddition").hide();
                $("#tableUpdation").show();

                $("#btnSubmit").hide();
                $("#btnUpdate").show();
                DisplayPurchaseDetails();
            }

            $("input[data-type='currency']").on({
                keyup: function () {
                    formatCurrency($(this));
                },
                blur: function () {
                    formatCurrency($(this), "blur");
                }
            });
            $("#txtDate").blur(function () {
                if ($("#txtDate")[0].value == "") {
                    jAlert('Please Enter date', 'Enter Date', function (r) {
                        $("#txtDate").focus();
                    });
                }
                else {
                    return validateDate($("#txtDate")[0].value, $("#txtDate"));
                }
            });
            function validateDate(FromDate, FieldName) {
                if (FromDate != "") {
                    var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                    if (filter.test(FromDate)) {
                    }
                    else {
                        jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                            $(FieldName).focus();
                        });
                    }
                }
            }

            function formatNumber(n) {
                // format number 1000000 to 1,234,567
                return n.replace(/\D/g, "").replace(/\B(?=(\d{3})+(?!\d))/g, ",")
            }


            function formatCurrency(input, blur) {
                // appends $ to value, validates decimal side
                // and puts cursor back in right position.

                // get input value
                var input_val = input.val();

                // don't validate empty input
                if (input_val === "") { return; }

                // original length
                var original_len = input_val.length;

                // initial caret position 
                var caret_pos = input.prop("selectionStart");

                // check for decimal
                if (input_val.indexOf(".") >= 0) {

                    // get position of first decimal
                    // this prevents multiple decimals from
                    // being entered
                    var decimal_pos = input_val.indexOf(".");

                    // split number by decimal point
                    var left_side = input_val.substring(0, decimal_pos);
                    var right_side = input_val.substring(decimal_pos);

                    // add commas to left side of number
                    left_side = formatNumber(left_side);

                    // validate right side
                    right_side = formatNumber(right_side);

                    // On blur make sure 2 numbers after decimal
                    if (blur === "blur") {
                        right_side += "00";
                    }

                    // Limit decimal to only 2 digits
                    right_side = right_side.substring(0, 2);

                    // join number by .
                    input_val = "" + left_side + "." + right_side;

                } else {
                    // no decimal entered
                    // add commas to number
                    // remove all non-digits
                    input_val = formatNumber(input_val);
                    input_val = "" + input_val;

                    // final formatting
                    if (blur === "blur") {
                        input_val += ".00";
                    }
                }

                // send updated string to input
                input.val(input_val);

                // put caret back in the right position
                var updated_len = input_val.length;
                caret_pos = updated_len - original_len + caret_pos;
                input[0].setSelectionRange(caret_pos, caret_pos);
            }




            $("#radioAddition").on("change", function () {
                debugger;
                if ($("#radioAddition").is(":checked")) {
                    btnClear();
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();
                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                    //$("#txtVendorName").focus();

                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();
                    
                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }
            });

            $("#radioUpdation").on("change", function () {
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    $('#wait').show();
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                    DisplayPurchaseDetails();
                }
                else {
                    btnClear();
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                }
            });

            $("#btnSubmit").click(function () {
                debugger;
                //               if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                //                    jAlert('Enter Date', 'Error Message', function (r) {
                //                        $("#txtDate").focus();
                //                    });
                //                    return;
                //                }
                if ($("#currency-field").val() == "") {
                    jAlert('Enter Rate', 'Error Message', function (r) {
                        $("#currency-field").focus();
                    });
                    return;
                }
                else if ($("#txtQuantity").val() == "") {
                    jAlert('Enter Quantity', 'Error Message', function (r) {
                        $("#txtQuantity").focus();
                    });
                    return;
                }
                else if ($("#txtinvoiceno").val() == "") {
                    jAlert('Enter Invoice No.', 'Error Message', function (r) {
                        $("#txtinvoiceno").focus();
                    });
                    return;
                }
                else if ($("#txtTotal").val() == "") {
                    jAlert('Enter Total', 'Error Message', function (r) {
                        $("#txtTotal").focus();
                    });
                    return;
                }
                else {
                    $.ajax({
                        type: "POST",
                        data: "{ProductName: '" + $("#ddlProductName").val() + "',Date: '" + $("#txtDate").val() + "',Rate: '" + $("#currency-field").val() + "',VendorName: '" + $("#ddlVendorName").val() + "',Quantity: '" + $("#txtQuantity").val() + "',Total: '" + $("#txtTotal").val() + "',Gst: '" + $("#txtgst").val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "',Invoice: '" + $("#txtinvoiceno").val() + "'}",
                        url: "PurchaseEntry.aspx/InsertData",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "" && msg.d >= 1) {
                                jAlert('Details Inserted', 'Information Message', function (r) {
                                    // $("#txtVendorName").focus();
                                    $("#btnSubmit").attr("disabled", true);
                                    //btnClear();
                                    window.location = '../Stock/PurchaseEntry.aspx';
                                });
                                return;
                            }
                            else {
                                jAlert('Details Not Inserted', 'Information Message', function (r) {
                                    //  $("#txtVendorName").focus();
                                    $("#btnSubmit").attr("disabled", false);
                                    btnClear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error unable to add product type', 'Information Message', function (r) {
                                $("#ddlProductName").focus();
                            });
                            return;
                        }
                    });
                }
            });
            debugger;
            $("#btnUpdate").click(function () {
                $.ajax({
                    type: "POST",
                    url: "PurchaseEntry.aspx/UpdatePurchaseInfo",
                    data: "{ProductName: '" + $("#ddlProductName").val() + "',Date: '" + $("#txtDate").val() + "',Rate: '" + $("#currency-field").val() + "',VendorName: '" + $("#ddlVendorName").val() + "',Quantity: '" + $("#txtQuantity").val() + "',Total: '" + $("#txtTotal").val() + "',Gst: '" + $("#txtgst").val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtPurchaseID").val() + "',Invoice: '" + $("#txtinvoiceno").val() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "-1") {
                            debugger;
                            jAlert('Purchase Details Not Updated', 'Information Message', function (r) {

                            });
                            return;
                        }
                        else {
                            jAlert('Purchase Details Updated', 'Information Message', function (r) {
                                window.location = '../Stock/PurchaseEntry.aspx';
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Purchase not updated', 'Error Message', function (r) {
                            $('#ddlProductName').focus();
                            btnClear();
                        });
                    }
                });
            });


        });

        function GetProductName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "PurchaseEntry.aspx/GetProductName1",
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
        function GetVendorName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "PurchaseEntry.aspx/GetVendorName1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#ddlVendorName').empty();
                    $('#ddlVendorName').append("<option value='0'>--SELECT--</option>")
                    $.each(JSON.parse(msg.d),function(index, obj){
                    $('#ddlVendorName').append("<option value='" + obj.ID + "'> " + obj.Vender_Name + "</option>");
                    });
                },
                error: function (msg) {
                jAlert('Vendors Cannot Be Added', 'Error Message', function (r) {

                });
                }
            });
        }

        function OnBlurCalculation(amt) {
            debugger;
            var Gst = $("#txtgst")[0].value;
            var Rate = $("#currency-field")[0].value;
            var Quantity = $("#txtQuantity")[0].value;
            var totalamt = $('#txtTotal').value;


            var Invoice = $("#txtinvoiceno")[0].value;


            var myStr = $('#currency-field')[0].value;
            var newStr = myStr.replace(/,/g, '');

           // console.log(newStr);




            //            var sum = parseFloat($('#currency-field')[0].value) * parseFloat($('#txtQuantity')[0].value);
            var sum = parseFloat(newStr) * parseFloat($('#txtQuantity')[0].value);
            var totalamt = (sum / 100) * parseFloat($('#txtgst')[0].value);            //+(18);


            if ($('#txtQuantity')[0].value == "" || $('#txtQuantity')[0].value == "0" || $('#txtQuantity')[0].value == "0.00") {
                 $('#txtQuantity').value= "0.00";
                 $('#txtTotal')[0].value = "0.00";
            //     $('#txtgst')[0].value = "0.00";
            }
             else {
                $('#txtTotal')[0].value = totalamt + sum ;
                //$('#txtTotal')[0].value = parseFloat($('#currency-field')[0].value) * parseFloat($('#txtQuantity')[0].value) + parseFloat($('#txtTotal').value);
                $('#txtTotal').show();
            }
        }

        function DisplayPurchaseDetails() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "PurchaseEntry.aspx/DisplayPurchaseDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#tableUpdation").find("tbody").empty();
                    $('#wait').hide();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Date + "</td><td>" + (obj.Vender_Name).toUpperCase() + "</td><td>" + obj.invoiceno + "</td><td>" + obj.ProductType + "</td><td style='text-align:right'>" + obj.Rate + "</td><td style='text-align:right'>" + obj.Quantity + "</td><td style='text-align:right'>" + obj.gst + ".00</td><td style='text-align:right'>" + obj.Total + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditPurchaseDetails('" + obj.PurchaseID + "')>Edit</a></td><td><a href='javascript:void(0);' style='text-decoration: none;color:red' onclick=DeletePurchaseDetails('" + obj.PurchaseID + "')>Delete</a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }

        function EditPurchaseDetails(ID) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    EditPurchaseDetails2(ID);
                }
            });
        }
        function DeletePurchaseDetails(ID) {
            debugger;
            jConfirm('Delete?', 'Confirm Action', function (r) {
                if (r) {
                    DeletePurchaseDetails2(ID);
                }
            });
        }
        function DeletePurchaseDetails2(Id) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Purchaseid: '" + Id + "'}",
                url: "PurchaseEntry.aspx/DeletePurchaseDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "200") {
                        jAlert('Purchase Delete Successfully', 'Information Message', function (r) {
                            window.location.href = "PurchaseEntry.aspx";
                        });
                        return;
                    }
                    else {
                        jAlert('Error modifying Purchase Entry', 'Information Message', function (r) {                           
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
        function EditPurchaseDetails2(ID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableUpdation").hide();
            $("#txtdate").attr("disabled", true);
            $("#btnsubmit").val('Update');
            EditPurchaseDetails3(ID);
        }
        function EditPurchaseDetails3(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID: '" + ID + "'}",
                url: "PurchaseEntry.aspx/EditPurchaseDetails3",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlProductName").val(JSON.parse(msg.d)[0].ProductName);
                    $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    $("#currency-field").val(JSON.parse(msg.d)[0].Rate);
                    $("#ddlVendorName").val(JSON.parse(msg.d)[0].VendorID);
                    $("#txtQuantity").val(JSON.parse(msg.d)[0].Quantity);
                    $("#txtTotal").val(JSON.parse(msg.d)[0].Total);
                    $("#txtPurchaseID").val(JSON.parse(msg.d)[0].PurchaseID);
                    $("#txtgst").val(JSON.parse(msg.d)[0].gst);
                    $("#txtinvoiceno").val(JSON.parse(msg.d)[0].invoiceno);
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }


        function btnClear() {
            $('#ddlProductName')[0].value = "0";
            $('#txtDate')[0].value = "";
            $('#currency-field')[0].value = "";
            $('#ddlVendorName')[0].value = "0";
            $('#txtQuantity')[0].value = "";
            $('#txtTotal')[0].value = "";
            $("#radioAddition").attr("checked", true);
            $('#txtinvoiceno')[0].value = "";
        }

        GetProductName();
        GetVendorName();
     
      
    </script>
    <input type="hidden" value="STOCK" class="pageHead"  />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Stock >> Purchase Entry </span>--%>
     <table style="width: 100%; color:White;" class="header" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="radioAddition"  class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    ADD</label>&nbsp;
                <input type="radio" value="2" id="radioUpdation" style="display:none;" checked="checked" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation" style="display:none;">
                      UPDATE</label>
            </td>
        </tr>
    </table>
    <table style="width: 90%;" class="data-table" id="tableAddition" align="center"
        border="0">
        <tr>
          
           <td style="vertical-align: middle; text-align: right; width: 25px ;">
              Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:20px;">
              <input type="text" class="form-control input-sm" style="width: 190px;" id="txtDate"
                    placeholder="DD/MM/YYYY" />
              </td>
              <td style="vertical-align: middle; text-align: right; width: 20px;">
              Invoice Number:
               <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width:20px;">
                <input type="text" class="form-control input-sm" id="txtinvoiceno" style="width: 190px; text-align:left;
                    text-transform: uppercase;" onblur="OnBlurCalculation(this);"/>               
            </td>
        </tr>
        <tr>
           <td style="vertical-align: middle; text-align: right; width: 20px;">
              Vendor Name:
               <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width: 20px;">
                <select class="form-control input-sm" id="ddlVendorName" style="width: 190px;">
                    <option value="0" selected>--SELECT--</option>
                </select>
              </td>
         <td style="vertical-align: middle; text-align: right; width:18px;">
               Product Type :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width:20px;">
                     <select class="form-control input-sm" id="ddlProductName" style="width:190px;">
                    <option value="0" selected>--SELECT--</option>
                </select>
                <input type="text" readonly = "readonly" style="width: 250px; display: none;" id="txtPurchaseID" class = "form-control input-sm" />
            </td>
        
        </tr>
         <tr>
            <td  style="vertical-align: middle; text-align: right; width: 18px;">
             Price/Rate:
               <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: left; width: 20px;">
         <%--   <input type="text" class="form-control input-sm" id="currency-field" pattern="^\$\d{1,3}(,\d{3})*(\.\d+)?$" placeholder="$1,000,000.00" style="width: 100px; text-align:left;" />--%>
          
            <input type="text" name="currency-field" style="width:190px;" id="currency-field"  value="0" />
          
           </td>
            <td style="vertical-align: middle; text-align: right; width:20px;">
               Quantity :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width:20px;">
                <input type="text" class="form-control input-sm" id="txtQuantity" style="width: 190px; text-align:left;
                    text-transform: uppercase;" onblur="OnBlurCalculation(this);"/>
               
            </td>
        
           </tr>

         <tr>
           
             <td style="vertical-align: middle; text-align: right; width: 20px;">
              Gst%
               <label style="color:Red; font-size:small; vertical-align:middle;"><%--*--%></label>
            </td>
            <td style="vertical-align: middle; text-align: right; width: 20px;">
                <input type="text" class="form-control input-sm" id="txtgst" style="width: 190px; text-align:left;
                    text-transform: uppercase;" onblur="OnBlurCalculation(this);" value="0" >
              </td>
              <td style="vertical-align: middle; text-align: right; width:20px;">
            Total :
            </td>
            <td style="vertical-align: middle; text-align: right; width:20px;">
                <input type="text" readonly="readonly" class="form-control input-sm" id="txtTotal" style="width: 190px; text-align:left;" />
              </td>

            </tr>
         
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-success" id="btnUpdate" value="UPDATE" />
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-danger" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;" >
                <td>
                    Sr.No
                </td>
                 <td>
                    Date
                </td>
                    <td>
                    Vendor Name
                </td>
                 <td>
                    Invoice Number
                </td>
                <td>
                    Product 
                </td>
            
                <td>
                   Rate 
                </td>
                <td>
                    Quantity
                </td>
                 <td>
                    GST(%)
                </td>
                 <td>
                    Total
                </td>
                 <td>
                    Update
                </td>
                <td>
                    Delete
                </td>
                
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
  <%--  <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>--%>
</asp:Content>

