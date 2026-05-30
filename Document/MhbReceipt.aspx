<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="MhbReceipt.aspx.cs" Inherits="Document_MhbReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script type="text/javascript" language="javascript">
     $(document).ready(function () {
         $('#wait').hide();
         $('#txtreceiptno').focus();
         $("#txtduedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

         $('#SelectRecipt')[0].value == "1";
         $('#txtnoofmonth')[0].value == "0";
         $('#txtreceiptno').bind('keydown', function (e) {
             debugger;
             //var key = (e.keyCode ? e.keyCode : e.charCode);
             var key = e.which;
             if (key == 13) {
                 e.preventDefault();
                 if ($('#txtreceiptno')[0].value == "") {
                     jAlert('Please enter receipt no', 'Information Message', function (r) {
                         $('#txtreceiptno').focus();
                     });
                     return;
                 }
                 else {
                     fnGetExistingReceiptDetails();
                 }
             }
         });
     });

     function ShowmodaldialogueBox() {
         $('#wait').show();
         debugger;
         var loc_array = $('#txtreceiptno')[0].value.split('|');
         $('#txtreceiptno')[0].value = loc_array[0];

         $.ajax({
             type: "POST",
             url: "MhbReceipt.aspx/ViewFile",
             data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',currentmonth:'" + $('#txtnoofmonth')[0].value + "',val:'" + $('#SelectRecipt')[0].value + "',radio: '" + $('input[name=name="Chknewupdate"]:checked').val() + "'}",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function () {
                 debugger;
                 if ($('#SelectRecipt')[0].value == 1) {

                     window.open('../Entry/ReceiptViewer.aspx?FileName=admissionreceipt1.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                     $('#wait').hide();
                 } else {
                     window.open('../Entry/ReceiptViewer.aspx?FileName=admissionreceipt1.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                     $('#wait').hide();
                  }
             },
             error: function () {
                 $('#wait').hide();
                 $('#btndownload').attr('disabled', 'disabled');
                 $('#btnview').attr('disabled', 'disabled');
            
             }
         });
     }   
        
        function fnGetExistingReceiptDetails() {
            debugger;
                         var loc_array = $('#txtreceiptno')[0].value.split('|');
            $('#txtreceiptno')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "MhbReceipt.aspx/GetExistingadmissionFormDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "',IsUpdation:" + $('input[name=name="Chknewupdate"]:checked').val() + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {

                        $('#hiddenBatchID')[0].value = msg.d[0].ID;
                        AssignvalueTextBoxesReceiptDetails(msg.d[0]);
                    }
                    else {
                        jAlert('Record is not there.', 'Information Message', function (r) {
                            $('#txtreceiptno').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#txtreceiptno').focus();
                    });
                    return;
                }
            });
        }
        function onBlurvalidation(obj) {

            if (obj.ID == "txtreceiptno") {
                jAlert('Please enter receipt no.', 'Information Message', function (r) {
                    $('#txtreceiptno').focus();
                });
                return
            }
        }

        function AssignvalueTextBoxesReceiptDetails(item) {
            debugger;
            $('#txtreceiptno')[0].value = item.ID;
            $('#txtapplicant')[0].value = item.tablename;
            //$('#txtdate')[0].innerHTML = item.CreatedDate;
            $('#txtbatchno')[0].value = item.BatchCode;
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option value='" + item.BatchFor + "'>" + (item.BatchFor) + "</option>");
           // $('#txtapplicant')[0].value = item.Applicant;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            $('#txtdivision')[0].value = item.Division;
            $('#txtformnumber')[0].value = item.FormNumber;

        }
        

    </script>
    
      <input type="hidden" id="hiddenDate" enableviewstate="true" />
       <input type="hidden" id="txtnoofmonth" enableviewstate="true" />
       <input type="hidden" id="SelectRecipt" enableviewstate="true" />
    <input type="hidden" id="hiddenAmount" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
    <div id="breadcrumb">
        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Documents >> Duplicate Admission Receipt  </span>
    <div class="header" style="background-color:#060613;color:FloralWhite; font-family:Book Antiqua; display:none;">
        <input type="radio" value="1" id="Radio3" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="rbtnew" />&nbsp;&nbsp;Receipt&nbsp;&nbsp;<%--<input type="radio" value="2" id="Radio4"
                class="inputRadio" onclick="OnRadioClick(this);" name="rbtnew" />&nbsp;&nbsp;UPDATION--%>

<%--  <input type="radio" value="2" id="Radio1"  class="inputRadio" onclick="window.location='../Reports/admissionreceiptaspx.aspx'"
            name="rbtnew" /> &nbsp;&nbsp;Blank Receipt&nbsp;&nbsp--%>
    </div>
    </div>
    
    <div>
        <table cellpadding="1" class="data-table"  width="100%" id="table1" style=" font-family:Book Antiqua">
            
           <%-- <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>--%>
                <%--<td class="Label" align="right" style="width: 194px">
                    Date&nbsp;&nbsp;
                </td>--%>
              <%--  <td class="Label" id="txtdate" style="height: 5px;">
                </td>
            </tr>--%>
            <tr>
                <td align="right" class="Label" style="width: 194px">
                    Receipt No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtreceiptno" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" value="000" />
                </td>
                 <td class="Label" colspan="3">
                    <span style="color:#4bb0d1; font-size:18px"><b>Put The Receipt No</b></span>&emsp;<span style="color:#FFA500; font-size:18px"><b>Then Press Enter Key</b></span>
                </td>
                
              
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 194px">
                    Applicant&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" disabled="disabled"  />
                </td>
                <td style="width: 250px">
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; " />
                </td>
                <td style="width: 234px">
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; " />
                </td>
                <td>
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; " />
                </td>
            </tr>
            <tr>
                <td style="width: 194px">
                </td>
                <td>
                </td>
                <td align="left" style="width: 250px">
                    SurName&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 234px">
                    Student Name&nbsp;&nbsp;
                </td>
                <td align="left" >
                    Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
            <td class="Label" align="right" style="width: 194px">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" disabled="disabled" />
                </td>
                 <td class="Label" align="right" style="width: 250px">
                    Division&nbsp;&nbsp;
                    </td>
                    <td colspan="4">
                    <input id="txtdivision" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" disabled="disabled"  />
                        </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 194px">
                    Standard&nbsp;
                    </td>
                    <td>
                        <select id="ddlclass"  style="width: 150px; " onchange="fngetClassDetails();" >
                            <option value="0"> Select</option>
                        </select>
                        </td>
                        <td  class="Label" align="right" style="width: 194px">
                    Addmission Form No&nbsp;&nbsp; 
                    <td colspan="4">
                    <input id="txtformnumber" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" maxlength="6" disabled="disabled" /></td>
               </td>
            </tr>
           <%-- <tr>
                
                 <%--<td class="Label" align="right" style="width: 194px">
                    Bus Form No&nbsp;&nbsp;
                </td>--%>
               <%--  <td>
                </td>--%>
               
                  <%--  <input id="txtbus" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" maxlength="6" disabled="disabled" />--%>
                <%--</td>
                <td  class="Label" align="right" style="width: 194px">
                    Addmission Form No&nbsp;&nbsp; 
                    <td>
                    <input id="Text2" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" maxlength="6" disabled="disabled" /></td>
                <td></td>
            </tr>--%>
          
                    
                
          
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <%--<td style="width: 194px">
                </td>--%>
                <td colspan="4" align="center">
                    &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<%--<asp:Button ID="Button1" class="button-button-success" runat="server" 
                        Text="Print" Height="30px"  Width="70px" onclick="Button1_Click" />--%>
                    <input class="button" id="btnview" value="Print"  type="button" onclick="ShowmodaldialogueBox();"style="width: 60px;"  />

                    <input class="btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />

                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000; font-family:Book Antiqua;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

