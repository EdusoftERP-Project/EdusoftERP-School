<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="TopperEntry.aspx.cs" Inherits="Entry_TopperEntry" %>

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
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $('#ddldivision').focus();
            fngetDivison(); //getMarks();
            $('#txttotalmarks')[0].value = 600;
        });
        function getMarks() {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "TopperEntry.aspx/GetMarks",
                data: "{standard:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                       // $('#txttotalmarks')[0].value = msg.d[0].Total1;
                        $('#txttotalmarks').prop('disabled', true);
                        $('#txttotalmarks')[0].value = 900;
                        $('#btnsubmit').focus();
                    }
                    else {
                        $('#txttotalmarks').prop('disabled', null);
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
        }
        function fngetDivison() {

            $.ajax
            ({
                type: "POST",
                url: "TopperEntry.aspx/GetDivision",
                data: "{standard:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddldivision').get(0).options.length = 0
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
                        });
                        $('#ddldivision').focus();
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
        }

        function fngetdata() {

           
            $('#wait').show();
	  
            debugger;
            if ($('input[name=radiobutton]:checked').val() == "1") {
                if ($('#txttotalmarks')[0].value == "" || $('#txttotalmarks')[0].value == "0") {
                    jAlert('Please enter total marks', 'Information Message', function (r) {
                        $('#txttotalmarks').focus();
                        $('#wait').hide();
                    });
                    return;
                }
                else
                    $('#txttotalmarks').prop('disabled', true);
            }
            $.ajax
           
            ({
                type: "POST",
                url: "TopperEntry.aspx/Getdata",
                data: "{standard:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
//                        deleteRow('autocompleteTable');
                        $('#autocompleteTable').show();
                        addTableRowDetails('#autocompleteTable', msg);
                        $('#ddlclass').focus();
                        $('#hiddenbatch')[0].value = msg.d[0].FatherName;

                        $('#btnsubmit').prop('disabled', true);
                        $('#wait').hide();
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#ddldivision').focus();
                            $('#wait').hide();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                        $('#wait').hide();
                    });
                    return;
                }
            });
        }
        function addTableRowDetails(jQtable, msg) {
            debugger;
            $('#txttotalmarks').prop('disabled', null);
            deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                if ($('input[name=radiobutton]:checked').val() == "2")
                    $('#txttotalmarks')[0].value = msg.d[z].Total1;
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
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].RollNumber
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
//                            case 3:
//                                tds += "<td style='width:25%;'align='left' >";
//                                tds += msg.d[z].Name
//                                tds += "</td>";
//                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal1' id='txt1_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Total1 + "' type='text'  class='form-control input-sm' style='width:55px;'  onblur='DoBlur1(this);' maxlength='3' onkeyup='this.value = minmax(this.value, 0, 100)' value='" + msg.d[z].Total1 + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal1' id='txt1_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Total1 + "' type='text'   class='form-control input-sm' style='width:55px;'  maxlength='3' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' value='" + msg.d[z].Total1 + "' disabled='disabled'/></td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal2' id='txt2_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper1T + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper1T + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal2' id='txt2_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper1T + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper1T + "' disabled='disabled'/></td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal3' id='txt3_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper2T + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper2T + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal3' id='txt3_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper2T + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper2T + "' disabled='disabled'/></td>";
                                break;

                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal4' id='txt4_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper3T + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper3T + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal4' id='txt4_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper3T + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper3T + "' disabled='disabled'/></td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal5' id='txt5_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper4T + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper4T + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal5' id='txt5_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper4T + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper4T + "' disabled='disabled'/></td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal6' id='txt6_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper5T + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper5T + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal6' id='txt6_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper5T + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper5T + "' disabled='disabled'/></td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal7' id='txt7_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper4A + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper4A + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal7' id='txt7_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper4A + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper4A + "' disabled='disabled'/></td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal8' id='txt8_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper5A + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper5A + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal8' id='txt8_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper5A + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);'onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper5A + "' disabled='disabled'/></td>";
                                break;
                              case 11:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal9' id='txt9_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper6A + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper6A + "'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal9' id='txt9_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Paper6A + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' onkeyup='this.value = minmax(this.value, 0, 100)' maxlength='3' value='" + msg.d[z].Paper6A + "' disabled='disabled'/></td>";
                                break;
                           
                           case 12:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    tds += "<input name='internal' class='internal10' id='txt10_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Total2 + "' type='text'  class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' maxlength='3' value='" + msg.d[z].Total2 + "' disabled='disabled'/></td>";
                                }
                                else
                                    tds += "<input name='internal' class='internal10' id='txt10_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "_" + msg.d[z].Name + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Total2 + "' type='text'   class='form-control input-sm' style='width:55px;' onblur='DoBlur1(this);' maxlength='3' value='" + msg.d[z].Total2 + "' disabled='disabled'/></td>";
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
            $('#autocompleteTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
                fnkeydown(textbox);
            });
        }


        function minmax(value, min, max) {
            debugger;
            if (parseInt(value) < min || isNaN(parseInt(value)))
                return 0;
            else if (parseInt(value) > max)
                return 100;
            else return value;
        }

        function keypress(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if
				    (
					    (key > 95 && key < 106 || key == 09 || key == 08)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            });
        }
        function fnkeydown(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;

                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "") {

                        if (control.value > $('#txttotalmarks')[0].value) {
                            jAlert('Please enter proper marks', 'Information Message', function (r) {
                                $(control).focus();
                            });
                            return
                        }
                        fninsertmarks(splitValue[1], splitValue[2], splitValue[3], splitValue[4], splitValue[5], control.value, control);
                    }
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

        function DoBlur1(value) {
            debugger;
            $('#hidden1total')[0].value = 100;

            var totalsss = 0;
            if ($('.internal1')[0].value <= $('#hidden1total')[0].value) {

                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);

            } else if ($('.internal2')[0].value <= $('#hidden1total')[0].value) {
                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);
            }
            else if ($('.internal3')[0].value <= $('#hidden1total')[0].value) {
                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);
            }
            else if ($('.internal4')[0].value <= $('#hidden1total')[0].value) {
                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);
            }
            else if ($('.internal5')[0].value <= $('#hidden1total')[0].value) {
                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);
            }
            else if ($('.internal6')[0].value <= $('#hidden1total')[0].value) {
                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);
            }
            else if ($('.internal7')[0].value <= $('#hidden1total')[0].value) {
                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);
            }
            else if ($('.internal8')[0].value <= $('#hidden1total')[0].value) {
                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);
            }
            else if ($('.internal9')[0].value <= $('#hidden1total')[0].value) {
                $('.internal10')[0].value = parseFloat($('.internal1')[0].value) + parseFloat($('.internal2')[0].value)
            + parseFloat($('.internal3')[0].value) + parseFloat($('.internal4')[0].value)
             + parseFloat($('.internal5')[0].value)
            + parseFloat($('.internal6')[0].value) + parseFloat($('.internal7')[0].value)
            + parseFloat($('.internal8')[0].value) + parseFloat($('.internal9')[0].value);
            }
            else {
                jAlert('Please enter marks under 100', 'Information Message', function (r) {
                  
                });
                return;
            }
        }
        function DoBlur11(value) {
            debugger;
            var Total = 0;
            var table = document.getElementById('autocompleteTable');

            var count = table.rows.length
            var strResult;
            var rows = $('#autocompleteTable tr:gt(0)');
            var date = "", English = ""; Hindi = ""; Marathi = ""; Maths = ""; IT = ""; Science = ""; Scoialsci1 = ""; Scoialsci2 = ""; Socialservice = "";

            var splitValue = value.id.split('_');

                if (splitValue[0] == "txt10") {
                    Total = splitValue[0];
                }
                if (splitValue[0] == "txt1") {
                    //English = $('#txt1')[0].value;
                    English = $("#txt1").val();
                   //English = splitValue[0];
                }
                if (splitValue[0] == "txt2") {
                    Hindi = splitValue[0];
                }
                if (splitValue[0] == "txt3") {
                    Marathi = this.splitValue[0].value;
                }
                if (splitValue[0] == "txt4") {
                    Maths = this.splitValue[5].value;
                }
                if (splitValue[0] == "txt5") {
                    IT = this.splitValue[5].value;
                }
                if (splitValue[0] == "txt6") {
                    Science = this.splitValue[5].value;
                }
                if (splitValue[0] == "txt7") {
                    Scoialsci1 = this.splitValue[5].value;
                }
                if (splitValue[0] == "txt8") {
                    Scoialsci2 = this.splitValue[5].value;
                }
                if (splitValue[0] == "txt9") {
                    Socialservice = this.splitValue[5].value;
                }
                var totalmarks = parseFloat(English == "" ? 0 : English + Hindi == "" ? 0 : Hindi + Marathi == "" ? 0 : Marathi + Maths == "" ? 0 : Maths + IT == "" ? 0 : IT + Science == "" ? 0 : Science + Scoialsci1 == "" ? 0 : Scoialsci1 + Scoialsci2 == "" ? 0 : Scoialsci2 + Socialservice == "" ? 0 : Socialservice);
               // var totalmarks = parseFloat(English+ Hindi + Marathi + Maths + IT + Science + Scoialsci1 + Scoialsci2 + Socialservice);
                Total = totalmarks;
            
        }

        function fninsertmarks(StudentCode, GrNumber, Name, Rollno, Marksd, Marks, control) {
            debugger;

            if ($('#ddldivision option:selected').val() == "0") {
                jAlert('Please select division', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#txttotalmarks')[0].value == "") {
                jAlert('Please enter total marks', 'Information Message', function (r) {
                    $('#txttotalmarks').focus();
                });
                return;
            }
            var table = document.getElementById('autocompleteTable');

            var count = table.rows.length
            var strResult;
            var rows = $('#autocompleteTable tr:gt(0)');
            rows.each(function (index) {

                var date = "", English = ""; Hindi = ""; Marathi = ""; Maths = ""; IT = ""; Science = ""; Scoialsci1 = ""; Scoialsci2 = ""; Socialservice = "";


                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        debugger;
                        if (this.childNodes[0].type == "text") 
                        {
                            debugger;
                            if (this.childNodes[0].name == "internal") 
                            {
                                var splitValue = this.childNodes[0].id.split('_');

                                if (splitValue[0] == "txt1") {
                                    English = this.childNodes[0].value;
                                }
                                else if (splitValue[0] == "txt2") {
                                    Hindi = this.childNodes[0].value;
                                }
                                else if (splitValue[0] == "txt3") {
                                    Marathi = this.childNodes[0].value;
                                }
                                else if (splitValue[0] == "txt4") {
                                    Maths = this.childNodes[0].value;
                                }
                                else if (splitValue[0] == "txt5") {
                                    IT = this.childNodes[0].value;
                                }
                                else if (splitValue[0] == "txt6") {
                                    Science = this.childNodes[0].value;
                                }
                                else if (splitValue[0] == "txt7") {
                                    Scoialsci1 = this.childNodes[0].value;
                                }
                                else if (splitValue[0] == "txt8") {
                                    Scoialsci2 = this.childNodes[0].value;
                                }
                                else if (splitValue[0] == "txt9") {
                                    Socialservice = this.childNodes[0].value;
                                }
                                 else if (splitValue[0] == "txt10") {
                                    Total = this.childNodes[0].value;
                                }
         

                                StudentCode = splitValue[1];

                                GrNumber = splitValue[2];
                                
                                Name = splitValue[3];
                                
                                RollNumber = splitValue[4];
                                
                            }
                        }
                    }
                });
            var ListDetails = [$('#ddldivision option:selected').text(),
                                StudentCode, //1
                                Name,
                                Rollno,
                                GrNumber,
                                English,
                                Hindi,
                                 Marathi,
                                  Maths,
                                   IT,
                                    Science,
                                     Scoialsci1,
                                      Scoialsci2,
                                       Socialservice,
                                        Total,
                                 //3
                                $('input[name=radiobutton]:checked').val(),
                                $('#ddlclass option:selected').text(), //5
            //                                $('#ddlsubjectCode option:selected').val(),
                                $('#hiddenbatch')[0].value,
                                $('#txttotalmarks')[0].value
                                ];

            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "TopperEntry.aspx/InsertupdateMarkDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "null" && msg.d != null && msg.d != "Error") {
                        if (msg.d == "-2") {
                            $('#' + control.id).focusNextInputField();
                        }
                        if (msg.d == "103") {
                            jAlert('Marks Updated.', 'Information Message', function (r) {
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    $('#' + control.id).focusNextInputField();
                                    $(control).css("background-color", "#C9F408");
//                                    jAlert('Marks inserted Succesfully.', 'Information Message', function (r) {
//                                    });
                                    break;
                                case "2":
                                    $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();  
                                    $(control).css("background-color", "#C9F408");
                                    jAlert('Marks Updated Succesfully.', 'Information Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Marks not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                    }
                },
                error: function (msg) {
                    jAlert('Error Description: ' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        });
      }


        $.fn.focusNextInputField = function () {
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                }
                return false;
            });
        };
        function OnRadioClick(ratio) {
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txttotalmarks')[0].value = "";
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            $('#txttotalmarks').prop('disabled', null);
            $('#btnsubmit').prop('disabled', null);
            $('#rbtexisting').prop('checked', null);
            $('#rbtnew').prop('checked', 'checked');
            if (ratio.value == "2") {
                $('#rbtexisting').prop('checked', 'checked');
                $('#txttotalmarks').prop('disabled', true);
                $('#rbtnew').prop('checked', null);
            }
            $('#ddldivision').focus();
            fngetDivison();
        }

        function fngetDivison() {

            $.ajax
            ({
                type: "POST",
                url: "TopperEntry.aspx/GetDivision",
                data: "{standard:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddldivision').get(0).options.length = 0
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
                        });
                        $('#ddldivision').focus();
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
        }



    </script>
    <input type="hidden" id="hiddenstudentid" enableviewstate="true" />
     <input type="hidden" id="hidden1total" enableviewstate="true" />
     <input type="hidden" id="hiddenbatch" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        EXAMINATION >> SSC Student Result </span>
    <div class="header" style="padding-left: 0px;">
    <center>
        <table style="font-size: 16px;">
            <tr>
            <td id="g43">
                    <a href="SSCStudentEntry.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('SSCStudentEntry.aspx','_self');" />&nbsp;&nbsp;STATUS
                        &nbsp;&nbsp;</a>&nbsp;&nbsp;
                </td>
                <td id="g44">
                    <a href="TopperEntry.aspx">
                        <input type="radio" checked="checked" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('TopperEntry.aspx','_self');" />&nbsp;&nbsp;MARKS
                    </a>
                </td>
            </tr>
        </table></center>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;PADDING-LEFT: 0px;">
    <center><input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATE&nbsp;</center>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr style=" display:none;">
                <td class="Label" align="right" style="width: 40%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddlclass" style="width: 140px;" disabled="disabled" class="form-control input-sm">
                        <option value="0">TENTH</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 38%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 09%;">
                    Total Marks&nbsp;
                </td>
                <td>
                    <input type="text" id="txttotalmarks" style="width: 140px;" class="form-control input-sm" />
                </td>
            </tr>
            <tr style="display: none;">
                <td class="Label" align="right" style="width: 40%;">
                    Subject&nbsp;
                </td>
                <td>
                    <select id="ddlsubjectCode" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <%--<tr>
                <td class="Label" align="right" style="width: 40%;">
                    Total Marks&nbsp;
                </td>
                <td>
                    <input type="text" id="txttotalmarks" style="width: 140px;" class="form-control input-sm" />
                </td>
            </tr>--%>
            <tr>
                <td colspan="6" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <%-- <tr>
                <td colspan="2" align="right">
                </td>
                <td>
                    <strong>&emsp;&emsp;&emsp;&emsp;&emsp;Pass- P / Fail- F / Absent- A</strong>
                </td>
            </tr>--%>
            <table id="autocompleteTable" class="data-table" align="center" style="width: 100%; font-family:Book Antiqua; color: Blue;">
                <tr>
                    <td align="center">
                        <b>SR NO</b>
                    </td>
                   <%-- <td align="center">
                        <b>Student Code</b>
                    </td>--%>
                    <td align="center">
                        <b>ROLL NO</b>
                    </td>
                    <td align="center">
                        <b>Student Name</b>
                    </td>
                     <td align="center">
                        <b>ENGLISH</b>
                    </td>
                     <td align="center">
                        <b>MARATHI</b>
                    </td>
                     <td align="center">
                        <b>HINDI</b>
                    </td>
                     <td align="center">
                        <b>MATHS-I</b>
                    </td>
                     <td align="center">
                        <b>MATHS-II</b>
                    </td>
                  
                     <td align="center">
                        <b>SCIENCE-I</b>
                    </td>
                    <td align="center">
                        <b>SCIENCE-II</b>
                    </td>
                     <%--<td align="center">
                        <b> SOCIAL SCIENCE-1</b>
                    </td>
                     <td align="center">
                        <b> SOCIAL SCIENCE-2</b>
                    </td>
                      <td align="center">
                        <b> SOCIAL SERVICE</b>
                    </td>--%>
                     <td align="center">
                        <b>GEOGRAPHY</b>
                    </td>
                     <td align="center">
                        <b>HISTORY</b>
                    </td>
                    <td align="center">
                        <b>TOTAL</b>
                    </td>
                   <%--  <td align="center">
                        <b>GRADE</b>
                    </td>--%>
                </tr>
            </table>
        </table>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>

    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
