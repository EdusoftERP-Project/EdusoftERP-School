<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="monthlyattendacerepot.aspx.cs" Inherits="Reports_monthlyattendacerepot" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"  media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>



    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#wait').hide();
            debugger;
            $('#searchnew').hide();
             fngetbatchcode("1");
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


            $('#checkboxid1').bind('change', function (e) {

                var a;

                var cnt = $('input[class="checkbox"]:checked').length;
                if ($("#checkboxid1").is(':checked')) {
                    $('input[class="checkbox"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox"]').attr("checked", false);
                }
            });


        });



//        $("#checkboxid1").changed(function () {
//            $("input:checkbox").prop('checked', $(this).prop("checked"));
//        });







        function fngetdata() {
            $('#wait').show();
            debugger;
            var strcheck = "";
            $('#tablecheckbox input:checkbox').each(function (index) {
                var checkbox = $(this)[0];
                if (checkbox.checked) {
                    $('#' + checkbox.value).show();
                    if (strcheck == "")
                        strcheck = checkbox.value;
                    else
                        strcheck += "," + checkbox.value;
                } else
                    $('#' + checkbox.value).hide();
            });

                $.ajax({
                type: "POST",
                url: "monthlyattendacerepot.aspx/getaatendanceinfo",
                data: "{batch:'" + $('#ddlbatch option:selected').text() + "',stander:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudent')[0].value + "',checkbox:'" + strcheck + "'}", //,selectmonth:'" + ('#checkbox option:checked')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        $('#searchnew').show();
                        AddTableRow('#searchnew', msg, strcheck);
                        $('#wait').hide();
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record is not there.', 'Information Message', function (r) {
                          
                        });
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                }
            });
        }



        function AddTableRow(jQtable, msg, strcheck) {
            debugger

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var array = strcheck.split(",");


            for (var k = 0; k < 15; k++) {
                var b = true;
                for (var p = 0; p < array.length; p++) {
                    if (k == array[p]) {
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
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Applicant;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Subject;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:6%;'align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Jun; //Jun
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].July; //July
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Aug; //Aug
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Sep; //Sep
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Oct; //Oct
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Nov; //Nov
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Dec; //Dec
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Jan; //Jan
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Feb; //Feb
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].March; //Mar
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].April; //Apr
                                tds += "</td>";
                                break;
                                case 16:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].May; //may
                                tds += "</td>";
                                break;
                            case 17: //Total1
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Total1; 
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

            $('#wait').show();
            debugger;
//           
        $.ajax({
            type: "POST",
            url: "monthlyattendacerepot.aspx/ViewFile",
            data: "{}",
          contentType:"application/json;charset=utf-8",        
          dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=monthlyattendacerepot.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                   // window.showModalDialog('../reports/ReportViewer.aspx?FileName=monthlyattendacerepot.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
        },
           error: function (e) {
               alert(e);
               $('#wait').hide();
                    $('#btndownload').attr('disabled', 'disabled');//   


                    
                }
            });
        }


        function ShowmodaldialogueBoxMod() {
            window.location = "../Reports/attendncecrystal.aspx";

        }





        function fndownload() {
            debugger;
            $('#wait').show();
            window.location = 'monthlyattendacerepot.aspx?Heading=Student List Register&Name=Student List For ALL Batches';
            $('#wait').hide();
        }                




      </script>


    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a><a id="myfancymail" style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Examination >> Monthly Attendance Report </span>--%>
           <div class="header" style=" color:White;padding-left:0px;"><center>
     <%--   <input type="radio" value="1" id="rbtnew"  class="inputRadio" onclick="window.open('AttendanceRegister.aspx','_self');"
            name="Chknewupdate" />&nbsp;&nbsp;Daily Attendence&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp; Monthly Attendence--%>
                   <input style="display: none;" type="radio" value="1" id="rbtnew"  class="inputRadio"   onclick="window.open('AttendanceRegister.aspx','_self');"
            name="Chknewupdate" /><%--&nbsp;&nbsp;Daily Attendence&nbsp;&nbsp;--%><input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked"  name="Chknewupdate"  onclick="window.open('monthlyattendacerepot.aspx','_self');" />&nbsp;&nbsp; Monthly Attendence
                &nbsp;&nbsp;<input style="display: none;" type="radio" value="3"
                id="Radio1" class="inputRadio"  name="Chknewupdate"  onclick="window.open('RFIDAttendenceRegister.aspx','_self');" /><%--RFID Daily Attendence--%>
        </center></div>
     <div class="form">
        <table width="100%" id="table1" class="data-table">
        
       <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Section&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <select id="ddlbatch" style="width: 135px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 13%;">
                    Standard&nbsp;
                </td>
                <td colspan="3">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
          <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Division&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 13%;">
                    Student Cod&nbsp;
                </td>
                <td colspan="3">
                    
                        <input id="txtstudent" onfocus="DoFocus(this);" style="width: 135px;" onblur="DoBlur(this);" class="form-control input-sm"
                         value="YYY" />
                    
                </td>
            </tr>
          </table>

           <table class="data-table" style="width: 100%;" id="tablecheckbox" >
            <tr>
            
             <td align="left" style="height: 17px;color:#2A11CB ;"> MONTHS(ALL)&nbsp;
                    <input  type="checkbox" id="checkboxid1" value=""/>
                </td>   
           
           <td align="left" style="height: 17px;color:#2A11CB ;"> Jun&nbsp;
                    <input  type="checkbox" name="vehicle" id="checkboxid2" class="checkbox" value="6"    />
                </td>  
        
        
           <td align="left" style="height: 17px;color:#2A11CB ;"> July&nbsp;
                    <input  type="checkbox" name="vehicle" id="myCheckboxes3" class="checkbox" value="7" />
                </td>  
        
           <td align="left" style="height: 17px;color:#2A11CB ;"> Aug&nbsp;
                    <input type="checkbox" name="vehicle" id="myCheckboxes4" class="checkbox" value="8" />
                </td>  
        
           <td align="left" style="height: 17px;color:#2A11CB ;"> Sep&nbsp;
                    <input  type="checkbox" name="vehicle" id="myCheckboxes5" class="checkbox" value="9" />
                </td>  
           <td align="left" style="height: 17px;color:#2A11CB ;"> Oct&nbsp;
                    <input  type="checkbox" name="vehicle" id="myCheckboxes6" class="checkbox" value="10"/>
                </td>  
           <td align="left" style="height: 17px;color:#2A11CB ;"> Nov&nbsp;
                    <input  type="checkbox"id="7" name="vehicle" class="checkbox" value="11"/>
                </td>  
         <td align="left" style="height: 17px;color:#2A11CB ;"> Dec&nbsp;
                    <input  type="checkbox"id="myCheckboxes7" name="vehicle"  class="checkbox" value="12"/>
                </td> 
         <td align="left" style="height: 17px;color:#2A11CB ;"> Jan&nbsp;
                    <input  type="checkbox"  id="myCheckboxes8" name="vehicle" class="checkbox" value="1" />
                </td>  
         <td align="left" style="height: 17px;color:#2A11CB ;"> Feb&nbsp;
                    <input  type="checkbox"  id="myCheckboxes9" name="vehicle" class="checkbox" value="2"/>
                </td>  
         <td align="left" style="height: 17px;color:#2A11CB ;"> Mar&nbsp;
                    <input  type="checkbox"id="myCheckboxes10" name="vehicle" class="checkbox" value="3"/>
                </td>  
        
        
         <td align="left" style="height: 17px;color:#2A11CB ;"> Apr&nbsp;
                    <input type="checkbox"  id="myCheckboxes11" name="vehicle" class="checkbox" value="4" />
                </td>  
                 <td align="left" style="height: 17px;color:#2A11CB ;"> May&nbsp;
                    <input type="checkbox"  id="Checkbox1" name="vehicle" class="checkbox" value="5" />
                </td>  
             </tr>
          




               <tr>
                <td colspan="13" align="center">
                    &nbsp;<input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                   <input class="button" id="btnview" value="Display" type="button" 
                        onclick="ShowmodaldialogueBox();" />
                     <input class="button" id="btndownload" value="Excel" type="button" onclick="fndownload();"/>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                     <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'"/>
                </td>
            </tr>

        </table>
        
     <table id="searchnew" class="data-table" style="width: 100%;">
            <tr>
            <td align='center' style="color:#2A11CB ;">
                    Sr.No
                </td>
                 <td align='center' style="color:#2A11CB ;">
                    Standard
                </td>
                 <td align='center' style="color:#2A11CB ;">
                    Div
                </td>
                 <td align='center' style="color:#2A11CB ;">
                   Roll  
                   </td>
                    <td align='center' style="color:#2A11CB ;">
                    Name
                </td>
               
               <td align='center' style="color:#2A11CB ;">
                   Jun
                </td>
                 <td align='center'style="color:#2A11CB ;">
                    Jul
                </td>
                 <td align='center' style="color:#2A11CB ;">
                    Aug
                </td>
                 <td align='center' style="color:#2A11CB ;">
                   Sep
                </td>
                 <td align='center'style="color:#2A11CB ;">
                    Oct
                </td>
                 <td align='center' style="color:#2A11CB ;">
                    Nov
                </td>
                 <td align='center' style="color:#2A11CB ;" >
                    Dec
                </td>
                 <td align='center'style="color:#2A11CB ;" >
                    Jan
                </td>
                 <td align='center' style="color:#2A11CB ;">
                    Feb
                </td>
                 <td align='center' style="color:#2A11CB ;">
                    Mar
                </td>
                 <td style="color:#2A11CB ;" align='center'>
                    Apr
                </td>
                 <td align='center' style="color:#2A11CB ;">
                    May
                </td>
                 <td align='center' style="color:#2A11CB ;">
                    Total
                </td>
 </tr>
 </table>
 </div>

    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

