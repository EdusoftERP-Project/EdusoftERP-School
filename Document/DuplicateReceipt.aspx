<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="DuplicateReceipt.aspx.cs" Inherits="Document_DuplicateReceipt"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript">
     $(document).ready(function() {
        $('#txtgprnumber').bind('keyup', function(e) {
                if(LTrim($('#txtgprnumber')[0].value)!=""){
                   if($('#txtgprnumber')[0].value.length  >=1 ){
                        fngetgrnumber();
                   }    
                }
            });
            
            $('#txtname').bind('keyup', function(e) {
                if(LTrim($('#txtname')[0].value)!=""){
                   if($('#txtname')[0].value.length  >=1 ){
                        fngetName();
                    }    
                }
            });
            
            $('#txtsurname').bind('keyup', function(e) {
                if(LTrim($('#txtsurname')[0].value)!=""){
                   if($('#txtsurname')[0].value.length  >=1 ){
                        fngetSurName();
                    }    
                }
            });
            
            $('#txtstudentcode').bind('keyup', function(e) {
                if(LTrim($('#txtstudentcode')[0].value)!=""){
                   if($('#txtstudentcode')[0].value.length  >=1 ){
                        fngetStudentCode();
                    }    
                }
            });         
         
         $('#dateofjoining').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
         $("#dateofjoining").blur(function() {
                return validateDate($("#dateofjoining")[0].value, $("#dateofjoining"));
         });
//             onclickMenu(49);                                        
      });
        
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
        
        function fngetgrnumber()
        {
            $.ajax({
                type:"POST",
                url:"DuplicateReceipt.aspx/getgrnumber",
                data:"{grnumber:'" + $('#txtgprnumber')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                    $('#txtgprnumber').autocomplete({ source: msg.d });
                },
                error: function() {
                    jAlert('Error occurred.', 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        
        function fngetName()
        {
             $.ajax
             ({
                type: "POST",
                url: "DuplicateReceipt.aspx/getName",
                data:"{name:'" + $('#txtname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    $('#txtname').autocomplete({ source: msg.d });
                },
                error: function()
                {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r) 
                    {
                    });
                    return;
                }
            });
        }
        
         function fngetSurName()
         {
            $.ajax
            ({
                type: "POST",
                url: "DuplicateReceipt.aspx/getSurName",
                 data:"{surname:'" + $('#txtsurname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    $('#txtsurname').autocomplete({ source: msg.d });
                },
                error: function() 
                {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r)
                    {
                    });
                    return;
                }
            });
         }    
        function fngetStudentCode()
        {
            $.ajax({
                type:"POST",
                url:"DuplicateReceipt.aspx/getStudentCode",
                data:"{studentcode:'" + $('#txtstudentcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                    $('#txtstudentcode').autocomplete({ source: msg.d });
                },
                error: function() {
                    jAlert('Error occurred.', 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }      
        function fnrequiredvalue()
        {
            var jointdate = $('#dateofjoining')[0].value;
            var gprnumber = $('#txtgprnumber')[0].value;
            var studentname = $('#txtname')[0].value;
            var surname = $('#txtsurname')[0].value;
            var student = $('#txtstudentcode')[0].value;
            if (gprnumber == "" && studentname == "" && jointdate == "" && surname == "" && student=="") {
                jAlert('Please enter search value.', 'Information Message', function(r) {
                    $('#txtgprnumber').focus();
                });
                return;
            }
            else{
                Getindexdetails();
            }
        }
            
        function Getindexdetails()
        {
             deleteRow('receiptdetail');
             deleteRow('autocompleteTable');
             $('#autocompleteTable').hide()
             $('#receiptdetail').hide();
            $('#dvheader').hide();    
                $.ajax({
                type: "POST",
                url: "DuplicateReceipt.aspx/Getsearchdetails",
                data: "{gprnumber:'" + $('#txtgprnumber')[0].value + "',studentname:'" + $('#txtname')[0].value + "',jointdate:'" + $('#dateofjoining')[0].value + "',surname:'" + $('#txtsurname')[0].value + "',studentid:'"+$('#txtstudentcode')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                if (msg.d.length > 0) {                       
                       $('#dvheader').show();
                       $('#dvheader')[0].innerHTML="Student Details";
                        addTableRow('#autocompleteTable',msg);   
                        
                                $('#autocompleteTable').show();
                                $('#btndownload').prop('disabled', null); 
                                $('#btndownload').focus()            
                                document.body.style.cursor = "default";            
                            } 
                            else {
                                    jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtgprnumber').focus();
                                     $('#dvheader').hide();  
                                     $('#btndownload').attr('disabled','disabled' ); 
                                    document.body.style.cursor = "default";
                                });
                          }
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
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].Name;   
                                tds += "</td>";
                                break;
//                            case 4:
//                                tds += "<td style='width:5%;' align='center' >";
//                                tds += msg.d[z].GRNumber;
//                                tds += "</td>";
//                                break;                                
//                             case 5:
//                                tds += "<td style='width:5%;' >";
//                                tds += msg.d[z].Date;
//                                tds += "</td>";
//                                break;    
                            case 2:
                                tds += "<td style='width:2%;' align='center' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:2%;' align='center' >";
                                tds += msg.d[z].Status;
                                tds += "</td>";
                                break; 
                            case 6:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='getFeeDetails("+msg.d[z].StudentCode +","+msg.d[z].ReceiptNo +");'>Get Fee Details</a></font>";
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
        }
        
       function deleteRow(tableID) 
       {
            try
            {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (var i = 1; i < rowCount; i++) 
                {
                        var row = table.rows[i];                    
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                }
            } 
            catch (e)
            {
                alert(e);
            }
        } 
        
        function ClearForm() 
        {
            $('#txtstudentcode')[0].value="";           
            $('#dateofjoining')[0].value = "";
            $('#txtname')[0].value = "";
            $('#txtsurname')[0].value = "";
            $('#txtgprnumber')[0].value = "";  
            deleteRow('receiptdetail');
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide()
            $('#receiptdetail').hide();
            $('#txtgprnumber')[0].focus();
            $('#btndownload').attr('disabled', 'disabled');  
            $('#dvheader').hide();        
        }
        
        function getFeeDetails(studentcode,Receipt)
        {
             document.body.style.cursor = "wait";  
             deleteRow('receiptdetail');
             deleteRow('autocompleteTable');
             $('#autocompleteTable').hide()
             $('#receiptdetail').hide();
             $.ajax({
                type: "POST",
                data: "{studentCode: '" + studentcode + "',Receipt: '" + Receipt + "'}",
                url: "DuplicateReceipt.aspx/FeeDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   if(msg!=null){
                        if(msg.d!="null"){ 
                               if (msg.d.length > 0) {                        
                                     $('#receiptdetail').show();  
                                     $('#dvheader')[0].innerHTML="Student Fee Details";              
                                     addTableFeeDetails('#receiptdetail',msg);
                                     document.body.style.cursor = "default";                                                 
                                } 
                                else {
                                     document.body.style.cursor = "default";
                                }
                        } 
                        else {
                             document.body.style.cursor = "default";
                        }
                   } 
                    else {                        
                         document.body.style.cursor = "default";                        
                    }            
                },
                error:function(){
                   document.body.style.cursor = "default";
                }
            });
        }
        
         function addTableFeeDetails(jQtable, msg)
         {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

             for(var z=0;z< msg.d.length;z++){   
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
                                    tds += "<td style='width:5%;' >";
 //                                   tds += msg.d[z].StudentCode;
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
                                    tds += "<td style='width:25%;'align='left' >";
 //                                   tds += msg.d[z].Name;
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
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].ReceiptNo;
                                    tds += "</td>";
                                    break;

//                                case 3:
//                                    tds += "<td style='width:5%;'align='center' >";
////                                    tds += msg.d[z].GRNumber;
//                                    if(z==0)
//										tds += msg.d[z].GRNumber;
//									else
//										if(msg.d[z].GRNumber!=msg.d[z-1].GRNumber)
//											tds += msg.d[z].GRNumber;
//										else
//											tds+="-";
//                                    tds += "</td>";
//                                    break;
                                
                                
 


   

                                case 5:
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].PaidFee;
                                    tds += "</td>";
                                    break;
                                case 6:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Publication;
                                    tds += "</td>";
                                    break;
                                case 7:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Remarks;
                                    tds += "</td>";
                                    break;
//                                case 7:
//                                    tds += "<td style='width:5%;'align='center' >";
//                                    tds += msg.d[z].Acadmicyear;
//                                    tds += "</td>";
                                //                                    break; 

    
//                                case 9:
//                                   tds += "<td style='width:10%;'align='left' >";
//                                   tds += msg.d[z].BatchCode;
//                                   tds += "</td>";
//                                   break;


//                                 case 8:
//                                   tds += "<td style='width:10%;'align='left' >";
////                                   tds += msg.d[z].strClass;
//                                   if(z==0)
//										tds += msg.d[z].strClass;
//									else
//										if(msg.d[z].strClass!=msg.d[z-1].strClass)
//											tds += msg.d[z].strClass;
//										else
//											tds+="-";
//                                   tds += "</td>";
//                                   break;
//                                 case 9:
//                                   tds += "<td style='width:10%;'align='left' >";
//                                   tds += msg.d[z].Remark2;
//                                   tds += "</td>";
//                                   break; 
                               case 8:
                                 tds += "<td style='width:10%;'align='left' >";
                                 tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick=ShowmodaldialogueBox('" + msg.d[z].Remark1 + "','" + msg.d[z].ReceiptNo + "','" + msg.d[z].StudentCode + "','" + msg.d[z].Remark2 + "','" + msg.d[z].Address + "');>Get Receipt</a></font>";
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

        function ShowmodaldialogueBox(FeeType, ReceiptNo, studentcode, month, Address) {
            $.ajax({
                type: "POST",
                url: "DuplicateReceipt.aspx/ViewFile",
                data: "{ReceiptNo:'" + ReceiptNo + "',month:'" + month + "',Type:'" + FeeType + "',Cmonth:'" + Address + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    if (parseInt(FeeType) == "9")
                        window.open('../Entry/ReceiptViewer.aspx?FileName=TuitionFeeReceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    else if (parseInt(FeeType) == "3")
                        window.open('../Entry/ReceiptViewer.aspx?FileName=ComputerFeeReceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    else if (parseInt(FeeType) == "11")
                        window.open('../Entry/ReceiptViewer.aspx?FileName=busfeereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    else if (parseInt(FeeType) == "10")
                        window.open('../Entry/ReceiptViewer.aspx?FileName=DanceFeeReceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    else if (parseInt(FeeType) == "5")
                        window.open('../Entry/ReceiptViewer.aspx?FileName=UniformFeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    else if (parseInt(FeeType) == "14")
                        window.open('../Entry/ReceiptViewer.aspx?FileName=OtherFeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    else
                        window.open('../Entry/ReceiptViewer.aspx?FileName=BookFeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }        
        function fnDownload()
        {
             window.location='Downloadfile.aspx?Heading=StudentRetrival';
        }
       
    </script>

    <input type="hidden" id="hiddenschool" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Documents >> Duplicate Fee Receipt</span>
    <div class="header" style="background-color:#060613;color:FloralWhite; font-family:Book Antiqua;  display:none;">
    </div>
    <div class="form">
        <table class="data-table" width="100%" id='table' style=" font-family:Book Antiqua">
            <tr>
                <td style="height: 10px;" colspan="4">
                </td>
            </tr>
            <tr>
            <td class="Label" style="width: 35%;" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 15%;" >
                    <input id="txtstudentcode" class="inputText" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                </td>
                <td class="Label" style="width: 15%;" align="right">
                    GR Number&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35%;">
                    <input id="txtgprnumber" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText" />
                </td>
                <td style="width: 20%; display:none;" class="Label" align="right">
                    Date of admission&nbsp;&nbsp;
                </td>
                <td align="left" style="display:none;" >
                    <input id="dateofjoining" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText" style="display:none" />
                </td>
            </tr>
            <tr>
              <td class="Label" style="width: 15%;" align="right">
                    Student Name&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35%;" >
                    <input id="txtname" class="inputText" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                </td>

                <td class="Label" style="width: 35%;" align="right">
                    SurName&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 15%;">
                    <input id="txtsurname" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText" />
                </td>
              
            </tr>
            <tr>
                
            </tr>
            <tr>
                <td  align="center" colspan="4">
                    <input class="button" id="btnsearch" value="Search" type="button" onclick="fnrequiredvalue();" style="background-color:Green" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="window.location='../Reports/Downloadfile.aspx?Heading=Student Details'" style="display:none;"/>
                    <input class="button" id="Button1" value="Clear" type="button" onclick="ClearForm();"  style="background-color:red" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
 
            </tr>
        </table>
        <br />
        <br />
        <div style="display: none; background-color: Silver; font-weight: bold; font-size: larger; font-family:Book Antiqua"
            id="dvheader" align="left">
            STUDENT DETAILS
        </div>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none; font-family:Book Antiqua">
            <tr align="center" style="color:Blue">
                <td style="width: 5%; color:Bluefont-weight: bold;">
                    SR
                </td>
                
                <td style="width: 10%; font-weight: bold;">
                    Student Code
                </td>
                <td style="width: 10%; font-weight: bold;">
                    Standard/Div
                </td>
                <td style="width: 5%; font-weight: bold;">
                    Roll No
                </td>
                <td style="width: 25%; font-weight: bold;">
                    Student Name
                </td>
                <%--<td style="width: 10%; font-weight: bold;">
                    GR No
                </td>
                <td style="width: 10%; font-weight: bold;" align="center">
                    Date
                </td>--%>
                
                <td style="width: 10%; font-weight: bold;">
                    STATUS
                </td>
                <td style="width: 15%; font-weight: bold;">
                Fees
                </td>
            </tr>
        </table>
        <table id="receiptdetail" class="data-table" style="width: 100%; display: none; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td style="width: 5%;color:Blue" class="Label">
                    Sr No
                </td>
                 <td style="width: 7%;color:Blue" class="Label">
                    Student Code
                </td>
                <td style="width: 25%;color:Blue" class="Label">
                   Student Name
                </td>
                <td style="width: 5%;color:Blue" class="Label">
                    Date
                </td>
                <td style="width: 5%;color:Blue" class="Label">
                    Receipt No
                </td>

               <%-- <td style="width: 5%;" class="Label">
                    GR No
                </td>--%>
                
                
                <td style="width: 5%;color:Blue" class="Label">
                    Amount
                </td>
                <td style="width: 5%;color:Blue" class="Label">
                    Payment Type
                </td>

                <td style="width: 5%;color:Blue" class="Label">
                    Fee Type
                </td>
                <%--<td style="width: 10%;" class="Label">
                    Acadmic Year
                </td>--%>
               <%-- <td style="width: 5%;" class="Label">
                    Batch Code
                </td>--%>
            
            
            <%--    <td style="width: 5%;" class="Label">
                    Standard
                </td>
                <td style="width: 5%;" class="Label">
                    Month
                </td>--%>
            </tr>
        </table>
    </div>
   
</asp:Content>
