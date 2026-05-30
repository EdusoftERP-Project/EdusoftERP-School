<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="IssuedEntry.aspx.cs" Inherits="Stock_IssuedEntry" %>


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
//            $('#subHead').text('ISSUED ENTRY');

            $('#btnUpdate').hide();
            $('#txtDate')[0].value = fngetDate();
            $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            //$("#radioAddition").attr("checked", true);
            $("#radioUpdation").attr("checked", true);

            $('#ddlProductName').on('change', function () {
                debugger;
                GetAvailavbleQuantity();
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
                DisplayIssuedDetails();
            }
            $("#radioAddition").on("change", function () {
                debugger;
                if ($("#radioAddition").is(":checked")) {
                    $("#tableAddition").show();
                    $("#tableUpdation").hide();
                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                    //$("#txtVendorName").focus();
                    btnClear();

                }
                else {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }
            });

            $("#radioUpdation").on("change", function () {
                $('#wait').show();
                debugger;
                if ($("#radioUpdation").is(":checked")) {
                    $("#tableAddition").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                    DisplayIssuedDetails();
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
                if ($("#txtDate").val() == "" || $("#txtDate").val().toLowerCase() == "dd/mm/yyyy") {
                    jAlert('Enter Date', 'Error Message', function (r) {
                        $("#txtDate").focus();
                    });
                    return;
                }
                else if ($("#txtRate").val() == "") {
                    jAlert('Enter Rate', 'Error Message', function (r) {
                        $("#txtRate").focus();
                    });
                    return;
                }
                else if ($("#txtQuantity").val() == "") {
                    jAlert('Enter Quantity', 'Error Message', function (r) {
                        $("#txtQuantity").focus();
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
                        data: "{ProductName: '" + $("#ddlProductName").val() + "',Date: '" + $("#txtDate").val() + "',IssuedTo: '" + $("#txtIssuedTo").val() + "',Purpose: '" + $("#txtPurpose").val() + "' ,AvailableStock: '" + $("#txtAvailableStock").val() + "',Quantity: '" + $("#txtQuantity").val() + "',Total: '" + $("#txtUpdatedAvailableStock").val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                        url: "IssuedEntry.aspx/InsertData",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "" && msg.d >= 1) {
                                jAlert('Details Inserted', 'Information Message', function (r) {
                                    $("#btnSubmit").attr("disabled", true);
                                    window.location = '../Stock/IssuedEntry.aspx';
                                });
                                return;
                            }
                            else {
                                jAlert('Details Not Inserted', 'Information Message', function (r) {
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

            $("#btnUpdate").click(function () {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "IssuedEntry.aspx/UpdateIssuedInfo",
                    data: "{ProductName: '" + $("#ddlProductName").val() + "',Date: '" + $("#txtDate").val() + "',IssuedTo: '" + $("#txtIssuedTo").val() + "',Purpose: '" + $("#txtPurpose").val() + "' ,AvailableStock: '" + $("#txtAvailableStock").val() + "',Quantity: '" + $("#txtQuantity").val() + "',Total: '" + $("#txtUpdatedAvailableStock").val() + "',Val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtProductIssuedID").val() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "-1") {
                            debugger;
                            jAlert('Issued Details Not Updated', 'Information Message', function (r) {

                            });
                            return;
                        }
                        else {
                            jAlert('Issued Details Updated', 'Information Message', function (r) {
                               // window.location = '../Stock/PurchaseEntry.aspx';

                                window.location.reload();
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Issued Details not updated', 'Error Message', function (r) {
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

        function GetAvailavbleQuantity() { 
          debugger;
          $.ajax({
              type: "POST",
              data: "{Id:'" + $('#ddlProductName').val() + "'}",
              url: "IssuedEntry.aspx/GetAvailavbleQuantity",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger; if (JSON.parse(msg.d)[0].Quantity) {
                      $('#txtAvailableStock').val(JSON.parse(msg.d)[0].Quantity);
                  }
                  else {
                      $('#txtAvailableStock').val(JSON.parse(msg.d)[0].HiddenQuantity);
                  }
              },
              error: function (msg) {
                  console.log(msg);
              }
          });
      }

      function DisplayIssuedDetails() {
          debugger;
          $.ajax({
              type: "POST",
              data: "{}",
              url: "IssuedEntry.aspx/DisplayIssuedDetails",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  // $('#autocompleteTable').dataTable().fnClearTable();
                  if (msg != "null" && msg != null) {
                      debugger;
                      if (msg.d != "null" && msg.d != null) {
                          debugger;
                          if (msg.d.length > 0) {
                              debugger;
                              addTableRow('#tableUpdation', msg);
                              $('#wait').hide();
 
                          } else {
                             
                              $('#wait').hide();
                              jAlert('Record not found.', 'Information Message', function (r) {
                                  $('#txtstartdate').focus();
                              });
                          }
                      } else {

                          $('#wait').hide();
                          jAlert('Record not found.', 'Information Message', function (r) {
                              $('#txtstartdate').focus();
                          });
                      }
                  }
                   //debugger;
                  //$("#tableUpdation").find("tbody").empty();
                  //$('#wait').hide();
                  //var data = JSON.parse(msg.d);
                  //$.each(data, function (index, obj) {
                  //    $("#tableUpdation").show();
                  //    $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td> " + obj.Date + "</td><td>" + (obj.ProductType).toUpperCase() + "</td><td>" + (obj.IssuedTo).toUpperCase() + "</td><td style='text-align:right'>" + obj.TotalQuantity + "</td><td style='text-align:right'>" + obj.IssuedQuantity + "</td><td style='text-align:right'>" + obj.Total + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditIssuedDetails('" + obj.IssuedID + "')>Edit</a></td></tr>");
                  //});


              },




              error: function (msg) {
                  jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                  });
                  return;

              }
          });
      }

      function EditIssuedDetails(ID) {
          debugger;
          jConfirm('Edit?', 'Confirm Action', function (r) {
              if (r) {
                  EditIssuedDetails2(ID);
              }
          });
      }
      function EditIssuedDetails2(ID) {
          debugger;
          $("#rbtUpdation").attr("checked", true);
          $("#tableAddition").show();
          $("#tableUpdation").hide();
          $("#txtdate").attr("disabled", true);
          $("#btnsubmit").val('Update');
          EditIssuedDetails3(ID);
      }
      function EditIssuedDetails3(ID) {
          debugger;
          $.ajax({
              type: "POST",
              data: "{ID: '" + ID + "'}",
              url: "IssuedEntry.aspx/EditIssuedDetails3",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  $("#ddlProductName").val(JSON.parse(msg.d)[0].ProductName);
                  $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                  $("#txtIssuedTo").val(JSON.parse(msg.d)[0].IssuedTo);
                  $("#txtQuantity").val(JSON.parse(msg.d)[0].IssuedQuantity);
                  $("#txtPurpose").val(JSON.parse(msg.d)[0].Purpose);
                  $("#txtAvailableStock").val(JSON.parse(msg.d)[0].BalanceAmount);
                  $("#txtUpdatedAvailableStock").val(JSON.parse(msg.d)[0].BalanceAmount - JSON.parse(msg.d)[0].IssuedQuantity);
                  $("#txtProductIssuedID").val(JSON.parse(msg.d)[0].IssuedID);
              },
              error: function (msg) {
                  console.log(msg);
              }
          });
        }

        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length+1 ;
                    var tds;
                    var r=0;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].SrNo;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].ProjectName;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:7%;'align='right' >";
                                if (z == 0)
                                    tds += msg.d[z].BatchCode;
                                else if (msg.d[z].BatchCode != msg.d[z - 1].BatchCode)
                                    tds += msg.d[z].BatchCode;
                                else tds += "";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:7%;'align='right' >";
                                tds += msg.d[z].GRNumber;
                                 r += parseFloat(msg.d[z].GRNumber);
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:7%;'align='right' >";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += "<a href='#'  onclick='EditIssuedDetails(" + msg.d[z].ReceiptNo + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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























      function OnBlurCalculation(amt) {
          debugger;
          if ($('#txtQuantity')[0].value == "" || $('#txtQuantity')[0].value == "0" || $('#txtQuantity')[0].value == "0.00") {
              // $('#txtQuantity').value= "0.00";
              $('#txtUpdatedAvailableStock')[0].value = "0.00";
          }
          else {
              $('#txtUpdatedAvailableStock')[0].value = parseFloat($('#txtAvailableStock')[0].value) - parseFloat($('#txtQuantity')[0].value);
              $('#txtUpdatedAvailableStock').show();
          }
      }
      function isNumber(evt) {
          evt = (evt) ? evt : window.event;
          var charCode = (evt.which) ? evt.which : evt.keyCode;
          if (charCode > 31 && (charCode < 48 || charCode > 57)) {
              return false;

          }
          return true;
      }
      function OnBlurCalculation(amt) {
          debugger;
          if ($('#txtQuantity')[0].value != "" || $('#txtQuantity')[0].value != "0" || $('#txtQuantity')[0].value != "0") 
          {
              $('#txtUpdatedAvailableStock')[0].value = parseFloat($('#txtAvailableStock')[0].value) - parseFloat($('#txtQuantity')[0].value);
              $('#txtUpdatedAvailableStock').show();
          }
          //            else {
          //                debugger;
          //                $('#txtRemaining')[0].value = parseFloat($('#txtAmountPay')[0].value) - parseFloat($('#txtFees')[0].value);
          //            }
          if (parseInt($('#txtQuantity')[0].value) > parseInt($('#txtAvailableStock')[0].value)) 
          {
              jAlert('Enter Available Stock ', 'Information message', function (r) 
              {

                  $('#txtQuantity')[0].value = "";
                  $('#txtQuantity').focus();
                  $('#txtUpdatedAvailableStock')[0].value = "";
              });
          }
          else {
              // jAlert('Amount is more than Remaining amount', 'Information message', function (r) { });
          }
      }


        GetProductName();

    </script>
   <input type="hidden" value="STOCK" class="pageHead"  />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Stock >> Issued Entry</span>--%>
     <table style="width: 100%; color:White;" class="header" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="radioAddition" class="inputRadio"
                    name="Chknewupdate" />
                <label for="radioAddition">
                    ADD</label>&nbsp;
                <input type="radio" value="2" id="radioUpdation" style="display:none;" checked="checked"  class="inputRadio" name="Chknewupdate" />
                <label for="radioUpdation" style="display:none;">
                    UPDATE</label>
            </td>
        </tr>
    </table>
    <table style="width: 100%;" class="data-table" id="tableAddition" align="center"
        border="0">
        <tr>
          
           <td style="vertical-align: middle; text-align: right; width: 18px ;">
              Date :
            </td>
            <td style="vertical-align: middle; text-align: right; width:18px;">
              <input type="text" class="form-control input-sm" id="txtDate"
                    placeholder="DD/MM/YYYY" />
              </td>
              <td colspan="2"></td>
        </tr>

         <tr>
         <td style="vertical-align: middle; text-align: right; width:18px;">
               Product :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width:18px;">
                     <select class="form-control input-sm" id="ddlProductName">
                    <option value="0" selected>--SELECT--</option>
                </select>
                <input type="text" readonly = "readonly" style="width:2px; display: none;" id="txtProductIssuedID" class = "form-control input-sm" />
            </td>
            <td  style="vertical-align: middle; text-align: right; width: 18px;">
              Issued To :
               <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width: 18px;">
                <input type="text" class="form-control input-sm" id="txtIssuedTo"  text-align:left;" />
            </td>
              
       
           </tr>

         <tr>

             <td style="vertical-align: middle; text-align: right; width: 18px;">
              Quantity:
               <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
             <td style="vertical-align: middle; text-align: right; width:18px;">
                <input type="text" class="form-control input-sm" id="txtQuantity" text-align:left;
                    text-transform: uppercase;" onblur="OnBlurCalculation(this);" onkeypress="return isNumber(event)" />
               
            </td>
            <td style="vertical-align: middle; text-align: right; width:18px;">
               Purpose :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right; width:25px;">
                <input type="text" class="form-control input-sm" id="txtPurpose"text-align:left;"/>
               
            </td>
            </tr>
            <tr>
           <td style="vertical-align: middle; text-align: right; width:18px;">
            Available Stock :
            </td>
            <td style="vertical-align: middle; text-align: right; width:18px;">
                <input type="text" disabled="disabled" class="form-control input-sm" id="txtAvailableStock" text-align:left;" />
              </td>

               <td style="vertical-align: middle; text-align: right; width:18px;">
            Updated Stock :
            </td>
            <td style="vertical-align: middle; text-align: right; width:18px;">
                <input type="text" disabled="disabled" class="form-control input-sm" id="txtUpdatedAvailableStock" text-align:left;" />
              </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success" id="btnSubmit" value="Submit" />
                <input type="button" class="btn btn-success" id="btnUpdate" value="Update" />
                <input type="button" class="btn btn-primary" id="btnClear" value="Clear" onclick="location.reload();" />
                <input type="button" class="btn btn-danger" id="btnExit" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table style="width: 100%;" class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
            <tr style="color:Blue;">
                <td>
                    Sr.No
                </td>
                   <td>
                   Date 
                </td>
                <td>
                    Product Name
                </td>
             
                <td>
                    Issued To
                </td>
                 <td>
                    Total Quantity
                </td>
                 <td>
                    Issued Quantity
                </td>
                 <td>
                    Abailable Quantity
                </td>
                <td style=" text-align:center;">
                Edit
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

