<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StockTypeMaster.aspx.cs" Inherits="Stock_StockTypeMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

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


            //$("#radioAddition").attr("checked", true);
            //$("#tableUpdation").attr("checked", true);

            $("#txtProductType").focus();
           
            if ($("#radioAddition").is(":checked")) {

                $("#tableAddition").show();
                $("#tableUpdation").hide();

                $("#btnSubmit").hide();
                $("#btnUpdate").show();

                $("#txtProductType").focus();
            }
            else {
                $('#wait').show();
                $("#tableAddition").hide();
                $("#tableUpdation").show();

                $("#btnSubmit").hide();
                $("#btnUpdate").show();
                GetProductTypes();
            }

            $("#radioAddition").on("change", function () {
                debugger;
                if ($("#radioAddition").is(":checked")) {
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                    $("#txtProductType").focus();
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

                    GetProductTypes();
                }
                else {
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                }
            });

            $("#btnUpdate").click(function () {
                debugger;
                if ($("#txtProductType").val() != "") {
                    $.ajax({
                        type: "POST",
                        data: "{ProductType: '" + $("#txtProductType").val() + "', ProductId: '" + $("#txtProductId").val() + "'}",
                        url: "StockTypeMaster.aspx/UpdateProductType",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                        debugger;
                            $("#btnUpdate").attr("disabled", true);
                            if (msg.d != "-1" && msg.d != "") {
                                jAlert('Product Updated', 'Information Message', function (r) {
                                    window.location.reload();
                                    $("#txtProductType").focus();
                                    $("#btnUpdate").attr("disabled", true);
                                    $("#radioAddition").attr("checked", true);
                                    btnClear();
                                    $('#btnUpdate').hide();
                                    $('#btnSubmit').show();
                                });
                                return;
                            }
                            else {
                                jAlert('Product type already exists.', 'Information Message', function (r) {
                                    window.location.reload();
                                    $("#txtProductType").focus();
                                $("#btnUpdate").attr("disabled", false);
                                    btnClear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error unable to update product type', 'Information Message', function (r) {
                                window.location.reload();
                                $("#txtProductType").focus();
                            });
                            return;
                        }
                    });
                }
                else {
                    jAlert('Product name not entered', 'Error Message', function (r) {
                        window.location.reload();
                    });
                    return;
                }
            });

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#txtProductType").val() != "") {
                    $.ajax({
                        type: "POST",
                        data: "{ProductType: '" + $("#txtProductType").val() + "'}",
                        url: "StockTypeMaster.aspx/NewStock",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "-1" && msg.d != "") {
                                jAlert('New product type added', 'Information Message', function (r) {
                                    window.location.reload();
                                    $("#txtProductType").focus();
                                    $("#btnSubmit").attr("disabled", true);
                                    btnClear();
                                });
                                return;
                            }
                            else {
                                jAlert('Product type already exists.', 'Information Message', function (r) {
                                    window.location.reload();
                                    $("#txtProductType").focus();
                                    $("#btnSubmit").attr("disabled", false);
                                    btnClear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error unable to add product type', 'Information Message', function (r) {
                                window.location.reload();
                                $("#txtProductType").focus();
                            });
                            return;
                        }
                    });
                }
                else {
                    jAlert('Product name not entered', 'Error Message', function (r) {
                        window.location.reload();
                    });
                    return;
                }
            });

        });

        function DeleteObject(Id) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ProductId: '" + Id + "'}",
                url: "StockTypeMaster.aspx/DeleteProductType",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "200") {
                        jAlert('Product deleted successfully', 'Information Message', function (r) {
                            GetProductTypes();
                        });
                        return;
                    }
                    else {
                        jAlert('Error modifying product type', 'Information Message', function (r) {
                            GetProductTypes();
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

        function EditObject(ProductType) {
            //$('#wait').show();
            debugger;
            $("#radioUpdation").attr("checked", true);
            
            $("#tableUpdation").hide();
            $("#tableAddition").show();
            $("#txtProductType").focus();
//            $("#txtProductType").val(JSON.parse(obj).ProductType);
//            $("#txtProductId").val(JSON.parse(obj).Id);
            UpdatePublication2(ProductType);
        }

        function Edit(ProductType) {
            debugger;
         
                jConfirm('Edit Product?', 'Confirm', function (r) {
                    if (r) {
                        EditObject(ProductType);
                 }
                });
           // }
        }


        function UpdatePublication2(ProductType) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{RackName: '" + ProductType + "'}",
                url: "StockTypeMaster.aspx/EditRack",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    $('#txtProductId').val(JSON.parse(msg.d)[0].Id);
                    $("#txtProductType").val(JSON.parse(msg.d)[0].ProductType);
                 

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function Delete(Id) {
            debugger;

            jConfirm('Are you sure want to delete this Master ?', 'Confirm', function (r) {
                    if (r) {
                        DeleteObject(Id);
                    }
                });
         
        }

        function GetProductTypes() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StockTypeMaster.aspx/GetProductTypes",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#tableUpdation").find("tbody").empty();
                    $('#wait').hide();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        debugger;
                        $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.ProductType + "</td><td><a href='javascript:void(0);' onclick = Edit('" + obj.Id + "') style='text-decoration: none;'>Edit</a></td><td style=''><a href='javascript:void(0);' onclick = Delete('" + obj.Id + "') style='text-decoration: none;color: red;'><i class='fa fa-trash' style='color: red; '></i>Delete</a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function btnClear() {
            $("#txtProductType")[0].value = "";
        }

    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
      <input type="hidden" value="STOCK" class="pageHead"  />
     <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Stock >> Stock Type Master</span>--%>
    <table style="width: 100%; color:White;" class="header" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="radioAddition" class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    +CREATE</label>&nbsp;
                <input type="radio" style="display:none;" value="2" checked="checked"  id="radioUpdation" class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation" style="display:none;">
                    UPDATE</label>
            </td>
        </tr>
    </table>
   
    <table style="width: 100%;" class="data-table" id="tableAddition" align="center"
        border="0">
        <tr>
            <td style="vertical-align: middle; text-align: right; width: 48%;">
                Product 
            </td>
            <td>
                <input type="text" class="form-control input-sm" id="txtProductType" style="width: 250px;
                    text-transform: uppercase;" />
                <input type="text" readonly = "readonly" style="width: 250px; display: none;" id="txtProductId" class = "form-control input-sm" />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success" id="btnSubmit" value="Submit" />
                <input type="button" class="btn btn-primary" id="btnUpdate" value="Update" />
                <input type="button" class="btn btn-lightgrey" id="btnclear" value="Clear" onclick="location.reload();" />
                <input type="button" class="btn btn-danger" id="btnexit" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 70%;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style=" color:Blue;">
                <td>
                    Sr.No
                </td>
                <td>
                    Product Name
                </td>
           
                <td>
                    Update
                </td>
                 <td style="">
                   Delete
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
      <div align="center" id="wait" style="display: none;">     
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>
