<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StudentRetrival_old.aspx.cs" Inherits="RecordRetrieval_StudentRetrival"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

    <link href="../css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

    <script src="../js/jquery-1.4.2.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
     $(document).ready(function() 
     {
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
                
                function fngetgrnumber()
        {
            $.ajax({
                type:"POST",
                url:"StudentRetrival.aspx/getgrnumber",
                data:"{grnumber:'" + $('#txtgprnumber')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                    $('#txtgprnumber').autocomplete({ source: msg.d });
                },
                error: function() 
                {
                    jAlert('Error occurred.', 'Error Message', function(r)
                    {
                    });
                    return;
                }
            });
        }                                       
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
        /* function fngetgrnumber()
        {
            $.ajax({
                type:"POST",
                url:"StudentRetrival.aspx/getgrnumber",
                data:"{grnumber:'" + $('#txtgprnumber')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                    $('#txtgprnumber').autocomplete({ source: msg.d });
                },
                error: function() 
                {
                    jAlert('Error occurred.', 'Error Message', function(r)
                    {
                    });
                    return;
                }
            });
        } */       
        function fngetName()
        {
             $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/getName",
                data:"{name:'" + $('#txtname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtname').autocomplete({ source: msg.d });
                },
                error: function() {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        
         function fngetSurName()
         {
            $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/getSurName",
                 data:"{surname:'" + $('#txtsurname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtsurname').autocomplete({ source: msg.d });
                },
                error: function() {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r) {
                    });
                    return;
                }
            });
         }    
        function fngetStudentCode()
        {
            $.ajax({
                type:"POST",
                url:"StudentRetrival.aspx/getStudentCode",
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
            deleteRow('autocompleteTable');
            $('#dvheader').hide();    
                $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/Getsearchdetails",
                data: "{gprnumber:'" + $('#txtgprnumber')[0].value + "',studentname:'" + $('#txtname')[0].value + "',jointdate:'" + $('#dateofjoining')[0].value + "',surname:'" + $('#txtsurname')[0].value + "',studentid:'"+$('#txtstudentcode')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                if (msg.d.length > 0) {                       
                       $('#dvheader').show();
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
            
            //Create table for existing index data
         function addTableRow(jQtable, msg) {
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
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;   
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;                                
                             case 5:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;    
                            case 6:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].Status;
                                tds += "</td>";
                                break; 
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox("+msg.d[z].ReceiptNo +");'>View</a></font>";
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
        
        function ClearForm() {
            $('#txtstudentcode')[0].value="";
            $('#ddlschooltype').val("0");
            $('#dateofjoining')[0].value = "";
            $('#txtname')[0].value = "";
            $('#txtsurname')[0].value = "";
            $('#txtgprnumber')[0].value = "";  
            deleteRow('autocompleteTable');
            $('#txtgprnumber')[0].focus();
            $('#btndownload').attr('disabled', 'disabled');  
             $('#dvheader').hide();        
        }
        
       function ShowmodaldialogueBox(Receipt) {
     
            window.open('StudentDetails.aspx?ReceiptNo='+Receipt, null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
           // deleteRow('autocompleteTable');
//             $.ajax({
//                type: "POST",
//                url: "AdmissionRegister.aspx/ViewFile",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function() {
                   // window.open('../reports/ReportViewer.aspx?FileName=NewAdmissionReceiptRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
               // },
//                error: function() {
//                    $('#btndownload').attr('disabled', 'disabled');
//                    $('#btnview').attr('disabled', 'disabled');
//                }
//            });
        }
         
        function fnDownload()
        {
             window.location='Downloadfile.aspx?Heading=StudentRetrival';
        }
       
    </script>

    <input type="hidden" id="hiddenschool" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: small;" id="SpanTitle">
        Record Retrival >> Retrival Details</span>
    <div class="header">
    </div>
    <div class="form">
        <table width="100%"  id='table'>
            <tr>
                <td style="height: 10px;" colspan="4">
                </td>
            </tr>
            <tr>
                <td class="Label" style="width: 35%;" align="right">
                    GR Number&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <input id="txtgprnumber" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText" />
                </td>
                <td style="width: 20%;" class="Label" align="right">
                    Date of admission&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="dateofjoining" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" style="width: 35%;" align="right">
                    SurName&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <input id="txtsurname" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText" />
                </td>
                <td class="Label" style="width: 20%;" align="right">
                    Student Name&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtname" class="inputText" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                </td>
            </tr>
            <tr>
                <td class="Label" style="width: 35%;" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtstudentcode" class="inputText" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="center" colspan="4">
                    <input class="button" id="btnsearch" value="Search" type="button"style="background-color: Blue" onclick="fnrequiredvalue();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="window.location='../Reports/Downloadfile.aspx?Heading=Student Details&Column=4'" />
                    <input class="button btn-danger" id="Button1" value="Clear" type="button" onclick="ClearForm();" />
                    <%--<input class="button" id="btnsubmit" value="Generate" type="button" onclick="fngetdataforEntry();" />--%>&nbsp;
                </td>
            </tr>
        </table>
        <br />
        <br />
        <div style="display: none; background-color: Silver; font-weight: bold; font-size: larger;"
            id="dvheader" align="left">
            STUDENT DETAILS
        </div>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr align="center">
                <td style="width: 5%; font-weight: bold;">
                    SR
                </td>
                <td style="width: 5%; font-weight: bold;">
                    RN
                </td>
                <td style="width: 5%; font-weight: bold;">
                    Code
                </td>
                <td style="width: 25%; font-weight: bold;">
                    Name
                </td>
                <td style="width: 5%; font-weight: bold;">
                    GR No
                </td>
                <td style="width: 5%; font-weight: bold;" align="center">
                    Date
                </td>
                <td style="width: 10%; font-weight: bold;">
                    STD
                </td>
                <td style="width: 5%; font-weight: bold;">
                    Status
                </td>
                <td style="width: 15%; font-weight: bold;">
                    View Details
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
