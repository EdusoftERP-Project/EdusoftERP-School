<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StudentRetrival.aspx.cs" Inherits="RecordRetrieval_StudentRetrival"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
      <link rel="stylesheet" href="css/bootstrap.min.css" />
    <script type="text/javascript" src="Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="Javascript/jquery.alerts.js"></script>
    <link rel="stylesheet" type="text/css" href="App_Themes/jquery.alerts.css" />
    <link href="bower_components/style.css" rel="stylesheet" type="text/css" />
     <link rel="stylesheet" href="css/font-awesome.min.css">
    <script src="Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        $(document).ready(function() {
            var $jq = jQuery.noConflict();
            $('#txtstudentcode').focus();
            $("#dateofjoining").mask("99/99/9999", { placeholder: "dd/mm/yyyy" });
            $("#dateofjoining").blur(function() {
                return validateDate($("#dateofjoining")[0].value, $("#dateofjoining"));
            });

            $('#txtgprnumber').bind('keyup', function(e) {
                if (LTrim($('#txtgprnumber')[0].value) != "") {
                    if ($('#txtgprnumber')[0].value.length >= 1) {
                        fngetgrnumber();
                    }
                }

            });
            $('#txtname').bind('keyup', function(e) {
                if (LTrim($('#txtname')[0].value) != "") {
                    if ($('#txtname')[0].value.length >= 1) {
                        fngetName();
                    }
                }
            });
            $('#txtadmissionformno').bind('keyup', function(e) {
            if (LTrim($('#txtadmissionformno')[0].value) != "") {
                if ($('#txtadmissionformno')[0].value.length >= 1) {
                        fngetadmissionformno();
                    }
                }
            });
            $('#txtsurname').bind('keyup', function(e) {
                if (LTrim($('#txtsurname')[0].value) != "") {
                    if ($('#txtsurname')[0].value.length >= 1) {
                        fngetSurName();
                    }
                }
            });
        });
        $('#txtstudentcode').bind('keyup', function(e) {
            if (LTrim($('#txtstudentcode')[0].value) != "") {
                if ($('#txtstudentcode')[0].value.length >= 1) {
                    fngetStudentCode();
                }
            }
        });

        //              $("#dateofjoining").mask("99/99/9999",{placeholder:"mm/dd/yyyy"});
        //                  $("#dateofjoining").blur(function()
        //                  {
        //                            return validateDate($("#dateofjoining")[0].value, $("#dateofjoining"));
        //                   });                                                     

        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {

                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetgrnumber() {
            $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/getgrnumber",
                data: "{grnumber:'" + $('#txtgprnumber')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtgprnumber').autocomplete({ source: msg.d });
                },
                error: function() {
                    jAlert('Error occurred.', 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        function fngetName() {
            $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/getName",
                data: "{name:'" + $('#txtname')[0].value + "'}",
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

        function fngetadmissionformno() {
            $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/getformno",
                data: "{formno:'" + $('#txtadmissionformno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                $('#txtadmissionformno').autocomplete({ source: msg.d });
                },
                error: function() {
                    jAlert('Error occured while fetching details.', 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }


        function fngetSurName() {
            $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/getSurName",
                data: "{surname:'" + $('#txtsurname')[0].value + "'}",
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
        function fngetStudentCode() {
            $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/getStudentCode",
                data: "{studentcode:'" + $('#txtstudentcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtstudentcode').autocomplete({ source: msg.d });
                },
                error: function() {
                    jAlert('Error occurred.', 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        function fnrequiredvalue() {
            var jointdate = $('#dateofjoining')[0].value;
            var gprnumber = $('#txtgprnumber')[0].value;
            var studentname = $('#txtname')[0].value;
            var surname = $('#txtsurname')[0].value;
            var student = $('#txtstudentcode')[0].value;
            var formno = $('#txtadmissionformno')[0].value;
            if (gprnumber == "" && studentname == "" && jointdate == "" && surname == "" && student == "" && formno=="") {
                jAlert('Please enter search value.', 'Information Message', function(r) {
                    $('#txtgprnumber').focus();
                });
                return;
            }
            else {
                Getindexdetails();
            }
        }

        function Getindexdetails() {
            deleteRow('autocompleteTable');
            $('#dvheader').hide();
            $.ajax({
                type: "POST",
                url: "StudentRetrival.aspx/Getsearchdetails",
                data: "{gprnumber:'" + $('#txtgprnumber')[0].value + "',studentname:'" + $('#txtname')[0].value + "',jointdate:'" + $('#dateofjoining')[0].value + "',surname:'" + $('#txtsurname')[0].value + "',studentid:'" + $('#txtstudentcode')[0].value + "',admissionformno:'" + $('#txtadmissionformno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#dvheader').show();
                        addTableRow('#autocompleteTable', msg);

                        $('#autocompleteTable').show();
                        $('#btndownload').prop('disabled', null);
                        $('#btndownload').focus()
                        document.body.style.cursor = "default";
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function(r) {
                            $('#txtgprnumber').focus();
                            $('#dvheader').hide();
                            $('#btndownload').attr('disabled', 'disabled');
                            document.body.style.cursor = "default";
                        });
                    }
                }
            });
            $('#btnsearch').prop('disabled', 'disabled');
        }

        //Create table for existing index data
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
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
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].FormNumber;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            
                            case 8:                               
                                if (msg.d[z].Status == "Left-AC")
                                {
                                    tds += "<td style='width:2%;color:red;'align='center' >";
                                    tds += msg.d[z].Status;
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Status == "Left-LC")
                                {
                                    tds += "<td style='width:2%;color:red;'align='center' >";
                                    tds += msg.d[z].Status;
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Status == "Left-LA") {
                                    tds += "<td style='width:2%;color:red;'align='center' >";
                                    tds += msg.d[z].Status;
                                    tds += "</td>";
                                }
                                else
                                {
                                    tds += "<td style='width:2%;color:green;'align='center' >";
                                    tds += msg.d[z].Status;
                                    tds += "</td>";
                                }
                                
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                //            tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox("+msg.d[z].ReceiptNo +");'>View</a></font>";
                                tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ViewAcadmicyeardetails1(" + msg.d[z].StudentCode + ");'>View</a></font>";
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
            $('#txtstudentcode')[0].value = "";
            $('#ddlschooltype').val("0");
            $('#dateofjoining')[0].value = "";
            $('#txtname')[0].value = "";
            $('#txtsurname')[0].value = "";
            $('#txtgprnumber')[0].value = "";
            deleteRow('autocompleteTable');
            $('#txtgprnumber')[0].focus();
            $('#btnsearch').attr('disabled',null);
            $('#btndownload').attr('disabled', 'disabled');
            $('#dvheader').hide();
            $('#txtadmissionformno')[0].value = "";
        }
        function ViewAcadmicyeardetails1(studcode) {
            //  window.open('StudentDetails.aspx?ReceiptNo=1', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

            window.open('../Retrieval/StudentDetails?StudentCode=' + studcode);
        }
        //         function ViewAcadmicyeardetails(studcode) 
        //         {
        //          deleteRow('autocompleteTable');
        //            $('#dvheader').hide();    
        //                $.ajax({
        //                type: "POST",
        //                url: "StudentRetrival.aspx/ViewStudentAcadmicyeardetails",
        //                data: "{gprnumber:'" + $('#txtgprnumber')[0].value + "',studentname:'" + $('#txtname')[0].value + "',jointdate:'" + $('#dateofjoining')[0].value + "',surname:'" + $('#txtsurname')[0].value + "',studentid:'"+$('#txtstudentcode')[0].value+"'}",
        //                contentType: "application/json; charset=utf-8",
        //                dataType: "json",
        //                success: function(msg) {
        //                if (msg.d.length > 0) {                       
        //                       $('#dvheader').show();
        //                        addTableRow('#autocompleteTable',msg);   
        //                        
        //                        $('#autocompleteTable').show();
        //                                $('#btndownload').prop('disabled', null); 
        //                                $('#btndownload').focus()            
        //                                document.body.style.cursor = "default";            
        //                            } 
        //                            else {
        //                                    jAlert('Record not found.', 'Information Message', function(r) {
        //                                    $('#txtgprnumber').focus();
        //                                     $('#dvheader').hide();  
        //                                     $('#btndownload').attr('disabled','disabled' ); 
        //                                    document.body.style.cursor = "default";
        //                                });
        //                          }
        //                }
        //            });
        //            }


        function ShowmodaldialogueBox(Receipt) {

            window.open('StudentDetails.aspx?ReceiptNo=' + Receipt, null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        }

        function fnDownload() {
            window.location = 'Downloadfile.aspx?Heading=StudentRetrival';
        }
       
    </script>

    <input type="hidden" id="hiddenschool" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Retrieval >> Retrieval Details</span>
    <div class="header" style="padding-left:38%;background-color:#20b2aa">
    </div>
    <div class="form">
        <table class="table table-bordered" style="width:90%; margin:0px auto;" id='table'>
            <tr>
                <td style="height: 10px;" colspan="4">
                </td>
            </tr>
            <tr>
                
                <td style="width: 18%;" class="Label" align="right">
                    Admission Form No&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtadmissionformno" class="inputText form-control input-sm" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                </td>
                <td style="display:none; width: 25%;" class="Label" align="right">
                    Date of admission&nbsp;
                </td>
                <td align="left" style="display:none; width:25%;">
                    <input id="dateofjoining" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText  form-control input-sm" />
                </td>
                <td class="Label" style="width: 25%;" align="right">
                    GR Number&nbsp;
                </td>
                <td class="Label" align="left" style="width: 25%;">
                    <input id="txtgprnumber" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText form-control input-sm" />
                </td>
            </tr>
            <tr>
            <td style="width: 18%;" class="Label" align="right">
                    Student Name&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtname" class="inputText  form-control input-sm" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                </td>
               <td class="Label" style="width: 25%;" align="right">
                    Surname&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <input id="txtsurname" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="inputText  form-control input-sm" />
                </td>
                
            </tr>
            <tr>
                <td class="Label" style="width: 25%;" align="right">
                    Student Code&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtstudentcode" class="inputText form-control input-sm" type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                </td>

                

            </tr>
            <tr>
                <td style="width: 10%;" align="center" colspan="4">
                    <input class="btn btn-primary" id="btnsearch" value="Search" type="button" onclick="fnrequiredvalue();" />
                    <%--<input class="btn btn-primary" id="btndownload" value="Download File" type="button" disabled="disabled"
                        onclick="window.location='../Reports/Downloadfile.aspx?Heading=Student Details&Column=4'" />--%>
                    <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" /><%--ClearForm();--%>
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <%--<input class="button" id="btnsubmit" value="Generate" type="button" onclick="fngetdataforEntry();" />--%>
                </td>
            </tr>
        </table>
        <br />
        <div style="display: none; background-color: Silver; font-weight: bold; font-size: larger;"
            id="dvheader" align="left">&emsp;
            Student Details
        </div>
        <table id="autocompleteTable" class="table table-striped table-bordered" style="width: 100%; display: none;">
            <tr align="center" style=" color:Blue;">
                <td style="width: 5%; font-weight: bold;">
                    Sr No
                </td>
                <td style="width: 8%; font-weight: bold;">
                  Student Code
                </td>
                <td style="width: 20%; font-weight: bold;">
                  Student Name
                </td>
                <td style="width: 5%; font-weight: bold;">
                    Class-Div
                </td>
                <td style="width: 8%; font-weight: bold;">
                    Roll Number
                </td>
                <td style="width: 5%; font-weight: bold;">
                    GR No
                </td>
                <td style="width: 5%; font-weight: bold;">
                    Form No
                </td>
                <td style="width: 10%; font-weight: bold;" align="center">
                  Admission Date
                </td>
                
                <td style="width: 5%; font-weight: bold;">
                    Status
                </td>
                <td style="width: 8%; font-weight: bold;">
                    View Details
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
