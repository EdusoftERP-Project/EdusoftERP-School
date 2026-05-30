<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StaffTransfer.aspx.cs" Inherits="HR_StaffTransfer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            GetPostList();
            $('#chkselectall').bind('change', function (e) {
                var a;
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");
                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
            });           
        });        

        function GetPostList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StaffTransfer.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#ddlmoti").empty();
                    $("#ddlmoti").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlmoti").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }


        function fngetdataforEntry() {                 
            document.body.style.cursor = "wait";
            $('#btnsubmit').attr('disabled', 'disabled');
            $('#wait').show();
            deleteRow('didi');
            $.ajax
            ({
                type: "POST",
                url: "StaffTransfer.aspx/GetmotiDetails",
                data: "{moti:'" + $('#ddlmoti option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            debugger;
                            if (msg.d.length > 0) {
                                debugger;
                                $('#didi').show();
                                deleteRow('didi');
                                addTableRow('#didi', msg);
                                $('#btnsubmit').prop('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                jAlert('🤩 Record not found 🤩', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    $('#wait').hide();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg);
                    $('#btnsubmit').attr('disabled', null);
                    $('#didi').hide();
                    $('#ddlbatch').focus();
                    $('#wait').hide();
                }
            });
        }
        function addTableRow(jQtable, msg) {
            debugger;
//            $('#btnaddmobile').css('display', 'inline');
//            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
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
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenjaan_" + count + "' value='" + msg.d[z].ID + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:6%;'align='center' >";
                                tds += msg.d[z].ID;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:12%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:12%;'align='left' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:12%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:12%;'align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:12%;'align='left' >";
                                tds += msg.d[z].FormNumber;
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
        function S_P_F_L_T(tableID, isCheck) {
            debugger;
            try {
                debugger;
                var rows = $("#didi tr:gt(0)");                
                var table = document.getElementById('didi');
                var rowcount = table.rows.length; var count = 1;
                rows.each(function (index) {
                    var moti_code = "";
                    $(this).children("td").each(function () {
                        debugger;
                        var chkbox = this.childNodes[0].id;
                        if (null != chkbox && $("#" + chkbox + "").is(':checked')) {
                            var array = chkbox.split("_");
                            var chal_be = "#hiddenjaan_" + array[1];                            
                            var kush = $(chal_be)[0].value;
                            moti_code = kush;
                        }
                    });
                    if (moti_code == "")
                    {
                        jAlert('Please Select Staff', 'Alert', function (r) {                            
                            //$('#btnsubmit').focus();
                        });
                    }
                   else
                      {
                        $('#wait').show();
                        $.ajax({
                            type: "POST",
                            url: "StaffTransfer.aspx/InsertMotiTransferDetails",
                            data: "{Staff_code:'" + moti_code + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                debugger;
                                count++;
                                if (msg.d != "" && msg.d != "null") {
                                    if (msg.d == "100" && count == rowcount) {
                                        jAlert('Staff successfully transfer to next  acadmic year', 'Information Message', function (r) {
                                            $('#btnsubmit').prop('disabled', true);
                                            $('#btndownload').prop('disabled', null);
                                            $('#Button1').prop('disabled', null);
                                            $('#wait').hide();
                                            window.location.reload();
                                        });
                                    }                                    
                                    else if (msg.d == "-2") {
                                        jAlert('Staff already transfered to next acadmic year', 'Information Message', function (r) {
                                            $('#wait').hide();
                                            window.location.reload();
                                        });
                                    }                                    
                                }
                                else
                                {
                                    jAlert('Staff already transfered to next acadmic year', 'Information Message', function (r) {
                                        $('#wait').hide();
                                        window.location.reload();
                                    });
                                }
                            },
                            error: function () {
                                jAlert('Sorry Techincal Issue Please contact administrator', 'Error Message', function (r) {
                                    $('#wait').hide();
                                });
                            }
                        });
                    }

                });
            }
            catch (e) {
                $('#wait').hide();
                alert(e);
            }
        }        
        function ClearForm() {
            $('#ddlmoti').val("0");
            deleteRow('didi');
            $('#btnsubmit').prop('disabled', null);
            $('#btndownload').prop('disabled', true);
            $('#Button1').prop('disabled', true);
        }                
    </script>
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR   >> Staff 's Transfer To Next AC Year</span>--%>
        <div class="header" style="background-color: #LIGHTSEAGREEN; color: FloralWhite;">
        </div>    
    <div class="form">
        <table class="data-table" style="width: 100%; font-family:Book Antiqua" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 46%;">
                    Designation&nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlmoti" style="width: 150px;">
                        <option value="0">YYY</option>
                    </select>
                </td>               
            </tr>
            <tr>
                <td align="center" colspan="6">
                    <input class="button" id="Button1" value="Get Staff List" type="button"
                        onclick="fngetdataforEntry();" />
                    <input class="button" id="btnsubmit" disabled="disabled" value="Transfer" type="button" onclick="S_P_F_L_T('didi', 1);" />               
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="didi" align="center" class="data-table" style="width: 100%; font-family:Book Antiqua;
            display: none;">
            <tr align="center" style=" color:Blue;">
                <td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 6%;" align="left">
                    <b>Staff ID</b>
                </td>
                <td style="width: 20%;" align="left">
                    <b>Staff Name</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Department/Group</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Designation</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Appointment Mode</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Contact No</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Email</b>
                </td>                
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;">     
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>
