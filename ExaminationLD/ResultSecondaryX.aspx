<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ResultSecondaryX.aspx.cs" 
Inherits="Document_ResultSecondaryX" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <style>
          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    .style1
    {
        font-size: small;
        color: #000000;
        font-weight: 500;
        font-family: Verdana;
        font-style: normal;
        line-height: normal;
        font-variant: normal;
        text-transform: none;
        height: 20px;
    }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            //           onclickMenu(49);
            //            GetMenuSubmDetails("81");
            debugger;
 
                  $('#ddldivision').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetsem_();

                }
                  });
            fngetbatchcode("3");
          //  fngetbatchcodes_();
            ///fngetbatchcode();
            //  $('#ddlbatch').prop('disabled', 'disabled');
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            //            $("#txtopen").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $("#txtdatet").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });


            $("#txtopen").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtopen")[0].value = fngetDate();

            $("#txtdatet").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdatet")[0].value = fngetDate();


            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        if ($('#txtstudent')[0].value.length >= 1) {
                            fngetStudentCode($('#txtstudent'));
                        }
                    }
                }
            });

            //moti
            var hiddenSection = '<%=Session["Section"]%>';
            var hiddenStudentCode = '<%=Session["StudentCode"]%>';
            var hiddenStandard = '<%=Session["Standard"]%>';
            var hiddenDivision = '<%=Session["Division"]%>';
            var hiddenSemester = '<%=Session["Semester"]%>';
            var hiddenReopenDate  = '<%=Session["ReopenDate"]%>';
            var hiddenDeclaredDate = '<%= Session["DeclaredDate"]%>';
           
            if (hiddenSection != '' && hiddenStudentCode != '' && hiddenStandard != '' && hiddenDivision != '' && hiddenSemester != '' && hiddenDeclaredDate != '' && hiddenReopenDate != '') {
                debugger;
                //masterpage change
                $('.sms-head').hide();
                $('.navbar-inverse').hide();
                $('.abc').hide();
                $('.abc1').hide();
                $('#SpanTitle').hide();
                //end masterpage change
                $('.header').hide();
                $('.moti143').hide();
                $('#table1').hide();
                $('#btnclear').hide();
                $('#btnexit').hide();
                $('#btnSave').show();                
                $('#btndownload').show();
                fnGreesheet(hiddenSection,hiddenStudentCode,hiddenStandard,hiddenDivision,hiddenSemester,hiddenDeclaredDate,hiddenReopenDate);
            }
            //end       
            $('#ddlclass').bind('change', function () {
                debugger;
//                if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
//                    debugger;

//                    $("option[value='2']").remove();
//                    $("option[value='6']").remove();
//                    $("#ddlsemester").append('<option value="3">First Unit Test</option>');
//                    $("#ddlsemester").append('<option value="1">First Semester </option>');
//                    $("#ddlsemester").append('<option value="4">First Preliminary</option>');
//                    $("#ddlsemester").append('<option value="2">Second Preliminary</option>');


//                }
//                else {
//                    $("option[value='4']").remove();
//                    $("option[value='2']").remove();

//                    $("#ddlsemester").append('<option value="2">Second TERM</option>');
//                    $("#ddlsemester").append('<option value="6">Final Report</option>');

//                }
            });







            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    if ($(this).val() == "IX") {
                        // $('#tdCheckBox1').html('Unit Test');

                        $('#tdCheckBox1').html('Unit Test');
                        $('#tdCheckBox2').html('<b>ASSIGNMENT</b>');
                        $('#tdCheckBox3').html('<b>ABILITY</b>');
                        $('#td1').html('<b>ACTIVITY/PRACTICAL</b>');
                        $('#tdCheckBox4').html('<b>INTERNAL</b>');
                        $('#tdCheckBox5').html('<b>Written</b>');
                        $('#tdCheckBox6').html('<b>NA</b>');
                        $('#tdCheckBox7').html('<b>NA</b>');
                        $('#tdCheckBox9').html('<b>INTERNAL</b>');
                    }
                    else if ($(this).val() == "X") {
                        $('#tdCheckBox1').html('<b>OW</b>');
                        $('#tdCheckBox2').html('<b>PRAC/EXP</b>');
                        $('#tdCheckBox3').html('<b>ACT</b>');
                        $('#td1').html('<b>PE</b>');
                        $('#tdCheckBox4').html('<b>OBT</b>');
                        $('#tdCheckBox5').html('<b>HCW</b>');
                        $('#tdCheckBox6').html('<b>UT</b>');
                        $('#tdCheckBox7').html('<b>OTHR</b>');
                        $('#tdCheckBox9').html('<b>Oral</b>');
                    }
                    else {
                        $('#tdCheckBox1').html('<b>DDO</b>');
                        $('#tdCheckBox2').html('<b>OW</b>');
                        $('#tdCheckBox3').html('<b>PE</b>');
                        $('#td1').html('<b>PE</b>');
                        $('#tdCheckBox4').html('<b>ACT</b>');
                        $('#tdCheckBox5').html('<b>PRO</b>');
                        $('#tdCheckBox6').html('<b>UT</b>');
                        $('#tdCheckBox7').html('<b>OTHR</b>');
                        $('#tdCheckBox9').html('<b>Oral</b>');

                    }

                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
          
            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }
                }
            });
            $('#ddlsemester').focus();
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
        });
        function fngetsem_() {
            debugger;
            $.ajax({
                type: "POST",
                url: "ResultSecondaryX.aspx/fngetsem_",
                 data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "',Div:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlsemester').children('option').remove();
                                      $("#ddlsemester").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlsemester").append("<option value ='"+msg.d[i].ID+"'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                        }
                      
                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
        //function fngetbatchcodes_() {
        //    debugger;
        //    $.ajax({
        //        type: "POST",
        //        url: "ResultSecondaryX.aspx/fngetbatchcodes",
        //        data: "{}",
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: function (msg) {
        //            if (msg.d.length > 0 || msg.d[0] != "") {
        //                $('#ddlbatch').children('option').remove();
        //                //                        $("#ddlbatch").append('<option value="0">Select</option>');
        //                for (var i = 0; i < msg.d.length; i++) {
        //                    $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
        //                }
        //                fngetStandard_forresult(msg.d[0].BatchCode);
        //            }


        //        },
        //        error: function (msg) {
        //            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

        //            });
        //            return;
        //        }
        //    });

        //}
        function fngetStandard_forresult(batchcode) {
            $.ajax({
                type: "POST",
                url: "ResultSecondaryX.aspx/fngetStandard_forresult",
                data: "{batchcode: '" + batchcode + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass').children('option').remove();
                        //                        $("#ddlbatch").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option>" + (msg.d[i].strClass).toUpperCase() + "</option>");
                        }
                        /// fngetdivision_forresult(msg.d[0].strClass);
                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
        function fngetdivision_forresult(std) {
            $.ajax({
                type: "POST",
                url: "ResultSecondaryX.aspx/fngetdivision_forresult",
                data: "{std: '" + std + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddldivision').children('option').remove();
                        //                        $("#ddlbatch").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddldivision").append("<option>" + (msg.d[i].Division).toUpperCase() + "</option>");
                        }
                        /// fngetdivision_forresult(msg.d[0].strClass);
                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
        function fngetStudentCodeOnEnter(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                                $('#txtdivision')[0].value = msg.d[0].Division;
                            }
                        }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fngetStudentCode(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByBatch",
                data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#hiddenBatchID')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#txtdivision')[0].value = LTrim(RTrim(loc_array[8]));
                            fngetSubjectCode($('#txtsubjectCode'));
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

        function Doblur(igh)
        {
        }
        var hiddenSection = '<%=Session["Section"]%>';  
        debugger;
        if (hiddenSection != '') {
            {
                function fnGreesheet(hiddenSection,hiddenStudentCode,hiddenStandard,hiddenDivision,hiddenSemester,hiddenDeclaredDate,hiddenReopenDate) {
                    debugger;                
                    $('#wait').show();                               
                    $.ajax({
                        type: "POST",
                        data: "{BatchId:'" + hiddenSection + "',studentCode:'" + hiddenStudentCode + "',standard:'" + hiddenStandard + "',division:'" + hiddenDivision + "',semester:'" + hiddenSemester + "',batchcode:'" + hiddenSection + "',stand:" + 1 + " , reopen:'" + hiddenReopenDate + "',curdate:'" + hiddenDeclaredDate + "'}",
                        url: "ResultSecondaryX.aspx/GetResultDetailsPrimary",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg != null) {
                                if (msg.d != null) {
                                    if (msg.d.length > 0) {
                                        fndownload();
                                        //jAlert('MARKSHEET GENRATED', 'Information Message', function (r) {


                                        //});
                                        //$('#btndownload').prop('disabled', null);
                                        //$('#btnview').prop('disabled', null);
                                        //$('#autocompleteTable').hide();
                                        $('#wait').hide();
                                        //debugger;
                                       


                                       
                                    }
                                    else {
                                        jAlert('Result in progress', 'Information Message', function (r) {
                                            //disabled download button
                                            //$('#btndownload').attr('disabled', 'disabled');
                                            //$('#btnview').attr('disabled', 'disabled');
                                            $('#wait').hide();
                                        }); return;
                                    }
                                }
                                else {

                                    jAlert('result not ready.', 'Information Message', function (r) {
                                        //disabled download button
                                        $('#btndownload').attr('disabled', 'disabled');
                                        $('#btnview').attr('disabled', 'disabled');
                                        $('#wait').hide();
                                    }); return;


                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                    $('#wait').hide();
                                }); return;
                            }
                        },
                        error: function (msg) {
                            jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                            });
                            return;
                        }
                    });
                }
            }
        }
        else

        {
            function fnGreesheet() {
                debugger;
                $('#wait').show();
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select Section', 'Information Message', function (r) {

                        $('#ddlsemester').focus();
                        $('#btnsubmit').prop('disabled', null);
                    });
                    return;
                }

                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select class', 'Information Message', function (r) {

                        $('#ddlclass').focus();
                        $('#btnsubmit').prop('disabled', null);
                    });
                    return;
                }
                var stand = "";
                var url = "";
                if ($('#ddlclass option:selected').text() == "FIRST" || $('#ddlclass option:selected').text() == "SECOND")
                    stand = 1;
                else
                    stand = 2;
                if ($('#ddlclass option:selected').text() == "NINTH" || $('#ddlclass option:selected').text() == "TENTH") {
                    if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2") {


                        url = "ResultSecondaryX.aspx/GetResultDetailsPrimary";
                    }
                    else {
                        url = "ResultSecondaryX.aspx/GetResultDetailsPrimary";
                    }
                }
                else {
                    if ($('#ddlsemester option:selected').val() == "6") {

                        url = "ResultSecondaryX.aspx/GetResultDetailsPrimary";

                    }
                        //                else if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                        //                {
                        //                    url = "ResultSecondary28.aspx/GetResultUnitTest";
                        //                }
                    else {
                        url = "ResultSecondaryX.aspx/GetResultDetailsPrimary";
                    }
                }
                if ($('#ddlsemester option:selected').val() == "6") {
                    $('#autocompleteTablefinal').show();
                    $('#txtlabel').show();
                    deleteRow('autocompleteTablefinal');
                }
                else {
                    $('#autocompleteTable').show();
                    deleteRow('autocompleteTable');
                }
                $.ajax({
                    type: "POST",
                    data: "{BatchId:'" + $('#ddlbatch option:selected').val() + "',studentCode:'" + $('#txtstudent')[0].value + "',standard:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',semester:'" + $('#ddlsemester option:selected').val() + "',batchcode:'" + $('#ddlbatch option:selected').val() + "',stand:" + stand + " , reopen:'" + $('#txtopen')[0].value + "',curdate:'" + $('#txtdatet')[0].value + "'}",
                    url: url,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg != null) {
                            if (msg.d != null) {
                                if (msg.d.length > 0) {
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                    $('#autocompleteTable').hide();
                                    $('#wait').hide();

                                    jAlert('MARKSHEET GENRATED', 'Information Message', function (r) {


                                    });
                                    fndownload();
                                    debugger;
                                  


                                    
                                }
                                else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        //disabled download button
                                        $('#btndownload').attr('disabled', 'disabled');
                                        $('#btnview').attr('disabled', 'disabled');
                                        $('#wait').hide();
                                    }); return;
                                }
                            }
                            else {

                                jAlert('result not ready.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                    $('#wait').hide();
                                }); return;


                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                            }); return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                        });
                        return;
                    }
                });
            }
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

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRO;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].TOB;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].HCW;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].OTH;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRA;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 18:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades;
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
        function addTableRowfinal(jQtable, msg) {
            debugger;

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO1;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW1;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE1;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AC1;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRO1;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].TOB1;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].HCW1;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].OTH1;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE1;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL1;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRA1;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks1;
                                tds += "</td>";
                                break;
                            case 18:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades1;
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
        function ShowmodaldialogueBox() {
            window.open('../reports/ReportViewer.aspx?FileName=Greensheet_Previous.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        }
        function ClearForm() {
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
            $('#txtname')[0].innerHTML = "";
            $('#ddldivision').val("0");
            fngetbatchcodes("2");
            $('#txtstudent')[0].value = "YYY";
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddlbatch').val("0");
            $('#ddlsemester').focus();
        }

        function fndownload() {
         debugger
            // window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
            getExcelFile(0);
        }

        function getExcelFile(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0; //encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }

        function getExcelFile(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            debugger;
            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }


        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            var frameWindow = window.frames["fileFrame"];

            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=marksheet.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            //var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=PrimaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
//        function fndownload() {
//            debugger;
//          // window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
//            getExcelFile(0);
//        }

//        function Doblur() {
//        }
//        function getExcelFile(FileId) {
//            debugger;
//            var frmWindow = getIFrameWindow();
//            var fileName = frmWindow.document.getElementById("fileId");

//            fileName.value = 0; //encodeURI(FileId);

//            var frm = frmWindow.document.getElementById("frmFile");
//            frm.submit();
//        }
//        function getExcelFile(FileId, DocName) {
//            var frmWindow = getIFrameWindow();
//            var fileName = frmWindow.document.getElementById("fileId");
//            var docName = frmWindow.document.getElementById("docName");
//            debugger;
//             fileName.value = encodeURI(FileId);
//            docName.value = encodeURI(DocName);

//            var frm = frmWindow.document.getElementById("frmFile");
//            frm.submit();
//        }
//        function getIFrameWindow() {
//            var ifr = document.getElementById("fileFrame");
//            if (!ifr) {
//                createFrame();
//            }
//            var wnd = window.frames["fileFrame"];
//            return wnd;
//        }
//        function createFrame() {
//            var frame = document.createElement("iframe");
//            frame.name = "fileFrame";
//            frame.id = "fileFrame";

//            document.body.appendChild(frame);
//            generateIFrameContent();
//            frame.style.width = "0px";
//            frame.style.height = "0px";
//            frame.style.border = "0px";
//        }
//        function generateIFrameContent() {
//            var frameWindow = window.frames["fileFrame"];
//            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=SecondaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
//            frameWindow.document.open();
//            frameWindow.document.write(content);
//            frameWindow.document.close();
//        }
//        function fnClearsubjectocde() {
//            fngetBatchCode($('#ddlbatch option:selected').text());
//            if ($('#ddlbatch option:selected').val() != "0")
//                $('#ddlsemester').focus();
//            else
//                $('#ddlsemester').focus();
//        }
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Examination >> Print Report Card</span>--%>
    <div class="header" style="padding-left:0%;">
        <table style="font-size: 16px; display:none;" align="center">
        <tr>
        <td id="g81" style="">
            <a href="PrePrimaryResultNew.aspx" > <input type="radio" value="9" id="rbtmonth" class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryResultNew.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g82" style="">
            <a href="ResultPrimary28.aspx"><input type="radio" value="3" id="rbtcomputer"  class="inputRadio"
                   name="menu" onclick="window.open('ResultNewPrimary.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                   
            </td>
            <td id="g83" style="">
            <a href="ResultNewPrimaryB.aspx"> <input type="radio" value="4" id="rbtterm" class="inputRadio"  
                    name="menu" onclick="window.open('ResultNewPrimaryB.aspx','_self');" />&nbsp;&nbsp;SECONDARY(V-VIII)</a>
            </td>
             <td id="g84" >
            <a href="ResultSecondary28.aspx"> <input type="radio" value="5"  id="Radio4" class="inputRadio"  
                    name="menu" onclick="window.open('ResultSecondary28.aspx','_self');" />&nbsp;&nbsp;SECONDARY(IX)</a>
            </td>

             <td id="g84" >
            <a href="ResultSecondaryX.aspx"> <input type="radio" value="5"  id="Radio4" class="inputRadio"  checked="checked"
                    name="menu" onclick="window.open('ResultSecondaryX.aspx','_self');" />&nbsp;&nbsp;SECONDARY(X)</a>
            </td>
                       <%--<td id="Td14" style="">
            <a href="kindergardenresultnew.aspx" > <input type="radio" value="10" id="Radio1"  class="inputRadio"
                    name="menu" onclick="window.open('kindergardenresultnew.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
            </td>--%>
           <%-- <td id="g81" >
            <a href="PrePrimaryResultNew.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryResultNew.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>--%>
           <%-- <td id="g81" style="">
            <a href="PrePrimaryResultNew.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryResultNew.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g82" style="">
            <a href="ResultPrimary28.aspx"><input type="radio" value="3" id="rbtcomputer"  class="inputRadio" 
                   name="menu" onclick="window.open('ResultNewPrimary.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                   
            </td>
            <td id="g83" style="">
            <a href="ResultSecondary28.aspx"> <input type="radio" value="4" id="rbtterm" class="inputRadio"   checked="checked"
                    name="menu" onclick="window.open('ResultSecondary28.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
            </td>--%>
             <!--<td id="g84" >
            <a href="JuniorCollegeResult.aspx"> <input type="radio" value="5"  id="Radio1" class="inputRadio"  
                    name="menu" onclick="window.open('JuniorCollegeResult.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>
            </td>-->
        </tr>
    </table>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr style=" display:none;">
                <td class="Label" align="right" style="width:25%">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" style="width:25%" id="txtdate">
                </td>
            

               
              
                  <td style=" display:none;"  colspan="2"></td>
                </tr>
            <tr ><%-- style=" display:none;"--%>
                <td class="Label" align="right" >
             Section&nbsp;&nbsp;
                </td>
                <td class="Label" colspan="4">
                    <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>

            <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 145px;"  class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
             
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                            <option>Select</option>
                        </select>
                </td>

                 

              
            </tr>
            <tr>
                <td class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width:145px"
                        value="YYY" />
                </td>



                 <td class="Label" style="width: 25%" align="right">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="1" style="width:25%">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 145px;">
                    <%--   <option value="3">First Unit Test</option>
                       <option value="4">Second Unit Test</option>--%>

                        <option value="0">SELECT</option>
                        
                    <%--    <option value="2">Second Term</option>--%>
                
                     <%--   <option value="6">Final Report</option>--%>

                               <%-- <option value="4">First Preliminary</option>
                        <option value="2">Second Preliminary</option>--%>

                    </select>
                  
                </td>



                <td class="Label" style=" display:none;" id="txtname" colspan="1">
                </td>
            </tr>

             <tr>

             
                   <td class="Label" align="right">
                School Reopen On:&nbsp;&nbsp;
                </td>
                  <td class="Label" align="left">
                
                 <input id="txtopen" onfocus="DoFocus(this);" onblur="Doblur(this);" class="form-control input-sm" style="width:145px"/>

                 </td>

            <td class="Label" align="right">
                Result Declared On:&nbsp;&nbsp; 
            </td>
            <td class="Label" colspan="1">
            <input id="txtdatet" onfocus="DoFocus(this);" class="form-control input-sm" style="width:130px"/>
            </td>


           
            </tr>
            <tr>
                 <td class="txtlabel"  style="text-align: right;"  colspan="6">

                 <span style="color:RED;"><b>Note:</b></span> when you select  <span style="color:Blue;">Final Report IX standard</span> result print should be taken in <span style="color:Green;"> scale 95</span>
 </td>
            </tr>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />
                    <input class="button" id="btndownload" value="Download" type="button" disabled="disabled"
                        onclick="fndownload();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <%--<tr>
                <td colspan="4">
                </td>
            </tr>--%>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td class="style1" style="text-align:center;font-family: Book Antiqua; color: Blue;">
                    Sr
                </td>
                <td class="style1" style="text-align:center;font-family: Book Antiqua; color: Blue;">
                    Roll No
                </td>
                <td class="style1" style="text-align:center;font-family: Book Antiqua; color: Blue;">
                    Student Code
                </td>
                <td class="style1" style="text-align:center;font-family: Book Antiqua; color: Blue;">
                   Student Name
                </td>
                <td class="style1" style="text-align:center;font-family: Book Antiqua; color: Blue;">
                  Standard
                </td>
                <td class="style1" style="text-align:center;font-family: Book Antiqua; color: Blue;">
                    Subject
                </td>
                <td class="style1" id="tdCheckBox1" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    DDO
                </td>
                <td class="style1" id="tdCheckBox2" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OW
                </td>
                <td class="style1" id="tdCheckBox3" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PE
                </td>
                <td class="style1" id="td1" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PE
                </td>
                <td class="style1" id="tdCheckBox4" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    ACT
                </td>
                <td class="style1" id="tdCheckBox5" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PRO
                </td>
                <td class="style1" id="tdCheckBox6" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    UT
                </td>
                <td class="style1" id="tdCheckBox7" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OTH
                </td>
                <td class="style1" id="tdCheckBox8" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    THE
                </td>
                <td class="style1" id="tdCheckBox9" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OP
                </td>
                <td class="style1" id="td2" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PRA
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Total
                </td>
                <td class="style1" style="text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Grade
                </td>
            </tr>
        </table>
    </div>
    <div  id="final" style="display:none;">
      
      <div style="text-align:center;background-color:ButtonFace;font-size:medium"><strong>Semester-I & Semester-II</strong></div>
        <div>
         <table id="autocompleteTablefinal" class="data-table" style="width: 100%;">
     
            <tr>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Sr
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    RN
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Code
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Name
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    STD
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Subject
                </td>
                <td class="Label" id="td3" style="text-align:center;font-weight:bold;">
                    OW
                </td>
                <td class="Label" id="td4" style="text-align:center;font-weight:bold;">
                    PE
                </td>
                <td class="Label" id="td5" style="text-align:center;font-weight:bold;">
                    ACT
                </td>
                <td class="Label" id="td6" style="text-align:center;font-weight:bold;">
                    PRO
                </td>
                <td class="Label" id="td7" style="text-align:center;font-weight:bold;">
                    TOB
                </td>
                <td class="Label" id="td8" style="text-align:center;font-weight:bold;">
                    HCW
                </td>
                <td class="Label" id="td9" style="text-align:center;font-weight:bold;">
                    UT
                </td>
                <td class="Label" id="td10" style="text-align:center;font-weight:bold;">
                    OTH
                </td>
                <td class="Label" id="td11" style="text-align:center;font-weight:bold;">
                    THE
                </td>
                <td class="Label" id="td12" style="text-align:center;font-weight:bold;">
                    OP
                </td>
                <td class="Label" id="td13" style="text-align:center;font-weight:bold;">
                    PRA
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Total
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Grade
                </td>
            </tr>
        </table>
        </div>
    </div>

       <div align="center" id="wait">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>
   
</asp:Content>

