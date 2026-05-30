<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Alumni_Entry.aspx.cs" Inherits="Entry_Alumni_Entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
    </style>

    <style>
#reportModal {
    display: none;
    position: fixed;
    z-index: 10000;
    left: 0;
    top: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(0,0,0,0.5);
}
.report-content {
    background: white;
    margin: 10% auto;
    padding: 20px;
    border-radius: 8px;
    width: 90%;
    max-width: 70%;
    box-shadow: 0 4px 20px rgba(0,0,0,0.3);
}
#reportTable {
    width: 100%;
    margin-top: 20px;
    border-collapse: collapse;
}
#reportTable th, #reportTable td {
    border: 1px solid #ddd;
    padding: 8px;
    text-align: left;
}
#reportTable th {
    background-color: #f2f2f2;
    font-weight: bold;
}
</style>

 <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />   
   
<%--===============================================================javascript===================================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        setupRealTimeFilter();
        $('#txtapplicant').bind('keydown', function (e) {
            debugger;
            fnApplicant();
        });

        $('#txtSearchAcceession').bind('keydown', function (e) {
             debugger;
            fngetData();
        });
        $('#txtSearchAcceession').bind('keydown', function (e) {
            debugger;
            if (LTrim($('#txtSearchAcceession')[0].value) != "") {
                getFilteredDataByAccession();
            }
        });

        $('#txtbookcodename2').bind('keydown', function (e) {
            if (LTrim($('#txtbookcodename2')[0].value) != "") {
                if ($('#txtbookcodename2')[0].value.length >= 1) {
                    getFilteredData();
                }
            }
        });
        $('#txtadmission').bind('keydown', function (e) {
            if (LTrim($('#txtadmission')[0].value) != "") {
                if ($('#txtadmission')[0].value.length >= 1) {
                    getFilteredData1();
                }
            }
        });

        //        $('#txtapplicant').bind('keydown', function (e) {
        //            debugger;
        //            var key = e.which;
        //            if (key == "13") {

        //                fnGetExistingDetails();
        //            } else { fnGetExistingDetails(); }
        //        });

        $('#autocompleteTable1').hide();
        $('#txtDate')[0].value = fngetDate();
        $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        $('#reportStartDate, #reportEndDate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });
        $('#reportStartDate')[0].value = fngetDate(); $('#reportEndDate')[0].value = fngetDate();
        // Initially DISABLED
        $('.btn-excel').prop('disabled', true);

    });

    $('#chkselectall').bind('change', function (e) {

        var cnt = $('input[class="checkbox1"]:checked').length;
        if ($("#chkselectall").is(':checked')) {
            $('input[class="checkbox1"]').attr("checked", "checked");

        }
        else {
            $('input[class="checkbox1"]').attr("checked", false);
        }


    });
    function setupRealTimeFilter() {
        ['#txtbookcodename2', '#txtSearchAcceession', '#txtadmission', '#txtMobile'].forEach(function (selector) {
            $(selector).off('keyup').on('keyup', debounce(function () {filterTable();}, 300));});
    }

    function debounce(func, wait) {
        var timeout; return function () {clearTimeout(timeout);timeout = setTimeout(func, wait);};
    }
    var noRecordsRowExists = false;
    function filterTable() {
        $('.no-records-row').remove();
        noRecordsRowExists = false;
        var passingYear = $('#txtbookcodename2').val().toLowerCase().trim();
        var studentName = $('#txtSearchAcceession').val().toLowerCase().trim();
        var admissionYear = $('#txtadmission').val().toLowerCase().trim();
        var mobile = $('#txtMobile').val().toLowerCase().trim();
        //console.log('Filtering:', { passingYear, studentName, admissionYear, mobile });
        $('#autocompleteTable1 tr').not(':first').each(function () {
            var row = $(this);
            var cells = row.find('td');
            var yearCell = cells.eq(5).text().trim().toLowerCase();
            var nameCell = cells.eq(3).text().trim().toLowerCase();
            var mobileCell = cells.eq(4).text().trim().toLowerCase();
            var admissionCell = cells.eq(1).text().trim().toLowerCase();

            var showRow = true;

            if (passingYear && yearCell.indexOf(passingYear) === -1) showRow = false;
            if (studentName && nameCell.indexOf(studentName) === -1) showRow = false;
            if (admissionYear && admissionCell.indexOf(admissionYear) === -1) showRow = false;
            if (mobile && mobileCell.indexOf(mobile) === -1) showRow = false;

            row.toggle(showRow);
        });        
        var visibleRows = $('#autocompleteTable1 tr:visible').not(':first').length;
        if (visibleRows === 0 && !noRecordsRowExists) {
            $('#autocompleteTable1 tbody').append(
                '<tr class="no-records-row"><td colspan="12" style="text-align:center;color:red;">No matching records</td></tr>'
            );
            noRecordsRowExists = true;
        }
    }

   
    function OnRadioClick(control) {
        $('#txtbookcodename').hide();
        $('#txtbookcodename2').hide();
        $('#txtadmission').hide();
        $("#btnsubmit").attr("disabled", false);
        $("#txtapplicant")[0].value = "";
        $("#hiddenID")[0].value = "0";
        if (control.value == "1") {  // ADD
            $("#autocompleteTable1").hide();
            $("#table4").hide();
            $("#table2").show();
            $("#table3").show();
            $("#btnsubmit")[0].value = "SUBMIT";
            location.reload();
        }
        else if (control.value == "2") {  // UPDATE
            $('#txtbookcodename2')[0].value = "";
            $('#txtadmission')[0].value = "";
            $('#txtbookcodename').hide();
            $('#txtbookcodename2').show();
            $('#txtadmission').show();
            $("#autocompleteTable1").show();
            $("#table4").show();
            $("#table2").hide();
            $("#table3").hide();
            $("#btnsubmit")[0].value = "UPDATE";
            fnGetAllStudent();
        }
        else if (control.value == "3") {  // REPORT ✅ NEW           
            setTimeout(() => $('#reportModal').show(), 100);  // Modal after table loads
        }
    }
   
    function closeReportModal(event) {
        event.preventDefault();        
        $('#reportTable tbody').empty();
        $('#reportTable').hide();        
        $('#reportStartDate').val('');
        $('#reportEndDate').val('');        
        $('#reportModal').hide();     
        $('#rbtnew').prop('checked', true);
        $('#table2, #table3').show();
        $('#autocompleteTable1, #table4').hide();
        $('#reportStartDate')[0].value = fngetDate(); $('#reportEndDate')[0].value = fngetDate();
    }


    function generateReport(event) {
        event.preventDefault();
        event.stopPropagation();      
        var startDate = $('#reportStartDate').val().trim();
        var endDate = $('#reportEndDate').val().trim();
        if (!startDate || !endDate) {
            jAlert('Please enter both start and end dates', 'Information Message', function (r) {
                $('#reportStartDate').focus();
            });            
            return false; 
        }            
        $.ajax({
            type: "POST",
            url: "Alumni_Entry.aspx/GetReportData",
            data: '{startDate: "' + startDate + '", endDate: "' + endDate + '"}',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                console.log('Response:', msg.d); 
                var reportData = JSON.parse(msg.d || '[]');
                displayReport(reportData);
              
            },
            error: function (xhr, status, error) {
                console.log('AJAX Error:', error);
                $('.btn-excel').prop('disabled', false).text('Excel');
                jAlert('Failed to generate report. Please try again.', 'Error Message', function (r) {
                    $('#reportStartDate').focus();
                });                
            }
        });
    }




    function isDateBetween(rowDate, startDate, endDate) {
        try {           
            function parseDate(dateStr) {
                var parts = dateStr.match(/(\d{2})\/(\d{2})\/(\d{4})/);
                if (parts) {
                    return parseInt(parts[3] + parts[2] + parts[1]);
                }
                return 0;
            }

            var rowNum = parseDate(rowDate);
            var startNum = parseDate(startDate);
            var endNum = parseDate(endDate);

            return rowNum >= startNum && rowNum <= endNum;
        } catch (e) {
            return false;
        }
    }


    function displayReport(data) {
        var tbody = $('#reportTable tbody');
        tbody.empty();

        if (!data || data.length === 0) {
            tbody.append('<tr><td colspan="12" style="text-align:center;color:red;padding:20px;">No records found</td></tr>');
            $('.btn-excel').prop('disabled', true).text('Excel');
        } else {
            $('.btn-excel').prop('disabled', false).text('Excel');
            $.each(data, function (i, row) {
                tbody.append(`
                <tr>
                    <td>${row.Sr || row.sr || i + 1}</td>
                    <td>${row.Date || ''}</td>
                    <td>${row.StudentCode || ''}</td>
                    <td>${row.StudentName || ''}</td>
                    <td>${row.MobileNo || ''}</td>
                    <td>${row.PassingYear || ''}</td>
                    <td>${row.JobTitle || ''}</td>
                    <td>${row.CompanyName || ''}</td>
                    <td>${row.office_adress || ''}</td>
                </tr>
            `);
            });
        }

        $('#reportTable').show();
    }


    function OnRadioClickold(control) {
        $('#txtbookcodename').hide();
        $('#txtbookcodename2').hide();
        $('#txtadmission').hide();
        $("#btnsubmit").attr("disabled", false);
        $("#txtapplicant")[0].value = "";
        $("#hiddenID")[0].value = "0";

        if (control.value == "1") {
            $("#autocompleteTable1").hide();
            $("#table4").hide();
            $("#table2").show();
            $("#table3").show();
            $("#btnsubmit")[0].value = "SUBMIT";
            location.reload();
        }
        else {
            $('#txtbookcodename2')[0].value = "";
            $('#txtadmission')[0].value = "";
            $('#txtbookcodename').hide();
            $('#txtbookcodename2').show();
            $('#txtadmission').show();
            $("#autocompleteTable1").show();
            $("#table4").show();
            $("#table2").hide();
            $("#table3").hide();
            $("#btnsubmit")[0].value = "UPDATE";
            fnGetAllStudent();
        }
    }


    function AssignvalueTextBoxes(item) {
        debugger;
        $('#txtapplicant')[0].value = item.Access;
        $('#txtsurname')[0].value = item.Weight;
        $('#txtname')[0].value = item.Name;
        $('#txtfathername')[0].value = item.FatherName;
        $('#txtadmissionyear')[0].value = item.Date;
        $('#txtmobileno')[0].value = item.SelfMobile;
        $('#txtlandlineno')[0].value = item.Code;
        $('#txtadress')[0].value = item.LocalAddress;
        $('#txtemailid')[0].value = item.Email;
        $('#txtpassingyear')[0].value = item.PassYear;
        $('#txtalternetemailid')[0].value = item.Applicant;
        $('#txtename')[0].value = item.Exam;
        $('#txtduration')[0].value = item.DD;
        $('#txtofficeadress')[0].value = item.Address;
        $('#txtdetails')[0].value = item.Sector_Details;
        $('#txtcontact').value = item.FatherMobile;
    }



    function fnApplicant() {
            $.ajax({
                type: "POST",
                url: "Alumni_Entry.aspx/studentautocomplete",
                data: "{studentcode:'" + $("#txtapplicant")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtapplicant").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtsurname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtfathername')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#txtadmissionyear')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#txtmobileno')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtlandlineno')[0].value = LTrim(RTrim(loc_array[6]));
                            $('#txtemailid')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtadress')[0].value = LTrim(RTrim(loc_array[8]));
                            $('#txtstdyear')[0].value = LTrim(RTrim(loc_array[9]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Error MEssage', function () {
                    });
                }
            });
        }

        function fnGetAllStudent() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Alumni_Entry.aspx/GetStudentList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#autocompleteTable1').show();
                                $('#table4').show();
                                $('#table2').hide();
                                deleteRow('autocompleteTable1');
                                // $('#table2').show();
                                addTableRow('#autocompleteTable1', msg);
                                setTimeout(setupRealTimeFilter, 100);

                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#autocompleteTable1').hide();
                                    $('#table2').show(); $('#autocompleteTable1').hide();
                                    $('#table4').hide(); $('#table3').show();
                                    $('#rbtexisting').attr('checked', null);
                                    $('#rbtnew').prop('checked', 'true'); $("#btnsubmit")[0].value = "Submit";
                                    
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable1').hide();
                    $('#table1').show(); $('#table2').hide();
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                tds += "<td style='width:3%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Datenew;
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Access;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:6%;text-transform:lowercase; 'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].Exam;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].DD;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:4%;' >";
                                tds += "<a href='#' onclick='UpdateRecord(" + msg.d[z].SelfMobile + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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
        //
        function UpdateRecord1(ContactNo) {
            debugger;
            $("#table1").show();
            $("#table2").show();
            $("#table3").show();
            $("#autocompleteTable1").hide();
            $("#table4").hide();
            UpdateRecord2(ContactNo);
        }

        function UpdateRecord(ContactNo) {
            debugger;
            jConfirm('Update?', 'Confirm Action', function (r) {
                if (r) {
                    UpdateRecord1(ContactNo);
                }
            });
        }


        function UpdateRecord2(ContactNo) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{RackName: '" + ContactNo + "'}",
                url: "Alumni_Entry.aspx/EditRack",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    $('#txtapplicant').val(JSON.parse(msg.d)[0].Applicant_type);
                    $("#txtsurname").val(JSON.parse(msg.d)[0].Surname);
                    $('#txtname').val(JSON.parse(msg.d)[0].Name);
                    $('#txtfathername').val(JSON.parse(msg.d)[0].Fathername);
                    $("#txtadmissionyear").val(JSON.parse(msg.d)[0].admissiondate);
                    $('#txtpassingyear').val(JSON.parse(msg.d)[0].passingyear);
                    $('#txtmobileno').val(JSON.parse(msg.d)[0].ContactNo);
                    $("#txtlandlineno").val(JSON.parse(msg.d)[0].landlineno);
                    $('#txtemailid').val(JSON.parse(msg.d)[0].Email);
                    $('#txtalternetemailid').val(JSON.parse(msg.d)[0].alternetemailid);
                    $("#txtadress").val(JSON.parse(msg.d)[0].address);
                    $('#txtename').val(JSON.parse(msg.d)[0].EmpName);
                    $('#txtduration').val(JSON.parse(msg.d)[0].Duration);
                    $("#txtofficeadress").val(JSON.parse(msg.d)[0].office_adress);
                    $('#txtdetails').val(JSON.parse(msg.d)[0].details);
                    $('#txtcontact').val(JSON.parse(msg.d)[0].Mobileno);
                    $('#txtstdyear').val(JSON.parse(msg.d)[0].std);
                    $('#txtremarks').val(JSON.parse(msg.d)[0].remarks);

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
         
    

        //
        function fninsert() {
            debugger;
            if ($("#txtapplicant")[0].value == "") {
                jAlert("Please Enter StudentCode", "Message", function (r) {
                });
            }
            if ($("#txtmobileno")[0].value == "") {
                jAlert('Plaese Enter MobileNo', 'Information Message', function () {
                });
                return false;
            }
                
                var ListDetails = [
               $('#txtapplicant')[0].value,              //0
               $('#txtpassingyear')[0].value,                 //1
               $('#txtalternetemailid')[0].value,          //2
               $('#txtename')[0].value,                     //3
               $('#txtduration')[0].value,            //4
               $('#txtofficeadress')[0].value,  //5
               $('#txtdetails')[0].value,  //6
               $('input[name=radiobutton]:checked').val(),      //7
                    $("#txtsurname")[0].value,   //8
                    $("#txtname")[0].value,   //9
                    $("#txtfathername")[0].value,   //10
                    $("#txtadmissionyear")[0].value,    //11
                    $("#txtmobileno")[0].value,   //12
                    $("#txtlandlineno")[0].value,   //13
                    $("#txtemailid")[0].value,   //14
                   $("#txtadress")[0].value,   //15
                   $("#txtadmissionyear")[0].value,   //16
                   $("#txtlandlineno")[0].value,   //17 
                    $("#txtcontact")[0].value,  //18   
                    $("#txtstdyear")[0].value,
                    $("#txtremarks")[0].value, $("#txtDate")[0].value
                ];

                var jsonText = JSON.stringify({ ilist: ListDetails });
               
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Alumni_Entry.aspx/Insertupdate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Record Insert successfully", "Message", function (r) {
                            $("#btnsubmit").attr("disabled", "disabled");
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "-100") {
                        jAlert("Record Already Exists", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "200") {
                        $("#btnsubmit").attr("disabled", "disabled");
                        jAlert("Record Updated successfully", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "-200") {
                        jAlert("Record Could not be updated", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else {
                        jAlert("Error Occured,Please try again", "Message", function (r) {
                            window.location.reload();
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Loading Error", "Message", function (r) {
                        window.location.reload();
                    });

                }
            });
        }




        function Edit(Email) {
            debugger;
           // var string = control.id.split('_');
            $("#autocompleteTable1").hide();
            $("table4").hide();
            $("#table1").show();
            $("#table2").show();
            $("#table3").show();
            fnGetExistingDetails(Email);
            $("#hiddenID")[0].value = string[0];
            $("#txtemailid")[0].value = string[1];
        }


        function fnGetExistingDetails(Email) {
            debugger;


            var loc_array = $('#txtemailid')[0].value.split('|');
            $('#txtemailid')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "Alumni_Entry.aspx/GetExistingRackDetails",
                data: "{Applicant:'" + Email + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtemailid').focus(); });

                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtemailid').focus(); });
                }
            });
        }


        //searching on updation

        function fngetData1() {
            $.ajax({
                type: "POST",
                url: "Alumni_Entry.aspx/GetDetails1",
                data: "{studentcode:'" + $("#txtSearchAcceession")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "[]") {
                        jAlert('Record Not Found', 'Information Message', function () {
                        });
                    }
                    else {
                        $("#txtSearchAcceession").val(JSON.parse(msg.d)[0].name);
                                          }
                },
                error: function (msg) {
                }
            });
        }

        function fngetData() {
            $.ajax({
                type: "POST",
                url: "Alumni_Entry.aspx/GetDetails",
                data: "{studentcode:'" + $("#txtSearchAcceession")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtSearchAcceession").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtSearchAcceession')[0].value = LTrim(RTrim(loc_array[0]));

                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Error MEssage', function () {
                    });
                }
            });
        }

        function getFilteredDataByAccession() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Alumni_Entry.aspx/GetBookByAccession",
                data: "{Accession: '" + $('#txtSearchAcceession')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    $("#autocompleteTable1").show();
                    $("#autocompleteTable1").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {

                        $("#autocompleteTable1").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Applicant_type + "</td> <td>" + obj.Name + " </td><td>" + obj.ContactNo + "</td><td>" + obj.Email + "</td><td>" + obj.EmpName + "</td><td>" + obj.passingyear + "</td><td>" + obj.admissiondate + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' class='btn btn-info btn-xs' onclick=UpdateRecord('" + obj.ContactNo + "')>Edit</a></td> </tr>");

                                                                                                                                                                                                                                                                                                                                                           // tds += "<a href='#' onclick='UpdateRecord(" + msg.d[z].SelfMobile + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function getFilteredData() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Alumni_Entry.aspx/GetBookByName",
                data: "{bkName: '" + $('#txtbookcodename2')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    $("#autocompleteTable1").show();
                    $("#autocompleteTable1").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        if (msg.d.length > 0) {
                            $("#autocompleteTable1").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Applicant_type + "</td> <td>" + obj.Name + " </td><td>" + obj.ContactNo + "</td><td>" + obj.Email + "</td><td>" + obj.EmpName + "</td><td>" + obj.passingyear + "</td><td>" + obj.admissiondate + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' class='btn btn-info btn-xs' onclick=UpdateRecord('" + obj.ContactNo + "')>Edit</a></td> </tr>");
                        }
                        else
                        {
                          jAlert('Record not found.', 'Information Message', function (r) {
                                });
                                }

                    });
                },
                error: function (msg) {
                    console.log('Error while fetching records..' + msg.d);
                }
            });
        }
        function getFilteredData1() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Alumni_Entry.aspx/admission",
                data: "{Date: '" + $('#txtadmission')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    $("#autocompleteTable1").show();
                    $("#autocompleteTable1").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        if (msg.d.length > 0) {
                        $("#autocompleteTable1").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Applicant_type + "</td> <td>" + obj.Name + " </td><td>" + obj.ContactNo + "</td><td>" + obj.Email + "</td><td>" + obj.EmpName + "</td><td>" + obj.passingyear + "</td><td>" + obj.admissiondate + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' class='btn btn-info btn-xs' onclick=UpdateRecord('" + obj.ContactNo + "')>Edit</a></td> </tr>");
                          }
                        else
                        {
                          jAlert('Record not found.', 'Information Message', function (r) {
                             });
                                }

                    });
                },
                error: function (msg) {
                    console.log('Error while fetching records..' + msg.d);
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
    function exportToExcel() {
        var table = document.getElementById('reportTable');
        var rows = table.querySelectorAll('tr');
        var csv = [];

        for (var i = 0; i < rows.length; i++) {
            var row = [], cols = rows[i].querySelectorAll('td, th');
            for (var j = 0; j < cols.length; j++) {
                row.push(cols[j].innerText);
            }
            csv.push(row.join(','));
        }

        // Download CSV as Excel
        var csvFile = new Blob([csv.join('\n')], { type: 'text/csv' });
        var downloadLink = document.createElement('a');
        downloadLink.download = 'Alumni_Report_' + new Date().toISOString().slice(0, 10) + '.csv';
        downloadLink.href = window.URL.createObjectURL(csvFile);
        downloadLink.click();
    }


</script>

<%--===============================================================Html===================================================================--%>
  <input type="hidden" value="ALUMNI" class="pageHead"  />  
        <input type="hidden" id="hiddenID" enableviewstate="true"/>

<table style="width: 95%;" class="data-table" id="table1" align="center" border="0">
    <tr>
        <td colspan="4" align="center" style="background-color: beige; color: black;">            
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />
            <label for="radioAddition">Add</label>&nbsp;&nbsp;&nbsp;&nbsp;
            
            <input type="radio" value="2" id="rbtexisting" class="radiobutton" name="radiobutton" onclick="OnRadioClick(this);" />
            <label for="radioUpdation">Update</label>                        
            <span style="float: right; margin-left: 30px;">
                <input type="radio" value="3" id="rbtreport" class="radiobutton" name="radiobutton" onclick="OnRadioClick(this);" style="margin-right: 5px;" />
                <span style="color: #ff6b35; font-size: 18px; font-weight: bold;">★ Report</span>
            </span>
        </td>
    </tr>
</table>




     <table style="width: 95%;" class="data-table" id="table2" align="center"
        border="0">
        
         <tr>
            <td  style="vertical-align: middle; text-align: right; font-weight:bold">
              Date :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtDate" placeholder="dd/mm/yyyy"/>
              </td>

         <td  style="vertical-align: middle; text-align: right; font-weight:bold">
             Enrollment No :
            </td>
                <td style="vertical-align: middle; text-align: right;">
            <%--  <input type="text" class="form-control input-sm" id="txtlandlineno"/>--%>
              <input id="txtlandlineno" disabled="disabled" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="10" onkeydown="fnNumericvalidation(this);" style="/*width: 170px;*/">
           
              </td>
          
           </tr>

            <tr>
                <td class="style1" style=" font-weight:bold; width:25%; text-align:right;">
                    Name Student / Code
                </td>
                <td class="style2">
                      <input id="txtapplicant"  onfocus="DoFocus(this);" class="form-control input-sm" />
                </td>
                <td>
                    <input id="txtsurname" disabled="disabled" style="min-width: 200px; " class="form-control input-sm" />
                </td>
                <td>
                    <input id="txtname" disabled="disabled" style="min-width: 200px; " class="form-control input-sm" />
                </td>
                <td>
                    <input id="txtfathername" disabled="disabled" style="min-width: 200px;" class="form-control input-sm" />
                </td>
            </tr>
            <tr style="display:none;">
                <td class="style1" style="padding-left: 2%">
                </td>
                <td class="style2">
                </td>
                <td align="center">
                    SurName
                </td>
                <td align="center">
                    Student Name
                </td>
                <td align="center">
                    Father Name
                </td>
            </tr>

            <tr>
            <td  style="vertical-align: middle; text-align: right; font-weight:bold">
             
            Admission Year :
            </td>
                <td style="vertical-align: middle; text-align: right;">
        <%--      <input type="text" class="form-control input-sm" id="txtadmissionyear"/>--%>
               <input id="txtadmissionyear" disabled="disabled" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="4" onkeydown="fnNumericvalidation(this);" style="/*width: 170px;*/"  />
           
              </td>

                    <td  style="vertical-align: middle; text-align: right; font-weight:bold">
             
            Admission Standard :
            </td>
                <td style="vertical-align: middle; text-align: right;">
        <%--      <input type="text" class="form-control input-sm" id="txtadmissionyear"/>--%>
               <input id="txtstdyear" disabled="disabled" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="4" onkeydown="fnNumericvalidation(this);" style="/*width: 170px;*/"  />
           
              </td>
            
          <td></td>
           </tr>
            <tr>
            <td  style="vertical-align: middle; text-align: right; font-weight:bold">
            Mobile No:
            </td>
                <td style="vertical-align: middle; text-align: right;">
                     <input id="txtmobileno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="10" onkeydown="fnNumericvalidation(this);" style="/*width: 170px;*/">
           
             <%-- <input type="text" class="form-control input-sm" id="txtmobileno"/>--%>
              </td>
               <td  style="vertical-align: middle; text-align: right; font-weight:bold">
              Year of Passing :
            </td>
                <td style="vertical-align: middle; text-align: right;">
<%--              <input type="text" class="form-control input-sm" id="txtpassingyear"/>--%>
                <input id="txtpassingyear" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="4" onkeydown="fnNumericvalidation(this);" style="/*width: 170px;*/" >
           
              </td>
          <td></td>
           </tr>
            <tr>
            <td  style="vertical-align: middle; text-align: right; font-weight:bold">
            Email ID:
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" style="text-transform:lowercase;" disabled="disabled" class="form-control input-sm" id="txtemailid"/>
              </td>
              <td  style="vertical-align: middle; text-align: right; font-weight:bold">
             Alternate Email ID :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" style="text-transform:lowercase;" class="form-control input-sm" id="txtalternetemailid"/>
              </td>
          <td></td>
           </tr>
            <tr>
             <td align="right" style="width: 30%;">
                             Current Residential Address:
                              </td>
                              <td colspan="3" style="/*width: 220px*/">
                               <textarea rows="3" id="txtadress" cols="30" align="left" name="Address" form="usrform" class="form-control input-sm">
                               </textarea>
                              </td>
              <td colspan="3"></td>
           </tr>
           <tr>
               <td colspan="12" style="color:Red;font-size:larger">PROFESSION DETAILS</td>               
           </tr>
            </table>

         <%--   <b style="color:Red;"><U>EMPLOYMENT DETAILS</U></b>--%>
        
             <table style="width: 95%;" class="data-table" id="table3" align="center"
        border="0">

        <tr>
            <td  style="vertical-align: middle; text-align: right; font-weight:bold">
            Profession/Job Title :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtename"/>
              </td>
              <td  style="vertical-align: middle; text-align: right; font-weight:bold">
             Organisation/Company :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtduration"/>
              </td>
          
           </tr>
           <tr>
           
              <td  style="vertical-align: middle; text-align: right; font-weight:bold">
            Industry/Sector :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtdetails"/>
              </td>

                <td  style="vertical-align: middle; text-align: right; font-weight:bold">
            Current Location :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtofficeadress"/>
              </td>
              </tr>
              <tr>
              <td  style="vertical-align: middle; text-align: right; font-weight:bold">
             <%--Contact No :--%>
                  Higher Education :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtcontact"/>
              <%--<input id="txtcontact" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" maxlength="10" onkeydown="fnNumericvalidation(this);" style="/*width: 170px;*/">--%>
           
              </td>
               <td  style="vertical-align: middle; text-align: right; font-weight:bold">
            Achievements/Remark :
            </td>
                <td style="vertical-align: middle; text-align: right;">
              <input type="text" class="form-control input-sm" id="txtremarks"/>
              </td>
           </tr>
           
           <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnsubmit" value="SUBMIT" onclick="fninsert();" />
                <input type="button" class="btn btn-primary btn-sm" id="btnclear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" id="btnexit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
            </table>

              <table class="data-table" id="table4" style="display: none; width:95%;">
            <tr>
                <td style="text-align: right;">                  
                  Passing Year 
                </td>
                <td align="left">
                    <input type="text" id="txtbookcodename" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="display:none;"
                        class="form-control input-sm" />
                    <input type="text" id="txtbookcodename2" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm"  />
                </td>
                <td id="tdbookTitle" style="width:12%;">
                
               Student Name</td>
                <td><input type="text" id="txtSearchAcceession" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
           
            <td style="text-align: right;">Admission Year</td>
              <td><input type="text" id="txtadmission" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                        class="form-control input-sm"  /></td>
                        <td text-align="center">Mobile</td>
              <td><input type="text" id="txtMobile" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                        class="form-control input-sm"  /></td>
            </tr>
        </table>

              <table id="autocompleteTable1" class="data-table" style="width: 95%;">
         
            <tr style="color:Blue;">
                <td style="width: 5%; display :none;">
                    <input id="Checkbox1" type="checkbox" />
                </td>
                <td style="width: 1%; font-weight: bold; font-size: small;">
                    Sr No
                </td>
                <td style="width: 1%; font-weight: bold; font-size: small;">
                    Date
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                   Student Code
                </td>
                <td style="width: 15%; font-weight: bold; font-size: small;">
                    Student Name 
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
              Mobile No.
                </td>
                 <td style="width: 6%; font-weight: bold; font-size: small;">
             Admission Year
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
             Professional/Job Title
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
              Organisation/Company Name
                </td>              
                <td style="width: 4%; font-weight: bold; font-size: small;">
               Edit
                </td>
            </tr>                    
        </table>


    <!-- Report Modal -->
<div id="reportModal">
    <div class="report-content">
        <h3 style="border:solid 1px;background-color:#e3e3d7;border-radius:20px;" align="center">Generate Report</h3>
          <!-- SINGLE ROW LAYOUT -->
    <div class="row" style="margin-bottom:15px;">
        <!-- Start Date - 6 columns -->
          <div class="col-md-2"> </div>
        <div class="col-md-4">
            <label>Start Date:</label>
            <input type="text" id="reportStartDate" placeholder="DD/MM/YYYY" class="form-control input-sm">
        </div>
        
        <!-- End Date - 6 columns -->
        <div class="col-md-4">
            <label>End Date:</label>
            <input type="text" id="reportEndDate" placeholder="DD/MM/YYYY" class="form-control input-sm">
        </div><div class="col-md-2"> </div>
    </div>
        <div class="row">
        <div class="col-md-12 text-center">
            <button type="button" class="btn btn-primary btn-sm" onclick="generateReport(event)">
                <i class="glyphicon glyphicon-list"></i> Get Report
            </button>
            &nbsp;
            <button type="button" class="btn btn-success btn-sm btn-excel" id="excelBtn" onclick="exportToExcel()">
                <i class="glyphicon glyphicon-download"></i> Excel
            </button>
            &nbsp;
            <button type="button" class="btn btn-default btn-sm" onclick="closeReportModal(event)">
                <i class="glyphicon glyphicon-remove"></i> Close
            </button>
        </div>
    </div>
        
        <!-- Report Table -->
        <table id="reportTable" style="display:none;">
            <thead>
                <tr>
                    <th>Sr</th><th>Date</th><th>Student Code</th><th>Student Name</th>
                    <th>Mobile No.</th><th>Passing Year</th><th>Professional/Job Title</th><th>Organisation/Company Name</th><th>Current Location</th>
                </tr>
            </thead>
            <tbody></tbody>
        </table>
    </div>
</div>

          <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: #000000;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>
</asp:Content>

