<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="CourseMaster.aspx.cs" Inherits="Master_CourseMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
        .style1
        {
            width: 64px;
        }
        .style2
        {
            width: 102px;
        }
        .style3
        {
            font-size: 0.9em;
            color: #000000;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            width: 162px;
        }
        .style4
        {
            font-size: 0.9em;
            color: #000000;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            width: 224px;
        }
        .style5
        {
            width: 62px;
        }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {

            $('#wait').hide();
            //            GetMenuSubmDetails("38");
            $('#ddlbatch').show();
            //            $('#btnsubmit').hide();
            //            $('#btnsubmit').prop('disabled', 'disabled');
            $('#ddlsemester').prop('disabled', 'disabled');
            $('#ddlclass').focus();
            // $('#ddlbatch').prop('disabled', 'disabled');
            $('#btndownload').hide();
            fngetbatchcodes("3");
            var Controlarr = new Array("#btnsubmit", "rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
            $('#ddlsemester').prop('disabled', null);
            $('#plus').prop('disabled', null);
            $('#minus').prop('disabled', null);
            $('rbtcomputer').prop('checked', true);


            $('#ddlclass').bind('change', function () {

                if ($('#ddlclass').val() != "0") {
                    if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
                        debugger;
//                        $("option[value='2']").remove();
//                        $("option[value='4']").remove();

                        $("#ddlsemester option[value='2']").remove();
                        $("#ddlsemester option[value='4']").remove();

                       ////   $("#ddlsemester").append('<option value="4">FIRST PRELIMINARY</option>');
                         // $("#ddlsemester").append('<option value="2">SECOND PRELIMINARY</option>');


                    }
                      else {
                          $("#ddlsemester option[value='2']").remove();
                          $("#ddlsemester option[value='4']").remove();

                        $("#ddlsemester").append('<option value="4">SECOND UNIT TEST</option>');
                        $("#ddlsemester").append('<option value="2">SECOND TERM</option>');
                    }

                }



                if ($('#ddlclass').val() != "0") {
                    if ($('#ddlclass option:selected').text() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {
                        debugger;
                        $('#Unittest').html('<b>DDO</b>');
                        $('#Assignment').html('<b> PRAC/EXP</b>');
                        $('#Ability').html('<b>UT</b>');
                        $('#ActivityPractical').html('<b>OW</b>');
                        $('#Internal').html('<b>OBT</b>');
                        $('#NA').html('<b>EXAM</b>');
                        $('#NAA').html('<b>ORAL</b>');
                        $('#NAP').html('<b>ACT/PRO</b>');
                        $('#Internal1').html('<b>PRAC</b>');
                        $('#mina').html('<b> Min<br />(A)</b>');
                        $('#minb').html('<b> Min<br />(B)</b>');

                    }
                    else {
                        $('#Unittest').html('<b>DDO</b>');
                        $('#Assignment').html('<b>PRAC/EXP</b>');
                        $('#Ability').html('<b>UT</b>');
                        $('#ActivityPractical').html('<b>OW</b>');
                        $('#Internal').html('<b>OBT</b>');
                        $('#NA').html('<b>EXAM</b>');
                        $('#NAA').html('<b>ORAL</b>');
                        $('#NAP').html('<b>ACT/PRO</b>');
                        $('#Internal1').html('<b>PRAC</b>');
                    }
                    if ($('input[name=radiobutton]:checked').val() == "1") {
                        $('#CodeTable').html('');
                        if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {
                            //  $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold; color:red;'> FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold;  color:green;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;  color:red;' align='center'>DDO </td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP</td><td  style='width: 5%;  color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width: 5%;  color:green;' align='center'>Min(A) </td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>INTERNAL</td><td  style='width: 7%; color:green ' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;color:green' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td><td  style='width: 5%;color:green' align='center'>MIN(B) </td></tr>");

                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");

                        } else {
                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");



                            // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;' align='center'>DDO</td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>ORAL</td><td  style='width: 7%; color:green' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td></tr>");

                            //$('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'> O W  </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                        }
                        // addTableRow('#CodeTable', 0);
                    }
                    if ($('input[name=radiobutton]:checked').val() == "2")
                        fnGetExistingDetails();
                }
            });


            $('#ddlsemester').bind('change', function () {
                $('#CodeTable').html('');
                if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {
                    //                    $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'>DDO</td><td  style='width: 5%;' align='center'>OW</td><td  style='width: 5%;' align='center'>ACT/PRO</td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width: 5%;' align='center'>Min(A) </td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>INTERNAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                    //                } else {
                    //                    $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'>DDO </td><td  style='width: 5%;' align='center'>OW</td><td  style='width: 5%;' align='center'>ACT/PRO</td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                    //                   
                    //   $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold; color:red;'> FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold;  color:green;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;  color:red;' align='center'>DDO </td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP</td><td  style='width: 5%;  color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width: 5%;  color:green;' align='center'>Min(A) </td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>INTERNAL</td><td  style='width: 7%; color:green ' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;color:green' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td><td  style='width: 5%;color:green' align='center'>MIN(B) </td></tr>");
                    $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");


                } else {
                    $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");


                    // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");
                    // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");
                    // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");


                    //$('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'> Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>ACT</td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>INTERNAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                    //$('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'> Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>ACT</td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                } $('#ddlclass').focus();
                if ($('input[name=radiobutton]:checked').val() == "2")
                    fnGetExistingDetails();
            });


            $('#ddlclass').bind('change', function () {
                debugger;
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    fngetsubject();
                }
            });
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
        });


        function fngetStandard(BatchCode) {
            debugger;
            $.ajax({
                type: "POST",
                url: "CourseMaster.aspx/GetStandard",
                data: "{BatchCode:'" + BatchCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass').children('option').remove();
                        $("#ddlclass").append('<option value="0">SELECT</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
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






        function fngetsubject() {
            debugger;
            $.ajax({
                type: "POST",
                url: "CourseMaster.aspx/getsubject",
                data: "{batch:'" + $('#ddlbatch option:selected').val() + "',standard:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "3") {
                        $('#rbtnew').attr('disabled', true);
                        $('#rbtexisting').attr('checked', 'checked');
                        fngetbatchcodes("3");
                        $('#plus').prop('disabled', 'disabled');
                        $('#ddlsemester').prop('disabled', null);
                        $('#minus').prop('disabled', 'disabled');
                        $('#btnsubmit')[0].value = "Update";
                        $('#ddlclass').get(0).options.length = 0
                        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                        $('#ddlclass').focus();
                        deleteRow('CodeTable', 0);
                        $('#CodeTable').html('');
                        if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {

//                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'>DDO </td><td  style='width: 5%;' align='center'>OW </td><td  style='width: 5%;' align='center'>ACT/PRO </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>WRITTEN </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:5%;' align='center'>Min(A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>Internal</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td><td  style='width:5%;' align='center'>MIN(B)</td></tr>");

//                        }
//                        else {

//                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'>DDO </td><td  style='width: 5%;' align='center'>OW</td><td  style='width: 5%;' align='center'>ACT/PRO</td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
//                           
                            //                           
                          //  $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold; color:red;'> FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold;  color:green;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;  color:red;' align='center'>DDO </td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP</td><td  style='width: 5%;  color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width: 5%;  color:green;' align='center'>Min(A) </td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>INTERNAL</td><td  style='width: 7%; color:green ' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;color:green' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td><td  style='width: 5%;color:green' align='center'>MIN(B) </td></tr>");
                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");


                        } else {

                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");

//                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;' align='center'>DDO</td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>ORAL</td><td  style='width: 7%; color:green' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td></tr>");

                           // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;' align='center'>DDO</td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>ORAL</td><td  style='width: 7%; color:green' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td></tr>");
                          
                            //$('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'> Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>ACT</td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                            //$('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'> O W </td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                        }
                    }
                    else {

                        $('#rbtnew').attr('checked', 'checked');
                        $('#rbtexisting').prop('checked', null);

                        $('#plus').prop('disabled', false);
                        $('#ddlsemester').prop('disabled', 'disabled');
                        $('#minus').prop('disabled', false);
                        $('#btnsubmit')[0].value = "Submit";

                        deleteRow('CodeTable', 0);

                      //  $('#btnsubmit').prop('disabled', true);
                        $('#CodeTable').html('');
                        if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {

//                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'> DDO  </td><td  style='width: 5%;' align='center'>OW </td><td  style='width: 5%;' align='center'>ACT/PRO </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:5%;' align='center'>MIN(B)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>INTERNAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td><td  style='width:5%;' align='center'>MIN(B)</td></tr>");

//                        }
//                        else {
//                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'>DDO </td><td  style='width: 5%;' align='center'>OW</td><td  style='width: 5%;' align='center'>ACT/PRO</td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");


                          //  $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold; color:red;'> FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold;  color:green;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;  color:red;' align='center'>DDO </td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP</td><td  style='width: 5%;  color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width: 5%;  color:green;' align='center'>Min(A) </td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>INTERNAL</td><td  style='width: 7%; color:green ' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;color:green' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td><td  style='width: 5%;color:green' align='center'>MIN(B) </td></tr>");
                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");


                        } else {

                            $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");

                          //  $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;' align='center'>DDO</td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>ORAL</td><td  style='width: 7%; color:green' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td></tr>");

                          //  $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");

                           // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'> Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>ASSIGNMENT</td><td  style='width: 5%;' align='center'>ABILITY</td><td  style='width: 5%;' align='center'>ACTIVITY/PRACTICAL </td><td  style='width: 5%;' align='center'>INTERNAL </td><td  style='width: 5%;' align='center'>WRITTEN </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>INTERNAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                           // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'> O W </td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                        }

                      //  $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP  </td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                        addTableRow('#CodeTable', 0);

                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Information Message', function (r) { });
                }
            });
        }

        function OnRadioClick(ratio) {
            debugger;
            deleteRow('CodeTable', 0);
            $('#ddlsemester').val("3");
            fngetbatchcodes("3");
            $('#ddlsemester').prop('disabled', 'disabled');
            $('#plus').prop('disabled', null);
            $('#minus').prop('disabled', null);
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
              //  $('#btnsubmit').prop('disabled', true);
            }
            $('#CodeTable').html('');
            if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {
//                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'>DDO </td><td  style='width: 5%;' align='center'>OW</td><td  style='width: 5%;' align='center'>ACT/PRO</td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:5%;' align='center'>MIN(A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>INTERNAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td><td  style='width:5%;' align='center'>MIN(B)</td></tr>");
//            } else {

//                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'>DDO</td><td  style='width: 5%;' align='center'>OW </td><td  style='width: 5%;' align='center'>ACT/PRO </td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                //            
              //  $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold; color:red;'> FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold;  color:green;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;  color:red;' align='center'>DDO </td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP</td><td  style='width: 5%;  color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width: 5%;  color:green;' align='center'>Min(A) </td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>INTERNAL</td><td  style='width: 7%; color:green ' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;color:green' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td><td  style='width: 5%;color:green' align='center'>MIN(B) </td></tr>");
                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");


            } else {
                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");

               // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;' align='center'>DDO</td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>ORAL</td><td  style='width: 7%; color:green' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td></tr>");
                           
            }


            if (ratio.value == "2") {
                //			$('#ddlbatch').val("0");
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                fngetbatchcodes("3");
                $('#plus').prop('disabled', 'disabled');
                $('#ddlsemester').prop('disabled', null);
                $('#minus').prop('disabled', 'disabled');
                $('#btnsubmit')[0].value = "Update";
                $('#ddlclass').get(0).options.length = 0
                $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                $('#ddlclass').focus();
                //			$('#ddlbatch').val("0");          
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#ddlclass').get(0).options.length = 0
                $('#ddlclass').get(0).options[0] = new Option("Select", "0");

            }
            $('#ddlclass').focus();
        }
        function FunctionDelete() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "CourseMaster.aspx/FunctionDelete",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    debugger;
                    $('#wait').show();
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) {
                    });
                }
            });
        }


        function fninsertcourse() {
            debugger;
            $('#wait').show();

            var table = document.getElementById('CodeTable');
            var count = table.rows.length

            if (count == 1) {
                alert('Please add course details.');
                return;
            }
            if ($('#ddlbatch option:selected').val() == "0") {
                $('#wait').hide();
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                $('#wait').hide();
                jAlert('Please select standard.', 'Information Message', function (r) {
                });
                return;
            }
            var result;

            var rows = $("#CodeTable tr:gt(0)");
            if ($('input[name=radiobutton]:checked').val() == "2") {
              //  FunctionDelete();
            }
               
                debugger;
                $('#wait').show();

                rows.each(function (index) {
                    debugger;
                    var cd = "", code = "", ddomin = "", ddomax = "", owmin = "", owmax = "", pracmin = "", pracmax = "", actmin = "", actmax = "", projmin = "", projmax = "", tobmin = "", tobmax = "", hcwmin = "", hcwmax = "", othmin = "", othmax = "", themin = "", themax = "", oralmin = "", oralmax = "0", pramax = "", totalA = "0", oralmaxtotB = "0", oralmaxtotC = "0", mina = "0", minb = "0";
                    $(this).children("td").each(function () {
                        debugger;

                        if (this.childNodes.length > 0) {
                            debugger;
                            if (this.childNodes[0].type == "text") {
                                debugger;
                                if (this.childNodes[0].name == "cd") {
                                    debugger;
                                    cd = this.childNodes[0].value;
                                    if (cd == "") {
                                        jAlert('Please enter code', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "code") {
                                    debugger;
                                    code = this.childNodes[0].value;
                                    if (code == "") {
                                        jAlert('Please enter subject code', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "ddo") {
                                    debugger;
                                    ddomin = this.childNodes[0].value;
                                    if (ddomin == "") {
                                        jAlert('Please enter day to day observation marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "ow") {
                                    debugger;
                                    owmin = this.childNodes[0].value;
                                    if (owmin == "") {
                                        jAlert('Please enter oral work marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "prac") {
                                    debugger;
                                    pracmin = this.childNodes[0].value;
                                    if (pracmin == "") {
                                        jAlert('Please enter practical experince marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "act") {
                                    debugger;
                                    actmin = this.childNodes[0].value;
                                    if (actmin == "") {
                                        jAlert('Please enter activity marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "proj") {
                                    debugger;
                                    projmin = this.childNodes[0].value;
                                    if (projmin == "") {
                                        jAlert('Please enter project marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "tob") {
                                    debugger;
                                    tobmin = this.childNodes[0].value;
                                    if (tobmin == "") {
                                        jAlert('Please enter test open book marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "hcw") {
                                    debugger;
                                    hcwmin = this.childNodes[0].value;
                                    if (hcwmin == "") {
                                        jAlert('Please enter home class work marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "oth") {
                                    debugger;
                                    othmin = this.childNodes[0].value;
                                    if (othmin == "") {
                                        jAlert('Please enter others marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "mia") {
                                    debugger;
                                    mina = this.childNodes[0].value;
                                    if (mina == "") {
                                        jAlert('Please enter minimum marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }

                                else if (this.childNodes[0].name == "totA") {
                                    debugger;
                                    totalA = this.childNodes[0].value;
                                    if (totalA == "") {
                                        jAlert('Please enter oral marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "the") {
                                    debugger;
                                    themin = this.childNodes[0].value;
                                    if (themin == "") {
                                        jAlert('Please enter theory marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "op") {
                                    debugger;
                                    oralmin = this.childNodes[0].value;
                                    if (oralmin == "") {
                                        jAlert('Please enter oral marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "pra") {
                                    debugger;
                                    pramax = this.childNodes[0].value;
                                    if (pramax == "") {
                                        jAlert('Please enter minimum marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }
                                else if (this.childNodes[0].name == "mib") {
                                    debugger;
                                    minb = this.childNodes[0].value;
                                    if (minb == "") {
                                        jAlert('Please enter minimum marks', 'Information Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;
                                    }
                                }

                                //                                                                else if (this.childNodes[0].name == "MinMarks") {
                                //                                                                    oralmax = this.childNodes[0].value;
                                //                                                                    if (oralmax == "") {
                                //                                                                        jAlert('Please enter minimum marks', 'Information Message', function (r) {
                                //                                                                            this.childNodes[0].focus();
                                //                                                                        });
                                //                                                                        return;
                                //                                                                    }
                                //                                                                }
                                else if (this.childNodes[0].name == "totB") {
                                    debugger;
                                    oralmaxtotB = this.childNodes[0].value;
                                    if (oralmaxtotB == "") {
                                        jAlert('Please enter semester marks', 'Informaion Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;

                                    }
                                }
                                else if (this.childNodes[0].name == "totC") {
                                    debugger;
                                    oralmaxtotC = this.childNodes[0].value;
                                    if (oralmaxtotC == "") {
                                        jAlert('Please enter Total marks', 'Informaion Message', function (r) {
                                            this.childNodes[0].focus();
                                        });
                                        return;

                                    }
                                }
                                if (cd != "" && code != "" && ddomin != "" && owmin != "" && pracmin != "" && actmin != "" && projmin != "" && tobmin != "" && hcwmin != "" && othmin != "" && themin != "" && oralmin != "" && pramax != "" && totalA != "" && oralmaxtotB != "" && oralmaxtotC != "" && mina != "" && minb != "") {
                                    debugger;
                                    var rtn = "success";
                                    var ListDetails = [
							$('#ddlbatch option:selected').val(),
							$('#ddlsemester option:selected').val(),
							code,
							ddomin, //3
							owmin,
							pracmin,
							actmin,
							projmin,
							tobmin, //8
							hcwmin, //9
							othmin, //10
							themin, //11
							oralmin, //12

                            pramax, //13
							$('input[name=radiobutton]:checked').val(), //14
							$('#ddlclass option:selected').val(), //15
							cd, //16
                            mina,
                            minb, //18
                            ];
                                    // $('#btnsubmit').prop('disabled', 'disabled');
                                    var jsonText = JSON.stringify({ ilist: ListDetails });

                                    $.ajax({
                                        type: "POST",
                                        data: jsonText,
                                        url: "CourseMaster.aspx/InsertupdateCourseDetails",
                                        contentType: "application/json; charset=utf-8",
                                        dataType: "json",
                                        async: false,
                                        success: function (msg) {
                                            debugger;
                                            $('#wait').show();
                                            if (msg.d == "-2") {
                                                $('#btnsubmit').prop('disabled', 'disabled');
                                                result = "1";
                                               // $('#wait').hide();
                                            }
                                            else {
                                                $('#btnsubmit').prop('disabled', 'disabled');
                                                result = msg.d;
                                               // $('#wait').hide();
                                            }
                                        },
                                        error: function (msg) {
                                            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                                $('#wait').hide();
                                            });
                                           // $('#wait').hide();
                                            return;
                                        }
                                    });
                                }
                            }
                        }
                    });
                });
            //            e.StopProgation;

            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Subject already exists or Subject code already exists .', 'Information Message', function (r) {
                                //$('#btnsubmit').prop('disabled', true);
                                $('#txtcode').focus();
                              //  $('#wait').hide();
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Course details inserted.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                                case "2":
                                    jAlert('Course details updated.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                                default:
                                    jAlert('Course details  not updated.', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured 1', 'Error Message', function (r) {
                            $('#wait').hide();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured 2', 'Error Message', function (r) {
                        $('#wait').hide();
                    });
                    return;
                }
            }
            else {
                jAlert('Error occured 3', 'Error Message', function (r) {
                    $('#wait').hide();
                });
                return;
            }
        }



        function fnGetExistingDetails() {
            debugger;

            $('#wait').show();
            if ($('input[name=radiobutton]:checked').val() == "2") {
                $('#ddlclass').focus();

//                if ($('#ddlclass option:selected').val() == "0") {
//                    jAlert('Please select class.', 'Information Message', function (r) {
//                    });
//                    return;
//                }

    jAlert('You cannot add new subject in updation.', 'Information Message', function (r) {
                });



                $.ajax({
                    type: "POST",
                    url: "CourseMaster.aspx/GetExistingCourseDetails",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "',radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {

                            $('#wait').hide();
                            //                            $('#CodeTable').show();
                            $('#CodeTable').html('');
                            if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {

//                                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold; color:red;'>FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold; color:Green;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'> DDO </td><td  style='width: 5%;' align='center'>OW </td><td  style='width: 5%;' align='center'>ACT/PRO </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:5%;' align='center'>Min(A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>Internal</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td><td  style='width:5%;' align='center'>MIN(B)</td></tr>");

//                            }
//                            else {
//                                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold; color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold; color:Green;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;' align='center'> DDO  </td><td  style='width: 5%;' align='center'>OW</td><td  style='width: 5%;' align='center'>ACT/PRO </td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>OBT </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>EXAM</td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");

                                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='10' align='center' style='font-weight: bold; color:red;'> FORMATIVE EVALUATION</td><td colspan='6' align='center' style='font-weight: bold;  color:green;'>SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE </td><td  style='width: 5%;  color:red;' align='center'>DDO </td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP</td><td  style='width: 5%;  color:red;' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width: 5%; display:none; color:green;' align='center'>Min(A) </td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>INTERNAL</td><td  style='width: 7%; color:green ' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;color:green' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td><td  style='width: 5%; display:none; color:green' align='center'>MIN(B) </td></tr>");
                            } else {
                               // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;' align='center'>SR NO</td><td  style='width: 15%;  color:red;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;' align='center'>DDO</td><td  style='width: 5%;  color:red;' align='center'>OW</td><td  style='width: 5%;  color:red;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red' align='center'>OBT </td><td  style='width: 5%;  color:red;' align='center'>HCW </td><td  style='width: 5%;  color:red;' align='center'>UT </td><td  style='width: 5%;  color:red;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green' align='center'>WRITTEN </td><td  style='width: 7%; color:green' align='center'>ORAL</td><td  style='width: 7%; color:green' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue' align='center'>TOTAL (A)+(B)</td></tr>");
                                $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;  color:red;'>FORMATIVE EVALUATION</td><td colspan='5' align='center' style='font-weight: bold;  color:green;font-weight:900; font-family: Book Antiqua;'> SUMMATIVE EVALUATION</td></tr><tr id='subTitle'><td style='width: 1%;  color:red;' align='center'></td><td style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SR NO</td><td  style='width: 15%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>SUBJECT TITLE  </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>DDO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OW</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>ACT/PRO</td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC/EXP </td><td  style='width: 5%; color:red;font-weight:900; font-family: Book Antiqua;' align='center'>OBT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>HCW </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>UT </td><td  style='width: 5%;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>EXAM </td><td  style='width: 8%;font-weight: bold;  color:red;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)</td><td  style='width:7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>WRITTEN </td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>ORAL</td><td  style='width: 7%; color:green;font-weight:900; font-family: Book Antiqua;' align='center'>PRAC </td><td  style='width: 10%; color:green ;font-weight: bold;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold; color:blue;font-weight:900; font-family: Book Antiqua;' align='center'>TOTAL (A)+(B)</td></tr>");

     
                               // $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'> O W </td><td  style='width: 5%;' align='center'>PRAC/EXP </td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ </td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                            }
                       //     $('#CodeTable').append("<tr><td colspan='3'></td><td colspan='9' align='center' style='font-weight: bold;'>Formative Evaluation</td><td colspan='5' align='center' style='font-weight: bold;'>Summative Evaluation</td></tr><tr id='subTitle'><td style='width: 1%;' align='center'></td><td style='width: 5%;' align='center'>Subject Code</td><td  style='width: 15%;' align='center'>Subject Title </td><td  style='width: 5%;' align='center'>O W </td><td  style='width: 5%;' align='center'>PRAC/EXP</td><td  style='width: 5%;' align='center'>ACT </td><td  style='width: 5%;' align='center'>PROJ</td><td  style='width: 5%;' align='center'>TOB </td><td  style='width: 5%;' align='center'>HCW </td><td  style='width: 5%;' align='center'>UT </td><td  style='width: 5%;' align='center'>OTHR </td><td  style='width: 8%;font-weight: bold;' align='center'>TOTAL (A)</td><td  style='width:7%;' align='center'>WRITTEN </td><td  style='width: 7%;' align='center'>ORAL</td><td  style='width: 7%;' align='center'>PRAC </td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (B)</td><td  style='width: 10%;font-weight: bold;' align='center'>TOTAL (A)+(B)</td></tr>");
                            if ($('#ddlsemester option:selected').val() == "3") {
                                $('#plus').prop('disabled', false);

                                $('#minus').prop('disabled', false);
                            }
                            else {
                                $('#plus').prop('disabled', 'disabled');

                                $('#minus').prop('disabled', 'disabled');
                            }
                            addTableRowwithvalue('#CodeTable', msg);
                        } else {
                            //                            deleteRow('CodeTable', 0);
                            jAlert('Record not found', 'Information Message', function (r) {
                                $('#wait').hide();
                            });

                        }
                    },
                    error: function () {
                        $('#wait').hide();
                        jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
        }
        function AssignvalueTextBoxes(item) {
            $('#hiddenCode')[0].value = item.ID;
            $('#ddlbatch')[0].value = item.BatchCode;
        }


        function CountTotal(id, count) {
            debugger;

            var Total_A = parseInt($('#txtNumericddo_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericddo_' + count).val()) +
            parseInt($('#txtNumericow_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericow_' + count).val()) +
            parseInt($('#txtNumericprac_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericprac_' + count).val()) +
            parseInt($('#txtNumericact_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericact_' + count).val()) +
            parseInt($('#txtNumericproj_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericproj_' + count).val()) +
            parseInt($('#txtNumerictob_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumerictob_' + count).val()) +
            parseInt($('#txtNumerichcw_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumerichcw_' + count).val()) +
             parseInt($('#txtNumericoth_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericoth_' + count).val());

            var Total_B = parseInt($('#txtNumericop_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericop_' + count).val()) +
            parseInt($('#txtNumericthe_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericthe_' + count).val()) +
            parseInt($('#txtNumericpra_' + count).val().toUpperCase() == "NAA" ? "0" : $('#txtNumericpra_' + count).val());

            $('#txtNumerictotA_' + count)[0].value = Total_A;
            $('#txtNumerictotB_' + count)[0].value = Total_B;
            $('#txtNumerictotC_' + count)[0].value = Total_A + Total_B;
        }


        function addTableRow(jQtable, count) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            count = table.rows.length;
            if (count > 16) {
                jAlert('Can not exceed more than 15', 'Error Message');
            }
            else {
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
                                tds += "<td style='width:3%;'align='center'>";
                                tds += createcheckBox(count, "_" + count);
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left'>";
                                if ((count - 1) < 10)
                                    tds += createTextboxwithvalueDisabled(count, "cd", "95%", '0' + (count - 1));
                                else
                                    tds += createTextboxwithvalueDisabled(count, "cd", "95%", +(count - 1));
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += createTextboxwithvalue(count, "code", "90%", '');
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ow' id='txtNumericow_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ow' id='txtNumericow_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='act' id='txtNumericact_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='act' id='txtNumericact_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='tob' id='txtNumerictob_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='tob' id='txtNumerictob_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='hcw' id='txtNumerichcw_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='hcw' id='txtNumerichcw_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oth' id='txtNumericoth_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oth' id='txtNumericoth_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totA' id='txtNumerictotA_" + count + "' style='width:70%' maxlength='4'  value='0' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;

                            //min  practical unit          
                            case 12:
                                if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {
                                    tds += "<td style='width:5%;'align='left' >";
                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                        if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mia' id='txtNumericmia_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                        else
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mia' id='txtNumericmia_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    } else {
                                        var firsunit = msg.d[z].FirstUnitMin;
                                        var fris = "";
                                        if (firsunit == "NULL" || firsunit == null) {
                                            fris = "NAA";
                                        } else {
                                            fris = msg.d[z].FirstUnitMin;
                                        }
                                        if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mia' id='txtNumericmia_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + fris + "' />";
                                        else
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mia' id='txtNumericmia_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + fris + "' disabled='disabled' readonly/>";
                                        tds += "</td>";
                                    }
                                }
                                break;

                            //end         
                            case 13:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='the' id='txtNumericthe_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='the' id='txtNumericthe_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='op' id='txtNumericop_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='op' id='txtNumericop_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pra' id='txtNumericpra_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' disabled='disabled' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pra' id='txtNumericpra_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totB' id='txtNumerictotB_" + count + "' style='width:70%' maxlength='4'  value='0' disabled='disabled' readonly/>";
                                tds += "</td>";

                                break;
                            case 17:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totC' id='txtNumerictotC_" + count + "' style='width:70%' maxlength='4'  value='0' disabled='disabled' readonly/>";
                                tds += "</td>";

                                break;
                            //min  practical unit           
                            case 18:
                                if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {
                                    tds += "<td style='width:5%;'align='left' >";
                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                        if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2")
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mib' id='txtNumericmib_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                        else
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mib' id='txtNumericmib_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                        tds += "</td>";
                                    } else {
                                        if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2")
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mib' id='txtNumericmib_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'   value='" + msg.d[z].FirstSemesterMin + "' />";
                                        else
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mib' id='txtNumericmib_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'   value='" + msg.d[z].FirstSemesterMin + "' />";
                                        tds += "</td>";
                                    } 
                                }
                                break;
                            //end min  practical unit           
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
            $('#CodeTable tr:last input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }


        function addTableRowwithvalue(jQtable, msg) {
            debugger;
            //            deleteRow('CodeTable', 0);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;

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
                        switch (i) {
                            case 0:
                                tds += "<td style='width:3%;'align='center'>";
                                //                                                                tds += createcheckBox(count, "_" + count);
                                if ($('#ddlsemester option:selected').val() == "3")
                                    tds += "<input type='checkbox' name=checkbox" + count + " id='chk" + count + "' value='' />";
                                else
                                    tds += "<input type='checkbox' name=checkbox" + count + " id='chk" + count + "' value='' disabled='disabled'/>";
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center'>";
                                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "4" || $('#ddlsemester option:selected').val() == "2")
                                    tds += createTextboxwithvalueDisabled(count, "cd", "95%", msg.d[z].SubjectCode);
                                else
                                    tds += createTextboxwithvalue(count, "cd", "95%", msg.d[z].SubjectCode);
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "4" || $('#ddlsemester option:selected').val() == "2")
                                    tds += createTextboxwithvalueDisabled(count, "code", "90%", msg.d[z].Title);
                                else

                                    tds += createTextboxwithvalue(count, "code", "90%", msg.d[z].Title);
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].DDOMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ddo' id='txtNumericddo_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].DDOMaxMarks + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ow' id='txtNumericow_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].OWMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='ow' id='txtNumericow_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].OWMaxMarks + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PRACMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='prac' id='txtNumericprac_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PRACMaxMarks + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='act' id='txtNumericact_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].ACMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='act' id='txtNumericact_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].ACMaxMarks + "' disabled='disabled' readonly/>";
                                tds += "</td>";

                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PROMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='proj' id='txtNumericproj_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PROMaxMarks + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='tob' id='txtNumerictob_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].TOBMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='tob' id='txtNumerictob_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].TOBMaxMarks + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='hcw' id='txtNumerichcw_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].HCWMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='hcw' id='txtNumerichcw_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].HCWMaxMarks + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oth' id='txtNumericoth_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].OTHMaxMarks + "' />";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='oth' id='txtNumericoth_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].OTHMaxMarks + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totA' id='txtNumerictotA_" + count + "' style='width:70%' maxlength='4'  value='" + msg.d[z].UniformFee + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;

                            //min  practical unit      
                            case 12:
                                if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH"){
                                tds += "<td style='width:5%;'align='left' >";
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mia' id='txtNumericmia_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                    else
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mia' id='txtNumericmia_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA'  disabled='disabled' readonly/>";
                                    tds += "</td>";
                                } else {
                                    var firsunit = msg.d[z].FirstUnitMin;
                                    var fris = "";
                                    if (firsunit == "NULL" || firsunit == null) {
                                        fris = "NAA";
                                    } else {
                                        fris = msg.d[z].FirstUnitMin;
                                    }
                                    if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mia' id='txtNumericmia_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + fris + "' />";
                                    else
                                        tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mia' id='txtNumericmia_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + fris + "' disabled='disabled' readonly/>";
                                    tds += "</td>";
                                }
                                }
                                break;

                            //end       
                            case 13:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='the' id='txtNumericthe_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].THEMaxMarks + "' disabled='disabled' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='the' id='txtNumericthe_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].THEMaxMarks + "' />";

                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='op' id='txtNumericop_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].OPMaxMarks + "' disabled='disabled' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='op' id='txtNumericop_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].OPMaxMarks + "' />";

                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:7%;'align='left' >";
                                if ($('#ddlsemester option:selected').val() == "3" || $('#ddlsemester option:selected').val() == "4")
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pra' id='txtNumericpra_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PRAMaxMarks + "' disabled='disabled' readonly/>";
                                else
                                    tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pra' id='txtNumericpra_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='" + msg.d[z].PRAMaxMarks + "' />";
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totB' id='txtNumerictotB_" + count + "' style='width:70%' maxlength='4'  value='" + msg.d[z].UniformFee2 + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='totB' id='txtNumerictotC_" + count + "' style='width:70%' maxlength='4'  value='" + msg.d[z].uniform + "' disabled='disabled' readonly/>";
                                tds += "</td>";
                                break;


                            //min  practical unit       
                            case 18:
                                if ($('#ddlclass option:selected').val() == "NINTH" || $('#ddlclass option:selected').val() == "TENTH") {
                                    tds += "<td style='width:5%;'align='left' >";

                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                        if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2")
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mib' id='txtNumericmib_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                        else
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mib' id='txtNumericmib_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'  value='NAA' />";
                                        tds += "</td>";
                                    } else {
                                        if ($('#ddlsemester option:selected').val() == "1" || $('#ddlsemester option:selected').val() == "2")
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mib' id='txtNumericmib_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'   value='" + msg.d[z].FirstSemesterMin + "' />";
                                        else
                                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='mib' id='txtNumericmib_" + count + "' style='width:80%;text-transform: uppercase;' maxlength='3'   value='" + msg.d[z].FirstSemesterMin + "' />";
                                        tds += "</td>";
                                    } 
                                }
                                break;
                            //end min  practical unit       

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
            $('#CodeTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        function keypress(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (control.id.indexOf('txtNumeric') != -1) {
                    if (key != 13) {
                        if (
						(key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
						(key == 8) || (key == 9) || (key == 12) || (key == 27) ||
						(key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
                            return true;
                        }
                        else {
                            return false;
                        }
                    }
                    else if (key == 13) {
                        if (control.value != "") {
                            $('#' + control.id).focusNextInputField();
                        }
                    }
                }
                else {
                    if (key == 13) {
                        if (control.value != "") {
                            $('#' + control.id).focusNextInputField();
                        }
                    }
                }
            });
        }
        $.fn.focusNextInputField = function () {
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                    else if (fields.eq(index + 2)[0].disabled == false)
                        fields.eq(index + 2).focus();
                }
                return false;
            });
        };
        function deleteRow(tableID, isCheck) {
            debugger;
            try {

                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        if (row.getAttribute("id") != "subTitle")
                            table.deleteRow(i);
                        //                        else if (aa1 == "1")
                        //                            table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }
               // CheckCellValue(tableID);
            } catch (e) {
                alert(e);
            }
        }

        function CheckCellValue(tableID) {
            debugger;
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var rowNumber = 0;
            for (var i = 0; i < rowCount; i++) {
                var row = table.rows[i];
                var srno = row.childNodes[1];
                if (null != srno) {
                    if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                        srno.innerText = parseInt(rowNumber) + 1;
                        rowNumber++;
                    }
                }
            }
        }
        function fnDownloadFile() {
            $.ajax({
                type: "POST",
                url: "CourseMaster.aspx/DownloadFile",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    getExcelFile(0);
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { //$('#txtbatchno').focus();
                    });
                }
            });
        }
        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            fileName.value = 0; //encodeURI(FileId);
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='../reports/DownloadFileHandler.ashx?FileName=primaryMarksDetails.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function fnchangname() 
        {
        //if($('#ddlclass option:selected').val()==)

       }
    </script>
    <input type="hidden" id="hiddenBatchCode" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" id="hidden1" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination  >> Secondary Subject Master For Result </span>
    <div class="header" style="padding-left: 35%;">
        <table style="font-size: 16px;">
            <tr id="trpri">
                    <%--<td id="Td1" <%--style="display:none;"-
                 <a  href="kindergardencourseMaster.aspx"> <input type="radio"  value="10" id="Radio1"  class="inputRadio"
                    name="menu" onclick="window.open('kindergardencourseMaster.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
            </td>--%>
               
             
              <td id="g38" <%--style="display:none;"--%>>
                 <a  href="PrePrimaryCourseMaster.aspx" > <input type="radio"  value="9" id="rbtmonth"  class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryCourseMaster.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g39" <%--style="display:none;"--%>>
                <a  href="PrimaryCourseMaster.aspx"><input type="radio"  value="3" id="rbtcomputer" class="inputRadio" 
                name="menu" onclick="window.open('PrimaryCourseMaster.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g40" <%--style="display:none;"--%>>
                <a  href="CourseMaster.aspx"> <input type="radio" value="4" id="rbtterm" class="inputRadio"  checked="checked"
                name="menu" onclick="window.open('CourseMaster.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>&nbsp;&nbsp;
            </td>
              <%-- <td id="g41"> <%--style="display: none;"
                    <a href="JuniorCourseMaster.aspx">
                        <input type="radio"  value="5" id="Radio1" class="inputRadio" name="menu"
                            onclick="window.open('JuniorCourseMaster.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>&nbsp;&nbsp;
                </td>--%>
             
            </tr>
        </table>
    </div>



      <div class="header" style="   background: darkcyan;padding-left: 42%;">
        <table style="font-size: 16px;">
            <tr id="tr1">
                
             
              <td id="Td2" >
                 <a  href="CourseMaster.aspx" > <input type="radio"  value="9" id="Radio2"   checked="checked" class="inputRadio"
                   onclick="window.open('CourseMaster.aspx','_self');" />&nbsp;&nbsp;V-X</a>&nbsp;&nbsp;
            </td>
            <td id="Td3">
                <a  href="CourseMasterForX.aspx"><input type="radio"  value="3" id="Radio3" class="inputRadio" 
             onclick="window.open('CourseMasterForX.aspx','_self');" />&nbsp;&nbsp;X-PRELIMINARY</a>&nbsp;&nbsp;
            </td>
       
            </tr>
        </table>
    </div>

    


    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
     
            <tr style=" display: none;">
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Section&nbsp;
                </td>
                <td style="width: 8%;">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="tdbatchfor" align="left" style="width: 20%;">
                </td>
            </tr>
            
         <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Standard&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm"  onchange="fnchangname();">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
                   <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Semester
                </td>
                <td colspan="3">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnGetExistingDetails();">
                        <option value="3">FIRST UNIT </option>
                        <option value="1">FIRST TERM</option>
                        <option value="4">SECOND UNIT </option>
                        <option value="2">SECOND TERM</option>                                         
                    </select>
                </td>
            </tr>
            
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
        </table>
        <table class="data-table" style="width: 100%;">
            <%-- <tr>
                <td colspan="8" style="background-color: #D6E5F5; color: Navy;" align="Center">
                    SUBJECT CATEGORY
                </td>
                <td style="background-color:#D6E5F5;color:Navy;" align="right">
                    ALL EXAMS
                </td>
                <td align="left" style="background-color:#D6E5F5;color:Navy;">
                    <input type="checkbox" id="Checkbox11" onclick="funcheckall(this);" />
                </td>
                <td style="background-color:#D6E5F5;color:Navy;" colspan="2">
                </td>
            </tr>--%>
            <tr>
<%--                <td align="right" style="width: 246px">
                    Day To Day Observation -
                </td>
                <td align="left" class="style1">
                    <b>DDO</b>
                </td>--%>
                <td  class="style3" align="right" style=" color:red ">
                    DAY TO DAY OBSERVATION -
                </td>
                <td id="Unittest" class="style2" style=" color:red; font-weight:900; ">
                    DDO
                </td>
                <td class="style4" align="right" style=" color:red; ">
                    PRACTICAL/EXPERIMENT -
                </td>
                <td id="Assignment" class="style5" style=" color:red;font-weight:900; ">
                    PRAC/EXP
                </td>
                <td align="right" style=" color:red ">
                    UNIT TEST -
                </td>
                <td id="Ability" colspan="1"style=" color:red;font-weight:900; ">
                    UT
                </td>
                     <td align="right" style="color:Green;">
                    THEORY -
                </td>
                <td id="Td1" colspan="1" style="color:Green;font-weight:900;">
                    WRITTEN
                </td>
            </tr>
            <tr>
                <td align="right" style="width: 246px;color:red" >
                     ORAL WORK -
                </td>
                <td id="ActivityPractical" class="style1" style="color:red;font-weight:900;">
                    OW
                </td>
                <td class="style3" align="right" style="color:red">
                    OPEN BOOK TEST -
                </td>
                <td id="Internal" class="style2" style="color:red;font-weight:900;">
                   OBT
                </td>
                <td class="style4" align="right" style="color:red">
                   EXAM -
                </td>
                <td  id="NA" class="style5" style="color:red;font-weight:900;" >
                    EXAM
                </td>
                    <td class="style4" align="right" style="color:Green;" >
                   INTERNAL -
                </td>
                <td id="NAA" class="style5" style="color:Green;font-weight:900;">
                   ORAL
                </td>
          
            </tr>
            <tr>
                  <td  align="right" style="color:red">
                     ACTIVITY/PROJECT -
                </td>
                <td id="NAP" style="color:red;font-weight:900;">
                    ACT/PRO
                </td>
                <td align="right" style="width: 246px;color:red">
                    HOME/CLASS WORK -
                </td>
                <td class="style1" style="color:red;font-weight:900;">
                    HCW
                </td>
                <td class="style3" align="right">
                 <%--   PRACTICAL ---%>
                </td>
                <td id="Internal1D" >
<%--                    <b>PRAC </b>--%>
                </td>
               <td class="style3" align="right" style="color:Green;">
                  PRACTICAL 
                </td>
                <td id="Internal1" style="color:Green;font-weight:900;" >
                    PRAC 
                </td>
                
            </tr>
            <tr>
                <td colspan="8" class="Label" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="addTableRow('#CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Add subject details' length ='12'
                        onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>
        </table>
        <div style="overflow: scroll">
            <table class="data-table" id="CodeTable" style="width: 110%">
                <tr>
                    <td colspan="3">
                    </td>
                    <td id="ab" colspan="9" align="center" style="font-weight: 900; color:Red;">
                        FORMATIVE EVALUATION
                    </td>
                    <td id="Ac" colspan="5" align="center" style="font-weight: 900; color:Green;">
                        SUMMATIVE EVALUATION
                    </td>
                </tr>
                <tr id="subTitle">
                    <td class="" style="width: 1%;" align="center">
                    </td>
                    <td class="" style="width: 5%;color:Red; font-weight:900; font-family: Book Antiqua; " align="center">
                        SR NO
                    </td>
                    <td class="" style="width: 15%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                     SUBJECT TITLE   
                    </td>
                   <%-- <td class="" style="width: 5%;" align="center">
                        DDO
                    </td>--%>
                    <td  style="width: 5%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                     DDO   
                    </td>
                    <td  class="" style="width: 5%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                    OW   
                        
                    </td>
                    <td  class="" style="width: 5%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                     ACT/PRO   
                    </td>
                    <td  class="" style="width: 5%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                     PRAC/EXP  
                    </td>
                    <td id="ore" class="" style="width: 5%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                      OBT  
                    </td>
                    <td  class="" style="width: 5%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                        HCW
                    </td>
                       <td  class="" style="width: 5%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                    UT
                    </td>
                    <td  class="" style="width: 5%; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                        EXAM
                    </td>
                    <td class="" style="width: 8%; font-weight: 900; color:Red;font-weight:900; font-family: Book Antiqua;" align="center">
                        TOTAL<br />
                        (A)
                    </td>   
                      <td  class="Label" id="mina" style="width: 5%; display:none;  color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                      MIN MARKS
                       <br />(A)
                    </td>    
                    <td class="" style="width: 7%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                        WRITTEN
                    </td>
                    <td id="ori" class="" style="width: 7%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                        ORAL
                    </td>
                    <td class="" style="width: 7%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                        PRAC
                    </td>
                    <td class="" style="width: 10%;  color:Green; font-weight: bold;font-weight:900; font-family: Book Antiqua;" align="center">
                        TOTAL<br />
                        (B)
                    </td>
                        
                        <td class="" style="width: 10%; color:Blue;  font-weight: 900;font-weight:900; font-family: Book Antiqua;" align="center">
                        TOTAL<br />
                        (A)+(B)
                    </td>
                  <td class="Label" id="minb" style="width: 5%; display:none;  color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                   MIN MARKS
                    <br />(B)
                </td>
                </tr>
            </table>
        </div>
        <table class="data-table" style="width: 100%">
            <tr>
                <td align="center">
                    <input class="button"  tabindex="-1" id="btnsubmit" value="Submit" type="button" onclick="fninsertcourse();" />


                    <input class="button" tabindex="-1" id="btndownload" value="DownLoad File" type="button"
                        disabled="disabled" onclick="fnDownloadFile()" />
                    <%--<input class="button" tabindex="-1" id="btnclear" value="Clear" type="button" onclick="window.location='../Master/CourseMaster.aspx'" />--%>
                    <input class="button btn-danger" tabindex="-1" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(0)" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>

        <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
    </div>
</asp:Content>
