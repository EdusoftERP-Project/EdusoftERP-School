<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="BankDetailsMaster.aspx.cs" Inherits="Accounts_BankDetailsMaster" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/Accounts/jquery.min.js" type="text/javascript"></script>
    <script src="../js/Accounts/bootstrap.min.js" type="text/javascript"></script>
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
    <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        </style>

    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript">
        $(document).ready(function () {
      
            //$("#ddlBank").append("<option value='0'>--SELECT--</option>");
            $('#ddlBank').on('change', function () {
                $('#tblshow').show();
                DisplayBankInfo();
            });


        });


        function DisplayBankInfo() {
            deleteRow('tblshow', 0);
            debugger;
            $.ajax({
                type: "POST",
                url: "BankDetailsMaster.aspx/DisplayBankInfo",
                data: "{Id:'" + $("#ddlBank").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    // $('#tblshow').children("tbody").remove();                




                    let data = [];
                    try {
                        data = JSON.parse(msg.d);
                    } catch (e) {
                        // If parsing fails, assume no data
                    }

                    if (Array.isArray(data) && data.length > 0) {
                        // Populate table with rows
                        $.each(data, function (index, obj) {
                            $("#tblshow").find("tbody").append(
                                "<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'>" +
                                "<td>" + (index + 1) + "</td>" +
                                "<td style='text-transform:capitalize;'>" + obj.BankName + "</td>" +
                                "<td style='text-transform:capitalize;'>" + obj.Branch + "</td>" +
                                "<td>" + obj.AccountNo + "</td>" +
                                "<td>" + obj.OpeningBalance.toFixed(2) + "</td>" +
                                "</tr>"
                            );
                        });
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#ddlBank').focus();
                        });
                    }

                    //$.each(JSON.parse(msg.d), function (index, obj) {
                    //    $("#tblshow").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='text-transform:capitalize;'>" + (obj.BankName) + "</td> <td style='text-transform:capitalize;'>" + obj.Branch + " </td><td>" + obj.AccountNo + "</td><td>" + obj.OpeningBalance.toFixed(2) + "</td></tr>");
                    //});
                },
                error: function (result) {
                    alert("error");
                }
            });
        }


        function deleteRow(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }

                //replace text
                CheckCellValue(tableID);

            } catch (e) {
                alert(e);
            }
        }


        function CheckCellValue(tableID) {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var rowNumber = 0;
            for (var i = 0; i < rowCount; i++) {
                var row = table.rows[i];
                var srno = row.childNodes[1];
                if (null != srno) {
                   // if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                       // srno.innerText = parseInt(rowNumber) + 1;
                       // rowNumber++;
                   // }
                }
            }
        } 


        function GetBankList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AccountMaster.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlBank").empty();
                    $("#ddlBank").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.ID + "'>" + obj.BANKNAME + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        GetBankList();


// ========================================================================================
    </script>
      <input type="hidden" id="hiddenCode" />
    <input type="hidden" value="Account" class="pageHead" />
  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Show Bank Balance </span>
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center" border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 44%; text-transform:capitalize;">
                Bank Name
            </td>
                 <td style="width: 200px;">
                            <select id="ddlBank" class="form-control input-sm" style="width: 200px;">
                            </select>
                   </td>
            </tr>
             <tr>
            <td colspan="4" style="text-align: center;">
             <input type="button" class="btn btn-info" id="btnclear" value="Clear"onclick="window.location.reload();" />
                 <input type="button" class="btn btn-warning" id="btnexit" value="Exit" onclick="window.location='../Home/HomeDashboard'"/>
                <input type="button" class="btn btn-success" id="btnSubmit" value="DISPLAY" style="display:none" />
               
                </td>
           </tr>
    </table>
     <table id="tblshow" class="data-table" style="width: 70%; display: none; ">
            <tr style="color:blue;">
                <td style="width: 1%; text-transform:capitalize;">
                    Sr No
                </td>
                <td style="width: 2%; text-transform:capitalize;">
                    Bank Name
                </td>
                <td style="width: 2%; text-transform:capitalize;">
                    Branch
                </td>
                <td style="width: 2%; text-transform:capitalize;">
                    Account No.
                </td>
                <td style="width: 2%; text-transform:capitalize;">
                    Balance
                </td>
                   
            </tr>
        </table>

</asp:Content>

