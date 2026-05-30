<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="studentpassword.aspx.cs" Inherits="Document_studentpassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script type="text/javascript">
     $(document).ready(function () {
         $('#wait').hide();
            $('#ddlbatch').focus();
            $('#autocompleteTableMonth').hide();

            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtapplicant').bind('keyup', function (e) {
                if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                    fngetStudentCode($('#txtapplicant')[0].value);
                }
            });
        });

        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            //  $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            //   $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            // $("#ddlbatch").append('<option value="0">Select</option>');
                           // $("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }


        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                //                url: "../MasterPage/Default.aspx/GetStudentCode",
                //                data: "{isCondition:1}",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fngetdetails() {
            $('#wait').show();
            $('#table2').show();
            deleteRow('table2');
            if ($('#txtapplicant')[0].value == 'YYY') {
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select Section', 'Information Message', function (r) {
                        $('#ddlbatch').focus();

                    });
                    return;
                }
            }
         

            debugger;
            $.ajax({
                type: "POST",
                url: "studentpassword.aspx/GETDETAILS",
                data: "{batch:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null && msg.d != "null") {
                        debugger;
                        if (msg.d.length > 0) {
                            debugger;
                            deleteRow('table2');
                            addTableRow('#table2', msg);
                            $('#table2').show();
                            $('#btnview').attr('disabled', false);
                            $('#btnsubmits').attr('disabled', 'disabled');
                            $('#wait').hide();
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Infromation Message', function (r) {

                            });
                            return;
                        }

                    }

                },
                error: function (msg) {
                    $('#wait').hide();

                }

            });
        }             
        function addTableRow(jQtable, msg) {
            //$('#btnaddmobile').show();
            $('#btnmoti').show();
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
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"                                
                                tds += "<input type='hidden' id='hiddenchat_" + count + "' value='" + msg.d[z].Email + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                         case 3:
                                tds += "<td style='width:25%;' align='left'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Email;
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
            debugger;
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
        function fnclear() {
          
            
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('table2');
            fngetbatchcode("3");
            $('#hiddenbatchid')[0].value = "";
            $('#btnsubmit').attr('disabled', false);
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            $('#txtapplicant')[0].value = "YYY";
            $('#ddlbatch').focus();
            $('#txtname')[0].value = "";
        }


        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "studentpassword.aspx/ViewFile",
              
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    //                    window.open('../reports/ReportViewer.aspx?FileName=FeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    window.open('../Reports/ReportViewer.aspx?FileName=Studentpassword.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });

        }


        function myFunction1() {
            debugger;
            if ($("#chkselectallindivial").is(':checked')) {
                debugger;
                $('input[class="checkbox2"]').attr("checked", "checked");


            }
            else {

                $('input[class="checkbox2"]').attr("checked", false);

            }
            if ($("#chkselectall").is(':checked')) {

                debugger;
                $('input[class="checkbox1"]').attr("checked", "checked");

            }
            else {
                $('input[class="checkbox1"]').attr("checked", false);

            }
        }
     function motichatting(tableID, isCheck) {
         $('#wait').show();
         try {
             debugger;
             var table = document.getElementById(tableID);
             var rowCount = table.rows.length;
             var moti_l = "";
             for (var i = 1; i < rowCount; i++) {
                 var spflt = table.rows[i];
                 if (isCheck == 1) {
                     var chkbox = spflt.cells[0].childNodes[0];
                     if (null != chkbox && true == chkbox.checked) {
                         var chal_be = chkbox.id.split("_");
                         var oohoo = "#hiddenchat_" + chal_be[1];
                         var love = $(oohoo)[0].value;
                         if (love.length > 0) {
                             if (moti_l == "")
                                 moti_l = love;
                             else {

                                 moti_l = moti_l + "," + love;
                             }
                         }
                     }
                 }
             }
             moti_l = LTrim(RTrim(moti_l));
             if (moti_l == "" || moti_l == "0") {
                 jAlert('Please Insert Student Email ID/Valid Email ID', 'Alert', function (r) {
                     $('#wait').hide();
                 });
             }
             else {
                 $.ajax({
                     type: "POST",
                     url: "studentpassword.aspx/SendMail",                    
                     data: "{StudentEmailID:'" + moti_l + "'}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;
                         if (msg.d == 143) {
                             jAlert('Email Send Successfully', 'Information Message', function (r) {
                                 $('#' + love).css({
                                     "background-color": "#D6E5F5"
                                 });
                                 $('#wait').hide();
                             });
                         }
                         else if (msg.d == -1) {
                             jAlert('Something is missing', 'Alert', function (r) {
                                 $('#wait').hide();
                             });
                         }
                         else {
                             jAlert('Sorry Techincal Issue Please contact administrator', 'Alert', function (r) {
                                 $('#wait').hide();
                             });
                         }
                     },
                     error: function () {
                         jAlert('Loading Error', 'Error Message', function (r) {
                             $('#wait').hide();
                         });
                     }
                 });
             }

         } catch (e) {
             $('#wait').hide();
             alert(e);
         }
     }
 </script>
      <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator >> Student Password Details</span>
      <%--    <div class="header" style="padding-left: 35%; background-color: #060613; height: 30px;
        color: #E8FAFA;">
        </div>--%>
    <div class="form">
        <table class="data-table" style="width: 100%" id="table1">
           <tr>
                <td align="right" class="Label" style="width: 35%;">
                    Section
                </td>
                <td colspan="1" style="width: 15%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
           <%-- </tr>
            <tr>--%>
                <td align="right" class="Label" style="width: 15%;">
                    Standard
                </td>
                <td colspan="1" style="width: 35%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 35%;">
                    Division
                </td>
                <td colspan="1" style="width: 15%;">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
          <%--  </tr>
            <tr>--%>
                <td align="right" class="Label" style="width: 15%;">
                    Student Code
                </td>
                <td colspan="1" >
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" class="inputText" style="width: 140px" />
                </td>
                <td id="txtname" align="left" colspan="2" style="height: 31px; display:none;">
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdetails()" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input type="button" value="Clear" class="button btn-danger" id="btnclear" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="table2" class="table-bordered table-condensed" style="width:100%; display:none">
        <tr>
               <td style="width: 5%;" align="center">
                        <input id="chkselectall" type="checkbox" onclick="myFunction1()" />
                    </td>
        <td style="width: 5px;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>Standard/ Division</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>User ID</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>Password</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>Mobile No</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>Email ID</b>
                </td>
        </tr>
        
        </table>
        </div>
         <br />
        <br />
         <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%;
        z-index: 9;">
        <table style="width: 100%;">
            <tr>               
                <td class="Label" align="center" style="width: 50%;">                 
                     <input class="button btn btn-success glow-on-hover" style="display: none;" id="btnmoti"  value="SEND E-MAIL" type="button"
                        onclick="motichatting('table2', 1);" />  
                </td>
            </tr>             
        </table>
    </div>

           <div align="center" id="wait" style="display: none;">
         <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>

