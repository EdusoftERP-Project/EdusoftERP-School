<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="pendingattendenceentrydetails.aspx.cs" Inherits="Reports_pendingattendenceentrydetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $('#wait').hide();
        var $jq = jQuery.noConflict();
        var array;
        $('#preprimary').hide();
        $('#jrcollege').hide();
        $('#primary').hide();
        $('#secondary').hide();
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtstartdate")[0].value = fngetDate();
//        $("#txtstartdate").blur(function () {
//            if ($("#txtstartdate")[0].value == "") {
////                jAlert('Please Enter start date', 'Enter Start Date', function (r) {
////                    $("#txtstartdate").focus();
////                });
//            }
//            else {
//                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
//            }
//        });

        $('#ddlbatch').bind('change', function () {
            deleteRow('autocompleteTable');
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
            }
        });
        /*fngetbatchcode("1");*/
        fngetbatchcode("4");
        var Controlarr = new Array("", "#rbtexisting", "", "", "");
        fnAccessApply(Controlarr);

        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });
        $('#txtapplicant').bind('keyup', function (e) {
            if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                fngetStudentCode($('#txtapplicant')[0].value);
            }
        });
        $('#ddldivision').bind("change", function () {
            if ($(this).val() != "0") {
           getlastupdateddate($('#ddlbatch option:selected').text());
           fngetteacher($('#ddldivision option:selected').text(), $('#ddlclass option:selected').text());
               

            }
        });
        $('#ddlbatch').focus();
    });
  
    function fngetStudentCode(control) {
        $.ajax({
            type: "POST",
            //                url: "../MasterPage/Default.aspx/GetStudentCode",
            //                data: "{isCondition:1}",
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

    function OnRadioClick(ratio) {
        $('#hiddenBatchID')[0].value = "";
        $('#table1 input:text,checkbox').each(function (index) {
            var textbox = $(this)[0];
            textbox.value = "";
        });
        $('#ddlbatch').val("0");
        $('#ddldivision').val("0");
        $('#ddlbatch').val("0");
        $('#ddlclass').get(0).options.length = 0
        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
        deleteRow('autocompleteTable');
        $('#autocompleteTable').hide();
        fngetbatchcode("4");
        $('#btnSave').prop('disabled', null);
        if (ratio.value == "2") {
            $('#rbtexisting').prop('checked', 'checked');
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#rbtnew').prop('checked', null);
            $('#ddlbatch').val("0");
        }
        else {
            $('#rbtnew').prop('checked', 'checked');
            $('#rbtexisting').prop('checked', null);
        }
        $('#ddlbatch').focus();
    }



    

    function fngetteacher(division, standard) {
        debugger;
        $.ajax
            ({
                type: "POST",
                url: "pendingattendenceentrydetails.aspx/Getteacher",
                data: "{division:'" + division + "',standard:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        AssignvalueTextBoxes1(msg.d[0]);
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
    }
    function getlastupdateddate(control) {
        debugger;
        $.ajax({
            type: "POST",
            url: "pendingattendenceentrydetails.aspx/GetPreviousDate",
            data: "{batch_id:'" + $('#ddlbatch option:selected').text() + "',Class:'" + $('#ddlclass option:selected')[0].text + "',division:'" + $('#ddldivision option:selected').text() + "',startdate:'" + $('#txtstartdate')[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                //                $('#txtpreDate')[0].innerHTML = msg.d[0].Date;
                AssignvalueTextBoxes(msg.d[0]);
                //$('#txtpreDate')[0].value = msg.d[0].Date;
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    //                        control.focus();
                });
                return;
            }
        });
    }

    function AssignvalueTextBoxes(item) {
        debugger;
        $('#txtpreDate')[0].value = item.Date;
       

    }

    function AssignvalueTextBoxes1(item) {
        debugger;
    
        $('#txtteacher')[0].value = item.strClass;

    }

    function GetStudentDetail() {
        debugger;
       
        deleteRow('autocompleteTable');
        $('#autocompleteTable').show();
        $.ajax
		({
		    type: "POST",
		    url: "pendingattendenceentrydetails.aspx/getdata",
		    data: "{ startdate:'" + $('#txtstartdate')[0].value + "',BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',predate:'" + $('#txtpreDate')[0].value + "',Teacher:'" + $('#txtteacher')[0].value + "'}",

		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg != "") {
		            if (msg.d != "null" && msg.d != null) {
		                if (msg.d.length > 0) {
		                    debugger;
		                    addTableRowDetails('#autocompleteTable',msg);
		                    $('#ddlbatch').focus();
		                }
		                else {
		                    jAlert('Record Not Found', 'Information Message', function (r) {
		                    });
		                    return;
		                }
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


function fngetdata() {
    debugger;

    $('#wait').show();
    $('#Button2').prop('disabled', 'disabled');

    deleteRow('autocompleteTable');
    $('#autocompleteTable').show();

    $.ajax({
        type: "POST",
        url: "pendingattendenceentrydetails.aspx/GetPreviousDate",
        data: "{batch_id:'" + $('#ddlbatch option:selected').text() + "',Class:'" + $('#ddlclass option:selected')[0].text + "',division:'" + $('#ddldivision option:selected').text() + "',startdate:'" + $('#txtstartdate')[0].value + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            if (msg != "null" && msg != null) {
                if (msg.d != "null" && msg.d != null) {
                    if (msg.d.length > 0) {
                        var jhsd = $('#ddldivision option:selected').text().toLowerCase();
                        if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                            preprimary(1);
                            primary(2);
                            secondary(3);
                            jrcollege(4);
                            // final();
                            $('#wait').hide();
                        }
                        else if ($('#ddlbatch option:selected').text() == "PRIMARY" && ($('#ddlclass option:selected').text() == "YYY" || $('#ddlclass option:selected').text().toLowerCase() == "select") && ($('#ddldivision option:selected').text() == "YYY" || $('#ddldivision option:selected').text().toLowerCase() == "select")) {
                            primary(2);
                            $('#wait').hide();
                        }
                        else if ($('#ddlbatch option:selected').text() == "PRE-PRIMARY" && ($('#ddlclass option:selected').text() == "YYY" || $('#ddlclass option:selected').text().toLowerCase() == "select") && ($('#ddldivision option:selected').text() == "YYY" || $('#ddldivision option:selected').text().toLowerCase() == "select")) {
                            preprimary(1);
                            $('#wait').hide();
                        }
                        else if ($('#ddlbatch option:selected').text() == "SECONDARY" && ($('#ddlclass option:selected').text() == "YYY" || $('#ddlclass option:selected').text().toLowerCase() == "select") && ($('#ddldivision option:selected').text() == "YYY" || $('#ddldivision option:selected').text().toLowerCase() == "select")) {
                            secondary(3);
                            $('#wait').hide();
                        }
                        else if ($('#ddlbatch option:selected').text() == "JR.COLLEGE" && ($('#ddlclass option:selected').text() == "YYY" || $('#ddlclass option:selected').text().toLowerCase() == "select") && ($('#ddldivision option:selected').text() == "YYY" || $('#ddldivision option:selected').text().toLowerCase() == "select")) {
                            jrcollege(4);
                            $('#wait').hide();
                        }
                        else {
                            debugger;
                            GetStudentDetail();
                            $('#wait').hide();
                        }


                    } else {

                        $('#wait').hide();

                    }
                }
                else {
                    $('#wait').hide();

                }
            }
        },

        error: function (msg) {
            //alert(msg.d);
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#wait').hide();
        }
    });

}


function preprimary(chk) {

    $.ajax({
        type: "POST",
        url: "pendingattendenceentrydetails.aspx/getpreprimary",
        data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            if (msg.d.length > 0) {
                $('#preprimary').show();
                $('#autocompleteTable').hide();
                addTableRowpreprimary('#preprimary', msg);
                //deleteRow('primary');
            }
            else {
                // $('#primary').hide();
                //  deleteRow('primary');
            }
        },
        error: function (msg) {
            deleteRow('preprimary');
        }
    });
}

function primary(chk) {

    $.ajax({
        type: "POST",
        url: "pendingattendenceentrydetails.aspx/getprimary",
        data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            if (msg.d.length > 0) {
                $('#primary').show();
                $('#autocompleteTable').hide();
                addTableRowprimary('#primary', msg);
                //deleteRow('primary');
            }
            else {
                // $('#primary').hide();
                //  deleteRow('primary');
            }
        },
        error: function (msg) {
            deleteRow('primary');
        }
    });
}

function secondary(chk) {

    $.ajax({
        type: "POST",
        url: "pendingattendenceentrydetails.aspx/getsecondary",
        data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            if (msg.d.length > 0) {
                $('#secondary').show();
                $('#autocompleteTable').hide();
                addTableRowsecondary('#secondary', msg);
                //deleteRow('primary');
            }
            else {
                // $('#primary').hide();
                //  deleteRow('primary');
            }
        },
        error: function (msg) {
            deleteRow('secondary');
        }
    });
}


function jrcollege(chk) {

    $.ajax({
        type: "POST",
        url: "pendingattendenceentrydetails.aspx/getjrcollege",
        data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            if (msg.d.length > 0) {
                $('#jrcollege').show();
                $('#autocompleteTable').hide();
                addTableRowjrcollege('#jrcollege', msg);
                //deleteRow('primary');
            }
            else {
                // $('#primary').hide();
                //  deleteRow('primary');
            }
        },
        error: function (msg) {
            deleteRow('jrcollege');
        }
    });
}


function addTableRowpreprimary(jQtable, msg) {
    debugger;
    var table = document.getElementById(jQtable.replace('#', ''));
    jQtable = $(jQtable);
    var Access = '<%= Session["Access"] %>';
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
                debugger;
                switch (i) {
                    case 0:
                        tds += "<td style='width:4%;' align='center'>";
                        tds += z + 1;
                        tds += "</td>";
                        break;
                    case 1:
                        tds += "<td style='width:9%;' align='center' >";
                        tds += msg.d[z].BookName;
                        tds += "</td>";
                        break;
                    case 2:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].City;
                        tds += "</td>";
                        break;
                    case 3:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].Division;
                        tds += "</td>";
                        break;
                    case 4:
                        tds += "<td style='width:25%;' align='left' >";
                        tds += msg.d[z].StuAddress;
                        tds += "</td>";
                        break;
                    case 5:
                        tds += "<td style='width:15%;' align='center' >";
                        tds += msg.d[z].Board;
                        tds += "</td>";
                        break;
                    case 6:
                        tds += "<td colspan='3' style='width:20%;' align='center' >";
                        tds += msg.d[z].Datenew; tds += " To "; tds += msg.d[z].Date;
                        tds += "</td>";
                        break;
                    //                    case 7:    
                    //                        tds += "<td style='width:10%;' align='center' >";    
                    //                        tds += msg.d[z].Date;    
                    //                        tds += "</td>";    
                    //                        break;    
                }
            }
            tds += '</tr>';
            if ($('tbody', this).length > 0)
                $('tbody', this).append(tds);
            else
                $(this).append(tds);
        });
    }

    $('#autocompleteTable input:text').each(function (index) {
        var textbox = $(this)[0];
    });
}


function addTableRowprimary(jQtable, msg) {
    debugger;
    var table = document.getElementById(jQtable.replace('#', ''));
    jQtable = $(jQtable);
    var Access = '<%= Session["Access"] %>';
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
                debugger;
                switch (i) {

                    case 0:
                        tds += "<td style='width:4%;' align='center'>";
                        tds += z + 1;
                        tds += "</td>";
                        break;
                    case 1:
                        tds += "<td style='width:9%;' align='center' >";
                        tds += msg.d[z].BookName;
                        tds += "</td>";
                        break;
                    case 2:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].City;
                        tds += "</td>";
                        break;
                    case 3:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].Division;
                        tds += "</td>";
                        break;
                    case 4:
                        tds += "<td style='width:25%;' align='left' >";
                        tds += msg.d[z].StuAddress;
                        tds += "</td>";
                        break;
                    case 5:
                        tds += "<td style='width:15%;' align='center' >";
                        tds += msg.d[z].Board;
                        tds += "</td>";
                        break;
                    case 6:
                        tds += "<td colspan='3' style='width:20%;' align='center' >";
                        tds += msg.d[z].Datenew; tds += " To "; tds += msg.d[z].Date;
                        tds += "</td>";
                        break;
                    //                    case 7: 
                    //                        tds += "<td style='width:10%;' align='center' >"; 
                    //                        tds += msg.d[z].Date; 
                    //                        tds += "</td>"; 
                    //                        break; 
                }
            }
            tds += '</tr>';
            if ($('tbody', this).length > 0)
                $('tbody', this).append(tds);
            else
                $(this).append(tds);
        });
    }

    $('#autocompleteTable input:text').each(function (index) {
        var textbox = $(this)[0];
    });
}

function addTableRowsecondary(jQtable, msg) {
    debugger;
    var table = document.getElementById(jQtable.replace('#', ''));
    jQtable = $(jQtable);
    var Access = '<%= Session["Access"] %>';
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
                        tds += "<td style='width:4%;' align='center'>";
                        tds += z + 1;
                        tds += "</td>";
                        break;
                    case 1:
                        tds += "<td style='width:9%;' align='center' >";
                        tds += msg.d[z].BookName;
                        tds += "</td>";
                        break;
                    case 2:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].City;
                        tds += "</td>";
                        break;
                    case 3:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].Division;
                        tds += "</td>";
                        break;
                    case 4:
                        tds += "<td style='width:25%;' align='left' >";
                        tds += msg.d[z].StuAddress;
                        tds += "</td>";
                        break;
                    case 5:
                        tds += "<td style='width:15%;' align='center' >";
                        tds += msg.d[z].Board;
                        tds += "</td>";
                        break;
                    case 6:
                        tds += "<td colspan='3' style='width:20%;' align='center' >";
                        tds += msg.d[z].Datenew; tds += " To "; tds += msg.d[z].Date;
                        tds += "</td>";
//                    case 7:
//                        tds += "<td style='width:10%;' align='center' >";
//                        tds += msg.d[z].Date;
//                        tds += "</td>";
//                        break;
                }
            }
            tds += '</tr>';
            if ($('tbody', this).length > 0)
                $('tbody', this).append(tds);
            else
                $(this).append(tds);
        });
    }

    $('#autocompleteTable input:text').each(function (index) {
        var textbox = $(this)[0];
    });
}


function addTableRowjrcollege(jQtable, msg) {
    debugger;
    var table = document.getElementById(jQtable.replace('#', ''));
    jQtable = $(jQtable);
    var Access = '<%= Session["Access"] %>';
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
                        tds += "<td style='width:4%;' align='center'>";
                        tds += z + 1;
                        tds += "</td>";
                        break;
                    case 1:
                        tds += "<td style='width:9%;' align='center' >";
                        tds += msg.d[z].BookName;
                        tds += "</td>";
                        break;
                    case 2:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].City;
                        tds += "</td>";
                        break;
                    case 3:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].Division;
                        tds += "</td>";
                        break;
                    case 4:
                        tds += "<td style='width:25%;' align='left' >";
                        tds += msg.d[z].StuAddress;
                        tds += "</td>";
                        break;
                    case 5:
                        tds += "<td style='width:15%;' align='center' >";
                        tds += msg.d[z].Board;
                        tds += "</td>";
                        break;
                    case 6:
                        tds += "<td colspan='3' style='width:20%;' align='center' >";
                        tds += msg.d[z].Datenew; tds += " To "; tds += msg.d[z].Date;
                        tds += "</td>";
//                    case 7:
//                        tds += "<td style='width:10%;' align='center' >";
//                        tds += msg.d[z].Date;
//                        tds += "</td>";
//                        break;
                }
            }
            tds += '</tr>';
            if ($('tbody', this).length > 0)
                $('tbody', this).append(tds);
            else
                $(this).append(tds);
        });
    }

    $('#autocompleteTable input:text').each(function (index) {
        var textbox = $(this)[0];
    });
}


function addTableRowDetails(jQtable, msg) {
    debugger;
    var table = document.getElementById(jQtable.replace('#', ''));
    jQtable = $(jQtable);
    var Access = '<%= Session["Access"] %>';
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
                        tds += "<td style='width:4%;' align='center'>";
                        tds += z+1;
                        tds += "</td>";
                        break;
                    case 1:
                        tds += "<td style='width:9%;' align='center' >";
                        tds += msg.d[z].BookName;
                        tds += "</td>";
                        break;
                    case 2:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].City;
                        tds += "</td>";
                        break;
                    case 3:
                        tds += "<td style='width:10%;' align='center' >";
                        tds += msg.d[z].Division;
                        tds += "</td>";
                        break;
                    case 4:
                        tds += "<td style='width:25%;' align='left' >";
                        tds += msg.d[z].StuAddress;
                        tds += "</td>";
                        break;
                    case 5:
                        tds += "<td style='width:15%;' align='center' >";
                        tds += msg.d[z].Board;
                        tds += "</td>";
                        break;
                    case 6:
                        tds += "<td colspan='3' style='width:20%;' align='center' >";
                        tds += msg.d[z].Datenew; tds += " To "; tds += msg.d[z].Date;
                        tds += "</td>";
                    //                                                case 7: 
                    //                                                    tds += "<td style='width:10%;' align='center' >"; 
                    //                                                    tds += msg.d[z].Date; 
                    //                                                    tds += "</td>"; 
                    //                                                    break; 
                }
            }
            tds += '</tr>';
            if ($('tbody', this).length > 0)
                $('tbody', this).append(tds);
            else
                $(this).append(tds);
        });
    }

    $('#autocompleteTable input:text').each(function (index) {
        var textbox = $(this)[0];
    });
}


//    function addTableRowDetails(jQtable, msg) {
//        debugger;
//        var table = document.getElementById(jQtable.replace('#', ''));
//        jQtable = $(jQtable);
//        var Access = '<%= Session["Access"] %>';
//        for (var z = 1; z <=1 ; z++) {
//           var count = table.rows.length;
//            jQtable.each(function () {
//                var $table = $(this);
//                var n = $('tr:last td', this).length + 1;
//                var tds;
//               if (((count) % 2) === 0)
//                    tds = "<tr class='odd'>";
//                else
//                    tds = "<tr class='even'>";

//                for (var i = 0; i < n; i++) {
//               
//                    switch (i) {
//                        case 0:
//                            tds += "<td style='width:5%;' align='center'>";
//                            tds += i+1;
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='width:10%;' align='center' >";
//                            tds += msg.d.BookName;
//                            tds += "</td>";
//                            break;
//                        case 2:
//                            tds += "<td style='width:25%;' align='left' >";
//                            tds += msg.d.BookName;
//                            tds += "</td>";
//                            break;
//                        case 3:
//                            tds += "<td style='width:25%;' align='center' >";
//                            tds += msg.d.BookName;
//                            tds += "</td>";
//                            break;
//                        case 4:
//                            tds += "<td style='width:5%;' align='center' >";
//                            tds += msg.d.BookName;
//                            tds += "</td>";
//                            break;
//                        case 5:
//                            tds += "<td style='width:5%;' align='center' >";
//                            tds += msg.d.BookName;
//                            tds += "</td>";
//                            break;
//                        case 6:
//                            tds += "<td style='width:5%;' align='center' >";
//                            tds += msg.d.BookName;
//                            tds += "</td>";
//                            break;
//                        case 7:
//                            tds += "<td style='width:5%;' align='center' >";
//                            tds += msg.d.BookName;
//                            tds += "</td>";
//                            break;

//                    }
//                }
//                tds += '</tr>';
//                if ($('tbody', this).length > 0)
//                    $('tbody', this).append(tds);
//                else
//                    $(this).append(tds);
//            });
//        }

//        $('#autocompleteTable input:text').each(function (index) {
//            var textbox = $(this)[0];
//        });
//    }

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

    function fninsertrollno() {
        debugger;
        var table = document.getElementById('autocompleteTable');

        var count = table.rows.length;
        if ($('#txtapplicant')[0].value == "YYY") {
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#txtbatchCode').focus();
                });
            }
        }
        var result;
        var rows = $('#autocompleteTable tr:gt(0)');
        rows.each(function (index) {
            var ROLLNUMBER = "";
            $(this).children("td").each(function () {
                if (this.childNodes.length > 0) {
                    if (this.childNodes[0].type == "text") {
                        if (this.childNodes[0].name == "grnumer") {
                            ROLLNUMBER = this.childNodes[0].value;
                            var splitValue = this.childNodes[0].id.split('_');
                            if (ROLLNUMBER == "") {
                                jAlert('PLEASE ENTER ROLL NUMBER:', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        var ListDetails = [$('#ddlbatch option:selected').text(),
								splitValue[1],
								splitValue[2],
								splitValue[3],
								ROLLNUMBER,
								$('input[name=radiobutton1]:checked').val(),
								$('#ddlclass option:selected').val(),
								$('#ddldivision option:selected').text()
										];

                        $('#btnSave').prop('disabled', 'disabled');
                        var jsonText = JSON.stringify({ ilist: ListDetails });
                        $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "RollNumberUpdation.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
						        debugger;
						        if (msg.d != "") {
						            if (msg.d != "Error") {
						                if (msg.d != "null" && msg.d != null) {
						                    if (msg.d == "1") {
						                        jAlert('Roll No. Details Inserted', 'Information Message', function (r) {
						                        });
						                    }
						                    if (msg.d == "-2") {
						                        jAlert('Roll number updated', 'Information Message', function (r) {
						                        });
						                    }
						                    if (msg.d == "-3") {
						                        jAlert('Roll Number already issued.', 'Information Message', function (r) {
						                        });
						                    }
						                }
						            }
						        }
						    },
						    error: function (msg) {
						        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
						            //					   $(control).focus();
						        });
						        return;
						    }
						});
                    }
                }
            });
        });
    }    
</script>
 <input type="hidden" id="hiddenReceiptNo" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Report >> Pending Student Attendance Reports </span>--%>
    <%--<div class="header" style="background-color: #060613; color: FloralWhite;">
    </div>--%>
    <div class="form">
        <table class="table table-striped table-condensed data-table" style="width: 100%;">
        




            <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Section&nbsp;&nbsp;
                </td>
                <td <%--style="width: 10%;"--%>>
                    <select id="ddlbatch" style="width: 145px; text-align: left;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                 <td class="col-sm-2" align="right" <%--style="width: 13%;"--%>>
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>



                 <tr>
                <td class="col-sm-2" align="right"<%-- style="width: 45%;"--%>>
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                

                   <td class="Label" align="right" <%--style="width: 30%;"--%>>
                    Till Date&nbsp;&nbsp;
                </td>
                <td <%--style="width: 10%;"--%>>
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);" disabled
                        class="form-control input-sm" />
                </td>


                 <td class="Label" align="right" style="width: 30%;    display: none;">
                    Last Attendence Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;display: none;">
                    <input id="txtpreDate"  style="width: 140px;    display: none;"  class="form-control input-sm" />
                </td>
            </tr>






            <tr   style="   display: none;">
               
                 <td class="Label" align="right" style="width: 30%;    display: none;">
                    class Teacher&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtteacher"  style="width: 140px;    display: none;"  class="form-control input-sm" />
                </td>
            </tr>
       
      
        </table>
        <table width="100%">
            <tr>
                <td align="center">
                   <%-- <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />--%>
                     <input class="button" id="Button2" value="Submit" type="button" onclick="fngetdata();" />&nbsp;
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                  <%--  <input class="button btn-success" id="btnSave" value="Save" type="button" onclick=" fninsertrollno();" />--%>
                </td>
            </tr>
        </table>
        <br />
        <br />
     
        <table id="autocompleteTable" align="center" class="table table-condensed table-bordered data-table"
            style="width: 100%;">
            <tr>
                <td style="width:5%;color:#2A11CB ;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Section</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Division  </b>
                </td>
              
                <td style="width: 25%;color:#2A11CB ;" align="left">
                    <b>Class Teacher</b>
                </td>
                <td style="width: 15%;color:#2A11CB ;" align="center">
                    <b>Contact No.</b>
                </td>
                <td style="width: 20%;color:#2A11CB ;" align="center">
                    <b>Date's</b>
                </td>
           <%--     <td style="width: 12%;color:#2A11CB ;" align="center">
                    <b>Date To </b>
                </td>--%>
            </tr>
        </table>

        <table id="preprimary" align="center" class="table table-condensed table-bordered data-table"
            style="width: 100%;">
              <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>PRE-PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width:5%;color:#2A11CB ;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Section</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Division  </b>
                </td>
              
                <td style="width: 25%;color:#2A11CB ;" align="left">
                    <b>Class Teacher</b>
                </td>
                <td style="width: 15%;color:#2A11CB ;" align="center">
                    <b>Contact No.</b>
                </td>
                <td style="width: 20%;color:#2A11CB ;" align="center">
                    <b>Date's</b>
                </td>
           <%--     <td style="width: 12%;color:#2A11CB ;" align="center">
                    <b>Date To </b>
                </td>--%>
            </tr>
        </table>


         <table id="primary" align="center" class="table table-condensed table-bordered data-table"
            style="width: 100%;">
              <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width:5%;color:#2A11CB ;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Section</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Division  </b>
                </td>
              
                <td style="width: 25%;color:#2A11CB ;" align="left">
                    <b>Class Teacher</b>
                </td>
                <td style="width: 15%;color:#2A11CB ;" align="center">
                    <b>Contact No.</b>
                </td>
                <td style="width: 20%;color:#2A11CB ;" align="center">
                    <b>Date's</b>
                </td>
        <%--        <td style="width: 12%;color:#2A11CB ;" align="center">
                    <b>Date To </b>
                </td>--%>
            </tr>
        </table>

          <table id="secondary" align="center" class="table table-condensed table-bordered data-table"
            style="width: 100%;">
              <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>SECONDARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width:5%;color:#2A11CB ;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Section</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Division  </b>
                </td>
              
                <td style="width: 25%;color:#2A11CB ;" align="left">
                    <b>Class Teacher</b>
                </td>
                <td style="width: 15%;color:#2A11CB ;" align="center">
                    <b>Contact No.</b>
                </td>
                <td style="width: 20%;color:#2A11CB ;" align="center">
                    <b>Date's</b>
                </td>
         <%--       <td style="width: 12%;color:#2A11CB ;" align="center">
                    <b>Date To </b>
                </td>--%>
            </tr>
        </table>


          <table id="jrcollege" align="center" class="table table-condensed table-bordered data-table"
            style="width: 100%;">
              <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>JR.COLLEGE</strong>
                </td>
            </tr>
            <tr>
                <td style="width:5%;color:#2A11CB ;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Section</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Division  </b>
                </td>
              
                <td style="width: 25%;color:#2A11CB ;" align="left">
                    <b>Class Teacher</b>
                </td>
                <td style="width: 15%;color:#2A11CB ;" align="center">
                    <b>Contact No.</b>
                </td>
                <td style="width: 20%;color:#2A11CB ;" align="center">
                    <b>Date's</b>
                </td>
           <%--     <td style="width: 12%;color:#2A11CB ;" align="center">
                    <b>Date To </b>
                </td>--%>
            </tr>
        </table>
    </div>

          <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>



</asp:Content>




