<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="OtherPendingReport.aspx.cs" Inherits="Reports_OtherPendingReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script type="text/javascript">

        $(document).ready(function () {
            debugger;
            
             $('#excel_div').hide();
             $('#trfeetxt').hide();
   $('#trother').show();

            $('#wait').hide();
            GetAcadmicyear();

            var d = new Date();
            //var n = (d.getMonth()+1);
            var n = 5;
            $('#ddlmonth').val(n);
            $('#ddlbatch').focus();
            fngetbatchcode("4");           
              
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });

            $('#ddlclass').bind("change", function () {
                debugger;
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    if ($(this).val() != "0") {
                        fngetDivison( $('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                        // fnGetAdditionalFees($('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text());
                    }
                }
                if ($('input[name=radiobutton]:checked').val() == "2") {
                debugger;
                    if ($(this).val() != "0") {
                        fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                        fnGetOtherFees($('#ddlacadmicyear option:selected').val(), $('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text());
                    }
                }
                else {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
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
                $('#chkselectallindivial').bind('change', function (e) {
                    var a;
                    var cnt = $('input[class="checkbox2"]:checked').length;
                    if ($("#chkselectallindivial").is(':checked')) {
                        $('input[class="checkbox2"]').attr("checked", "checked");

                    }
                    else {
                        $('input[class="checkbox2"]').attr("checked", false);
                    }
                });
            });
            $('#txtapplicant').bind('keydown', function (e) {
                if ($('#txtapplicant')[0].value > 0) {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        fngetStudentCode($('#txtapplicant')[0].value);
                    }
                }
            });
            $('#ddlfeetype').bind("change", function () {
                debugger;
                if ($(this).val() == "14") {

                    $('#ddladditionaltype').show();
                    $('#txtadditionaltype').show();
                    fnGetadditionalFees($('#ddlacadmicyear option:selected').val(), $('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text());
                }
                else {
                    $('#ddladditionaltype').hide();
                    $('#txtadditionaltype').hide();
                }
            });
              $('#ddlacadmicyear').bind("change", function () {
                debugger;
                getadditiontype();
            });
            $('#trfee1').show();
          //  $('#tdmonth').show();
          //  $('#tdmonthname').show();
            $('input[name="radiobutton"]:checked').val() == "1";
        //getadditiontype();
        });
//          $('#ddlacadmicyear').change( 
//          getadditiontype();
//          );
    
        function OnRadioClick(ratio) {
            debugger;
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#ddlother').val("0");
            $('#ddlfeetype').val("0");
            $('#btnsubmit').attr('disabled', false);
            deleteRow('table2');
            deleteRow('autocompleteTable');
            deleteRow('table3');
            $('#ddladditionaltype').hide();
            $('#txtadditionaltype').hide();


            if (ratio.value == 1) {

                $('#ddlbatch').focus();
                $('#trfee').hide();
                $('#trfeetxt').hide();
                $('#trother').hide();
                $('#trfee1').show();
              //  $('#tdmonth').show();
             //   $('#tdmonthname').show();
                $('#txtapplicant')[0].value = "YYY";
                $('#table2').hide();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#ddlfeetype').val("0");
                $('#ddlother').val("0");
                $('#btnsubmit').attr('disabled', false);
                $('#autocompleteTable').show();
                deleteRow('autocompleteTable');
                $('#table2').hide();
                $('#table3').hide();
                $('#txtname')[0].value = "";

            }
            else if (ratio.value == 2) {

                $('#ddlbatch').focus();
                $('#trfee').hide();
                $('#trfeetxt').hide();
                $('#trother').show();
                $('#trfee1').hide();
              //  $('#tdmonth').hide();
               // $('#tdmonthname').hide();
                $('#txtapplicant')[0].value = "YYY";
                deleteRow('table2');
                $('#table2').show();
                $('#autocompleteTable').hide();
                $('#table3').hide();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#ddlfeetype').val("0");
                $('#ddlother').val("0");
               // $('#txtname')[0].value = "";
            }
            else if (ratio.value == 3) {
                $('#ddlbatch').focus();
                $('#trfee').show();
                $('#trfeetxt').show();
                $('#trother').hide();
                $('#trfee1').show();
              //  $('#tdmonth').show();
              //  $('#tdmonthname').show();
                $('#txtapplicant')[0].value = "YYY";
                $('#table3').show();
                deleteRow('table3');
                $('#table2').hide();
                $('#autocompleteTable').hide();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#ddlfeetype').val("0");
                $('#ddlother').val("0");
                $('#txtname')[0].value = "";
                $('#ddladditionaltype').hide();
                $('#txtadditionaltype').hide();



            }
        }
        //        function GetOtherType(selectedval) {
        //            debugger;
        //        $.ajax({
        //            type: "POST",
        //            url: "OtherPendingReport.aspx/GetOtherType",
        //            data: "{}",
        //            contentType: "application/json; charset=utf-8",
        //            dataType: "json",
        //            success: function(msg) {
        //                if (msg.d.length > 0) {
        //                    $('#ddlother').get(0).options.length = 0
        //                    $('#ddlother').get(0).options[0] = new Option("Select", "0");
        //                    $.each(msg.d, function(index, item) {
        //                        $('#ddlother').get(0).options[$('#ddlother').get(0).options.length] = new Option(item.strClass, item.Class);
        //                    });
        //                    $('#ddlother').bind("change", function () {
        //                        if ($(this).val() != "0") {
        //                            $('#ddlother').focus();
        //                        }
        //                    });
        //                    $('#ddlother').val(selectedval);
        //                    $('#ddlother').focus();
        //                }
        //                else {
        //                    jAlert('Please create other type master', 'Information Message', function(r) {
        //                        $('#ddlother').focus();

        //                    });
        //                }
        //            },
        //            error: function(msg) {
        //                jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
        //                    $('#ddlother').focus();
        //                });
        //                return;
        //            }
        //        });
        //    }   
          function getadditiontype() {
        debugger;
            $.ajax({
                type: "POST",
//                data: "{type:'" + $('input[name="ddlacadmicyear"]:checked').val() + "'}",
                   data: "{type:14}",
                url: "OtherPendingReport.aspx/additiontype",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                debugger;
                    if (msg.d.length > 0) {
                        $('#ddlother').children('option').remove();
                      
                        $("#ddlother").append('<option value="0">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {                            
                            $('#ddlother').append("<option value="+msg.d[i].ID+">" + (msg.d[i].AdditionalFeeTypeStr).toUpperCase() + "</option>")
                        }
                        
                        }
                    else {
                        jAlert('First Create Master', 'Information Message', function (r) {

                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }

            });
        }
        function GetAcadmicyear() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "OtherPendingReport.aspx/GetAcadmicyear",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlacadmicyear").empty();
                    $("#ddlacadmicyear").append("<option value='0'>SELECT</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlacadmicyear").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                   
                    });
                },
              
            });
        
        }

        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });

        }
        function fngetdata() {
            debugger;
            if ($('#ddlacadmicyear')[0].value == "0" || $('#ddlacadmicyear')[0].value.toUpperCase() == "SELECT") {
                jAlert('Please Select Acadmic year', 'Information Message', function (r) {
                    $('#ddlacadmicyear').focus();
                });
                return;
            }
            var data = "", urldata;
           
                data = "{Academic_year:'" + $('#ddlacadmicyear option:selected').val() + "', batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Applicant: '" + $('#txtapplicant')[0].value + "',other:'" + $('#ddlother option:selected').text() + "' ,other_id:'" + $('#ddlother option:selected').val() + "',report_type:'" + $('#ddl_report_type option:selected').val() + "'}";
                urldata = "OtherPendingReport.aspx/GetOtherPendingfees";

           

            $('#wait').show();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtexcel').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: data,
                url: urldata,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#excel_div').hide();
                    $('#table2').hide();
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d == "Record Not Found") {
                            jAlert('Record Not Found..', 'Message', function (r) {
                                $('#wait').hide();
                            });
                        }
                        else {
                            $('#table2').empty();
                            $('#table2').show();
                            $('#table2').append(msg.d);
                            $('#wait').hide();
                            $('#btndownload').attr('disabled', false);
                            $('#btnview').attr('disabled', false);
                            $('#txtexcel').attr('disabled', false);
                        }
                    }
                    else {
                        jAlert('Please Contect Adminester..' + msg.d, 'Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#wait').hide();
                }
            });
        }
       // old code
        function fngetdata1() {
            debugger;
            var data = "", urldata;
            //deleteRow('autocompleteTable');
            if ($('input[name=radiobutton]:checked').val() == "1") {
                data = "{Academic_year:'" + $('#ddlacadmicyear option:selected').val() + "', batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Applicant: '" + $('#txtapplicant')[0].value + "',DropMonth:'" + $('#ddlmonth').val() + "'}";
                urldata = "OtherPendingReport.aspx/GetPendingfees";
            }
            else if ($('input[name=radiobutton]:checked').val() == "2") {
                data = "{Academic_year:'" + $('#ddlacadmicyear option:selected').val() + "', batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Applicant: '" + $('#txtapplicant')[0].value + "',other:'" + $('#ddlother option:selected').text() + "' ,other_id:'" + $('#ddlother option:selected').val() + "',report_type:'" + $('#ddl_report_type option:selected').val() + "'}";
                urldata = "OtherPendingReport.aspx/GetOtherPendingfees";

            }
            else {
                if ($('#ddlfeetype option:selected').val() == 4 && $('#ddlmonth')[0].value >= 6 && $('#ddlmonth')[0].value <= 10) {
                    jAlert('Please select appropriate term', 'Information Message', function (r) {

                    });
                    deleteRow('table3');
                    return;

                }

                data = "{Academic_year:'" + $('#ddlacadmicyear option:selected').val() + "', batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Applicant: '" + $('#txtapplicant')[0].value + "',fees:'" + $('#ddlfeetype').val() + "',DropMonth:'" + $('#ddlmonth').val() + "'}";
                urldata = "OtherPendingReport.aspx/GetIndividualPendingfees";

            }

            $('#wait').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                //data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Applicant: '" + $('#txtapplicant')[0].value + "',DropMonth:'" + $('#ddlmonth').val() + "'}",
                //url: "OtherPendingReport.aspx/GetPendingfees",
                data: data,
                url: urldata,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                //showdownload();
                 $('#excel_div').show();
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    deleteRow('autocompleteTable');
                                    if ($('#ddlmonth').val() >= 6 && $('#ddlmonth').val() <= 10) {
                                        $('#termfee1').show();
                                        $('#termfee2').hide();
                                        $('#wait').hide();
                                    }
                                    else {
                                        $('#termfee2').show();
                                        $('#termfee1').show();
                                        $('#wait').hide();
                                    }
                                    addTableRow('#autocompleteTable', msg);
                                    $('#autocompleteTable').show();
                                }
                                else if ($('input[name=radiobutton]:checked').val() == "2") {
                                    deleteRow('table2');
                                    addTableRowother('#table2', msg);
                                    $('#table2').show();
                                    $('#wait').hide();
                                }
                                else {
                                    deleteRow('table3');
                                    addTableRowindividual('#table3', msg);
                                    $('#table3').show();
                                    $('#wait').hide();
                                }

                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                //							$('#btnsubmit').attr('disabled','disabled');
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    $('#wait').hide();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
               /// showdownload();
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function addTableRow(jQtable, msg) {
            $('#btnaddmobile').show();
            $('#btnaddemail').show();
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var Totalfee = 0, examfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                debugger;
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
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:21%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].uniform;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].BookName;
                                tds += "</td>";
                                break;
                            case 6:
                                if ($('#ddlmonth')[0].value >= 6 && $('#ddlmonth')[0].value <= 10) {
                                    tds += "<td style='width:5%;'align='right' >";
                                    tds += msg.d[z].TermFee1.toFixed(2);
                                    tds += "</td>";

                                }
                                else {
                                    tds += "<td style='width:5%;'align='right' >";
                                    tds += msg.d[z].TermFee1.toFixed(2);
                                    tds += "</td>";

                                    tds += "<td style='width:5%;'align='right' >";
                                    tds += msg.d[z].TermFee2.toFixed(2);
                                    tds += "</td>";

                                }
                                break;

                            case 7:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].string_array[2];
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].GrandTotal.toFixed(2);
                                Totalfee += msg.d[z].GrandTotal;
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
            jQtable.each(function () {
                debugger;
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    debugger;
                    switch (i) {
                        case 1:
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].monthfee).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;
                        case 4:
                            if ($('#ddlmonth')[0].value >= 6 && $('#ddlmonth')[0].value <= 10) {
                                tds += "<td style='width:5%;' align='right' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI).toFixed(2) + "</b>";
                                tds += "</td>";

                            }
                            else {
                                tds += "<td style='width:5%;' align='right' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI).toFixed(2) + "</b>";
                                tds += "</td>";

                                tds += "<td style='width:5%;' align='right' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermII).toFixed(2) + "</b>";
                                tds += "</td>";

                            }

                            break;

                        case 5:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandSchoolfund).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].Grandsport).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandBus).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandDance).toFixed(2) + "</b>";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + Totalfee.toFixed(2) + "</b>";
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
        function addTableRowother(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var Totalfee = 0, examfee = 0;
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
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:21%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StdPassed;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].OTH;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].OtherFee+".00";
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
            jQtable.each(function () {
                $('#btnaddmobile').show();
                $('#btnaddemail').show();
                debugger;
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 1:
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='left' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandAdditionalFee).toFixed(2) + "</b>";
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

        function addTableRowindividual(jQtable, msg) {
            debugger;
            $('#btnaddmobile').show();
            $('#btnaddemail').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var Totalfee = 0, examfee = 0;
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


                    if ($('#ddlfeetype').val() == "4") {
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:21%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</tds>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += $('#ddlfeetype option:selected').text();
                                    break;
                                case 6:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].TermFee2.toFixed(2);
                                    tds += "</td>";
                                    break;
                            }
                        }
                    }
                    if ($('#ddlfeetype').val() == "3") {
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:21%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</tds>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += $('#ddlfeetype option:selected').text();
                                    break;
                                case 6:
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].BookName;
                                    tds += "</td>";
                                    break;
                            }
                        }

                    }
                    if ($('#ddlfeetype').val() == "9") {
                        debugger;
                        for (var i = 0; i < n; i++) {
                            debugger;
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:21%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</tds>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += $('#ddlfeetype option:selected').text();
                                    break;
                                case 6:
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].uniform;
                                    tds += "</td>";
                                    break;
                            }
                        }

                    }
                    if ($('#ddlfeetype').val() == "10") {
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:21%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</tds>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += $('#ddlfeetype option:selected').text();
                                    break;
                                case 6:
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].Source;
                                    tds += "</td>";
                                    break;
                            }
                        }

                    }
                    if ($('#ddlfeetype').val() == "11") {
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:21%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</tds>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += $('#ddlfeetype option:selected').text();
                                    break;
                                case 6:
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].Destination;
                                    tds += "</td>";
                                    break;
                            }
                        }

                    }
                    if ($('#ddlfeetype').val() == "12") {
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:21%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</tds>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += $('#ddlfeetype option:selected').text();
                                    break;
                                case 6:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].InstallmentFee.toFixed(2);
                                    tds += "</td>";
                                    break;
                            }
                        }

                    }
                    if ($('#ddlfeetype').val() == "20") {
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:21%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</tds>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += $('#ddlfeetype option:selected').text();
                                    break;
                                case 6:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].TermFee1.toFixed(2);
                                    tds += "</td>";
                                    break;
                            }
                        }

                    }
                    if ($('#ddlfeetype').val() == "13") {
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:21%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</tds>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:5%;'align='left'>";
                                    tds += $('#ddlfeetype option:selected').text();
                                    break;
                                case 6:
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].ExamType;
                                    tds += "</td>";
                                    break;
                            }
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
            jQtable.each(function () {
                debugger;
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                if ($('#ddlfeetype').val() == "4") {
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 1:
                                tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                                tds += "</td>";
                                break;


                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermII).toFixed(2) + "</b>";
                                tds += "</td>";
                                break;

                        }
                    }
                }
                if ($('#ddlfeetype').val() == "3") {
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 1:
                                tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer).toFixed(2) + "</b>";
                                tds += "</td>";
                                break;
                        }
                    }
                }
                if ($('#ddlfeetype').val() == "9") {
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 1:
                                tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].monthfee).toFixed(2) + "</b>";
                                tds += "</td>";
                                break;
                        }
                    }
                }
                if ($('#ddlfeetype').val() == "10") {
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 1:
                                tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandDance).toFixed(2) + "</b>";
                                tds += "</td>";
                                break;
                        }
                    }
                }
                if ($('#ddlfeetype').val() == "11") {
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 1:
                                tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandBus).toFixed(2) + "</b>";
                                tds += "</td>";
                                break;
                        }
                    }
                }
                if ($('#ddlfeetype').val() == "12") {
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 1:
                                tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandSchoolfund).toFixed(2) + "</b>";
                                tds += "</td>";
                                break;
                        }
                    }
                }
                if ($('#ddlfeetype').val() == "20") {
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 1:
                                tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI).toFixed(2) + "</b>";
                                tds += "</td>";
                                break;
                        }
                    }
                }
                if ($('#ddlfeetype').val() == "13") {
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 1:
                                tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += "<b>" + (msg.d[msg.d.length - 1].Grandsport).toFixed(2) + "</b>";
                                tds += "</td>";
                                break;
                        }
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


        //        function ShowmodaldialogueBox() {
        //            $.ajax({
        //                type: "POST",
        //                data: "{month: '" + $('#ddlmonth option:selected').val() + "'}",
        //                url: "OtherPendingReport.aspx/ViewFile",
        //                contentType: "application/json;charset=utf-8",
        //                dataType: "json",
        //                success: function () {
        //                    window.open('../reports/ReportViewer.aspx?FileName=AllFeePendingRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        //                },
        //                error: function () {
        //                    $('#btndownload').attr('disabled', 'disabled');
        //                    $('#btnview').attr('disabled', 'disabled');
        //                }
        //            });
        //        }

        //            function ShowmodaldialogueBox() {
        //                debugger;
        //                           var data = "", urldat;

        //                $.ajax({
        //                    type: "POST",
        //                    data: "{pendingfeetype:'" + $('input[name="radiobutton"]:checked').val() + "'}",
        //                    url: "OtherPendingReport.aspx/ViewFile",
        //                    contentType: "application/json;charset=utf-8",
        //                    dataType: "json",
        //                    success: function () {
        //                        debugger;
        //                        if ($('input[name="radiobutton"]:checked').val() == "1") {
        //                            window.open('../reports/ReportViewer.aspx?FileName=AllFeePendingRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

        //                        }
        //                        if ($('input[name="radiobutton"]:checked').val() == "2") {
        //                            window.open('../reports/ReportViewer.aspx?FileName=OtherPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        //                        }
        //                        if ($('input[name="radiobutton"]:checked').val() == "3") {
        //                            window.open('../reports/ReportViewer.aspx?FileName=IndividualpendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        //                        }
        //                    },
        //                    error: function () {
        //                        $('#btndownload').attr('disabled', 'disabled');
        //                        $('#btnview').attr('disabled', 'disabled');
        //                    }
        //                });
        //            
        //                        }       



        function ShowmodaldialogueBox() {
            debugger;
//            var data = "", urldat;
//            if ($('input[name="radiobutton"]:checked').val() == "1") {
//                data = "{pendingfeetype:'" + $('input[name="radiobutton"]:checked').val() + "',feetype:'" + $('#ddlfeetype').val() + "'}";
//                urldat = "OtherPendingReport.aspx/ViewFile";
//            }
//            else if ($('input[name="radiobutton"]:checked').val() == "2") {
//                data = "{pendingfeetype:'" + $('input[name="radiobutton"]:checked').val() + "',feetype:'" + $('#ddlfeetype').val() + "'}";
//                urldat = "OtherPendingReport.aspx/ViewFile";
//            }
//            else if ($('input[name="radiobutton"]:checked').val() == "3") {
//                data = "{pendingfeetype:'" + $('input[name="radiobutton"]:checked').val() + "',feetype:'" + $('#ddlfeetype').val() + "'}";
//                urldat = "OtherPendingReport.aspx/ViewFile";
//            }
            $.ajax({
                type: "POST",
                data: "{}",
//                url: urldat,
                url:  "OtherPendingReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    if ($('input[name="radiobutton"]:checked').val() == "1") {
                        window.open('../reports/ReportViewer.aspx?FileName=AllFeePendingRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                    }
                    if ($('input[name="radiobutton"]:checked').val() == "2") {
                        window.open('../reports/ReportViewer.aspx?FileName=OtherPendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    }
                    if ($('input[name="radiobutton"]:checked').val() == "3") {
                        window.open('../reports/ReportViewer.aspx?FileName=IndividualpendingfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    }
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
        //        function Clear() {
        //            $('#ddlbatch').val("0");
        //            $('#ddlclass').val("0");
        //            $('#ddldivision').val("0");
        //            $('#txtapplicant')[0].value = "YYY";
        //            deleteRow('autocompleteTable'); 
        //            $('#autocompleteTable').show();
        //        }
//                function getdeatils() {
//                    debugger;
//                  
//                    window.location = 'Downloadfile.aspx/NormalExcelFilePendingALL?Heading=All Fee Pending Register&Name=FeePending';

//                    }
                    function getdeatils() {
                    debugger;
            if ($('input[name="radiobutton"]:checked').val() == "1")
                window.location = 'OtherPendingReport.aspx/NormalExcelFilePendingALL?Heading=Pending Fee Register&Name=FeePending';
            else if ($('input[name="radiobutton"]:checked').val() == "3")
                 window.location = 'OtherPendingReport.aspx/NormalExcelFilePendingInd?Heading=Individual Pending Fee Register&Name=FeePendingInd';
            else if ($('input[name="radiobutton"]:checked').val() == "2")
                 window.location = 'OtherPendingReport.aspx/NormalExcelFilePendingOther?Heading=Other Pending Fee Register&Name=FeePendingOther';
            

                }
                function getdeatils_customise() {
                    debugger;
           
                window.location = 'OtherPendingReport.aspx/FeePendingOther_CUSTOMISE?Heading=Pending Fee Register&Name=FeePending';
          
            

                }
                 function showdownload() {

            $('#wait').show();
            debugger;
            window.location = 'OtherPendingReport.aspx/FeePending_CUSTOMISE?Heading=Other Pending Fee Register&Name=FeePending_CUSTOMISE';

            $('#wait').hide();
        }
        function showdownload2() {

            $('#wait').show();
            debugger;
            window.location = 'OtherPendingReport.aspx/feechart_CUSTOMISE?Heading=Other Fee chart Register&Name=feechart_CUSTOMISE';

            $('#wait').hide();
        }
        function showdownload3() {

            $('#wait').show();
            debugger;
            window.location = 'OtherPendingReport.aspx/paidfee_CUSTOMISE?Heading=Other Fee paid Register&Name=paidfee_CUSTOMISE';

            $('#wait').hide();
        }



        function fnGetOtherFees(acdmicyear,batch, classnam) {
            debugger;

            $.ajax({
                type: "POST",
                url: "OtherPendingReport.aspx/GetOtherFees",
                data: "{Academic_year: '" +acdmicyear+ "', Batchcode:'" + batch + "',Classname:'" + classnam + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length == 0) {
                        jAlert('Please create other fee master.', 'Information Message', function (r) {
                            $('#ddlother').get(0).options.length = 0
                            $('#ddlother').get(0).options[0] = new Option("Select", "0");

                        });
                        return;
                    }
                    else {
                        $('#ddlother').get(0).options.length = 0
                        $('#ddlother').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlother').get(0).options[$('#ddlother').get(0).options.length] = new Option(item.Remark1, item.ID);
                        });

                        $('#ddldivision').focus();


                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddlother').focus();
                    });
                    return;
                }
            });
        }
        function fnGetadditionalFees(batch, classnam) {
            debugger;

            $.ajax({
                type: "POST",
                url: "OtherPendingReport.aspx/GetAdditionalfees",
                data: "{Academic_year: '" + $('#ddlacadmicyear option:selected').val() + "', batchcode:'" + batch + "',ClassID:'" + classnam + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length == 0) {
                        jAlert('Please create additional fee master.', 'Information Message', function (r) {
                            $('#ddladditionaltype').get(0).options.length = 0
                            $('#ddladditionaltype').get(0).options[0] = new Option("Select", "0");

                        });
                        return;
                    }
                    else {
                        $('#ddladditionaltype').get(0).options.length = 0
                        $('#ddladditionaltype').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddladditionaltype').get(0).options[$('#ddladditionaltype').get(0).options.length] = new Option(item.Remark1, item.ID);
                        });

                        $('#ddladditionaltype').focus();


                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddlother').focus();
                    });
                    return;
                }
            });
        }
        function addmobile(tableID, isCheck) {
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var phn = "";
                for (var i = 0; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var phnid = "#hiddenphn_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "OtherPendingReport.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();

                            //window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }
        function addemail(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var email = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var eid = "#hiddeemail_" + array[1];
                            var eno = $(eid)[0].value;
                            if (eno.length > 5) {
                                if (email == "")
                                    email = eno;
                                else {

                                    email = email + "," + eno;
                                }
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "OtherPendingReport.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'Information MESSAGE', function (r) {
                                });
                            }
                            else
                                fnGetMailPage();
                            //window.open("../EMAIL/Send_MAIL.aspx");

                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
    </script>
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a><a id="myfancymail" style="display: none;" href="../SMS/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Other Pending Fees Report </span>
    <div class="header" style="color: FloralWhite;padding-left:0px; display:none;">
    <center>
       <%-- <input type="radio" value="1" id="rbtallpending" class="inputRadio" onclick="OnRadioClick(this);"
             name="radiobutton" />&nbsp;&nbsp;Pending Fees&nbsp;&nbsp;
            <input type="radio" value="3" id="rbtindividual" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;Individual Pending Fees&nbsp;&nbsp;--%>
        <input style=" display:none;" checked="checked" type="radio" value="2" id="rbtotherpending" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;Other Pending Fees&nbsp;&nbsp;
        </center>
    </div>
    <div class="form">
        <table class="data-table" id="table1"  style="width: 900PX">
            <tr>
             <td></td>   <td align="right" class="Label" >
                    Academic Year
                </td>
                <td >
                    <select  name="ddlacadmicyear" id="ddlacadmicyear"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                
                <td align="right" class="Label" >
                    Section
                </td>
                <td >
                    <select id="ddlbatch"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td></td> 
            </tr>
            <tr> <td></td>
                <td align="right" class="Label" >
                    Standard
                </td>
                <td >
                    <select id="ddlclass" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
      
                <td align="right" class="Label">
                    Division
                </td>
                <td >
                    <select id="ddldivision"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
           <td></td>
            </tr>
            <tr>
             <td></td> 
                <td align="right" class="Label" >
                    Student Code
                </td>
                <td >
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" />
                </td>
                

                <td align="right" class="Label" style="display:none; id="tdmonth">
                    Month
                </td>
                <td style=" display:none; width: 35%"  id="tdmonthname">
                    <select class="form-control input-sm" id="ddlmonth" >
                        <option value="6">June</option>
                        <option value="7">July</option>
                        <option value="8">August</option>
                        <option value="9">September</option>
                        <option value="10">October</option>
                        <option value="11">November</option>
                        <option value="12">December</option>
                        <option value="1">January</option>
                        <option value="2">February</option>
                        <option value="3">March</option>
                        <option value="4">April</option>
                        <option value="5">May</option>
                    </select>
                </td>
                
                <td  id="trfee"  align="right" class="Label"  style="display:none;">
                    Fees Type
                </td>
                <td  id="trfeetxt"  style="width: 35%">
                    &nbsp;<select class="form-control input-sm" id="ddlfeetype" >
                        <option value="0">SELECT</option>
                        <option value="9">TUITION</option>
                        <option value="3">COMPUTER</option>
                        <option value="20">TERM-I</option>
                        <option value="4">TERM-II</option>
                        <option value="12">INSTALLMENT</option>
                        <option value="11">BUS</option>
                        <option value="10">DAY BOARDING</option>
                        <option value="13">EXAM</option>
                    </select>
                </td>
                 <td></td> 
            </tr>
            <tr style="display: none;">
                
                
                <td  colspan="2">
                   
                </td>
            </tr>
            
            <tr id="trother" style="display: none;">
             <td></td> 
                <td align="right" class="Label" >
                    Other Type
                </td>
                <td style="width: 15%">
                    <select id="ddlother"  class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                
                <td align="right" class="Label" >
                    REPORT TYPE
                </td>
                <td >
                    <select id="ddl_report_type"  class="form-control input-sm">
                        <option value="0">ALL</option>
                         <option value="2">PART PAID</option>
                        <option value="3">UNPAID</option>
                      
                    </select>
                </td>
                 <td></td> 
            </tr>
            <tr> <td></td> 
                <td colspan="9" align="center" >
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                   <input class="button" id="txtexcel" value="Excel" type="button" disabled="disabled" onclick="showdownload();" />
                                           
                    
                    
                    <input type="button" value="Clear" class="btn btn-danger" id="btnclear" onclick="OnRadioClick(0);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
                 <td></td> 
            </tr>
             </table>
            <div id="excel_div" style="text-align:center" >
             <ol>
             <input class="button" id="excel_pending" value="Excel_Pending_Fees" type="button" onclick="showdownload();" />
             <input class="button" id="excel_fee_chart" value="Excel_Fee_Chart" type="button" onclick="showdownload2();"/>
            <input class="button" id="excel_paid_fee" value="Excel_Fee_Paid" type="button" onclick="showdownload3();"/> 
             </ol>
             </div>
              
            
       
        <div style="overflow: auto">
            <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
                <tr>
                    <td style="width: 5%;" align="center">
                        <input id="chkselectall" type="checkbox" />
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%;">
                        <b>Sr No</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 19%;">
                        <b>Student Name</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%;">
                        <b>Roll No</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%;">
                        <b>Class-Div</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%;">
                        <b>Tuition</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%;">
                        <b>Computer</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%; display: none" id="termfee1">
                        <b>Term I</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%; display: none" id="termfee2">
                        <b>Term II</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%;">
                        <b>Installment</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%;">
                        <b>Exam</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%;">
                        <b>Bus</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%;">
                        <b> Day Boarding</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%;">
                        <b>Total Pending</b>
                    </td>
                </tr>
            </table>
            <table id="table2" class="table table-condensed table-bordered data-table" style="width: 100%;
                display: none;">
                <tr>
                    <td style=" color:Blue;font-weight:bold; width: 5%">
                        <b>Sr No</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 20%">
                        <b>Student Name</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%">
                        <b>Roll No</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%">
                        <b>Class-Div</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%">
                        <b>Other Type</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 20%">
                        <b>Other Fees Pending</b>
                    </td>
                </tr>
            </table>
            <table id="table3" class="table table-bordered table-condensed data-table" style="width: 100%;
                display: none;">
                <tr>
                    <td style="width: 5%;" align="center">
                        <input id="chkselectallindivial" type="checkbox" />
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%">
                        <b>Sr No</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 20%">
                        <b>Student Name</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%">
                        <b>Class-Div</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%">
                        <b>Student Code</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 5%">
                        <b>Roll No</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%">
                        <b>Fees Type</b>
                    </td>
                    <td style="color:Blue;font-weight:bold;width: 10%">
                        <b>Total Pending</b>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%;
        z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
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

