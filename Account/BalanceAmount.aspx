<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BalanceAmount.aspx.cs" Inherits="Account_BalanceAmount" %>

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

            

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            //================================================================================

            if ($("#rbtAddition").is(":checked")) {
                $("#btnUpdate").hide();
                $("#btnSubmit").show();
                $("#txtPettyCash").focus();
                $("#tableUpdate").hide();
                $("#tableAdd").show();
            }
            else {
                $("#btnUpdate").show();
                $("#btnSubmit").show();
                $("#tableUpdate").show();
                $("#tableAdd").hide();
            }

            $("#rbtAddition").on("click", function () {

                if ($("#rbtAddition").is(":checked")) {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#ddlbalance").focus();
                    $("#hiddendemo").hide();
                    $("#tableUpdate").hide();
                    $("#tableAdd").show();
                }
                else {
                    $("#btnUpdate").show();
                    $("#btnSubmit").show();
                    $("#ddlbalance").focus();
                    $("#tableUpdate").show();
                    $("#tableAdd").hide();
                }
            });

            $("#rbtUpdation").on("click", function () {
                if ($("#rbtUpdation").is(":checked")) {

                    $("#btnUpdate").show();
                    $("#btnSubmit").show();
                    $("#tableUpdate").show();
                    $("#tableAdd").hide();
                    DisplayAccountInformation();
                }
                else {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#ddlbalance").focus();
                    $("#tableUpdate").hide();
                    $("#tableAdd").show();
                }
            });


            $("#tableUpdate").hide();

            function Clear() {
                $('#btnSubmit').prop('disabled', null);
                $('#btnUpdate').prop('disabled', null);
                $("#ddlbalance").val('');

            }



            function addTableRow(jQtable, msg) {
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        // Number of td's in the last table row         
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;

                                case 2:
                                    tds += "<td style='width:5%;'align='right' >";
                                    tds += msg.d[z].FatherName;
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

            $("#btnSubmit").click(function () {
                $("#tableUpdate").show();
                deleteRow('tableUpdate');
                $('#tdamount')[0].innerHTML = 0;
                $('#tabletotal').hide();
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{PettyCash:'" + $("#ddlbalance").val() + "'}",
                    url: "BalanceAmount.aspx/NewPettyCashEntry",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "null" && msg.d != null && msg.d != [] && msg.d != "[]") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    addTableRow('#tableUpdate', msg);

                                    $('#tabletotal').show();
                                    $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee.toFixed(2);
                                } else {
                                    jAlert('Record not found', 'Information Message', function (r) {

                                    });
                                }
                            } else {
                                jAlert('Record not found', 'Information Message', function (r) {

                                });
                            }
                        } else {
                            jAlert('Record not found', 'Information Message', function (r) {

                            });
                        }
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });


            });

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




            function DisplayAccountInformation() {
                deleteRow('tableUpdate');
                $.ajax({
                    type: "POST",
                    data: "{}",
                    url: "BalanceAmount.aspx/DisplayAccountInformation",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                           
                        $("#tableUpdate").find("tbody").empty();

                        var data = JSON.parse(msg.d);
                        $.each(data, function (index, obj) {
                            debugger;

                            $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td style=' text-align:left;'>" + (index + 1) + "</td><td style=' text-align:left;'>" + obj.pettyCashType + "</td><td style=' text-align:right;'> <a href='javascript:void(0);' style='text-decoration: none;background-color:red;'onclick=PromptAlert('" + obj.ID + "')>Delete<span  class='glyphicon glyphicon-trash'></a>&nbsp; </td><td style=' text-align:right;'><a href='javascript:void(0);' style='text-decoration: none;background-color:yellow;' onclick=EditAccount('" + obj.ID + "')>Edit<span  class='glyphicon glyphicon-edit'></a></td></tr>");

                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;

                    }
                });
            }



        });



        function GetTypeList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BalanceAmount.aspx/GetTypeList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;               
                    $("#ddlbalance").empty();
                    $("#ddlbalance").append("<option value='0'>ALL</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlbalance").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Cash A/C cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        GetTypeList();


    </script>
      <input type="hidden" id="hiddenCode" />
    <input type="hidden" value="Account" class="pageHead" />
  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Balance Amount </span>

        <table class="data-table" width="90%" id="rbttable">
   <tr>
    <td align="center">
    <input type="radio" id="rbtjunior" name="radio" value="99"  onclick="window.location='../Account/DepositPettyCashReport.aspx'"/>&nbsp;&nbsp;Deposit
     &nbsp;&nbsp;<input type="radio" id="rbtdegree" name="radio" value="100" onclick="window.location='../Account/ExpensePettyCashReport.aspx'"/>&nbsp;&nbsp;Expense
     &nbsp;&nbsp;<input type="radio" id="Radio1" name="radio" value="101" onclick="window.location='../Account/AllTranPettyCashReport.aspx'"/>&nbsp;&nbsp;All Transaction
     &nbsp;&nbsp;<input type="radio" id="Radio2" name="radio" value="102" checked="checked" onclick="window.location='../Account/BalanceAmount.aspx'"/>&nbsp;&nbsp;Balance
    </td>
   </tr>
   </table>


 <table class="data-table" style="width: 90%;" id="table1" align="center">
          <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; width: 43%;">
               Cash A/C 
            </td>
            <td ">
                <select id="ddlbalance" class="form-control input-sm" style="width: 200px;">
                <option value="0">ALL</option>
                </select>
            </td>
        </tr>

            
             <tr>
            <td colspan="4" style="text-align: center;">
         
                <input type="button" style=" font-family:Book Antiqua;" class="btn btn-primary" id="btnSubmit" value="Submit" />
                <input type="button" style=" font-family:Book Antiqua;" class="btn btn-info" id="btnclear" value="Clear"  onclick="window.location.reload();"  />
                <input type="button" style=" font-family:Book Antiqua;" class="btn btn-warning" id="btnexit" value="Exit" onclick="window.location='../Home/HomeDashboard'"/>
            </td>
        </tr>          
            </table>
    <table style="width: 60%;" class="data-table" id="tableUpdate" align="center"
        border="0">
        <thead>
      <tr style="width: 70%; color:Blue; ">
                <td style="width: 1%; text-transform:capitalize; text-align:center;">
                    Sr No.
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center; ">
                   Cash A/C Type
                </td>
              
                 <td style="width: 2%;text-transform:capitalize; text-align:right;">
                    Balance
                </td>

               
            </tr>
        </thead>
    </table>
            
     <table style="display: none; float: center;" id="tabletotal">
            <tr> <td colspan="5" style="width: 10.8%;text-align:center; font-weight: bold; font-size: normal; text-transform:capitalize;  font-family:Book Antiqua;">
                    Total Amount&nbsp;:&nbsp;<span id="tdamount" style="color:green;">&nbsp; 0</span>
                </td>
                
            </tr>
        </table>

</asp:Content>


