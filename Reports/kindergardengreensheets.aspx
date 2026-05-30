<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="kindergardengreensheets.aspx.cs" Inherits="Reports_kindergardengreensheets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    </style>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            GetMenusDetails();
            fngetbatchcodes("0");
       //     $('#ddlbatch').prop('disabled', 'disabled');
            $('#ddlclass').bind("change", function () {
                GetSubject();

                $('#ddlsubjectCode').focus();
            });
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
            $('#ddlsemester').focus();
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

            $('#txtsubjectCode').bind('keyup', function (e) {
                if (LTrim(RTrim($('#txtsubjectCode')[0].value)) != "" && $('#txtsubjectCode')[0].value.length > 0) {
                    fngetSubjectCode($('#txtsubjectCode'));
                }

            });
        });

        function fnGreesheet() {
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $.ajax
            ({
                type: "POST",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',standard:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',subjectcode:'" + $('#ddlsubjectCode option:selected').val() + "'}",
                url: "kindergardengreensheets.aspx/Getgreetsheetdetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                addTableRow('#autocompleteTable', msg);
                            }
                            else {
                                jAlert('Record not Found', 'Information Message', function (r) {
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                }); return;
                            }
                        }
                        else {
                            jAlert('Green sheet not ready.', 'Information Message', function (r) {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('No pending order.', 'Information Message', function (r) {
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while greensheet.', 'Error generation', 'Error Message', function (r) {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                    });
                    return;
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
        function addTableRow(jQtable, msg) {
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
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:8%;'align='left' >";
                                if (z == 0)
                                    tds += msg.d[z].StudentCode;
                                else
                                    if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode)
                                        tds += msg.d[z].StudentCode;
                                    else
                                        tds += "-";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z == 0)
                                    tds += msg.d[z].Name;
                                else
                                    if (msg.d[z].Name != msg.d[z - 1].Name)
                                        tds += msg.d[z].Name;
                                    else
                                        tds += "-";
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:3%;' >";
                                tds += msg.d[z].Semster;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].UNM;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].BHR;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].SBM;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ATD;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PRACT;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].WRT;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].grades;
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
        function ShowmodaldialogueBox() {
            if ($('#ddlbatch option:selected').val() == "0") {
                jA
                lert('Please select batch', 'Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            $.ajax
          ({
              type: "POST",
              url: "kindergardengreensheets.aspx/ViewFile",
              data: "{BatchId:'" + $('#ddlbatch option:selected').val() + "',standard:'" + $('#ddlclass option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',subjectcode:'" + $('#ddlsubjectCode')[0].value + "'}",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function () {
                  $('#btndownload').attr('disabled', null);
                  window.open('ReportViewer.aspx?FileName=KinderGardenGreensheet.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
              },
              error: function () {
                  $('#btndownload').attr('disabled', 'disabled');
                  $('#btnview').attr('disabled', 'disabled');
              }
          });
        }
        function fnDownload() {
            var subject = $('#ddlsubjectCode').Text;
            //  window.location = 'Downloadfile.aspx?Heading=GREENSHEET&Name=SecondaryGreenSheet_anj&semester=' + $('#ddlsemester option:selected').val() + '&BatchId=' + $('#txtbatchno')[0].value + '&standard=' + $('#ddlclass option:selected').val() + '&division=' + $('#txtdivision')[0].value + '&subjectcode=' + $('#txtsubjectCode')[0].value + '';
            window.location = 'Downloadfile.aspx?Heading=GREENSHEET&Name=Downloadkindergardengreensheets&semester=' + $('#ddlsemester option:selected').val() + '&subject=' + document.getElementById("txtsubjectCode").value + '&BatchId=' + $('#ddlbatch option:selected').val() + '&standard=' + $('#ddlclass option:selected').val() + '&division=' + $('#ddldivision option:selected').text() + '';
        }
        function ClearForm() {
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            fngetbatchcodes("0");
            $('#ddlsemester').get(0).options[0] = new Option("Select", "0");
            deleteRow('autocompleteTable');
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#hiddenbatchid')[0].value = "";
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#hiddenSubjectCode')[0].value = "";
            $('#ddlsubjectCode').val("0");
            $('#ddlsemester').focus();
            $('#ddldivision').val("0");
        }
        function GetSubject() {
            $.ajax
		({
		    type: "POST",
		    url: "Greensheetsjunior.aspx/GetSubjectType",
		    data: "{Semester:" + $('#ddlsemester option:selected').val() + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddlsubjectCode').get(0).options.length = 0
		            $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
		            });
		        }
		        else {
		            jAlert('Record not found', 'Error Message', function (r) {
		                $('#ddlsubjectCode').focus();
		            });
		            return;
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error S' + msg.d, 'Error Message', function (r) {
		            $('#ddlsubjectCode').focus();
		        });
		        return;
		    }
		});
        }
//        function fngetSubjectCode() {
//            $.ajax
//            ({
//                type: "POST",
//                url: "../MasterPage/Default.aspx/GetSubjectCodewithbatchidsemester",
//                data: "{batch:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    $('#txtsubjectCode').autocomplete({ source: msg.d,
//                        select: function (event, ui) {
//                            var loc_array = ui.item.value.split('|');
//                            $('#txtsubjectCode')[0].value = LTrim(RTrim(loc_array[1]));
//                            $('#hiddenSubjectCode')[0].value = LTrim(RTrim(loc_array[0]));
//                            return false;
//                        }
//                    });
//                },
//                error: function (msg) {
//                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//                        control.focus();
//                    });
//                    return;
//                }
//            });
//        }
        function GetMenusDetails() {
            debugger;
            var arr = [];
            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                data: '{Type: "' + 65 + '"}',
                success: function (msg) {
                    debugger
                    if (msg.d.length > 0) {
                        var id = "", pre = 0, pri = 0, sec = 0;
                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                            if (parseInt(ad) == "65")
                                pre = 1;
                            if (parseInt(ad) == "66")
                                pri = 1;
                            if (parseInt(ad) == "67") 
                                sec = 1;
                            if (parseInt(ad) == "68")
                                kin = 1;
                        }
                        if (parseInt(msg.d.length) > "1" && parseInt(pre) == "1") {
                            for (var k = 65; k < 68; k++) {
                                var b = true;
                                for (var p = 0; p < arr.length; p++) {
                                    if (k == arr[p]) {
                                        b = false;
                                        var id = "#g" + k;
                                        $(id).show();
                                    }
                                }
                                if (b) {
                                    var id = "#g" + k;
                                    $(id).hide();
                                }
                            }
                        }
                        var data = document.location.pathname.match(/[^\/]+$/)[0];

                        if (data == "GreenSheetPreprimary.aspx" && parseInt(pre) == "1")
                            return false;
                        else if (data == "Greensheetsjunior.aspx" && parseInt(pri) == "1")
                            return false;
                        else if (data == "Greensheets.aspx" && parseInt(sec) == "1")
                            return false;
                        else if (data == "kindergardengreensheets.aspx" && parseInt(kin) == "1")
                            return false;

                        if (parseInt(pre) == "1")
                            window.parent.location = "../Reports/GreenSheetPreprimary.aspx";
                        else if (parseInt(pre) != "1" && parseInt(pri) == "1")
                            window.parent.location = "../Reports/Greensheetsjunior.aspx";
                        else if (parseInt(pre) != "1" && parseInt(sec) == "1")
                            window.parent.location = "../Reports/Greensheets.aspx";
                                          else if (parseInt(kin) == "1")
                                              window.parent.location = "../Reports/kindergardengreensheets.aspx";
                    }
                    else {
                        for (var k = 65; k <= 68; k++) {
                            var id = "#g" + k;
                            $(id).show();
                        }
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Error Message', function (r) {
                    });
                }
            });
        }
    </script>

    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Kinder-Garden GreenSheet </span>
    <div class="header" style="background-color: #060613; color: FloralWhite; padding-left:30%;">
        <table style="font-size: 16px;">
            <tr>
              <td id="g68" style="display: none;">
                    <a  href="kindergardengreensheets.aspx">
                        <input type="radio" value="4" id="Radio1" checked="checked" class="inputRadio"
                            name="menu" onclick="window.open('kindergardengreensheets.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
                </td>
                <td id="g65" style="display: none;">
                    <a  href="GreenSheetPreprimary.aspx">
                        <input type="radio" value="1" id="rbtpreprimary"class="inputRadio"
                            name="menu" onclick="window.open('GreenSheetPreprimary.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="g66" style="display: none;">
                    <a  href="Greensheetsjunior.aspx">
                        <input type="radio" value="2" id="rbtprimary" class="inputRadio" name="menu" onclick="window.open('Greensheetsjunior.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="g67" style="display: none;">
                    <a  href="Greensheets.aspx">
                        <input type="radio" value="3" id="rbtsecon" class="inputRadio" name="menu" onclick="window.open('Greensheets.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 25%">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select  id="ddlsemester" style="width: 150px;"  class="form-control input-sm">
                       <option value="0">Select</option>
                        <option value="1">IST TERM</option>
                        <option value="2">2ND TERM</option>
                        <%--<option value="3">Both</option>--%>
                       <%-- <option value="3">First Unit Test</option>
                        <option value="4">Second Unit Test</option>--%>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 25%; height: 33px;">
                 Section&nbsp;&nbsp;
                </td>
                <td style="width: 10%; height: 33px;">
                    <select id="ddlbatch" style="width: 150px;"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 20%; height: 33px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 25%">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 150px;"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="height: 30px; width: 25%">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="height: 30px" colspan="2">
                    <select id="ddldivision" style="width: 150px;"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" style="width: 25%;" align="right">
                    Subject &nbsp;&nbsp;
                </td>
                <td class="style2" align="left"  colspan="2">
                    <%--<input id="txtsubjectCode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 133px" />--%>
                        <select id="ddlsubjectCode" style="width: 150px;" class="form-control input-sm">
                         <option value="0">Select</option>
                          </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnDownload();" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td align="center" style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 5%;">
                    Student Code
                </td>
                <td style="width: 30%;">
                    Name
                </td>
                <td style="width: 5%;">
                    Subject
                </td>
                <td style="width: 2%;">
                    Semester
                </td>
                <td style="width: 5%;">
                    UNM
                </td>
                <td style="width: 5%;">
                    BHR
                </td>
                <td align="center" style="width: 5%;">
                    SBM
                </td>
                <td align="center" style="width: 5%;">
                    ATD
                </td>
                <td align="center" style="width: 5%;">
                    PRAC
                </td>
                <td align="center" style="width: 5%;">
                    WRT
                </td>
                <td align="center" style="width: 5%;">
                    ORAL
                </td>
                <td>
                    Total
                </td>
                <td>
                    Grade
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

