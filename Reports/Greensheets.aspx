<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Greensheets.aspx.cs" Inherits="Reports_Greensheetsjunior"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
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
        .style1
        {
            font-size: small;
            color: #000000;
            font-weight: 500;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            width: 25%;
            height: 32px;
        }
        .style2
        {
            font-size: small;
            color: #000000;
            font-weight: 500;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            height: 32px;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            GetMenuSubmDetails("65");
            var array;
            fngetbatchcodes("3");
            $('#ddlbatch').prop('disabled', 'disabled');
            //            array = new Array("A", "B", "C", "D");
            //            autocomplete($('#txtdivision'), array);
            $('#ddlsemester').focus();
            $('#ddlclass').bind("change", function () {
                $('#txtsubjectCode').focus();
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    GetSubject();
                }
            });
            $('#txtsubjectCode').bind('keyup', function (e) {
                if (LTrim(RTrim($('#txtsubjectCode')[0].value)) != "" && $('#txtsubjectCode')[0].value.length > 0) {
                    fngetSubjectCode($('#txtsubjectCode'));
                }

            });
            $('#ddlbatch').focus();
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
        });
        function fnGreesheet() {
            debugger;
            $('#wait').show();
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Message', function(r) {
                    $('#ddlbatch').focus()
                });
                return;
            }
            if ($('#ddlsubjectCode option:selected').val() == "0") {
                jAlert('Please select subject', 'Message', function (r) {
                    $('#ddlsubjectCode').focus();
                });
                return;
            }
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            debugger;
            $.ajax({
                type: "POST",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',standard:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',subjectcode:'" + $('#ddlsubjectCode option:selected').val() + "'}",
                url: "Greensheets.aspx/Getgreetsheetdetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                addTableRow('#autocompleteTable', msg);
                                $('#wait').hide();
                            }
                            else {
                                jAlert('Record not found', 'Information Message', function(r) {
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                    $('#wait').hide();
                                }); return;
                            }
                        }
                        else {
                            jAlert('Record not found', 'Information Message', function(r) {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function(r) {
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                        }); return;
                    }
                },
                error: function(msg) {
                    jAlert('Error while greensheet', 'Error generation', 'Error Message', function(r) {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#wait').hide();
                    });
                    return;
                }
            });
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
        function addTableRow(jQtable, msg) {
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Message', function (r) {
                    $('#ddlbatch').focus()
                });
                return;
            }
            if ($('#ddlsubjectCode option:selected').val() == "0") {
                jAlert('Please select subject', 'Message', function (r) {
                    $('#ddlsubjectCode').focus()
                });
                return;
            }
            deleteRow('autocompleteTable');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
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
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' >";
                                if (msg.d[z].Semster == "1")
                                    tds += "First Semester";
                                else if (msg.d[z].Semster == "2")
                                    tds += "Second Semester";
                                else if (msg.d[z].Semster == "3")
                                    tds += "First Unit Test";
                                else if (msg.d[z].Semster == "4")
                                    tds += "Second Unit Test";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PRO;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].TOB;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].HCW;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OTH;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='center' >";
                                var total_a = 0;
                                total_a = (parseInt(msg.d[z].DDO) + parseInt(msg.d[z].OW) +
                                            parseInt(msg.d[z].PE) + parseInt(msg.d[z].AC) +
                                            parseInt(msg.d[z].PRO) + parseInt(msg.d[z].TOB) +
                                            parseInt(msg.d[z].HCW) + parseInt(msg.d[z].OTH));
                                tds += total_a;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].THE;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PRACT;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='center' >";
                                var total_b = 0;
                                total_b = (parseInt(msg.d[z].THE) + parseInt(msg.d[z].ORAL) + parseInt(msg.d[z].PRACT));
                                tds += total_b;
                                tds += "</td>";
                                break;
                            case 18:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 19:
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

        function ShowmodaldialogueBox() 
        {
            if ($('#ddlbatch option:selected').val() == "0") {
                jA
                lert('Please enter batch code', 'Message', function(r) {
                    $('#ddlbatch').focus()
                });
                return;
            }
            $.ajax
          ({
              type: "POST",
              url: "Greensheets.aspx/ViewFile",
              data: "{BatchId:'" + $('#ddlbatch option:selected').val() + "',standard:'" + $('#ddlclass option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',subjectcode:'" + $('#ddlsubjectCode option:selected').val() + "'}",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function() {
                  $('#btndownload').attr('disabled', null);
                  window.open('ReportViewer.aspx?FileName=SecondaryGreensheet.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
              },
              error: function() {
                  $('#btndownload').attr('disabled', 'disabled');
                  $('#btnview').attr('disabled', 'disabled');
              }
          });
        }
        function ClearForm() {
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#ddlsemester').get(0).options[0] = new Option("Select", "0");
            deleteRow('autocompleteTable');
           
            $('#ddldivision').val("0");
            $('#ddlclass').val("0");
            $('#txtsubjectCode')[0].value = "";
            fngetbatchcodes("3");
            //            $('#table1') = "";   
            //fngetBatchCode($('#txtbatchno'));          
        }
        function fngetSubjectCode(control) {

            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetSubjectCodewithbatchidsemester",
                data: "{batch:'" + $('#ddlbatch option:selected').val() + "',semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtsubjectCode').autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtsubjectCode')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#hiddenSubjectCode')[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function fnDownload() {
            debugger;
            var subject = $('#txtsubjectCode').Text;
            window.location = 'Greensheets.aspx?Heading=GREENSHEET&Name=DownloadSecondaryGreensheets&semester=' + $('#ddlsemester option:selected').val() + '&BatchId=' + $('#ddlbatch option:selected').val() + '&standard=' + $('#ddlclass option:selected').val() + '&division=' + $('#ddldivision option:selected').text() + '&subjectcode=' + $('#ddlsubjectCode option:selected').text() + '';
          //  window.location = 'Greensheets.aspx?Heading=GREENSHEET&Name=DownloadSecondaryGreensheets'; // For ALL Batches
                  
        }
    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> GreenSheet - Subject Wise For Teacher Secondary </span>
    <div class="header" style="background-color:LIGHTSEAGREEN;color:FloralWhite;padding-left:0px">
    <center>
    <table style="font-size: 16px;">
        <tr>
           <%--  <td id="g68" style="display: none;">
                    <a  href="kindergardengreensheets.aspx">
                        <input type="radio" value="4" id="Radio1"  class="inputRadio"
                            name="menu" onclick="window.open('kindergardengreensheets.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
                </td>
            <td id="g65" style="display:none;">
                <a  href="GreenSheetPreprimary.aspx" > <input type="radio" value="1" id="rbtpreprimary"  class="inputRadio"
                name="menu" onclick="window.open('GreenSheetPreprimary.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>--%>
            <td id="g65" style="display:none;">
                <a  href="GreenSheetPreprimary.aspx" > <input type="radio" value="1" id="rbtpreprimary"  class="inputRadio"
                name="menu" onclick="window.open('GreenSheetPreprimary.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
             <td id="g66" style="display:none;">
                <a  href="Greensheetsjunior.aspx"><input type="radio" value="2" id="rbtprimary" class="inputRadio" 
               name="menu" onclick="window.open('Greensheetsjunior.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
           </td>
           <td id="g67" style="display:none;">
                <a  href="Greensheets.aspx"> <input type="radio" value="3" id="rbtsecon" class="inputRadio" checked="checked"
                name="menu" onclick="window.open('Greensheets.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
           </td>
        </tr>
    </table>
    </center>
    </div>
    <div class="form">
        <%--<table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 25%">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select class="inputText" id="ddlsemester" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                        <option value="1">First Term</option>
                        <option value="2">Second Term</option>
                        <option value="3">First Unit Test</option>
                        <option value="4">Second Unit Test</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 25%;">
                    Batch Code&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 20%;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 25%">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;" colspan="2" >
                    <select id="ddlclass" style="width: 150px;"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td class="Label" align="right" style="width: 25%">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left"  colspan="2">
                    <select id="ddldivision" style="width: 150px;"  class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                </td>
            </tr>
            <tr>
                <td class="style1" align="right">
                    Subject &nbsp;&nbsp;
                </td>
                <td class="style2" align="left"  colspan="2">
                    <input id="txtsubjectCode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 133px"/>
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
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnDownload();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>--%>

        <table class="data-table" width="100%" id="table1">
        <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Date &nbsp;&nbsp;
                </td>
                <td style="width: 15%;" id="txtdate">
                  
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 15%; display:none;">
                </td>

                <td class="Label" align="right" style="width: 15%;">
                    Semester&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select class="inputText" id="ddlsemester" style="width: 150px;" class="form-control input-sm">
                       <%-- <option value="0">Select</option>--%>
                         <option value="3">First Unit</option>
                         <option value="1">First Term</option>                                              
                         <option value="4">Second Unit</option>
                         <option value="2">Second Term</option>
                    </select>
                </td>
            </tr>
             <tr style=" display: none;">
                <td class="Label" align="right" style="width: 25%;">
                    Batch Code&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="Td2" align="left" style="width: 20%;">
                </td>
            </tr>

                 <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                   <select id="ddlclass" style="width: 150px;"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

                <td class="Label" align="right" style="width: 15px;">
                   Divivsion&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select id="ddldivision" style="width: 150px;"  class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                </td>
            </tr>


                 <tr>
                <td class="Label" align="right">
                    Subject&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlsubjectCode" style="width: 150px;" class="form-control input-sm">
                       <option value="0">Select</option>
                       </select>
                </td>

                
            </tr>

            <tr>
                <td align="center" colspan="6">
               
                   <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <input class="button" id="btnview" value="DownLoad" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                 <%--   <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnDownload();" />--%>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        
        
        </table>



        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td align="center" style=" text-transform:uppercase; width: 5%;font-weight:bold; font-family: Book Antiqua; color: Blue;" class="Label">
                    Sr no
                </td>
                <td style=" text-transform:uppercase;width: 5%;font-weight:bold; font-family: Book Antiqua; color: Blue;" class="Label">
                    Code
                </td>
                <td style=" text-transform:uppercase;width: 30%;font-weight:bold; font-family: Book Antiqua; color: Blue;" class="Label">
                    Name
                </td>
                <td class="Label" style=" text-transform:uppercase;width: 20%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                    Subject
                </td>
                <td class="Label" id="tdsemester" style=" text-transform:uppercase;width: 5%;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                    Semester
                </td>
                <td class="Label" id="tdCheckBox1" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    DDO
                </td>
                <td class="Label" id="tdCheckBox2" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                   OW
                </td>
                <td class="Label" id="tdCheckBox3" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    ACT/PRO
                </td>
                <td class="Label" id="tdCheckBox4" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                  PRAC/EXP
                </td>
                <td class="Label" id="tdCheckBox5" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    OBT
                </td>
                <td class="Label" id="tdCheckBox6" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                   HCW
                </td>
                <td class="Label" id="tdCheckBox7" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    UT
                </td>
                <td class="Label" id="tdCheckBox8" style= "text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    EXAM
                </td>
                <td class="Label" id="tdCheckBox9" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    Total(A)
                </td>
                <td class="Label" id="tdCheckBox10" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    WRITTEN
                </td>
                <td class="Label" id="tdCheckBox11" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    ORAL
                </td>
                <td class="Label" id="td1" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    PRAC
                </td>
                <td class="Label" id="tdCheckBox12" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    Total(B)
                </td>
                <td class="Label" id="tdCheckBox13" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    Total(A+B)
                </td>
                <td class="Label" id="tdCheckBox14" style=" text-transform:uppercase;font-weight:bold; font-family: Book Antiqua; color: Blue;"
>
                    Grade
                </td>
            </tr>
        </table>
    </div>

    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
