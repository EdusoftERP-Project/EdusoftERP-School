<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="JuniorCollegeMarksEntry.aspx.cs" Inherits="Entry_JuniorCollegeMarksEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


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
    </style>

<%--===================================================================================JavaScript==============================================================--%>   
<script type="text/javascript">
    $(document).ready(function () {

      $('#wait').hide();
        $("#ddlsemester").prop("disabled", true);
        fngetbatchcodes("4"); //To Add batches 


        $('#ddlsubjectCode').bind('change', function () {
            if ($('#ddlsubjectCode').val() != "0") {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    CheckForNew();

                }
                if ($('input[name=radiobutton]:checked').val() == "2")
                    fnGetExistingDetails();
            }
        });

        $('#ddlclass').bind('change', function () {
            fnGetSubjectCode();
            fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
        });

    });

    function funcheckall(control) {
        for (var i = 3; i < 12; i+=2) {
            var checkbox = $('#Checkbox' + i)[0];
            if (checkbox != null)
                if (control.checked == true)
                    checkbox.checked = true;
                else
                    checkbox.checked = false;
        }
    }

    function fnGetSubjectCode() { 
        $.ajax
		({
		    type: "POST",
		    url: "JuniorCollegeMarksEntry.aspx/GetSubjectType",
		    data: "{strclass:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            $('#ddlsubjectCode').get(0).options.length = 0
		            $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
		            });
		        }
		        else {
		            jAlert('Subjects Not Found', 'Error Message', function (r) {
		                $('#ddlsubjectCode').focus();
		            });
		            return;
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error S' + msg.d, 'Error Message', function (r) {
		            $('#ddlsubjectCode').focus();
		        });
		        return;
		    }
		});
    }


    function GetStudentDetail() {
        debugger;
          $('#wait').show();
        deleteRow('ExamTable');

        if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") {
            jAlert('Please select Batch', 'Information Message', function (r) {
              $('#wait').hide();
                $('#ddlclass').focus();
            });
            return;
        }
        if ($('#ddldivision').val() == "0") {
            jAlert('Please select Division', 'Information Message', function (r) {
              $('#wait').hide();
                $('#ddldivision').focus();
            });
            return;
        }
        if ($('#ddlsubjectCode').val() == "0") {
            jAlert('Please select subject', 'Information Message', function (r) {
              $('#wait').hide();
                $('#ddlsubjectCode').focus();
            });
            return;
        }
        var ExamID = "";
        for (var i = 3; i < 12; i+=2) {
            var checkbox = $('#Checkbox' + i)[0];
            if (checkbox.checked == true) {
                if (ExamID == "") {
                    ExamID = i;
                }
                else {
                    ExamID = ExamID + "," + i;
                }
            }
        }
        if (ExamID == "") {
            jAlert('Please select exam', 'Information Message', function (r) {
              $('#wait').hide();
                $('#btnsubmit').prop('disabled', null);
                $('#Checkbox1').focus();
            });
            return;
        }
        $.ajax({
            type: "POST",
            url: "JuniorCollegeMarksEntry.aspx/GetStudentDetails",
            data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + ",ExamID:'" + ExamID + "',studentCode:'" + $('#txtstudent')[0].value + "',ClassID:'" + $('#ddlclass option:selected').val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d != null) {
                    if (msg.d.length > 0) {
                        for (var i = 3; i < 12; i+=2) {
                            debugger;
                            var checkbox = $('#Checkbox' + i)[0];
                            switch (i) {
                                case 3:
                                    if (checkbox.checked == true) {
                                        $('#tdCheckBox3').show();
                                        $('#tdCheckBox3Max').show();
                                    }
                                    else {
                                        $('#tdCheckBox3').hide();
                                        $('#tdCheckBox3Max').hide();
                                    }
                                    break;
                                case 5:
                                    if (checkbox.checked == true) {
                                        $('#tdCheckBox5').show();
                                        $('#tdCheckBox5Max').show();
                                    }
                                    else {
                                        $('#tdCheckBox5').hide();
                                        $('#tdCheckBox5Max').hide();
                                    }
                                    break;
                                case 7:
                                    if (checkbox.checked == true) {
                                        $('#tdCheckBox7').show();
                                        $('#tdCheckBox7Max').show();
                                    }
                                    else {
                                        $('#tdCheckBox7').hide();
                                        $('#tdCheckBox7Max').hide();
                                    }
                                    break;
                                case 9:
                                    if (checkbox.checked == true) {
                                        $('#tdCheckBox9').show();
                                        $('#tdCheckBox9Max').show();
                                    }
                                    else {
                                        $('#tdCheckBox9').hide();
                                        $('#tdCheckBox9Max').hide();
                                    }
                                    break;
                                case 11:
                                    if (checkbox.checked == true) {
                                        $('#tdCheckBox11').show();
                                        $('#tdCheckBox11Max').show();
                                    }
                                    else {
                                        $('#tdCheckBox11').hide();
                                        $('#tdCheckBox11Max').hide();
                                    }
                                    break;
                            }
                        }
                        //addTableRow($('#ExamTable'), msg);
                        if (AddMaxMarks(false)) {
                          $('#wait').hide();
                            addTableRow($('#ExamTable'), msg);
                        }
                    }
                    else {
                      $('#wait').hide();
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', null);
                            $('#ddlsubjectCode').focus();
                        });
                    }
                }
                else {
                  $('#wait').hide();
                    jAlert('Record not found.', 'Information Message', function (r) {
                        $('#btnsubmit').prop('disabled', null);
                        $('#ddlsubjectCode').focus();
                    });
                }
            },
            error: function () {
              $('#wait').hide();
                $('#btnsubmit').prop('disabled', null);
                alert('Error occured load')
            }
        });
    }




    function AddMaxMarks(Isexists) {
        debugger;
        var ExamID = "";
        for (var i = 3; i < 12; i+=2) {
            var checkbox = $('#Checkbox' + i)[0];
            if (checkbox.checked == true) {
                if (ExamID == "") {
                    ExamID = i;
                }
                else {
                    ExamID = ExamID + "," + i;
                }
            }
        }
        $.ajax
            ({
                type: "POST",
                url: "JuniorCollegeMarksEntry.aspx/GetMaxMarks",
                data: "{SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',ExamID:'" + ExamID + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            debugger;
                            Isexists = true;
                            for (var z = 0; z < msg.d.length; z++) {
                                var exam = parseInt(msg.d[z].Exam);
                                $('#tdCheckBox' + exam + 'Max')[0].innerHTML = "(" + msg.d[z].MaxMarks + ")";
                                $('#hiddenCheckBox' + exam + 'Max')[0].value = msg.d[z].MaxMarks;
                            }
                        }
                        else {
                            Isexists = false;
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#ddlsubjectCode').focus();
                            });
                        }
                    }
                    else {
                        Isexists = false;
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', null);
                            $('#ddlsubjectCode').focus();
                        });
                    }
                },
                error: function () {
                    Isexists = false;
                    $('#btnsubmit').prop('disabled', null);
                    alert('Error occured load.')
                }
            });
            debugger;
            return Isexists;
        }
     



    //add /del col in table
        function addTableRow(jQtable, msg) {
            debugger;
            jQtable.each(function () {
                debugger;
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;

                for (var z = 0; z < msg.d.length; z++) {
                    debugger;

                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:

                                if ($('#Checkbox3')[0].checked == true) {  //To Select ExamType

                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                        tds += "<td style='width:5%;'align='center' >";
                                        if ($('#hiddenCheckBox3Max')[0].value.toLowerCase() == "na") {
                                            tds += "<input id='firstunit_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_3" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3' disabled ='disabled'/></td>";
                                        }
                                        else {
                                            tds += "<input id='firstunit_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_3" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3'/></td>";
                                        }
                                    }
                                    else {
                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, 3);
                                        if (marks != "") {
                                            tds += "<td style='width:5%;'align='center' >";
                                            if ($('#hiddenCheckBox3Max')[0].value.toLowerCase() == "na")
                                                tds += "<input id='firstunit_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_3" + "' type='text'  onfocus='DoFocus(this);' class='inputText' style='width:60%;' maxlength='3' value='" + marks + "' disabled ='disabled'/></td>";
                                            else
                                                tds += "<input id='firstunit_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_3" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3' value='" + marks + "'/></td>";

                                        }
                                        else {
                                            // $('#tdfirstunit').hide();
                                            // $('#tdfirstunitMax').hide();
                                            $('#Checkbox3')[0].checked = false;
                                        }
                                    }

                                }
                                break;
                            case 4:
                                if ($('#Checkbox5')[0].checked == true) {

                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                        tds += "<td style='width:5%;'align='center' >";
                                        if ($('#hiddenCheckBox5Max')[0].value.toLowerCase() == "na") {
                                            tds += "<input id='txtfirstsem_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_5" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3' disabled ='disabled'/></td>";
                                        }
                                        else {
                                            tds += "<input id='txtfirstsem_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_5" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3' /></td>";
                                        }
                                    }
                                    else {
                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, 5);
                                        if (marks != "") {
                                            tds += "<td style='width:5%;'align='center' >";
                                            if ($('#hiddenCheckBox5Max')[0].value.toLowerCase() == "na") {
                                                tds += "<input id='txtfirstsem_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_5" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;'  maxlength='2' value='" + marks + "' disabled ='disabled' '/></td>";
                                            }
                                            else {
                                                tds += "<input id='txtfirstsem_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_5" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;'  maxlength='2' value='" + marks + " '/></td>";
                                            }
                                        }
                                        else {
                                            // $('#tdfirstsem').hide();
                                            // $('#tdfirstsemMax').hide();
                                            $('#Checkbox5')[0].checked = false;
                                        }
                                    }

                                }
                                break;
                            case 5:
                                if ($('#Checkbox7')[0].checked == true) {

                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                        tds += "<td style='width:5%;'align='center' >";
                                        if ($('#hiddenCheckBox7Max')[0].value.toLowerCase() == "na") {
                                            tds += "<input id='txtsecondunit_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_7" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3' disabled ='disabled'/></td>";
                                        }
                                        else {
                                            tds += "<input id='txtsecondunit_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_7" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3'/></td>";
                                        }
                                    }
                                    else {
                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, 7);
                                        if (marks != "") {
                                            tds += "<td style='width:5%;'align='center' >";
                                            if ($('#hiddenCheckBox7Max')[0].value.toLowerCase() == "na")
                                                tds += "<input id='txtsecondunit_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_7" + "' type='text'  onfocus='DoFocus(this);' class='inputText' style='width:60%;' maxlength='3' value='" + marks + "' disabled ='disabled'/></td>";
                                            else
                                                tds += "<input id='txtsecondunit_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_7" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='2' value='" + marks + "'/></td>";
                                        }
                                        else {
                                            // $('#tdsecondunit').hide();
                                            // $('#tdsecondunitMax').hide();
                                            $('#Checkbox7')[0].checked = false
                                        }
                                    }

                                }
                                break;
                            case 6:
                                if ($('#Checkbox9')[0].checked == true) {
                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                        tds += "<td style='width:5%;'align='center' >";
                                        if ($('#hiddenCheckBox9Max')[0].value.toLowerCase() == "na") {
                                            tds += "<input id='txtsecondsem_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_9" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3' disabled ='disabled'/></td>";
                                        }
                                        else {
                                            tds += "<input id='txtsecondsem_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_9" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3'/></td>";
                                        }

                                    }
                                    else {
                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, 9);
                                        if (marks != "") {
                                            tds += "<td style='width:5%;'align='center' >";
                                            if ($('#hiddenCheckBox9Max')[0].value.toLowerCase() == "na")
                                                tds += "<input id='txtsecondsem_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_9" + "' type='text'  onfocus='DoFocus(this);' class='inputText' style='width:60%;' maxlength='3' value='" + marks + "' disabled ='disabled'/></td>";
                                            else
                                                tds += "<input id='txtsecondsem_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_9" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;' maxlength='3' value='" + marks + "'/></td>";
                                        }
                                        else {
                                            //$('#tdsecondsem').hide();
                                            // $('#tdsecondsemMax').hide();
                                            $('#Checkbox9')[0].checked = false;
                                        }

                                    }
                                }

                                break;
                            case 7:
                                if ($('#Checkbox11')[0].checked == true) {

                                    if ($('input[name=radiobutton]:checked').val() == "1") {
                                        tds += "<td style='width:5%;'align='center' >";
                                        if ($('#hiddenCheckBox11Max')[0].value.toLowerCase() == "na") {
                                            tds += "<input id='txtpractical_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_11" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;'  maxlength='3' disabled ='disabled'/></td>";
                                        }
                                        else {
                                            tds += "<input id='txtpractical_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_11" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;'  maxlength='3'/></td>";
                                        }
                                    }
                                    else {
                                        var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, 11);
                                        if (marks != "") {
                                            tds += "<td style='width:5%;'align='center' >";
                                            if ($('#hiddenCheckBox11Max')[0].value.toLowerCase() == "na") {
                                                tds += "<input id='txtpractical_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_11" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;'  maxlength='3' value='" + marks + "' disabled ='disabled' '/></td>";
                                            }
                                            else {
                                                tds += "<input id='txtpractical_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_11" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:60%;'  maxlength='3' value='" + marks + "'/></td>";
                                            }

                                        }
                                        else {
                                           // $('#tdpractical').hide();
                                           // $('#tdpracticalMax').hide();
                                            $('#Checkbox11')[0].checked = false;
                                        }
                                    }
                                }
                                break;
                            ////For PE            
                            //                               case 8:              
                            //                               if ($('input[name=radiobutton]:checked').val() == "1") {              
                            //                                  tds += "<td style='width:5%;'align='left' >";              
                            //                                  tds += "<input id='txtPE_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_10" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:35px;'  maxlength='1'/></td>";              
                            //                               }              
                            //                               else {              
                            //                                  var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, 10);              
                            //                                  if (marks != "") {              
                            //                                  tds += "<td style='width:5%;'align='left' >";              
                            //                                  tds += "<input id='txtPE_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_10" + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='inputText' style='width:35px;' maxlength='1' value='" + marks + "'/></td>";              
                            //                               }              
                            //                               }              
                            //                               break;              
                        }
                    }
                    tds += '</tr>';

                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                }
            });
        ////add keydownenven to textbox
        //$('#ExamTable input:text').each(function (index) {
        $('#ExamTable input:text').each(function (index) {
            var textbox = $(this)[0];
            fnkeydown(textbox);
        });
    }



    //CHECK PROPER VALUE AND MAX MARKS
    function onblurcheckvalue(fld) {
        debugger;
        fld.className = 'normalfld';
        var IsCorrect = true;

        if (fld.value != "A" && fld.value != "NA" && fld.value != "" && fld.value != "C") {
            var splitValue = fld.id.split('_');
            switch (splitValue[3]) {
                case "3":
//                    if (fld.value.toLowerCase().indexOf('a') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('na') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('n') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('c') != -1)
//                        fld.value = "C";

                    if (parseInt($('#hiddenCheckBox3Max')[0].value) < parseInt(fld.value)) {
                        jAlert('Please check marks, its exeed than max marks.', 'warning Message', function (r) {
                            IsCorrect = false;
                            fld.focus();
                        });
                        return;
                    }
                    break;
                case "5":
//                    if (fld.value.toLowerCase().indexOf('a') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('na') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('n') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('c') != -1)
//                        fld.value = "C";

                    if (parseInt($('#hiddenCheckBox5Max')[0].value) < parseInt(fld.value)) {
                        jAlert('Please check marks, its exeed than max marks.', 'warning Message', function (r) {
                            IsCorrect = false;
                            fld.focus();
                        });
                        return;
                    }
                    break;
                case "7":
//                    if (fld.value.toLowerCase().indexOf('a') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('na') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('n') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('c') != -1)
//                        fld.value = "C";

                    if (parseInt($('#hiddenCheckBox7Max')[0].value) < parseInt(fld.value)) {
                        jAlert('Please check marks, its exeed than max marks.', 'warning Message', function (r) {
                            IsCorrect = false;
                            fld.focus();
                        });
                        return;
                    }
                    break;
                case "9":
//                    if (fld.value.toLowerCase().indexOf('a') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('na') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('n') != -1)
//                        fld.value = "A";
//                    else if (fld.value.toLowerCase().indexOf('c') != -1)
//                        fld.value = "C";

                    if (parseInt($('#hiddenCheckBox9Max')[0].value) < parseInt(fld.value)) {
                        jAlert('Please check marks, its exeed than max marks.', 'warning Message', function (r) {
                            IsCorrect = false;
                            fld.focus();
                        });
                        return;
                    }
                    break;
                case "11":
//                    if ($('#hiddenIsPractical')[0].value.toLowerCase() != "na") {
//                        if (fld.value.toLowerCase().indexOf('a') != -1)
//                            fld.value = "A";
//                        else if (fld.value.toLowerCase().indexOf('na') != -1)
//                            fld.value = "A";
//                        else if (fld.value.toLowerCase().indexOf('n') != -1)
//                            fld.value = "A";
//                        else if (fld.value.toLowerCase().indexOf('c') != -1)
//                            fld.value = "C";
//                    }
                    if (parseInt($('#hiddenCheckBox11Max')[0].value) < parseInt(fld.value)) {
                        jAlert('Please check marks, its exeed than max marks.', 'warning Message', function (r) {
                            IsCorrect = false;
                            fld.focus();
                        });
                        return;
                    }
                    break;
            }
        }
        return IsCorrect;
    }  
      



    function deleteRow(tableID) {
        debugger;
        for (var i = 3; i < 12; i+=2) {
            $('#tdCheckBox' + i + 'Max')[0].innerHTML = "";
        }
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;

            for (i = 2; i < rowCount; i++) {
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




<%--=================================================================================To Insert & Update Marks===================================================================--%>
       function fnkeydown(control) {
            debugger;
            $(control).bind('keydown', function (e) {
            debugger;
                var key = e.which;
                if (key != 13) {
                    if ((key >= 96 && key <= 105) || (key >= 48 && key <= 57) || (key == 9)|| (key == 65)|| (key == 67)|| (key == 8)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else if (key == 13) {
                    debugger;
                    if (onblurcheckvalue(control)) {
                        var splitValue = control.id.split('_');
                        if (control.value != "") {
                            fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                        }
                    }
                    else
                        return false;
                }
            });
          }

        function keypress(control) {
            debugger;

            $(control).bind('keyup', function (e) {
                var key = e.which;
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "")
                        fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                }
            });
        }

        $.fn.focusNextInputField = function () {
            debugger;
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                    else
                        if (fields.eq(index + 2)[0].disabled == false)
                            fields.eq(index + 2).focus();
                }
                return false;
            });
        };
       
        function fninsertmarks(studentcode, RollNumber, Exam, Marks, control) {
            debugger;
              $('#wait').show();
            if ($('#ddlsubjectCode').val() == "") {
                jAlert('Please enter subject code', 'Information Message', function (r) {
                    $('#ddlsubjectCode').focus();
                });
                return;
            }
            if ($('#ddlsubjectCode option:selected').val() == 13) {
                Exam = 16;
            }
            var ListDetails = [
            $('#ddlbatch option:selected').val(),
            studentcode,
            RollNumber,
            Exam,
            $('#ddlsemester option:selected').val(),
            $('#ddlsubjectCode option:selected').val(),
            Marks, 0, $('input[name=radiobutton]:checked').val(),
                $('#ddlclass option:selected').val(), $('#ddldivision option:selected').text()];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
            ({
                type: "POST",
                data: jsonText,
                url: "JuniorCollegeMarksEntry.aspx/InsertupdateMarkDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    $('#' + control.id).focusNextInputField();
                                }
                                if (msg.d == "-3") {
                                  $('#wait').hide();
                                    jAlert('Course master not created for selected Section.', 'Information Message', function (r) {
                                        $(control).focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            $('#' + control.id).focusNextInputField();
                                            $(control).css("background-color", "#ffffcc");
                                            break;
                                        case "2":
                                            $('#' + control.id).focusNextInputField();
                                            $(control).css("background-color", "#ffffcc");
                                            break;
                                        default:
                                          $('#wait').hide();
                                            jAlert('Mark details  not updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                              $('#wait').hide();
                                jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {
                          $('#wait').hide();
                            jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                            });
                            return;
                        }
                    }
                    else {
                      $('#wait').hide();
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                        });
                        return;
                    }
                },
                error: function (msg) {
                  $('#wait').hide();
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }     


       //get updated mark
        function fngetObtainedMarks(studentcode, rollnumber, exam) {
            var Marks = "0";
            $.ajax({
                type: "POST",
                data: "{SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',studentcode:" + studentcode + ",RollNumber:" + rollnumber + ",Exam:" + exam + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "JuniorCollegeMarksEntry.aspx/GetMarkDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function(msg) {
                    Marks = msg.d;
                },
                error: function(msg) {
                    alert(msg.d);
                }
            });
            return Marks;
        }


</script>
<%--======================================================================================HTML===================================================================--%>
    <input type="hidden" id="hiddenCheckBox3Max" enableviewstate="true" />
    <input type="hidden" id="hiddenCheckBox5Max" enableviewstate="true" />
    <input type="hidden" id="hiddenCheckBox7Max" enableviewstate="true" />
    <input type="hidden" id="hiddenCheckBox9Max" enableviewstate="true" />
    <input type="hidden" id="hiddenCheckBox11Max" enableviewstate="true" />
   
  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination >> Junior College Marks Entry </span>
    <div class="header" style="padding-left: 0%;">
        <table style="font-size: 16px;"   align="center">
            <tr>
            <%--     <td id="Td3"--%> <%--style="display: none;"--%>
                 <%--<a href="kindergardenmarksentry.aspx">
                        <input type="radio" value="4" id="Radio1" class="inputRadio" 
                            name="menu" onclick="window.open('kindergardenmarksentry.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
                </td>---%>
                <td id="g17" <%--style="display: none;"--%>>
                    <a href="PrePrimaryMarksEntry.aspx">
                        <input type="radio" value="1" id="rbtmonth" class="inputRadio" 
                            name="menu" onclick="window.open('PrePrimaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="g18" <%--style="display: none;"--%>>
                    <a href="PrimaryMarksEntry.aspx">
                        <input type="radio" value="2" id="rbtcomputer" class="inputRadio" name="menu" onclick="window.open('PrimaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="g19" <%--style="display: none;"--%>>
                    <a href="SecoundaryMarksEntry.aspx">
                        <input type="radio" value="3" id="rbtterm" class="inputRadio" name="menu" onclick="window.open('SecoundaryMarksEntry.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
                </td>
                <td id="g20" <%--style="display: none;"--%>>
                    <a href="JuniorCollegeMarksEntry.aspx">
                        <input type="radio"  value="5" id="Radio2" class="inputRadio" name="menu" checked="checked"
                            onclick="window.open('JuniorCollegeMarksEntry.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>
                </td>
            </tr>
        </table>
    </div>
  
   <div class="header" style="background-color: #D6E5F5; color: #050D14;padding-left:0px;">
   <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE</center>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Semester
                </td>
                <td colspan="3">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnGetExistingDetails();">
                        <option value="1">First Unit Test</option>
                        <option value="2">First Semester</option>
                        <option value="3">Second Unit Test</option>
                        <option value="4">Second Semester</option>
                    </select>
                </td>
            </tr>
            <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Section&nbsp;
                </td>
                <td style="width: 8%;">
                    <select style="width: 150px;" id="ddlbatch" class="form-control input-sm">
                        <option value="0">JR.COLLEGE</option>
                    </select>
                </td>
                <td class="Label" id="tdbatchfor" align="left" style="width: 20%;">
                </td>
            </tr>


            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Batch&nbsp;
                </td>
                <td class="Label" align="left" style="width: 25%;" colspan="1">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                       <option value="0">Select</option>
                    </select>
                </td>

                  <td class="col-sm-2" align="right" style="width: 25%;">
                    Division&nbsp;
                </td>
                <td style="width: 25%;" colspan="1">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

            </tr>






        

            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Student Code&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" style="width: 150px" onblur="DoBlur(this);"
                        class="form-control input-sm" value="YYY" />
                </td>

                <td class="col-sm-2" align="right" style="width: 25%;">
                    Subject&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                        <select id="ddlsubjectCode" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>




                <td class="Label" style="display:none;" id="txtname" colspan="2">
                </td>
                 <td class="Label" style="display:none;" id="txtsubname" colspan="2" >
                </td>
            </tr>
        



           <tr>
                <td style="background-color: #D6E5F5;" align="left">
                    SELECT EXAM TO ENTRY OF MARKS
                    </td>
                    <td colspan="3" style="background-color: #D6E5F5;">
                    <input type="checkbox" id="Checkbox10" checked="checked" onclick="funcheckall(this);" />ALL SUBJECTS
                </td>
            </tr>


            <tr>
                <td class="Label" align="right" style="width: 26%;">
                    First Unit Test
                </td>
                <td align="left" colspan="1">
                    <input type="checkbox" checked="checked" id="Checkbox3" />
                </td>
                 <td class="Label" align="right">
                    First Semester Exam
                </td>
                <td colspan="1">
                    <input type="checkbox" checked="checked" id="Checkbox5" />
                </td>
            </tr>
            
            <tr>
                <td class="Label" align="right" checked="checked" style="width: 26%;">
                    Second Unit Test
                </td>
                <td align="left" colspan="1">
                    <input type="checkbox" checked="checked" id="Checkbox7" />
                </td>

                 <td class="Label" align="right">
                    Second Semester Exam
                </td>
                <td colspan="1">
                    <input type="checkbox" checked="checked" id="Checkbox9" />
                </td>
            </tr>
          
            <tr>
                <td class="Label" align="right">
                    Practical
                </td>
                <td colspan="3">
                    <input type="checkbox" checked="checked" id="Checkbox11" />
                </td>
            </tr>
            <tr>
                <td colspan="8" align="center">
                    <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="GetStudentDetail();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
</div>
   
<%--===================================================================AutoTable===============================================================================--%>

    <div style="font-size: 13px;">
            <table class="data-table" id="ExamTable" style="width: 100%">
                <tr>
                    <td class="Label" style=" color:Blue; width: 8%; font-weight: bold;">
                        Student Code
                    </td>
                    <td class="Label" style="color:Blue;width: 5%; font-weight: bold;">
                        Roll No.
                    </td>
                    <td class="Label" align="center" style="color:Blue;width: 30%; font-weight: bold; text-align: center;">
                        Student Name
                    </td>
                    <td class="Label" id="tdCheckBox3" style="color:Blue;width: 8%; font-weight: bold; text-align: center;">
                       First Unit
                    </td>
                    <td class="Label" id="tdCheckBox5" style="color:Blue;width: 8%; font-weight: bold; text-align: center;">
                        First Semester
                    </td>
                    <td class="Label" id="tdCheckBox7" style="color:Blue;width: 8%; font-weight: bold; text-align: center;">
                       Second Unit 
                    </td>
                    <td class="Label" id="tdCheckBox9" style="color:Blue;width: 8%; font-weight: bold; text-align: center;">
                       Second Semester
                    </td>
                    <td class="Label" id="tdCheckBox11" style="color:Blue;width: 8%; font-weight: bold; text-align: center;">
                        Oral/Project/ Pactical
                    </td>
                </tr>
                <tr>
                    <td class="Label">
                    </td>
                    <td class="Label">
                    </td>
                    <td class="Label">
                    </td>
                    <td class="Label" id="tdCheckBox3Max" style="text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox5Max" style="text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox7Max" style="text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox9Max" style="text-align: center; font-weight: bold;">
                    </td>
                    <td class="Label" id="tdCheckBox11Max" style="text-align: center; font-weight: bold;">
                    </td>
                </tr>
            </table>
        </div>

              <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>


</asp:Content>

