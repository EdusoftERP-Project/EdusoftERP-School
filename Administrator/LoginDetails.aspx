<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LoginDetails.aspx.cs" Inherits="Reports_LoginDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


  <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
              
            $('#wait').hide();
            group();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
          
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
           // document.getElementById("fndisplay").disabled = true;
            $('#btnview').attr('disabled', 'disabled');

            $("#txtstartdate").blur(function () {
                if ($("#txtstartdate")[0].value == "") {
                    jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                        $("#txtstartdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
            });
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            $("#txtstartdate").focus();



            $(document).on('click', '.view-url-btn', function (e) {
                e.preventDefault();
                e.stopPropagation();

                var index = parseInt($(this).data('index'));
                var url = $(this).data('url');

                var urlList = url.split(',')
                    .map(function (item) { return item.trim(); })
                    .filter(function (item) { return item.length > 0; });

                var content = '<div style="font-family:Arial;font-size:12px; width:200px;">';

                for (var i = 0; i < urlList.length; i++) {
                    content += '<div style="padding:5px 0;border-bottom:1px solid #eee;">';
                    content += (i + 1) + ') ' + urlList[i];
                    content += '</div>';
                }

                content += '</div>';

                jAlert(content, 'URLs', function (r) { });

                return false;
            });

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




        function fngetLogindetails() {
            debugger;      
            deleteRow('datatablelogin');
            $.ajax({
                type: "post",
                url: "LoginDetails.aspx/getLogindetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',userid:'" + $('#ddluser')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#datatablelogin', msg);
                                document.getElementById("btnview").disabled = false;
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {

                                });
                            }
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {

                        });
                    }

                },
                error: function (msg) {
                    alert(msg.d);
                   
                }

            });
        }


        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd' style=background-color:#E5E4E2;>";
                    else
                        tds = "<tr class='even' style=backgruond-color:#FFFFFF;>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count-1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' align='center'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                              case 2:
                                tds += "<td style='width:20%;' align='center'>";
                                tds += msg.d[z].Status;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='center'>";
                                tds += msg.d[z].StartTime;
                                tds += "</td>";


                                tds += "<td style='width:5%;' align='center'>";
                                if (msg.d[z].Unifomrsize && msg.d[z].Unifomrsize !== '-') {
                                    tds += "<button class='btn btn-primary btn-sm view-url-btn' ";
                                    tds += "data-url='" + msg.d[z].Unifomrsize + "' ";
                                    tds += "style='font-size:10px;padding:2px 6px;'>View</button>";
                                } else {
                                    tds += "-";
                                }
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;  display:none;' align='center'>";
                                tds += msg.d[z].EndTime;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;  display:none;' align='center'>";
                                tds += msg.d[z].DanceType;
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

                for (var i = 2; i < rowCount; i++) {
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
        function fndisplay() {
            debugger;
            $.ajax({
                type: "post",
                url: "LoginDetails.aspx/viewfile",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.open('../Reports/ReportViewer.aspx?filename=Logindetails.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {

                }

            });

        }
        function group() {
            $.ajax({
                type: "POST",
                url: "LoginDetails.aspx/Getmotiname",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;                   
                    for (var i = 0; i < msg.d.length; i++) {
                        debugger;
                        var data = msg.d[i].split("|");
                        $("#ddluser").append("<option value=" + data[0] + ">" + data[1] + "</option>");
                    }
                },
                error: function (err) {
                }
            });
        }


    </script>
<input type="hidden" id="hiddenbatchid" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Administrator >> Login Details Report</span>--%>

    <div class="form">
        <table width="100%" id="table1" class="data-table" style" font-family:Book Antiqua">
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 8%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                  <td align="right" class="Label" style="width: 8%;">
                   Select User
                </td>
                <td class="Label">
                    <select id="ddluser" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
             <%--<tr>
                <td colspan="6" style="height: 10px;">
                </td>
            </tr>--%>
            <tr>
              <%--  <td>
                </td>--%>
                <td colspan="6" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetLogindetails();" />
                    <input class="button" id="btnview" value="Display File" type="button" 
                        onclick="fndisplay();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
             <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
       

        <table id="datatablelogin" class="data-table" align="center" style="width: 90%; font-family:Book Antiqua">
            <tr>
                <td align="center" colspan="9" style="background-color: #D6E5F5;">
                    <strong>LOGIN DETAILS</strong>
                </td>
            </tr>
            <tr>
       <td style="width: 7%; text-align: center; color: blue; font-weight: 900;">
                    <b>Sr No</b>
                </td>
           <%--      <td style="width: 7%; text-align: center;">
                    <b>User ID</b>
                </td>--%>
                <td style="width: 13%; text-align: center; color: blue; font-weight: 900;">
                    <b>User Name</b>
                </td>
                  <%--<td style="width: 20%; text-align: center; color: blue; font-weight: 900;">
                    <b>Group Name</b>
                </td>--%>

                <td style="width: 15%; text-align: center; color: blue; font-weight: 900;">
                    <b>IP Address</b>
                </td>
                <td style="width: 15%; text-align: center; color: blue; font-weight: 900;">
                    <b>Login Time</b>
                </td>
  
                  <td style="width: 5%;color: blue; font-weight: bold; font-size: small;text-align:center">
                    URL
                </td> 
                <td style="width: 15%; text-align: center; color: blue; font-weight: 900; display:none;">
                    <b>Logout Time</b>
                </td>
                       <td style="width: 15%; text-align: center; color: blue; font-weight: 900;  display:none;">
                    <b>Time Spend(Minutes)</b>
                </td>
                 </tr>
        </table>
        </div>
        <br />
         

     <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>

</asp:Content>

