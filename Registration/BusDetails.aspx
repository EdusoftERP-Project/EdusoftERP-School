<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BusDetails.aspx.cs" Inherits="Master_BusDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtdate")[0].value = fngetDate();
        $("#txtdate1").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtdate1")[0].value = fngetDate();
        // $("#TextDriverMobileNo").mask("99:99", { placeholder: '__:__' });
        // $("#TextDriverMobileNo").mask("00:00", { placeholder: '00:00' });

        $('#TextDriverMobileNo').keyup(function () { //Event that will fire on each change of textbox value.
            var myLength = $("#TextDriverMobileNo").val().length;
            if (myLength == 1) //To check only when entering first character.
            {
                if ($(this).val() === '0') {
                    alert('0 is not allowed as Mobile No. first character');
                    $(this).val('');

                }
            }
        });
       
        $('#TextDriverMobileNo').on('change', function (e) {
            if (this.value.length === 10) {
                return;
            } else {
                jAlert('Mobile No Should be 10 Digit', 'Information Message', function (r) { $('#TextDriverMobileNo').focus(); }); return;
            }
        });


        $('#TextAttendentMobileNo').keyup(function () { //Event that will fire on each change of textbox value.
            var myLength = $("#TextAttendentMobileNo").val().length;
            if (myLength == 1) //To check only when entering first character.
            {
                if ($(this).val() === '0') {
                    alert('0 is not allowed as Mobile No. first character');
                    $(this).val('');

                }
            }
        });

        $('#TextAttendentMobileNo').on('change', function (e) {
            if (this.value.length === 10) {
                return;
            } else {
                jAlert('Mobile No Should be 10 Digit', 'Information Message', function (r) { $('#TextAttendentMobileNo').focus(); }); return;
            }
        });

       


    });
    /*function AssignvalueTextBoxes(item) {
        debugger;
        $('#table1').show();
        $('#hiddenid')[0].value = item.ID;
        if (parseInt(item.ID) == "1")
            $('#txtsource').prop('disabled', null);
        else
            $('#txtsource').prop('disabled', true);
        $('#txtbusfee')[0].value = item.Amount;
        $('#txtbusno')[0].value = item.Code;
        $('#txtDriver')[0].value = item.uniform;
        $('#txtcontact')[0].value = item.Size;
        $('#txtRoute')[0].value = item.BHR;
        $('#txtEventTime')[0].value = item.StudentCode1;

        $('#txtdrop')[0].value = item.Name1;   // drop time

        $('#txtsource')[0].value = item.Source;
        $('#txtdestination')[0].value = item.Destination;
    }*/
    function fninsertbusdetails() {
        debugger;

        var table = document.getElementById('CodeTable');
        var count = table.rows.length

        if (count == 1) {
            alert('Please add course details.');
            return;
        }
        if ($('#txtSerialNo')[0].value == "") {
            jAlert('Please Enter Bus Serial No.', 'Information Message', function (r) {
                $('#txtSerialNo').focus();
            });
            return;
        }
        if ($('#txtRTORegistrationNo')[0].value == "") {
            jAlert('Please Enter Bus RTO Registration No.', 'Information Message', function (r) {
                $('#txtRTORegistrationNo').focus();
            });
            return;
        }
        if ($('#txtdate')[0].value == "") {
            jAlert('Please Enter Bus Fee', 'Information Message', function (r) {
                $('#txtdate').focus();
            });
            return;
        }
        if ($('#txtdate1')[0].value == "") {
            jAlert('Please Enter Bus Fee', 'Information Message', function (r) {
                $('#txtdate1').focus();
            });
            return;
        } debugger;

        var result;

        var rows = $("#CodeTable tr:gt(0)");


        debugger;

        rows.each(function (index) {
            debugger;
            var stopn = "", disn = "", pickn = "", dropn = "", faren = "";
            $(this).children("td").each(function () {
                debugger;
                if (this.childNodes.length > 0) {
                    debugger;
                    if (this.childNodes[0].type == "text") {
                        if (this.childNodes[0].name == "cd") {
                            debugger;
                            cdn = this.childNodes[0].value;
                            if (cdn == "")
                            { cdn = 0; }
                            //                            if (cdn == "") {
                            //                                jAlert('Please enter  code', 'Information Message', function (r) {
                            //                                    this.childNodes[0].focus();
                            //                                });
                            //                                return;
                            //                            }
                        }
                        else if (this.childNodes[0].name == "stop") {
                            debugger;
                            stopn = this.childNodes[0].value;
                            if (stopn == "") {
                                jAlert('Please enter subject code', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "dis") {
                            debugger;
                            disn = this.childNodes[0].value;
                            if (disn == "") {
                                jAlert('Please enter subject code', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "pick") {
                            debugger;
                            pickn = this.childNodes[0].value;
                            if (pickn == "") {
                                jAlert('Please enter subject code', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "drop") {
                            debugger;
                            dropn = this.childNodes[0].value;
                            if (dropn == "") {
                                jAlert('Please enter subject code', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "fare") {
                            debugger;
                            faren = this.childNodes[0].value;
                            if (faren == "") {
                                jAlert('Please enter subject code', 'Information Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }


                        if (stopn != "" && disn != "" && pickn != "" && dropn != "" && faren != "") {
                            debugger;
                            var ListDetails = [

							$('#txtSerialNo')[0].value, //0
							$('#txtRTORegistrationNo')[0].value,
							$('#txtdate')[0].value, //2
                            $('input[name=radiobutton]:checked').val(),

							$('#txtdate1').val(),
							$('#TextStudentCapacityintheBus')[0].value,

                         $('#TextDriverName')[0].value,
                        $('#TextDriverMobileNo')[0].value,
                        $('#TextAttendentName')[0].value,
                        $('#TextAttendentMobileNo')[0].value,
                        cdn,
                        stopn,
                        disn,
                        pickn,
                        dropn,
                        faren
                            /*$('#txtEventTime')[0].value,    
                            $('#TimeFormat')[0].value,     

                            $('#txtdrop')[0].value,  // drop  11
                            $('#TimeFormat1')[0].value     // drop formate 12*/

                          ];


                            var jsonText = JSON.stringify({ ilist: ListDetails });
                            debugger;

                            $.ajax
		({
		    type: "POST",
		    data: jsonText,
		    url: "BusDetails.aspx/InsertupdateBusDetails",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    async: false,
		    success: function (msg) {
		        if (msg.d != "") {
		            if (msg.d != "Error") {
		                switch (msg.d) {
		                    case "25":
		                        jAlert('Bus details not inserted.', 'Error!', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                            $('#txtSerialNo').focus();
		                        });
		                        break;
		                    case "150":
		                        jAlert('Bus details already exists.', 'Alert', function (r) {
		                            $('#btnsubmit').prop('disabled', null);
		                            $('#txtSerialNo').focus();
		                        });
		                        break;
		                    case "100":
		                        jAlert('Bus details Inserted.', 'Alert', function (r) {
		                            $('#btnsubmit').prop('disabled', 'disabled');

		                        });
		                        break;
		                    case "50":
		                        jAlert('Bus Details Updated.', 'Alert', function (r) {
		                            //fnGetExistingDetails("0");
		                        });
		                        break;
		                    case "10":
		                        jAlert('Bus Details Not Updated.', 'Error!', function (r) {
		                        });
		                        break;
		                    case "20":
		                        jAlert('Information is not Updated. Students are registered.', 'Alert', function (r) {
		                        });
		                        break;
		                    default:
		                        break;
		                }
		            }
		            else {
		                jAlert('Error occured while inserting Bus Details', 'Error Message', function (r) {
		                });
		                return;
		            }
		        }
		        else {
		            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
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
                    }
                }
            });

        });
    }
    function OnRadioClick(ratio) {
        debugger;
    var Access = '<%= Session["Access"] %>';
    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
        $('#btnsubmit').prop('disabled', null);
    deleteRow('autocompleteTable');
    $('#table1').show();
//    $('#table1 input:text').each(function (index) {
//        var textbox = $(this)[0];
//        if (textbox.alt == "")
//            textbox.value = "";
//        else
//            textbox.value = "00";
//    });
   /* $('#txtsource')[0].value = "";
    fnGetExistingsourceDetails();*/
   /* $('#txtdestination')[0].value == "";*/
    $('#autocompleteTable').hide();
    $('#rbtnew').prop('checked', 'checked');
    if (ratio.value == "2") {
        $('#rbtexisting').prop('checked', 'checked');
        $('#rbtnew').prop('checked', null);
        $('#table1').hide();
        $('#autocompleteTable').show();
        fnGetExistingDetails("0");
        $('#btnsubmit')[0].value = "Update";
        $('#btnsubmit').hide();
        $('#Button1').hide();
        $('#Button2').hide();
        
        //$('#table1').show();
    }
    else {
        $('#table1').show();
       // $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
       // $("#txtdate")[0].value = fngetDate();
       // $("#txtdate1").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
       // $("#txtdate1")[0].value = fngetDate();
        $('#btnsubmit')[0].value = "Submit";
        $('#rbtnew').prop('checked', 'checked');
        $('#rbtexisting').prop('checked', null);
        $('#CodeTable').html('');
        //$('#CodeTable').show();
        $('#CodeTable').append("<tr id='subTitle'><td style='width: 1%; color:red'  align='center'></td><td style='width: 1%; color:red'  align='center'>Serial No.</td><td style='width: 15%; color:red' align='center'>Source</td><td  style='width: 10%; color:red' align='center'>Distance From School(In Km) </td><td  style='width: 5%; color:red' align='center'>Pick Time </td><td  style='width: 5%; color:red' align='center'>Drop Time</td><td  style='width: 5%; color:red' align='center'>Fare Per Month</td></tr>");
       
        $('#txtSerialNo')[0].value = "";
        $('#txtRTORegistrationNo')[0].value = "";
        $('#autocompleteTable').hide();
        $('#txtSerialNo').focus();
      
    }
}

function fnGetExistingDetails(r) {
    debugger;
    $.ajax
        ({
            type: "POST",
            url: "BusDetails.aspx/GetExistingBusDetails",
            data: "{r:'" + r + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    $('#CodeTable').html('');
                    if (r == "0") {
                        deleteRow('autocompleteTable');
                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                        $('#autocompleteTable').show();
                        $('#table1').hide();
                       
                    }
                    else {
                        deleteRow('autocompleteTable');
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                        $('#CodeTable').append("<tr id='subTitle'><td style='width: 1%; color:red'  align='center'></td><td style='width: 1%; color:red'  align='center'>Serial No.</td><td style='width: 15%; color:red' align='center'>Source</td><td  style='width: 10%; color:red' align='center'>Distance From School(In Km) </td><td  style='width: 5%; color:red' align='center'>Pick Time </td><td  style='width: 5%; color:red' align='center'>Drop Time</td><td  style='width: 5%; color:red' align='center'>Fare Per Month</td></tr>");
                        addTableRowwithvalue('#CodeTable', msg);
                        $('#btnsubmit').show();
                        $('#Button1').show();
                        $('#Button2').show();
                    }
                }
                else {
                    jAlert('Record not found', 'Information Message', function (r) {
                    });
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { });
            }
        });
    }

    function addTableRowwithvalue(jQtable, msg) {
        debugger;
        //            deleteRow('CodeTable', 0);
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            debugger;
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
                            tds += "<td style='width:4%;'align='left'>";
                            if ((count - 1) < 10) {
                                // tds += createTextboxwithvalueDisabled(count, "cd", "40%", '0' + (count));
                                //  tds += count;
                                tds += createcheckBox(count, "_" + count);
                            }
                            else {
                                //    tds += createTextboxwithvalueDisabled(count, "cd", "50%", +(count));
                                tds += createcheckBox(count, "_" + count);
                            }
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='left'>";
                            if ((count) < 10) {
                                //   tds += createTextboxwithvalueDisabled(count, "cd", "40px", '0' + (count));
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='cd' id='txt_" + count + "' style='display:none;width:90%;text-transform: uppercase;' maxlength='50'  value='" + msg.d[z].ID + "'/>";
                                tds += createTextboxwithvalueDisabled(count, "cd1", "40px", '0' + (count));
                            }
                            else {
                                //                                tds += createTextboxwithvalueDisabled(count, "cd", "40px", +(count));
                                tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='cd' id='txt_" + count + "' style='display:none;width:90%;text-transform: uppercase;' maxlength='50'  value='" + msg.d[z].ID + "'/>";
                                tds += createTextboxwithvalueDisabled(count, "cd1", "40px", +count);
                            }
                            tds += "</td>";
                            break;
                        case 2:

                            tds += "<td style='width:35%;'align='left' >";
                            // tds += createTextboxwithvalue(count, "stop", "90%", );
                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='stop' id='txt_" + count + "' style='width:90%;text-transform: uppercase;' maxlength='50'  value='" + msg.d[z].admissionstd + "'/>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += createTextboxwithvalue(count, "dis", "90%", msg.d[z].Address);
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='pick' id='txt_" + count + "' style='width:90%;text-transform: uppercase;' maxlength='50'  value='" + msg.d[z].BankName + "'/>";
                            tds += "</td>";
                            // tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='drop' id='txt_" + count + "' style='width:90%;text-transform: uppercase;' maxlength='50'  value='" + msg.d[z].TOB + "' />";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='fare' id='txt_" + count + "' style='width:90%;text-transform: uppercase;' maxlength='50'  value='" + msg.d[z].Thursday + "' />";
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
        $('#CodeTable input:text').each(function (index) {
            var textbox = $(this)[0];
            keypress(textbox);
        });
    }

    function AssignvalueTextBoxes(item) {
        debugger;
       
        $('#table1').show();

        $('#txtSerialNo')[0].value = item.MenuName;
        $('#txtRTORegistrationNo')[0].value = item.FormNumber;
        $('#txtdate')[0].value = item.DueDate;
        $('#txtdate1')[0].value = item.CreatedDate;
        $('#TextStudentCapacityintheBus')[0].value = item.MaxstudentClass;
        $('#TextDriverName')[0].value = item.Name;

        $('#TextDriverMobileNo')[0].value = item.ClassStrength;   // drop time

        $('#TextAttendentName')[0].value = item.Other_G_Name;
        $('#TextAttendentMobileNo')[0].value = item.GroupId;
    }
    function addTableRow1(jQtable, count) {
        debugger;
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
                            tds += "<td style='width:4%;'align='left'>";
                            if ((count - 1) < 10) {
                                // tds += createTextboxwithvalueDisabled(count, "cd", "40%", '0' + (count));
                              //  tds += count;
                                tds += createcheckBox(count, "_" + count);
                            }
                            else {
                            //    tds += createTextboxwithvalueDisabled(count, "cd", "50%", +(count));
                                tds += createcheckBox(count, "_" + count);
                            }
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='left'>";
                            if ((count) < 10)
                                tds += createTextboxwithvalueDisabled(count, "cd", "40px", '0' + (count));
                            else
                                tds += createTextboxwithvalueDisabled(count, "cd", "40px", +(count));
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:35%;'align='left' >";
                          //  tds += createTextboxwithvalue(count, "stop", "90%", '');
                            tds += "<input type='text' align='center' onFocus='DoFocus(this);' onBlur='CountTotal(this," + count + ");' name='stop' id='txt_" + count + "' style='width:90%;text-transform: uppercase;' maxlength='50'  value=''/>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='left' >";
                            //tds += createTextboxtdistance(count, "dis", "90%", '');
                            tds += createTextboxwithvalue(count, "dis", "90%", '00 Km');
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td name='pickt' style='width:10%;'align='left' >";
                            tds += createTextboxwithvalue(count, "pick", "90%", '00:00   PM');
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += createTextboxwithvalue(count, "drop", "90%", '00:00   PM');
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += createTextboxwithvalue(count, "fare", "90%", '00');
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
////    function addTableRow2(jQtable, msg) {
////        debugger;
////        var table = document.getElementById(jQtable.replace('#', ''));
////        jQtable = $(jQtable);
////        count = table.rows.length;
////        if (count > 16) {
////            jAlert('Can not exceed more than 15', 'Error Message');
////        }
////        else {
////            jQtable.each(function () {
////                var $table = $(this);
////                var n = $('tr:last td', this).length + 1;
////                var tds;
////                if (((count) % 2) === 0)
////                    tds = "<tr class='odd'>";
////                else
////                    tds = "<tr class='even'>";
////                for (var i = 0; i < n; i++) {
////                    switch (i) {
////                        case 0:
////                            tds += "<td style='width:4%;'align='left'>";
////                            if ((count - 1) < 10) {
////                                // tds += createTextboxwithvalueDisabled(count, "cd", "40%", '0' + (count));
////                                tds += count;
////                                tds += createcheckBox(count, "_" + count);
////                            }
////                            else {
////                                tds += createTextboxwithvalueDisabled(count, "cd", "50%", +(count));
////                                tds += createcheckBox(count, "_" + count);
////                            }
////                            tds += "</td>";
////                            break;
////                        case 1:
////                            tds += "<td style='width:35%;'align='left' >";
////                            tds += createTextboxwithvalue(count, "stop", "90%", msg.d[z].admissionstd;);
////                            tds += "</td>";
////                            break;
////                        case 2:
////                            tds += "<td style='width:10%;'align='left' >";
////                            tds += createTextboxwithvalue(count, "dis", "90%", msg.d[z].admissionstd);
////                            tds += "</td>";
////                            break;
////                        case 3:
////                            tds += "<td style='width:10%;'align='left' >";
////                            tds += createTextboxwithvalue(count, "pick", "90%", msg.d[z].Thursday);
////                            tds += "</td>";
////                            break;
////                        case 4:
////                            tds += "<td style='width:10%;'align='left' >";
////                            tds += createTextboxwithvalue(count, "drop", "90%", msg.d[z].Thursday);
////                            tds += "</td>";
////                            break;
////                        case 5:
////                            tds += "<td style='width:10%;'align='left' >";
////                            tds += createTextboxwithvalue(count, "fare", "90%", msg.d[z].Thursday);
////                            tds += "</td>";
////                            break;

////                    }
////                }
////                tds += '</tr>';
////                if ($('tbody', this).length > 0) {
////                    $('tbody', this).append(tds);
////                }
////                else {
////                    $(this).append(tds);
////                }
////            });
////        }
////    }
    function addTableRow(jQtable, msg) {
        debugger;
        var vacant = 0, totalallocated = 0, totalstudent=0; 
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            debugger;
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
                        //                        case 0:   
                        //                            tds += "<td style='width:2%;'align='center'>";   
                        //                            if (z == 0)   
                        //                            { tds += msg.d[z].MenuName; }   
                        //                            else {   
                        //                                if (msg.d[z].MenuName == msg.d[z - 1].MenuName) {   

                        //                                    tds += "-";   
                        //                                    tds += "</td>";   
                        //                                }   
                        //                                else {   

                        //                                    tds += msg.d[z].MenuName;   
                        //                                    tds += "</td>";   
                        //                                }   
                        //                            }   
                        //                            break;   
                        case 0:
                            tds += "<td style='width:3%;    text-transform: uppercase;'align='left'>";
                            if (z == 0) { tds += msg.d[z].MenuName; }
                            else {
                                if (msg.d[z].MenuName != msg.d[z - 1].MenuName) {
                                    tds += msg.d[z].MenuName;
                                } else
                                { tds += "   "; }
                            }
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:4%;text-transform: uppercase;'align='left' >";
                            if (z == 0) { tds += msg.d[z].FormNumber; }
                            else {
                                if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                    tds += msg.d[z].FormNumber;
                                } else
                                { tds += "   "; }
                            }
                            tds += "</td>";
                            break;
                        case 2:

                            tds += "<td style='width:4%;text-transform: uppercase;'align='left' >";
                            if (z == 0) { tds += msg.d[z].DueDate; }
                            else {
                                if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                    tds += msg.d[z].DueDate;
                                }
                                else {
                                    tds += "   ";
                                }
                            }
                            tds += "</td>";
                            break;
                        case 3:

                            tds += "<td style='width:4%;text-transform: uppercase;'align='left' >";
                            if (z == 0) { tds += msg.d[z].CreatedDate; }
                            else {
                                if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                    tds += msg.d[z].CreatedDate;
                                } else
                                { tds += "   "; }
                            }
                            tds += "</td>";
                            break;

                        case 4:

                            tds += "<td style='width:4%;text-transform: uppercase;font-size:20px;' align='center' >";

                            if (z == 0) { tds += msg.d[z].MaxstudentClass; totalstudent += msg.d[z].MaxstudentClass; }
                            else {
                                if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                    tds += msg.d[z].MaxstudentClass;
                                    totalstudent += msg.d[z].MaxstudentClass;
                                } else
                                { tds += "  "; }
                            }
                            tds += "</td>";
                            break;
                        case 5:

                            tds += "<td style='width:4%;text-transform: uppercase;font-size:20px;' align='center'  >";

                            if (z == 0) { tds += msg.d[z].Total2; totalallocated += msg.d[z].Total2; }
                            else {
                                if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                    tds += msg.d[z].Total2;
                                    totalallocated += msg.d[z].Total2;
                                } else
                                { tds += "  "; }
                            }
                            tds += "</td>";
                            break;
                        case 6:

                            tds += "<td style='width:4%;text-transform: uppercase;font-size:20px;color:red;' align='center'  >";

                            if (z == 0) { tds += msg.d[z].MaxstudentClass - msg.d[z].Total2; vacant += msg.d[z].MaxstudentClass - msg.d[z].Total2; }
                            else {
                                if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                    tds += msg.d[z].MaxstudentClass - msg.d[z].Total2;
                                    vacant += msg.d[z].MaxstudentClass - msg.d[z].Total2; 
                                } else
                                { tds += "  "; }
                            }
                            tds += "</td>";
                            break;

                        case 7:

                            tds += "<td style='width:4%;text-transform: uppercase;'align='left' >";
                            if (z == 0) { tds += msg.d[z].Name + " - " + msg.d[z].ClassStrength; }
                            else {
                                if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                    tds += msg.d[z].Name + " - " + msg.d[z].ClassStrength;
                                }
                                else
                                { tds += "  "; }
                            }
                            tds += "</td>";
                            //  tds += "<td style='width:4%;'align='right' >";
                            //   tds += msg.d[z].ClassStrength;
                            //   tds += "</td>";
                            break;

                        //                        case 7:           

                        //                            tds += "<td style='width:4%;'align='right' >";           
                        //                            tds += msg.d[z].ClassStrength;           
                        //                            tds += "</td>";           
                        //                            break;           
                        case 8:

                            tds += "<td style='width:4%;text-transform: uppercase;'align='left' >";
                            if (z == 0) { tds += msg.d[z].Other_G_Name + " - " + msg.d[z].GroupId; }
                            else {
                                if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                    tds += msg.d[z].Other_G_Name + " - " + msg.d[z].GroupId;
                                }
                                else
                                { tds += " "; }
                            }
                            tds += "</td>";
                            break;
                        //                        case 9:           

                        //                            tds += "<td style='width:4%;'align='right';padding-right: 2px; >";           
                        //                            tds += msg.d[z].GroupId;           
                        //                            tds += "</td>";           
                        //                            break;           
                        case 9:

                            tds += "<td style='width:20%;text-transform: uppercase;'align='left';padding-left: 2px; >";
                            tds += msg.d[z].admissionstd + " - " + msg.d[z].Address + " - " + msg.d[z].BankName + " - " + msg.d[z].TOB + " - " + msg.d[z].Thursday;
                            tds += "</td>";
                            break;
                        //                        case 9:           

                        //                            tds += "<td style='width:4%;'align='right';padding-right: 2px; >";           
                        //                            tds += msg.d[z].Address;           
                        //                            tds += "</td>";           
                        //                            break;           
                        //                        case 10:           

                        //                            tds += "<td style='width:4%;'align='right';padding-right: 2px; >";           
                        //                            tds += msg.d[z].BankName;           
                        //                            tds += "</td>";           
                        //                            break;           
                        //                        case 13:           

                        //                            tds += "<td style='width:4%;'align='right';padding-right: 2px; >";           
                        //                            tds += msg.d[z].TOB;           
                        //                            tds += "</td>";           
                        //                            break;           
                        //                        case 14:           

                        //                            tds += "<td style='width:4%;'align='right';padding-right: 2px; >";           
                        //                            tds += msg.d[z].Thursday;           
                        //                            tds += "</td>";           
                        //                            break;           

                        case 10:
                            if (z == 0) {
                                tds += "<td style='width:5%;' align='center'>";
                                var Access = '<%= Session["Access"] %>';
                                //if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                tds += "<a href='#'  onclick=fnGetExistingDetails('" + msg.d[z].FormNumber + "') class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";
                            }
                            else if (msg.d[z].FormNumber != msg.d[z - 1].FormNumber) {
                                tds += "<td style='width:5%;' align='center'>";
                                var Access = '<%= Session["Access"] %>';
                                //if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                tds += "<a href='#'  onclick=fnGetExistingDetails('" + msg.d[z].FormNumber + "') class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";
                            } else { tds += "<td style='width:5%;' align='center'>"; tds += "</td>"; }

                            break;

                        //                                case 5:            
                        //                                    tds += "<td style='width:5%;' align='center'>";            
                        //                                    var username = '<%= Session["UserName"] %>'            
                        //                                    var Access = '<%= Session["Access"] %>';            
                        //                                    if((Access.toLowerCase()=="f" || Access.toLowerCase()=="m") || username.toLowerCase()=="admin")            
                        //                                          tds += "<a href='#' onclick='fndelAcd("+msg.d[z].ID+")' class='table-delete'></a>"            
                        //                                    else            
                        //                                          tds += "<a href='#' class='table-delete'></a>"            
                        //                                            tds += "</td>";            
                        //                                            break;                                      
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
                switch (i) {
                    case 1:
                        tds += "<td colspan='4' align='center'><b>TOTAL</b>";
                        tds += "</td>";
                        break;
                    case 5:

                        tds += "<td style='width:5%; font-weight:bold;font-size:20px;'align='center' >";
                        //  tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal) + ".00</b>";
                        tds += "<b>" + totalstudent + "</b>";
                        tds += "</td>";
                        break;
                    case 6:

                        tds += "<td style='width:5%; font-weight:bold;font-size:20px;'align='center' >";
                        tds += "<b>" + totalallocated + "</b>";
                        tds += "</td>";
                        break;
                    case 7:

                        tds += "<td style='width:5%; font-weight:bold;font-size:20px;color:red;'align='center' >";
                        tds += "<b>" + vacant + "</b>";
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
    function deleteRow1(tableID, isCheck) {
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
                }
                else {
                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            CheckCellValue(tableID);
        }
        catch (e) {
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
                if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Stop Name")) && RTrim(LTrim(srno.innerText)) != "") {
                    //srno.innerText = parseInt(rowNumber) + 1;
                    rowNumber++;
                }
            }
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
</script>
 <%--  <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
  Registration >>  Registration For Bus </span>--%>
         <div class="header" style="color:FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
      
        </div>
          <div class="form">
        <table class="table table-striped table-condensed data-table" id="table1" style="width:75%; margin-left:155px;">
            
            <tr>
                <td align="right" class="col-sm-2" style="width:32%">
                    Bus Serial No.
                </td>
                <td style="width: 10%"> 
                <input id="txtSerialNo" class="form-control input-sm" value="0" style="width:205px;"  maxlength="12" onkeydown="fnNumericvalidation(this);"  />
                </td>
                <td class="col-sm-2" align="right" 
                    style="width:25%; top: 0px; left: 620px; height: 21px;">
                  &nbsp;Bus RTO Registration No.
                </td>
                <td style="width: 21%">
                    <input id="txtRTORegistrationNo"  class="form-control input-sm" style="width:230px;" maxlength="12"/>
                </td>



            </tr>
            <tr>
                <td align="right" class="col-sm-2" style="width:32%">
                    Bus PUC Expiry Date.
                </td>
                <td style="width: 10%"> 
                <input id="txtdate"  class="form-control input-sm" style="width:205px; font-weight:bold;" />
                </td>
                <td class="col-sm-2" align="right" 
                    style="width:25%; top: 0px; left: 620px; height: 21px;">
                  &nbsp;Bus Fitness Certificate  Expiry Date.
                </td>
                <td style="width: 21%">
                    <input id="txtdate1"  class="form-control input-sm" style="width:230px; font-weight:bold;"/>
                </td>



            </tr>
            <tr>
                <td align="right" class="col-sm-2" style="width:32%">
                    Total Student Capacity in the Bus
                </td>
                <td style="width: 10%"> 
                <input id="TextStudentCapacityintheBus" class="form-control input-sm" style="width:205px;"  onkeypress="fnNumericvalidation(this);"  maxlength="4" />
                </td>
                <td class="col-sm-2" align="right" 
                    style="width:25%; top: 0px; left: 620px; height: 21px;">
                  &nbsp;Bus Driver Name
                </td>
                <td style="width: 21%">
                    <input id="TextDriverName"  class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" maxlength="25" style="width:230px;"/>
                </td>



            </tr>
            <tr>
                <td align="right" class="col-sm-2" style="width:32%">
                    Bus Driver Mobile No.
                </td>
                <td style="width: 10%"> 
                <input id="TextDriverMobileNo" class="form-control input-sm" style="width:205px;" onkeydown="fnNumericvalidation(this);"  maxlength="10"   />
                </td>
                <td class="col-sm-2" align="right" 
                    style="width:25%; top: 0px; left: 620px; height: 21px;">
                  &nbsp;Bus Attendent Name
                </td>
                <td style="width: 21%">
                    <input id="TextAttendentName"  class="form-control input-sm" style="width:230px;" onKeyPress="return ValidateAlpha(event);" maxlength="25" />
                </td>



            </tr>
            <tr>
                <td align="right" class="col-sm-2" style="width:32%">
                    Bus Attendent Mobile No.
                </td>
                <td style="width: 10%"> 
                <input id="TextAttendentMobileNo" class="form-control input-sm" style="width:205px;"  onkeydown="fnNumericvalidation(this);" maxlength="10" />
                </td>
              <%--  <td class="col-sm-2" align="center" 
                    style=" top: 0px; left: 620px; height: 21px;" colspan='2'> 
                    <input type="button" value="Submit" class="btn btn-primary" id="btnsubmit" onclick="fninsertbusdetails()" />
                     <input type="reset" value="Clear" class="btn btn-danger" id="Button1" onclick="OnRadioClick(this);" />
                      <input type="button" value="Exit" class="btn btn-success" id="Button2" onclick="window.location='../Home/HomePg.aspx'" />
                
                </td>--%>

                <tr>   <td colspan="8" class="Label" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="addTableRow1('#CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Add subject details' length ='12'
                        onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow1('CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>

            </tr>
            
            </table>

             <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:100%;display: none;">
            <tr>
                <%--<td style="width: 5%;" align="center">
                    <b>Sr No.</b>
                </td>--%>
                <td style="width: 3%;font-weight: 900;text-transform:uppercase;" align="center">
                   <b> Bus Serial No.</b>
                </td>
                <td style="width: 4%;font-weight: 900;text-transform:uppercase;" align="center">
                    <b>Bus RTO Registration No.</b>
                </td>

                <td align="center" style="width: 4%;font-weight: 900;text-transform:uppercase;">
                   <b>  Bus PUC Expiry Date.</b>
                </td>



                <td align="center" style="width: 4%;font-weight: 900;text-transform:uppercase;">
                   <b> Bus Fitness Certificate  Expiry Date.</b>
                </td>


                <td align="center" style="width: 4%;font-weight: 900;text-transform:uppercase;"  >
                   <b>Total Student Capacity in the Bus</b>
                </td>
                <td align="center" style="width: 4%;font-weight: 900;text-transform:uppercase;"  >
                   <b>Total Student Alocated In The Bus</b>
                </td>
                <td align="center" style="width: 4%;font-weight: 900;text-transform:uppercase;"  >
                   <b>Vaccant Seat</b>
                </td>
                 <td align="center" style="width: 4%;font-weight: 900;text-transform:uppercase; " >
                   <b>  Bus Driver Name and Mobile No.</b>
                </td>
                 <td align="center" style="width: 4%;font-weight: 900;text-transform:uppercase;">
                   <b> Bus Attendent Name and Mobile No.</b>
                </td>
                <td align="center" style="width: 20%;font-weight: 900;text-transform:uppercase;">
                   <b>Stop Details</b>
                </td>
                <%-- <td align="center" style="width: 9%;">
                   <b> Bus Attendent Mobile No.</b>
                </td>
                <td align="center" style="width: 9%;">
                   <b> Stop Name</b>
                </td>
                <td align="center" style="width: 9%;">
                   <b> Distance From School</b>
                </td>
                <td align="center" style="width: 9%;">
                   <b> Pick Time</b>
                </td>
                <td align="center" style="width: 9%;">
                   <b> drop Time</b>
                </td>
                 <td align="center" style="width: 9%;">
                   <b> Fare Per Month</b>
                </td>--%>
                <td  style="width: 5%;font-weight: 900;" align="center">
                    <b>Update</b>
                </td>
                <%--<td style="width: 5%;">
                    Delete
                </td>--%>
            </tr>
        </table>

        <div >
       <table class="data-table" id="CodeTable" style="width: 100%">
       <tr>
        <td id="ori" class="" style="width: 4%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                       
                    </td>
                     <td id="Td6" class="" style="width: 4%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                       Serial No.
                    </td>
                     <td id="Td1" class="" style="width: 35%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                       Stop Name
                    </td>
                    <td id="Td2" class="" style="width: 10%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                        Distance From School
                    </td>
                    <td id="Td3" class="" style="width: 10%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                        Pick Time 
                    </td>
                    <td id="Td4" class="" style="width: 10%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                        Drop Time
                    </td>
                    <td id="Td5" class="" style="width: 10%; color:Green;font-weight:900; font-family: Book Antiqua;" align="center">
                        Fare Per Month
                    </td>
       </tr>
       
        </table>
        </div>
        <div class="form"  style=" margin-left: 600px">
           <input type="button" value="Submit" class="btn btn-primary" id="btnsubmit" onclick="fninsertbusdetails()" />
                     <input type="reset" value="Refresh" class="btn btn-danger" id="Button1" onclick="OnRadioClick(this);" />
                      <input type="button" value="Exit" class="btn btn-success" id="Button2" onclick="window.location='../Home/HomePg.aspx'" />
        </div>





</asp:Content>

