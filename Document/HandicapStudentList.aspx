<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HandicapStudentList.aspx.cs" Inherits="Document_HandicapStudentList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
       .fancybox-custom .fancybox-skin
       {
          -box-shadow: 0 0 50px #222;
       }
    </style>
     <script language="javascript" type="text/javascript">
         $(document).ready(function () {
          $('#wait').show();
             $("#ddlbatch").focus();
             fngetbatchcode("3");

             $('#ddlbatch').click(function () {
                 
                 fngetStd($("#ddlbatch")[0].val());
             });

             $('#ddlbatch').bind('change', function () {
                 deleteRow('autocompleteTable');
                 if ($(this).val() != "0") {
                     fngetStandard($('#ddlbatch option:selected').text());
                 }
             });
             $('#ddlclass').bind("change", function () {
                 if ($(this).val() != "0") {
                     fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                 }
             });



             $('#ddlhandicap').bind("change", function () {
                 if ($(this).val() != "0") {
                     fngetDivison($('#ddlhandicap option:selected').text(), $('#ddlbatch option:selected')[0].text);
                 }
             });
             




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





         function fngetdataforEntry() {
             $('#wait').show();
             $('#autocompleteTable').show();
             deleteRow('autocompleteTable');
             if ($('#ddlbatch option:selected').val() == "0") {
                 jAlert('Please select Section', 'Information Message', function (r) {
                     $('#ddlbatch').focus();
                     document.body.style.cursor = "default";
                 });
                 return;
             }
             document.body.style.cursor = "wait";
             $('#btnsubmit').attr('disabled', 'disabled');
             $.ajax
            ({
                type: "POST",
                url: "HandicapStudentList.aspx/GetStudentDetailsBatchwise",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Gender:" + $('input[name="Chkfm"]:checked').val() + ",code: '" + $('input[name=Chknewupdate]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                $('#btndisplay').attr('disabled', null);
                                $('#btndownload').focus()
                                document.body.style.cursor = "default";
                           
                            $('#wait').hide();
                            }
                            else {
                                jAlert('Record is not there..', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    document.body.style.cursor = "default";
                                });
                                 $('#wait').hide();
                            }
                        }
                    }
                },
                error: function (msg) {

                    alert(msg);
                    document.body.style.cursor = "default";
                    $('#btnsubmit').attr('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#ddlbatch').focus();
                }
                 $('#wait').hide();
            });
        }


        function OnChkfmClick(control) 
        {

        }

            function OnRadioClick(ratio) {
            $('#ddlbibatch').focus();
            $('#btnaddmole').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $('#ddlclass').val("0");
             var Access = '<%= Session["Access"] %>';
             if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                 $('#btnsubmit').attr('disabled', null);
             fngetbatchcode("3");
             $('#btnview').attr('disabled', 'disabled');
             if (ratio.value == 1) {
                 $('#ddlbatch').focus();
                 $('#btnaddmobile').css('display', 'none');
                 $('#btnaddemail').css('display', 'none');
                 $('#ddlclass').val("0");
                 $('#ddldivision').val("0");

                 $('#ddlhandicap').val("0");

                 deleteRow('autocompleteTable');
             }
             else if (ratio.value == 2) {
                 $('#ddlbatch').focus();
                 $('#btnaddmobile').css('display', 'none');
                 $('#btnaddemail').css('display', 'none');
                 $('#ddlclass').val("0");
                 $('#ddldivision').val("0");

                 $('ddlhandicap').val("0");


                 deleteRow('autocompleteTable');
                 $('#rbtall').attr('checked', true)
                 $('#rbtf').attr('disabled', true)
                 $('#rbtm').attr('disabled', true)
             }
         }

         function addTableRow(jQtable, msg) {
             debugger;
             $('#btnaddmobile').css('display', 'inline');
             $('#btnaddemail').css('display', 'inline');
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
                                 tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                 tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                 tds += "</td>";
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
                                 tds += "<td style='width:20%;'align='left' >";
                                 tds += msg.d[z].Name;
                                 tds += "</td>";
                                 break;
                             case 3:
                                 tds += "<td style='width:20%;'align='left' >";
                                 tds += msg.d[z].Gender;
                                 tds += "</td>";
                                 break;
                             case 4:
                                 tds += "<td style='width:5%;'align='left' >";
                                 tds += msg.d[z].strClass;
                                 tds += "</td>";
                                 break;
                             case 5:
                                 tds += "<td style='width:5%;' >";
                                 debugger;
                                 tds += msg.d[z].Author;
                                 tds += "</td>";
                                 break;

                             /*case 5:
                             tds += "<td style='width:5%;' >";
                             tds += msg.d[z].BirthPlace;
                             tds += "</td>";
                             break;

                             case 6:
                             tds += "<td style='width:5%;' >";
                             tds += msg.d[z].Handicaped;
                             tds += "</td>";
                             break;
                             */ 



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

         function fnListOfStuntde(){
        debugger;
            $.ajax({
                type: "POST",
                url: "HandicapStudentList.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() 
                {
                    window.open('../Reports/ReportViewer.aspx?FileName=GRRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function()
                {
                    $('#btndisplay').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }


        function ClearForm() {
            $('#chkselectall').prop('checked', false);
            $('#btndisplay').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
            fngetbatchcode("3");
            $('#hiddenBatchId')[0].value = "";
            $('#btnsubmit').attr('disabled', null);
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            $('#txtbatchfor')[0].innerHTML = "";
            $('#ddlbatch').focus();
        }
        

</script>

     <input type="hidden" id="hidden1" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      Documents >> Handicap StudentList</span>
    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    
    <div class="header" style="background-color: #060613; color: FloralWhite; font-family:Book Antiqua">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
    </div> 

 
<div class="form">
    <table class="data-table" style="width: 100%; font-family:Book Antiqua" id="table2">
         <tr>
           <td class="Label" align="right" style="width: 40%;">&nbsp;&nbsp;Section</td>
           <td style="width: 184px">
              <select id="ddlbatch" style="width: 150px;">
              <option value="0">Select Section</option>
              </select>
           </td>
           <td class="Label" id="txtbatchfor" align="left" colspan="2">
           </td>
         </tr>

          <tr>
           <td class="Label" align="right">Standard&nbsp;&nbsp; </td>
           <td class="Label" align="left">

             <select id="ddlclass" style="width: 150px;" onclick="return ddlclass_onclick()">
              <option value="0">Select</option>
              </select>
           </td>
         </tr>

          <tr>
           <td class="Label" align="right">Division&nbsp;&nbsp;
           </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddldivision" style="width: 150px;">
                        <option>Select</option>
                    </select>
                </td>
            </tr>

            <tr>
                <td class="Label" align="right">
                    Gender&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                  <input type="radio" value="3" id="rbtall" checked="checked" class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;All
                    <input type="radio" value="1" id="rbtf"  class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Female
                    <input type="radio" value="2" id="rbtm" class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Male
                  
                </td>
            </tr>

            <tr>
                <td align="center" colspan="6">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforEntry();" />
                    <input class="button" id="btndisplay" value="Display" type="button"style="background-color:orange" disabled="disabled"
                        onclick="fnListOfStuntde();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" align="center" class="data-table" style="width: 90%; font-family:Book Antiqua;
            display: none;">
           <tr align="center">
              <td style="width: 10%;">
                    <input id="chkselectall" type="checkbox" />
                </td>
    
              <td style="width: 7%;color:#2A11CB ; font-weight: bold;" align="left"><b>Sr No</b></td>
              <td style="width: 10%;color:#2A11CB ; font-weight: bold;" align="left"><b>StudentCode</b></td>
              <td style="width: 20%;color:#2A11CB ; font-weight: bold;" align="left"><b>Student Name</b></td>
              <td style="width: 20%;color:#2A11CB ; font-weight: bold;" align="left"><b>Gender</b></td>
              <td style="width: 10%;color:#2A11CB ; font-weight: bold;" align="left"><b>Standard/Div</b></td>
              <td style="width: 15%;color:#2A11CB ; font-weight: bold;" align="left"><b>Handicap Type</b></td>
           
           </tr>
        </table>
    </div>

     <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>



</asp:Content>

