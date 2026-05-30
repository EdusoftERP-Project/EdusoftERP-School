<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EmployeeBioID.aspx.cs" Inherits="HR_EmployeeBioID" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<%-----------------------------------------------------------------------------Javascript  Starts---------------------------------------------------%>
    <style>
.ui-moti-titlebar{background-color:#c2c2c2;}
.ui-moti .ui-moti-titlebar-close
{
  background-image: url(https://cdnjs.cloudflare.com/ajax/libs/aui/6.0.1/aui/css/icons/aui-icon-close.png);
  z-index:999999;
}
    .data-table
    {
        font-family: Book Antiqua;
    }
        
    .table table-condensed
    {
        font-family: Book Antiqua;
    }
</style>
<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        // debugger;


    $("#ddlPost").append("<option value='0'>--Select--</option>");
    $("#ddlPost").append("<option value='0'>YYY</option>");
        //GetPostList();
        fngetgrop();
    });      
    function fngetgrop() {

        $.ajax
            ({
                type: "POST",
                url: "staffRFIDentry.aspx/fngetgrop",
                data: "{group:'" + $('#ddlgroup option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='0'>--Select--</option>");
                    $("#ddlPost").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {

                        $("#ddlPost").append("<option value='" + obj.Departmentcode + "'>" + obj.Department + "</option>");

                        $('#btnsubmit').focus();
                    });
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddlgroup').focus();
                    });
                    return;
                }
            });
    }
 function GetPostList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "EmployeeBioID.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='0'>--Select--</option>");
                    $("#ddlPost").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function getstaffdetails() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{radioval:'" + $('input[name=radiobutton]:checked').val() + "',post:'" + $("#ddlPost option:selected").text() + "'}",
                url: "EmployeeBioID.aspx/GetStaffDetailsDeatils",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    deleteRow('StaffDataTable');
                    addTableRow($('#StaffDataTable'), msg);
                    $("div#moti").dialog({
                        autoOpen: true
                    });
                },
                error: function (msg) {
                    jAlert('Something went wrong. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }


        function addTableRow(jQtable, msg) {
            debugger;
            jQtable.each(function () {
                var $table = $(this);

                var n = $('tr:last td', this).length;
                debugger;
                for (var z = 0; z < msg.d.length; z++) {
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                if ($('input[name=radiobutton]:checked').val() == 1) {
                                    tds += "<td style='width:10%;display:none;' align='center' >";
                                    tds += "<input type='text' disabled='disabled' id='txtbioid_" + msg.d[z].StudentCode + "' />"
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:10%;display:none;' align='center'>";
                                    tds += "<input type='text' disabled='disabled' id='txtbioid_" + msg.d[z].StudentCode + "' style='text-align:center' value='" + msg.d[z].Subject + "'  />"
                                    tds += "</td>";
                                }
                                break;
                            case 3:
                                if ($('input[name=radiobutton]:checked').val() == 1) {
                                    tds += "<td style='width:10%;' align='center' >";
                                    tds += "<input type='text' id='txtmachineid_" + msg.d[z].StudentCode + "' />"
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:10%;' align='center'>";
                                    tds += "<input type='text' id='txtmachineid_" + msg.d[z].StudentCode + "' style='text-align:center' value='" + msg.d[z].AccountNo + "'  />"
                                    tds += "</td>";
                                }
                                break;
                               case 4:
                               // $(".regdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                                if ($('input[name=radiobutton]:checked').val() == 1) {
                                    tds += "<td style='width:10%;'align='center' >";
                                    tds += "<input type='text'  id='txtregid_" + msg.d[z].StudentCode + "'  onclick='mask(this);' />"
                                    tds += "</td>"
                                }
                                else {
                                    //$(".regdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                                    tds += "<td style='width:10%;'align='center' >";
                                    tds += "<input type='text'  id='txtregid_" + msg.d[z].StudentCode + "' style='text-align:center' value='" + msg.d[z].BirthDate + "' onclick='mask(this);' />"
                                    tds += "</td>";
                                }
                                break;


                        }
                    }
                    tds += '</tr>';
                    if ($('tbody', this).length > 0)
                        $('tbody', this).append(tds);
                    else
                        $(this).append(tds);

                }
            });
            $('#StaffDataTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
                fnkeydown(textbox);
            });
        }



        function mask(control) {
            debugger;
            var checkid = control;
            $(control).addClass('regdate');

            $(".regdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
//            var checkid1 = control[0].value;
//            var checkid2 = control[1].value;
//            //$(checkid).mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //$("#'"+checkid+"'").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

      //      $(".regdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

           // $("'#" + checkid + "'").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        }


        function keypress(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key != 13) {
                    if
				    (
					    (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
					    (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
					    (key == 37) || (key == 39) || (key == 46)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            });
        }
        function fnkeydown(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;

                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "") {
                        fninsertmarks(splitValue[0], splitValue[1], control.value, control);
                    }
                }
            });
        }        
       



//        function insertupdateid(control) {
//            debugger;
//            var splitValue = control.id.split('_');

//            if (control.value != "") {
//                fninsertmarks(splitValue[0], splitValue[1], control.value, control);
//            }
//        }


        function fninsertmarks(name, id, text, date, control) {
            debugger;
                $.ajax({
                    type: "POST",
                    data: "{name:'" + name + "',id:'" + id + "',text:'" + text + "',radioval:'" + $('input[name=radiobutton]:checked').val() + "'}",
                    url: "EmployeeBioID.aspx/updatebioid",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "10") {
                            jAlert('ID updated succesfully.', 'Information Message', function (r) {
                                $('#' + name+id).css('background-color', 'pink');
                            });
                        }
                        else if (msg.d == "-1") {
                            jAlert('Please Insert Correct ID.', 'Information Message', function (r) {
                            });
                        }
                        else if (msg.d == "-2") {
                            jAlert('Please Insert Correct Registartion Date.', 'Information Message', function (r) {
                            });
                        }
                    },
                    error: function (msg) {
                        jAlert('Something went wrong. Try again.', 'Error Message', function (r) {
                            $(control).focus();
                        });
                    }
                });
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
</script>

<%-----------------------------------------------------------------------------HTML Starts---------------------------------------------------%>

<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR>> Assign Staff Biometric ID </span>   --%>   
    <div>

    <div class="header" style="color:White;padding-left:0px;">
    <center>
    <table>
    <tr>
                <td  colspan="4" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                        name="radiobutton" />&nbsp;&nbsp;ADD&nbsp;<input type="radio" value="2" id="rbtexisting"
                            class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;VIEW
                </td>
            </tr>
            </table></center>
    </div>

        <table width="100%" id="table1" class="data-table">
            
            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 50%;">
                Group
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;" onchange="getstaffdetails();">
                </select>

            </td>
            <td colspan="2" style=" color:Red;">
            Note: Please Select Group To View List.
            </td>
        </tr>
        <tr>
        <td colspan="3" align="left">
        <center>
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location='../HR/EmployeeBioID.aspx'" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
        </center>        
                </td>
                </tr>
   </table>
   <table class="data-table" id="StaffDataTable">
   <tr style=" color:blue;">
   <td style="text-align:center;font-weight:bold;">Staff ID</td>
   <td style="text-align:center;font-weight:bold;">Name</td>
   <td style="text-align:center;font-weight:bold;display:none;">Bio ID</td>
   <td style="text-align:center;font-weight:bold;">MachineID</td>
   <td style="text-align:center;font-weight:bold;">Registration Date</td>
   </tr>
   </table>
   </div>
<%-----------------------------------------------------------------------------HTML Ends---------------------------------------------------%>

    <div id="moti" title="Note" class="moti"  style="display:none";>
	<p>It is very important to press <samp style="color:red"> ENTER BUTTON </samp> when you write   <samp style="color:red">MachineID & Registration Date</samp>  textbox then press  <samp style="color:red">ENTER</samp> </p>
	</div>
</asp:Content>

