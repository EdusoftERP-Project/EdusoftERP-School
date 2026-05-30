<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BankDepositedPaidFeeRegister.aspx.cs" Inherits="Reports_BankDepositedPaidFeeRegister"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>
--%>

    <script type="text/javascript">
        $(document).ready(function() {
//            onclickMenu(32);
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate")[0].value = fngetDate();

            $("#txtstartdate").blur(function() {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
           
            $("#txtstartdate").focus();
        });
        
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                       // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }



        function ClearForm() {
            $('#txtstartdate')[0].value = fngetDate();          
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
            deleteRow('accountLink');
        }
        
        function ShowmodaldialogueBox() {
             $.ajax({
                type: "POST",
                url: "BankDepositedPaidFeeRegister.aspx/ViewFile",
                data:"{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('ReportViewer.aspx?FileName=BankDepositRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function() {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        
        function fngetdata() {
            deleteRow('accountLink');
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "'}",
                url: "BankDepositedPaidFeeRegister.aspx/GetAdmissionReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow('#autocompleteTable',msg);
                            //AccountLinking(msg);3.                            
                            //enable download button
                                AccountLinking();
                            $('#btndownload').attr('disabled', null);
                            $('#btnview').attr('disabled', null);

                        } 
                        else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtstartdate').focus();
                            });
                        }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        
         function AccountLinking()
         {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankDepositedPaidFeeRegister.aspx/GetAccountDetailwithAmount",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                  if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                        CreateAccountTable('#accountLink',msg);
                        $('#tdcash')[0].innerHTML=parseFloat(GrandTotal-accTot);
                        $('#btndownload').attr('disabled', null);
                        $('#btnview').attr('disabled', null);
                        }
                        else {
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Bank Account linking not done.', 'Information Message', function(r) {
                                $('#txtstartdate').focus();
                            });
                        }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            
            });
         }
         var GrandTotal=0; 
          var accTot=0;
        //add /del col in table
        function addTableRow(jQtable, msg) {
       var other=0,fund=0;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){            
            var count = table.rows.length;
            if( msg.d[z].BatchCode!=null &&  msg.d[z].BatchCode!=""){
            jQtable.each(function() {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                 var total=0;
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                   tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;                                       
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                   tds += msg.d[z].AdmissionFee;
                                   total+=msg.d[z].AdmissionFee;
                                tds += "</td>";
                                break;    
                            case 3:
                                tds += "<td style='width:8%;'align='center' >";
                                tds += msg.d[z].TutionFee; 
                                total+=msg.d[z].TutionFee;  
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].TermFee;
                                total+=msg.d[z].TermFee;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ExaminationFee;
                                total+=msg.d[z].ExaminationFee;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ComputerFee;
                                total+=msg.d[z].ComputerFee;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].GymkhanaFee;
//                                total+=msg.d[z].GymkhanaFee;
                                tds += msg.d[z].GrandOther;
                                other+= msg.d[z].GrandOther;
                                total+=msg.d[z].GrandOther;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";                                
                                tds += msg.d[z].Fund; 
                                fund+=msg.d[z].Fund;
                                total+=msg.d[z].Fund;                              
                                tds += "</td>";
                                break; 
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";                                
                                tds +=total;
                                GrandTotal+=total;
                                tds += "</td>";
                                break; 
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date;                                
                                tds += "</td>";
                                break;                                
                        }
                    }
                tds += '</tr>';
               //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
           }
          }        
          
          // TOTAL DETAIL ROW
            jQtable.each(function() {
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
                                tds += "<td colspan='2' align='center'>TOTAL";
                                tds += "</td>";
                                break;    
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandAdmission;
                                tds += "</td>";
                                break;    
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandTuition;
                                tds += "</td>";
                                break;
                             case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandTermI;
                                tds += "</td>";
                                break;
                             case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandTermII;
                                tds += "</td>";
                                break;
                              case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[msg.d.length-1].GrandComputer;
                                tds += "</td>";
                                break;
                               case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += other;
                                tds += "</td>";
                                break;
                               case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += fund;
                                tds += "</td>";
                                break;
                               case 8:
                                tds += "<td style='width:5%;'align='center' >";                                
                                tds += GrandTotal;
                                tds += "</td>";
                                break;
                               case 9:
                                tds += "<td style='width:5%;'align='center' >"; 
                               // tds += GrandTotal;                              
                                tds += "</td>";
                                break;                     
                              
                        }
                    }
                tds += '</tr>';
               //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });         
        
        
        // Particulars DETAIL ROW
        for(var z=0;z< msg.d.length;z++){ 
        if(msg.d[z].Arrparticular!=null)
        {
          if( msg.d[z].Arrparticular.length>0)
          for(var y=0;y<msg.d[z].Arrparticular.length;y++){
            var count = table.rows.length;
            jQtable.each(function() {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                //var n1=msg.d[msg.d.length-1].Arrparticular.length;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
              
                  for (var i = 0; i < n; i++) {
                                   
                        switch (i) {
                             case 0:
                                tds += "<td  style='width:2%;' align='center'>";
                                tds+=count;
                                tds += "</td>";
                                break;    
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Arrparticular[y];
                                tds += "</td>";
                                break;    
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                               // tds += msg.d[msg.d.length-1].ArrAmount[0];
                                tds += "</td>";
                                break;
                             case 3:
                                tds += "<td style='width:5%;'align='center' >";
                               // tds += msg.d[msg.d.length-1].Arrparticular;
                                tds += "</td>";
                                break;
                             case 4:
                                tds += "<td style='width:5%;'align='center' >";
                              //  tds += msg.d[msg.d.length-1].IDCardFee;
                                tds += "</td>";
                                break;
                              case 5:
                                tds += "<td style='width:5%;'align='center' >";
                               // tds += msg.d[msg.d.length-1].Arrparticular;
                                tds += "</td>";
                                break;
                               case 6:
                                tds += "<td style='width:5%;'align='center' >";
                               // tds += msg.d[msg.d.length-1].GrandOther;
                                tds += "</td>";
                                break;
                               case 7:
                                tds += "<td style='width:5%;'align='center' >";
                               // tds += msg.d[msg.d.length-1].Arrparticular;
                                tds += "</td>";
                                break;
                               case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                //tds += msg.d[msg.d.length-1].GrandTotalPaidFee;
                                tds += "</td>";
                                break;
                              case 9:
                                tds += "<td style='width:5%;'align='center' >";
                               // tds +=msg.d[z].ArrAmount[y];
                                tds += "</td>";
                                break;  
                              case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds +=msg.d[z].ArrAmount[y];
                                accTot+=msg.d[z].ArrAmount[y];
                                tds += "</td>";
                                break;           
                              
                        }                       
                    }                    
                tds += '</tr>';
               //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
          }
          }
          else {                    
                     $('#btndownload').attr('disabled', 'disabled');
                     $('#btnview').attr('disabled', 'disabled');     
               }
         }             
      }
      
        function CreateAccountTable(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function() {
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
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].AccountNo;
                                tds += "</td>";
                                break;                                       
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].GrandTotalFee;     
                                accTot+=msg.d[z].GrandTotalFee;              
                                tds += "</td>";
                                break;                                                           
                        }
                    }
                tds += '</tr>';
               //total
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
        
        
    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
         Account >> Bank Deposit Register</span>
    <div class="header" style="background-color:#060613;color:FloralWhite;">
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    &nbsp;Admission Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <%-- <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>--%>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="window.location='Downloadfile.aspx?Heading=Bank Deposit&Name=BankDeposit'"
                        disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;" align="center">
                    Sr
                </td>
                <td style="width: 5%;" align="center">
                    Section
                </td>
                <td style="width: 5%;" align="center">
                    Admission
                </td>
                <td style="width: 8%;" align="center">
                    Tuition
                </td>
                <td style="width: 5%;" align="center">
                    Term I
                </td>
                <td style="width: 5%;" align="center">
                    Term II
                </td>
                <td style="width: 5%;" align="center">
                    Computer
                </td>
                <td style="width: 5%;" align="center">
                    Other
                </td>
                <td style="width: 5%;" align="center">
                    Fund
                </td>
                <td style="width: 5%;" align="center">
                    Total
                </td>
                <td style="width: 5%;" align="center">
                    Date
                </td>
            </tr>
        </table>
        <div id="dvAccount" class="form" align="center">
            <table id="accountLink" class="data-table" style="width: 80%;">
                <tr>
                    <td style="width: 2%;" align="center">
                        Sr No
                    </td>
                    <td style="width: 5%;" align="center">
                        Account Number
                    </td>
                    <td style="width: 5%;" align="center">
                        Amount
                    </td>
                </tr>
            </table>
            <table id="Table2" class="data-table" style="width: 80%;">
                <tr>
                    <td style="width: 2%;" align="center">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        Petty Cash
                    </td>
                    <td style="width: 2%;" align="center" id="tdcash">
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
