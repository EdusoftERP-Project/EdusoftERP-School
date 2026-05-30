<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="DailyCollectionRegister1.aspx.cs" Inherits="Reports_DailyCollectionRegister"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
    $(document).ready(function() 
        {         

//            onclickMenu(32);
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            
            $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {         
                    fngetDivison($('#txtbatchno')[0].value, $('#ddlclass option:selected')[0].text);
                }
            });
//            $("#txtstartdate").datepicker({dateFormat:'dd/mm/yy'});
//                $("#txtenddate").datepicker({dateFormat:'dd/mm/yy'});
            $('#txtbatchno').bind('keyup', function(e) {
                if ($('#txtbatchno')[0].value.length > 1) {
                    if ($('#txtbatchno')[0].value != "") {
                        fngetBatchCodeOnKeyPress($('#txtbatchno')[0].value);
                    }
                }
            });

            $('#txtstudent').bind('keyup', function(e) 
            {
                if($('#txtstudent')[0].value!="")
                {
                   if($('#txtstudent')[0].value.length >=1)
                   {
                        fngetStudentCode($('#txtstudent'));
                   }    
                }
            });

            $("#txtstartdate").blur(function() 
            {
                if ($("#txtstartdate")[0].value == "") 
                {
                    jAlert('Please Enter start date', 'Enter Start Date', function(r) 
                    {
                        $("#txtstartdate").focus();
                    });
                }
                else 
                {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
            });
            $("#txtenddate").blur(function() 
            {
                if ($("#txtenddate")[0].value != "") 
                {
                    if ($("#txtstartdate")[0].value == "") 
                    {
                        jAlert('Please Enter start date', 'Enter Start Date', function(r) 
                        {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            $("#txtbatchno").focus();
        });
        
         function fngetBatchCodeOnKeyPress(control) {
            if (control != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + control + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $('#txtbatchno').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtbatchno')[0].value = $.trim(loc_array[0]);
                                fngetStandard($('#txtbatchno')[0].value);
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
        }
        
        function fngetStudentCode(control) 
        {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:20,surname:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) 
                        {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
                            return false;
                        }
                    });
                },
                error: function(msg) 
                {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        
        
        function validateDate(FromDate, FieldName) 
        {
            if (FromDate != "")
            {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) 
                {
                }
                else 
                {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) 
                    {
                        $(FieldName).focus();
                    });
                }
            }
        }
        function ClearForm()
        {
            $('#txtstartdate')[0].value =  fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
            $('#txtbatchno')[0].value = "YYY";
            $('#ddldivision').get(0).options.length=0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");  
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtbatchno').focus();
        }
        function ShowmodaldialogueBox()
        {
            $.ajax
            ({
                type: "POST",
                url: "DailyCollectionRegister1.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() 
                {
                    window.open('../reports/ReportViewer.aspx?FileName=PaidFeeRegister.html', null);
                },                                                                                        //'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes'
                error: function() 
                {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdata() 
        {
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $.ajax
            ({
                type: "POST",
                 data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',ClassID:'"+$('#ddlclass option:selected').val()+"',Division:'"+$('#ddldivision option:selected').text()+"'}",
                url: "DailyCollectionRegister1.aspx/GetDailyCollection",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg != "null" && msg != null) 
                    {
                        if (msg.d != "null" && msg.d != null) 
                        {
                            if (msg.d.length > 0) 
                            {
                                 addTableRow('#autocompleteTable',msg);
                                $('#tabletotal').show();
                             //   $('#tdamount')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalPaidFee;                                
                                fngetdataofRefund();
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#btnsubmit').attr('disabled', null);
                            } 
                            else 
                            {                            
                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML="";
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Error Message', function(r) 
                                {
                                    $('#txtbatchno').focus()
                                });
                            }
                         } 
                         else
                         {                            
                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML="";
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Error Message', function(r)
                                {
                                    $('#txtstartdate').focus();
                                });
                            }   
                    }
                },
                error: function(msg) 
                {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }  
         function fngetdataofRefund() 
         {
            deleteRow('Table2');
            $('#Table2').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "DailyCollectionRegister1.aspx/GetRefundAmountDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg != "null" && msg != null) 
                    {
                        if (msg.d != "null" && msg.d != null) 
                        {
                            if (msg.d.length > 0) 
                            {
                                $('#Table2').show(); 
                                addTableRow('#Table2',msg);
                                $('#Table3').show();
                                $('#tdrefundamount')[0].innerHTML=msg.d[msg.d.length-1].TotalFee;
                             }
                             else 
                             {  
                                $('#Table2').hide();
                                $('#Table3').hide();
                                $('#tdrefundamount')[0].innerHTML="";
                             }   
                        }
                        else
                        {
                            $('#Table2').hide();
                            $('#Table3').hide();
                            $('#tdrefundamount')[0].innerHTML="";
                        }    
                    }
                    else
                    {
                        $('#Table2').hide();
                        $('#Table3').hide();
                        $('#tdrefundamount')[0].innerHTML="";
                    } 
                },
                error:function()
                {
                    alert('Error occured while getting refund details');
                    $('#Table2').hide();
                    $('#Table3').hide();
                    $('#tdrefundamount')[0].innerHTML="";
                }
             });
         }                 
        function addTableRow(jQtable, msg) 
        {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++)
         {   
            var count = table.rows.length;
            jQtable.each(function() 
            {
                var $table = $(this);       
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";                 
                    for (var i = 0; i < n; i++) 
                    {
                        switch (i) 
                        {
                            case 0:
                                tds += "<td align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td 'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
//                            case 3:
//                                tds += "<td style='width:5px;' align='left' >";
//                                tds += msg.d[z].RollNumber;
//                                tds += "</td>";
//                                break;
                            case 3:
                               tds += "<td align='left' >";
                               tds += msg.d[z].strClass;
                               tds += "</td>";
                               break;
//                            case 5:
//                                tds += "<td style='width:10px;'align='center' >";
//                                if(msg.d[z].Remarks == "Admission")
//                                tds += msg.d[z].Destination+"-"+msg.d[z].Remarks;
//                                else
//                                tds += msg.d[z].Remarks;
//                                tds += "</td>";
//                                break;
                            case 4:
                                tds += "<td align='center' >";
                                tds += msg.d[z].Date; 
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td align='left' title='Admission Fees' >";
                                tds += msg.d[z].AdmissionFee;
                                tds += "</td>";
                                break;
                             case 6:
                                tds += "<td align='left' title='Tuition Fees' >";
                                tds += msg.d[z].monthfee;
                                tds += "</td>";
                                break;    
                             case 7:
                               tds += "<td align='left' title='Computer Fees'>";
                               tds += msg.d[z].ComputerFee;
                               tds += "</td>";
                               break;
                              
                             case 8:
                               tds += "<td align='left' title='Term Fees I' >";
                               tds += msg.d[z].TermFee1;
                               tds += "</td>";
                               break;  
                            case 9:
                               tds += "<td align='left' title='Term Fees II' >";
                               tds += msg.d[z].TermFee2;
                               tds += "</td>";
                               break;  
                            case 10:
                               tds += "<td align='left' title='Other Fees' >";
                               tds += msg.d[z].OtherFee;
                               tds += "</td>";
                               break;
                            case 11:
                               tds += "<td align='left' title='Additional Fees' >";
                               tds += msg.d[z].AdditionalFee;
                               tds += "</td>";
                               break;
                                 
//                            case 14:
//                                tds += "<td style='width:8px;' align='center' >";
//                                tds += msg.d[z].PaidFee;
//                                tds += "</td>";
//                                break;
                            case 12:
                                tds += "<td align='left' title='Late Fees' >";
                                tds += msg.d[z].TutionFee;
                                tds += "</td>";
                                break;    
                          case 13: 
                                tds += "<td align='left' title='No Of Month' >";
                                tds += msg.d[z].Month_String;
                                tds += "</td>";
                                break;
                                case 14:
                                tds+="<td  align='left'>";
                                tds+= msg.d[z].RenewAmount;
                                tds+="</td>";
                                break;
                                case 15:
                                tds+="<td  align='left'>";
                                tds+= msg.d[z].bookfees;
                                tds+="</td>";
                                break;
                               
                          case 16:
                                tds+="<td  align='left'>";
                                tds+= msg.d[z].sports;
                                tds+="</td>";
                                break;
                          case 17:
                                tds+="<td  align='left'>";
                                tds+= msg.d[z].BookFee1;
                                tds+="</td>";
                                break;
                           case 18:
                                tds+="<td  align='left'>";
                                tds+= msg.d[z].MisFee; 
                                tds+="</td>";
                         break;
                          case 19:
                                tds+="<td  align='left'>";
                                tds+= msg.d[z].schoolactivity;
                                tds+="</td>";
                                break;
                          case 20: 
                                tds += "<td style='width:8px;'align='right' title='Total Fees' >";
                                tds += msg.d[z].GrandTotalFee;
                                tds += "</td>";
                                break;                               
                        }
                    }
                tds += '</tr>';              
                if ($('tbody', this).length > 0) 
                {
                    $('tbody', this).append(tds);
                }
                else 
                {
                    $(this).append(tds);
                }
            });
            
           
          }
          jQtable.each(function()
            {
                var $table = $(this);      
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                 
                    for (var i = 0; i < n; i++) 
                    {
                        switch (i) 
                        {
                             case 5:
                                tds += "<td colspan='5' align='left'>";
                                tds += "</td>";
                                tds += "<td  align='center'>";
                                tds+=msg.d[msg.d.length-1].GrandAdmission;
                                tds += "</td>";
                                break;    
                            case 6:
                                tds += "<td style='width:5%;' align='left' >";
                                tds +=msg.d[msg.d.length-1].GrandMonth;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds+=msg.d[msg.d.length-1].GrandComputer;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[msg.d.length-1].GrandTermI;
                                tds += "</td>";
                                break;    
//                            case 9:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[msg.d.length-1].GrandTuition;
//                                tds += "</td>";
//                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[msg.d.length-1].GrandTermII;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[msg.d.length-1].GrandOther;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[msg.d.length-1].GrandAdditionalFee;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[msg.d.length-1].GrandTuition;
                                tds += "</td>";
                                break; 
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                
                                tds += "</td>";
                                break;
                                case 14:
                                tds+="<td  align='left'>";
                                tds+= msg.d[msg.d.length-1].GrandUniform;
                                tds+="</td>";
                                break;
                                case 15:
                                tds+="<td  align='left'>";
                                tds+= msg.d[msg.d.length-1].GrandBook;
                                tds+="</td>";
                                break;
                                case 16:
                                tds+="<td  align='left'>";
                                tds+= msg.d[msg.d.length-1].Grandsport;
                                tds+="</td>";
                                break;
                                 case 17:
                                tds+="<td  align='left'>";
                                tds+= msg.d[msg.d.length-1].Grandbookfees;
                                tds+="</td>";
                                break;
                                  case 18:
                                tds+="<td  align='left'>";
                                tds+= msg.d[msg.d.length-1].GrandMaterialCharge; 
                                tds+="</td>";
                                break;
                                   case 19:
                                tds+="<td  align='left'>";
                                tds+= msg.d[msg.d.length-1].Grandschoolactivity;
                                tds+="</td>";
                                break;
                            case 20:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[msg.d.length-1].GrandTotalPaidFee;
                                tds += "</td>";
                                break;     
                           
                          
                        }
                    }
                tds += '</tr>';
                if ($('tbody', this).length > 0) 
                {
                    $('tbody', this).append(tds);
                }
                else
                {
                    $(this).append(tds);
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
        function fndownload(){
        
        }
    </script>

    <%--<script type="text/javascript" language="javascript">
        /*
        Make the creation of a sample data set easier.
        */
        function Person(SrNo, ReceiptNo, date, Grno, code, name,amount,type,year,batch) {
            this.SrNo = SrNo;
            this.ReceiptNo = ReceiptNo;
            this.date=date;
            this.Grno = Grno;
            this.code = code;
            this.name = name;
            this.amount = amount;
            this.type = type;
            this.year = year;
            this.batch=batch;
        }

        var people;
        function setArrayList(msg) {
            people = new Array();
            for (var w = 0; w < msg.d.length; w++) {
                people[w] = new Person(msg.d[w].SrNo, msg.d[w].ReceiptNo,msg.d[w].Date, msg.d[w].GRNumber, msg.d[w].StudentCode, msg.d[w].Name, msg.d[w].PaidFee, msg.d[w].Remarks, msg.d[w].Acadmicyear, msg.d[w].BatchCode);
            }
        }


        function filterList(val) {
            var prev = $(this).data('enteredVal');
            $('#autocompleteTable').dataTable().fnClearTable();
            if (val !== prev) {
                for (var i in people) {
                    var person = people[i];
                    if (personContains(person, val)) {
                        $('#autocompleteTable').dataTable().fnAddData(person);
                    }
                }
            }
        }
        function getdata() {
            filterList($('#txtstartdate')[0].value);
        }
        function personContains(person, val) {
            var lcVal = val.toLowerCase();
            return stringContains(person.BatchCode, lcVal) ||
						stringContains(person.GRNumber, lcVal) ||
						stringContains(person.Date, lcVal) ||
						stringContains(person.Name, lcVal) ||
						stringContains(person.StudentCode, lcVal);
        }

        function stringContains(str, val) {
            return str.toLowerCase().indexOf(val) >= 0;
        }

        $(document).ready(function() {
            $("#autocompleteTable").dataTable({
                aaData: [],
                bLengthChange: false,
                bPaginate: false,
                bInfo: false,
                bFilter: false,
                aoColumns: [
					{ mDataProp: 'SrNo', sTitle: 'Sr No' },
					{ mDataProp: 'ReceiptNo', sTitle: 'Receipt No' },
					{ mDataProp: 'date', sTitle: 'Date' },
					{ mDataProp: 'Grno', sTitle: 'GR No' },
					{ mDataProp: 'code', sTitle: 'Student Code' },
					{ mDataProp: 'name', sTitle: 'Name' },					
					{ mDataProp: 'amount', sTitle: 'Amount' },
					{ mDataProp: 'type', sTitle: 'Type' },
					{ mDataProp: 'year', sTitle: 'Acadmic Year' },
					{ mDataProp: 'batch', sTitle: 'Batch Code' }
					]
            });
        });
    </script>--%>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Paid Fee Register </span>
    <div class="header">
    <a href="DailyCollectionRegister1.aspx" > <input type="radio" value="" id="Radio1" checked="checked" class="inputRadio"
            name="menu" onclick="window.open('DailyCollectionRegister1.aspx','_self');" />&nbsp;&nbsp;ALL&nbsp;&nbsp;</a>
    <a href="AllPaidFeeRegister.aspx" > <input type="radio" value="" id="Radio2"  class="inputRadio"
            name="menu" onclick="window.open('AllPaidFeeRegister.aspx','_self');" />&nbsp;&nbsp;INDIVIDUAL&nbsp;&nbsp;</a>
     </div>
    
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    For Section&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left" colspan="2">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 150px;">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    For Student&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left" colspan="2">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;STUDENT
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="window.location='Downloadfile.aspx?Heading=Paid Fee Register&Column=0'"
                        disabled="disabled" />
                  
                    <%--onclick="fndownload()"--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <div style="font-size:13px;overflow:auto">
            <table id="autocompleteTable" class="data-table" style="width: 135%;">
                <tr>
                    <td style="width: 5%;">
                        Sr No
                    </td>
                    <td style="width: 5%;">
                        Rcpt No
                    </td>
                    <%--<td style="width: 5%;">
                    GR No
                </td>--%>
                    <%--<td style="width: 5%;">
                    Student Code
                </td>--%>
                    <td style="width: 25%;">
                        Name
                    </td>
                    <%--  <td style="width: 5px;">
                    Roll No
                </td>--%>
                    <td style="width: 5%;">
                        STD
                    </td>
                    <%-- <td style="width: 10px;">
                    Type
                </td>--%>
                    <td style="width: 5%;">
                        Date
                    </td>
                    <td style="width: 5%;" title="Admission Fees">
                        Admission
                    </td>
                    <td style="width: 5%;">
                        Tuition
                    </td>
                    <td style="width: 4%;" title="Computer Fees">
                        Comp
                    </td>
                    <td style="width: 4%;">
                        Term I
                    </td>
                    <td style="width: 4%;">
                        Term II
                    </td>
                    <td style="width: 4%;">
                        Other
                    </td>
                    <td style="width: 8%;" title="Additional Fees">
                        Additional
                    </td>
                    <td style="width: 8%;">
                        ID/Calnder
                    </td>
                    <td style="width: 5%;">
                        Month
                    </td>
                    <td style="width: 5%;">
                        Uniform
                    </td>
                    <td style="width: 5%;">
                        Book
                    </td>
                    <td style="width: 5%;">
                        Sport
                    </td>
                    <td style="width: 5%;">
                        Sport
                    </td>
                    <td style="width: 5%;">
                        Material
                        <br />
                        Charges
                    </td>
                    <td style="width: 5%;">
                        School
                        <br />
                        Activities
                    </td>
                    <td style="width: 5%;">
                        Total Fees
                    </td>
                    <%--<td style="width: 5%;">
                    Institute
                </td>--%>
                    <%--<td style="width: 5%;">
                    Admission Type
                </td>--%>
                </tr>
            </table>
        </div>
        <%-- <table style="display: none; float: right;" id="tabletotal">
            <tr>
                <td class="Label">
                    TOTAL AMOUNT :-
                </td>
                <td class="Label" id="tdamount">
                </td>
            </tr>
        </table>--%>
        <table id="Table2" class="data-table" style="width: 100%; display: none;">
            <tr>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Receipt No
                </td>
                <td style="width: 5%;">
                    Date
                </td>
                <td style="width: 5%;">
                    GR No
                </td>
                <td style="width: 5%;">
                    Student Code
                </td>
                <td style="width: 25%;">
                    Name
                </td>
                <td style="width: 10%;">
                    Amount
                </td>
                <td style="width: 5%;">
                    Type
                </td>
                <td style="width: 15%;">
                    Acadmic Year
                </td>
                <td style="width: 5%;">
                    Section Code
                </td>
                <td style="width: 5%;">
                    Standard
                </td>
            </tr>
        </table>
        <%--<table style="display: none; float: right;" id="Table3">--%>
            <%-- <tr>
                <td class="Label">
                    TOTAL REFUNDED AMOUNT :-
                </td>
                <td class="Label" id="tdrefundamount">
                </td>
            </tr>--%>
        <%--</table>--%>
    </div>
</asp:Content>
