<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="studentattendancemontly.aspx.cs" Inherits="Entry_studentattendancemontly" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
         a
        {
            color: FloralWhite;
        }
        a:hover
        {
  
            text-decoration: none;
        }

         body {
            margin: 0;
            font-family: 'Verdana', sans-serif;
            background-color: #f4f4f4; /* Light background for better contrast */
        }

        #Examwait {
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            display: none; /* Initially hidden */
            z-index: 1000; /* Ensure it’s on top of other content */
        }

        .modal-content {
            text-align: center;
            width: 300px;
            height: 160px;
            font-family: 'Verdana', sans-serif;
            color: #ffffff;
            background: linear-gradient(135deg, #4A90E2, #50E3C2);
            border-radius: 15px;
            padding: 20px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
            position: relative;
            animation: fadeIn 0.5s ease-in-out;
        }

        .loader-container {
            display: flex;
            align-items: center;
            justify-content: center;
            height: 100%;
            width: 100%;
            position: absolute;
            top: 0;
            left: 0;
            z-index: 0;
        }

        .loader {
            border: 8px solid rgba(255, 255, 255, 0.2);
            border-left: 8px solid #ffffff;
            border-radius: 50%;
            width: 125px;
            height: 125px;
            animation: spin 1s linear infinite;
            position: relative;
        }

        .inner-circle {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            width: 20px;
            height: 20px;
            background-color: #ffffff;
            border-radius: 50%;
        }

        #textexam {
            font-size: 35px;
            color: #ffffff;
            position: relative;
            z-index: 1;
            margin-top: 32px;
        }

        @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }

        @keyframes fadeIn {
            from { opacity: 0; }
            to { opacity: 1; }
        }

    </style>
    <script type="text/javascript">
        $(document).ready(function () {
 $('#wait').hide();
            fngetmonth();
            fngetbatchcode("3");
            var hiddenSection = '<%=Session["Section"]%>';
            var hiddenStandard = '<%=Session["Standard"]%>';
            var hiddenDivision = '<%=Session["Division"]%>';            
            var hiddenMonth = '<%=Session["Month"]%>';
            var hiddenIsupdate = '<%= Session["Isupdate"]%>';
            if (hiddenSection != '' && hiddenStandard != '' && hiddenDivision != ''  && hiddenMonth != '' && hiddenIsupdate != '') {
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
                $('#btnsubmit').hide();
                $('#btnclear').hide();
                $('#btnexit').hide();
                $('#btnSave').show();
                //$('#table1').hide();
                
                fngetWorkingDay(hiddenSection, hiddenMonth, hiddenStandard);
                GetStudentDetail(hiddenSection, hiddenMonth, hiddenIsupdate, hiddenStandard, hiddenDivision);
            }
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

                }

            });


            //            $('#semester').on("change", function () {
            //                debugger;
            //                if ($('#semester  option:selected').text() == "First Semester") {
            //                    $("#ddlmonth").append("<option  value='1' >Cash</option>");
            //                    $("#ddlmonth").append("<option   value='2'>Cheque</option>");
            //                    $("#ddlmonth").append("<option  value='4'>DD</option>");
            //                    $("#ddlmonth").append("<option  value='3'>Online</option>");
            //                }


            //            });



            $('#semester').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {

                   fngetmonth();

                }
            });

            $('#ddlmonth').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {

                    fngetWorkingDay();

                }
            });


            debugger;
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
                debugger;
                if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
                    debugger;
                    $("#semester option[value='2']").remove();
                    $("#semester option[value='4']").remove();

                    $("#semester").append('<option value="4">FIRST PRELIMINARY</option>');
                    $("#semester").append('<option value="2">SECOND PRELIMINARY</option>');


                }
                else {
                    $("#semester option[value='2']").remove();
                    $("#semester option[value='4']").remove();

                    $("#semester").append('<option value="4">SECOND UNIT </option>');
                    $("#semester").append('<option value="2">SECOND TERM</option>');
                }
            });
            var array = new Array("A", "B", "C", "D");
            autocomplete($('#ddldivision'), array);
            var Controlarr = new Array("", '#rbtexisting', "", "", "");
            fnAccessApply(Controlarr);
            $('#ddlbatch').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#ddlbatch option:selected').val() == "") {
                        jAlert('Please enter value', 'Warning Message', function (r) {
                            $('#ddlbatch').focus();
                        });
                        return;
                    }
                    else {

                    }
                }
            });
            $("#ddlmonth").focus();
            $('#ddlclass').bind('change', function () {
                if ($('#ddlclass option:selected') != "select") {
                    fngetDivison($('#ddlbatch option:selected').val(), $('#ddlclass option:selected').val());
                }
            });
            //check();
        });



        


//        function fngetmonth(id) {
//            debugger;

//            $("#ddlmonth").append('<option value="0">Select</option>');
//            switch(id){
//                case "1":
//                    $('#ddlmonth').children('option').remove();
//                    $("#ddlmonth").append('<option value="0">Select</option>');
//                    
//                    break;
//                case "2":
//                    $('#ddlmonth').children('option').remove();
//                    $("#ddlmonth").append('<option value="0">Select</option>');
//                    $("#ddlmonth").append('<option value="3">March</option>');
//                    $("#ddlmonth").append('<option value="4">April</option>');
//                    $("#ddlmonth").append('<option value="5">May</option>');
//                    $("#ddlmonth").append('<option value="6">Jun</option>');
//                    $("#ddlmonth").append('<option value="7">July</option>');
//                    $("#ddlmonth").append('<option value="8">August</option>');
//                    $("#ddlmonth").append('<option value="9">September</option>');
//                    $("#ddlmonth").append('<option value="10">October</option>');
//                    $("#ddlmonth").append('<option value="11">November</option>');
//                    $("#ddlmonth").append('<option value="12">December</option>');
//                    $("#ddlmonth").append('<option value="1">January</option>');
//                    $("#ddlmonth").append('<option value="2">February</option>');
//                    break;
//                case "3":
//                    $('#ddlmonth').children('option').remove();
//                    $("#ddlmonth").append('<option value="0">Select</option>');
//                  
//                    break;

//                case "4":
//                    $('#ddlmonth').children('option').remove();
//                    $("#ddlmonth").append('<option value="0">Select</option>');
//                   
//                    break;

//                default:
//                    alert("Select Month");
//                    break;


//            }
//        }



        function fngetmonth() {
            debugger;
            $.ajax({
                type: "POST",
                url: "studentattendancemontly.aspx/fngetmonth",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlmonth").empty();
                    $("#ddlmonth").append("<option value='0'>SELECT</option>");
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlmonth").append("<option  value='" + (msg.d[i].ID) + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                    }
                },
                error: function (msg) {
                    jAlert('create month', 'Error Message', function (r) {
                    });
                }


            });
        }
        function check() {
            debugger;
            $.ajax({
                type: "POST",
                url: "studentattendancemontly.aspx/check",
                data: "",
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                success: function (msg) {
                    debugger;
                    if (msg.d == "") {

                        jAlert('Please confirm before selecting <br>monthly attendence type because it will block daily type attendence.', 'Alert Message');

                    }
                    else if (msg.d == "9") {
                        $('#rbtmonthly').attr('disabled', 'disabled');
                    }
                    else if (msg.d == "10") {
                        $('#rbtdaily').attr('disabled', 'disabled');
                    }


                },
                error: function (msg) { }

            });

        }
        var hiddenIsupdate = '<%= Session["Isupdate"]%>';
        if (hiddenIsupdate != '') {
            function fngetWorkingDay(hiddenSection, hiddenMonth, hiddenStandard) {
                debugger;                
                $.ajax({
                    type: "POST",
                    data: "{BatchID:'" + hiddenSection + "',month:'" + hiddenMonth + "',Std:'" + hiddenStandard + "'}",
                    url: "studentattendancemontly.aspx/GetWorkingDay",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != null && msg.d != "") {
                            if (msg.d.length > 0) {
                                $('#tdworkingday')[0].innerHTML = msg.d;

                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    $('#btnok').attr('disabled', 'disabled');
                                });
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
        }
        else

        {
            function fngetWorkingDay() {
                debugger;
                if ($('#ddlbatch option:selected').val() == "0" || $('#ddlbatch option:selected').text == "Select") {
                    jAlert('Please enter Section code', 'Warning Message', function (r) {
                        $('#txtbatchno').focus();
                    });
                    return;
                }
                if ($('#ddlmonth option:selected').val() == "0" || $('#ddlmonth option:selected').text == "Select") {
                    jAlert('Please select month', 'Warning Message', function (r) {
                        $('#ddlmonth').focus();
                    });
                    return;
                }
                $.ajax({
                    type: "POST",
                    data: "{BatchID:'" + $('#ddlbatch option:selected').text() + "',month:'" + $('#ddlmonth option:selected').val() + "',Std:'" + $('#ddlclass option:selected').text() + "'}",
                    url: "studentattendancemontly.aspx/GetWorkingDay",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != null && msg.d != "") {
                            if (msg.d.length > 0) {
                                $('#tdworkingday')[0].innerHTML = msg.d;

                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    $('#btnok').attr('disabled', 'disabled');
                                });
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
        }
//    function fngetBatchCodeOnKeyPress(control) {
//        debugger;
//        if (control != "") {
//            $.ajax
//                ({
//                    type: "POST",
//                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
//                    data: "{BatchCode:'" + control + "'}",
//                    contentType: "application/json; charset=utf-8",
//                    dataType: "json",
//                    success: function (msg) {
//                        debugger;
//                        $('#txtbatchno').autocomplete
//                        ({
//                            source: msg.d,
//                            selectFirst: true,
//                            select: function (event, ui) {
//                                var loc_array = ui.item.value.split('|');
//                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[1]));
//                                fngetStandard($('#txtbatchno')[0].value);
//                                return false;
//                            }
//                        });
//                    },
//                    error: function (msg) {
//                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
//                            control.focus();
//                        });
//                        return;
//                    }
//                });
//        }
//    }
        debugger;
        var hiddenIsupdate = '<%= Session["Isupdate"]%>';
        if (hiddenIsupdate != '') {
            debugger;
            function GetStudentDetail(hiddenSection, hiddenMonth, hiddenIsupdate, hiddenStandard, hiddenDivision) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "studentattendancemontly.aspx/GetStudentDetails",
                    data: "{BatchID:'" + hiddenSection + "',month:'" + hiddenMonth + "',Isupdate:" + hiddenIsupdate + ",ClassID:'" + hiddenStandard + "',Division:'" + hiddenDivision + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;

                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow($('#AttendenceTable'), msg);
                                $('#btnok').attr('disabled', null);
                                // jAlert('Daily Type Attendence Block', 'Information Message');
                                $('#rbtdaily').attr('disabled', 'disabled');
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                     
                                });
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtBatchCode').focus();
                                $('#btnok').attr('disabled', 'disabled');
                            });
                        }
                    },
                    error: function () {
                        alert('Error occured load.')
                        $('#btnok').attr('disabled', 'disabled');
                    }
                });
                $('#btnsubmit').attr('disabled', null);
                debugger;
            }
        }
        else
        {
            function GetStudentDetail() {


                debugger;
                // fngetWorkingDay();
                if ($('#ddlmonth option:selected').val() == "0") {
                    jAlert('Please select month', 'Warning Message', function (r) {
                        $('#ddlmonth').focus();
                    });
                    return;
                }
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please enter Section code', 'Warning Message', function (r) {
                        $('#ddlbatch').focus();
                    });
                    return;
                }
                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select class.', 'Warning Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
                if ($('#ddldivision option:selected').text() == "") {
                    jAlert('Please select Division.', 'Warning Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }

                debugger;
                $.ajax({
                    type: "POST",
                    url: "studentattendancemontly.aspx/GetStudentDetails",
                    data: "{BatchID:'" + $('#ddlbatch option:selected').val() + "',month:'" + $('#ddlmonth option:selected').val() + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + ",ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;

                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow($('#AttendenceTable'), msg);
                                $('#btnok').attr('disabled', null);
                                // jAlert('Daily Type Attendence Block', 'Information Message');
                                $('#rbtdaily').attr('disabled', 'disabled');
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                });
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtBatchCode').focus();
                                $('#btnok').attr('disabled', 'disabled');
                            });
                        }
                    },
                    error: function () {
                        alert('Error occured load.')
                        $('#btnok').attr('disabled', 'disabled');
                    }
                });
                $('#btnsubmit').attr('disabled', null);
                debugger;
            }
        }
        var hiddenIsupdate = '<%= Session["Isupdate"]%>';         
        if (hiddenIsupdate != '') {
            function addTableRow(jQtable, msg) {
                debugger;
                deleteRow('AttendenceTable');
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;

                    for (var z = 0; z < msg.d.length; z++) {

                        var tds;
                        if (((z + 1) % 2) === 0)
                            tds = "<tr class=''>";
                        else
                            tds = "<tr class=''>";
                        for (var i = 0; i < n; i++) {
                            debugger;
                            switch (i) {

                                case 0:

                                    tds += "<td type='text' name='cd' style='width:5%;'align='center' >";
                                    tds += z + 1;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td type='text' name='code' style='width:5%;'align='center' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";
                                    break;
                                case 2:

                                    tds += "<td type='text' name='code' style='width:5%;'align='center' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td type='text' name='name' style='width:5%;' align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:10%;'align='left' >";
                                    
                                    if (hiddenIsupdate == 1)
                                            tds += "<input type='text'  name='internal' id='txtattendence_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Name + "' type='text'   class='inputText' style='width:225px;'  />";
                                        else
                                            tds += "<input type='text' name='internal' id='txtattendence_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Name + "' type='text'  onfocus='DoFocus(this);' class='inputText' style='width:225px;'   value='" + msg.d[z].Present + "'/>";
                                  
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
                    }
                });
                //add keydownenven to textbox
                $('#AttendenceTable input:text').each(function (index) {
                    var textbox = $(this)[0];
                    fnkeydown(textbox);
                });
            }
        }
        else
        {
            function addTableRow(jQtable, msg) {
                debugger;
                deleteRow('AttendenceTable');
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;

                    for (var z = 0; z < msg.d.length; z++) {

                        var tds;
                        if (((z + 1) % 2) === 0)
                            tds = "<tr class=''>";
                        else
                            tds = "<tr class=''>";
                        for (var i = 0; i < n; i++) {
                            debugger;
                            switch (i) {

                                case 0:

                                    tds += "<td type='text' name='cd' style='width:5%;'align='center' >";
                                    tds += z + 1;
                                    tds += "</td>";

                                    //                            tds += "<td style='width:5%;'align='left' >";
                                    //                            tds += "<input  name='cd'  type='text'  onfocus='DoFocus(this);' class='inputText' style='width:225px;'  maxlength='2' value='" + msg.d[z].StudentCode + "'/>";
                                    //                            tds += "</td>";

                                    break;

                                case 1:

                                    tds += "<td type='text' name='code' style='width:5%;'align='center' >";
                                    tds += msg.d[z].strClass;
                                    tds += "</td>";

                                    //                            tds += "<td style='width:5%;'align='left' >";
                                    //                            tds += "<input  name='code'  type='text'  onfocus='DoFocus(this);' class='inputText' style='width:225px;'  maxlength='2' value='" + msg.d[z].RollNumber +"'/>";
                                    //                            tds += "</td>";



                                    break;
                                case 2:

                                    tds += "<td type='text' name='code' style='width:5%;'align='center' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";

                                    //                            tds += "<td style='width:5%;'align='left' >";
                                    //                            tds += "<input  name='code'  type='text'  onfocus='DoFocus(this);' class='inputText' style='width:225px;'  maxlength='2' value='" + msg.d[z].RollNumber +"'/>";
                                    //                            tds += "</td>";



                                    break;
                                case 3:
                                    tds += "<td type='text' name='name' style='width:5%;' align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";

                                    //                            tds += "<td style='width:5%;'align='left' >";
                                    //                            tds += "<input  name='name1'  type='text'  onfocus='DoFocus(this);' class='inputText' style='width:225px;'  maxlength='2' value='" + msg.d[z].Name +"'/>";
                                    //                            tds += "</td>";

                                    break;
                                case 4:
                                    tds += "<td style='width:10%;'align='left' >";
                                    var Access = '<%= Session["Access"] %>';
                            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                // onblur='onblurcheckvalue(this);' 
                                if ($('input[name=radiobutton]:checked').val() == 1)
                                    tds += "<input type='text'  name='internal' id='txtattendence_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Name + "' type='text'   class='inputText' style='width:225px;' oninput ='validateInput(this);' />";
                                else
                                    tds += "<input type='text' name='internal' id='txtattendence_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Name + "' type='text'  onfocus='DoFocus(this);' class='inputText' style='width:225px;'   value='" + msg.d[z].Present + "' oninput ='validateInput(this)'/>";
                            }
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
            }
        });
                //add keydownenven to textbox
        $('#AttendenceTable input:text').each(function (index) {
            var textbox = $(this)[0];
            fnkeydown(textbox);
        });
    }
        }

 function validateInput(input) {
   debugger;  

               const number = Number(input.value.toUpperCase());

                  if(input.value.length> $('#tdworkingday')[0].innerHTML.length)
                    input.value = ''; 

                if (isNaN(number) || number < -1 || number > $('#tdworkingday')[0].innerHTML) {
                    if (!/^(A0-9]{3})$/.test(input.value.toUpperCase())) {
                input.value = ''; }
                                }   
       
           }

    function onblurcheckvalue(fld) {
        $(fld).bind('keyup', function (e) {
            var key = e.which;
            //fld.className = 'normalfld';          
            if (key == 13) {
                if (fld.value != "NA" && fld.value != "") {
                    if (fld.value > parseInt($('#tdworkingday')[0].innerHTML) || fld.value < 0) {
                        jAlert('Present days should be less than or equal to working days', 'Warning Message', function (r) {
                            fld.focus();
                            fld.value = "";
                        });
                        return;
                    }
                    else {
                        var splitValue = fld.id.split('_');
                        if (fld.value != "") {
                      
                             fninsertmarks(splitValue[1], splitValue[2], fld.value, fld);
                        }
                    }
                }
            }
        });

    }
    function deleteRow(tableID) {
        try {
            // var table = document.head || document.getElementById(tableID);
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
    function OnRadioClick(ratio) {
        debugger;
        $('#hiddenBatchID')[0].value = "";
        $('#btnok').attr('disabled', 'disabled');
        $('#tdworkingday')[0].innerHTML = "";
        $('#table1 input:text,checkbox').each(function (index) {
            var textbox = $(this)[0];
            textbox.value = "";
        });
        $('#ddlbatch').val("0");
        $('#ddlclass').val("0");
        $('#ddlmonth').val("0");
        $('#ddldivision').val("0");
    

        deleteRow('AttendenceTable');
        var Access = '<%= Session["Access"] %>';
        if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
            $('#btnsubmit').attr('disabled', null);
        if (ratio.value == "2") {
            $('#rbtexisting').prop('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('label[for=rbtnew]').removeClass('ui-state-active');
            $('label[for=rbtexisting]').addClass('ui-state-active');
        }
        else {
            $('#rbtnew').prop('checked', 'checked');
            $('#rbtexisting').prop('checked', null);
            $('label[for=rbtnew]').addClass('ui-state-active');
            $('label[for=rbtexisting]').removeClass('ui-state-active');
        }
        $('#ddlbatch').focus();
    }
    function fnkeydown(control) {
        $(control).bind('keydown', function (e) {
            var key = e.which;
            if (key != 13) {
                if
                        ((key >= 48 && key <= 57) || (key >= 96 && key <= 105) || (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                        (key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 66) || (key == 78)) {
                    return true;
                }
                else {
                    return false;
                }
            }
            else if (key == 13) {
                var splitValue = control.id.split('_');
                $(control).css("background-color", "#ffffcc");
                if (control.value != "") {
                    onblurcheckvalue(control);
                }
            }
        });
    }
    function keypress(control) {
        $(control).bind('keyup', function (e) {
            var key = e.which;
            if (key != 13) {
                if
                        ((key >= 48 && key <= 57) || (key >= 96 && key <= 105) || (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                        (key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
                    return true;
                }
                else {
                    return false;
                }
            }
            if (key == 13) {
                var splitValue = control.id.split('_');
                if (control.value != "") {
                    fnkeydown(control);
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
            }
            return false;
        });
    };
    var hiddenSection = '<%=Session["Section"]%>';
    var hiddenStandard = '<%=Session["Standard"]%>';
        var hiddenDivision = '<%=Session["Division"]%>';       
        var hiddenMonth    ='<%=Session["Month"]%>';
        var hiddenIsupdate ='<%= Session["Isupdate"]%>';  
        if (hiddenMonth != '' && hiddenIsupdate != '') {
            function fnSaveRecords() {
                debugger;
                var counter = 0;
                $('#wait').show();
                $('#wait1').show();
                var table = document.getElementById('AttendenceTable');
                var count = table.rows.length
                var countc = table.rows.length - 1;
                var counter1 = countc;                
                var result;
                var count2 = 0;
                var rows = $("#AttendenceTable tr:gt(0)");
                rows.each(function (index) {
                    debugger;
                    var cd = "", code = "", oralmaxtotC19 = "", owmin4 = "";
                    $(this).children("td").each(function () {
                        debugger;
                        count2++;
                        if (this.childNodes.length > 0) {
                            debugger;
                            if (this.childNodes[0].type == "text") {
                                debugger;
                                if (this.childNodes[0].name == "internal") {                                    
                                    owmin4 = this.childNodes[0].value;                                   
                                    var splitValue = this.childNodes[0].id.split('_');
                                    st = splitValue[1];
                                    roll = splitValue[2];
                                    name = splitValue[3];

                                }




                                debugger;
                                var add = 0;
                                var ListDetails = [
                        hiddenSection,
                              st,
                               roll,
                               name,
                                owmin4, //p.days
                        $('input[name=radiobutton]:checked').val(),
                        $('#ddldays option:selected').val(), //6
                        hiddenStandard,
                        0,
                        //$('#semester option:selected').val(),
                        hiddenDivision, //9
                        hiddenMonth,
                        hiddenIsupdate
                                ];                               
                                var jsonText = JSON.stringify({ ilist: ListDetails });
                                if (owmin4 != "") {

                                    $.ajax({
                                        type: "POST",
                                        data: jsonText,
                                        url: "studentattendancemontly.aspx/InsertupdateMarkDetails",

                                        contentType: "application/json; charset=utf-8",
                                        dataType: "json",

                                        success: function (msg) {
                                            debugger;
                                            result = msg.d; add++; counter++;
                                            if (result == 0) {

                                                jAlert('Records already exists', 'Information Message', function (r) {
                                                    $('#wait').hide();
                                                    $('#wait1').hide();
                                                });
                                                return;
                                            }
                                            else if (result == 40) {

                                                jAlert('Records Updated', 'Information Message', function (r) {
                                                    $('#wait').hide();
                                                    $('#wait1').hide();                                                   
                                                });

                                            }
                                            else {
                                                jAlert('Records Inserted', 'Information Message', function (r) {                                                  
                                                });
                                                return;
                                            }

                                        },
                                        error: function (msg) {
                                            jAlert(' Error occured while inserting', 'Error Message', function (r) {
                                                $('#wait').hide();
                                                $('#wait1').hide();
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
        }
        else
        {
            function fnSaveRecords() {
        debugger;
        var counter = 0;
          var   myrows=0;
        $('#Examwait').show();
        $('#wait1').show();
        var table = document.getElementById('AttendenceTable');
        var count = table.rows.length
           var myrows1=0;
      for(var xx=1; xx<=table.rows.length - 1; xx++){
        var value= table.rows[xx].cells[4].childNodes[0].value;
             if(value!="")
              myrows1++;
          }
        var countc = table.rows.length - 1;
        var counter1 = countc;
        if ($('#ddlbatch option:selected').text() == "0") {
            jAlert('Please select Section.', ' Message', function (r) {
            });
                 $('#Examwait').hide();
            return;
        }
        var result;

        //  var cd = "", code = "", name = "", OutOfB17 = "", ddomin3 = "", ddomax = "", owmin4 = "", owmax = "", pracmin5 = "", pramax15 = "", actmin6 = "", actmax = "", projmin7 = "",ddomin3="", projmax = "", tobmin8 = "", tobmax = "", hcwmin9 = "", hcwmax = "", othmin10 = "", othmax = "", themin13 = "", themax = "", oralmin14 = "", oralmax = "0", pramax15 = "", totalA12 = "0", oralmaxtotB18 = "0", oralmaxtotC19 = "0", mina11 = "0", minb16 = "0";
        var count2 = 0;
        var rows = $("#AttendenceTable tr:gt(0)");
        rows.each(function (index) {
            //debugger;

            var cd = "", code = "", oralmaxtotC19 = "", owmin4 = "";


            $(this).children("td").each(function () {
                //debugger;
                count2++;
                if (this.childNodes.length > 0) {
                    //debugger;

                    if (this.childNodes[0].type == "text") {
                       // debugger;

                        if (this.childNodes[0].name == "internal") {
                            // debugger;
                            owmin4 = this.childNodes[0].value;
                            //                                if (oralmaxtotC19 == "") {
                            //                                    jAlert('Please enter Total marks', 'Informaion Message', function (r) {
                            //                                        this.childNodes[0].focus();
                            //                                    });
                            //                                    return;

                            //                                }

                            var splitValue = this.childNodes[0].id.split('_');
                            st = splitValue[1];
                            roll = splitValue[2];
                            name = splitValue[3];

                        }




                        //debugger;
                        var add = 0;
                        var ListDetails = [
                $('#ddlbatch option:selected').text(),
                      st,
                       roll,
                       name,
                        owmin4, //p.days
                $('input[name=radiobutton]:checked').val(),
                $('#ddldays option:selected').val(), //6
                $('#ddlclass option:selected').text(),
                $('#semester option:selected').val(),
                $('#ddldivision option:selected').text(), //9
                $('#ddlmonth option:selected').val(),
                $('input[name=menu]:checked').val()
                ];
                        // $('#btnSave').prop('disabled', 'disabled');
                        //$('#btnsubmit').prop('disabled', 'disabled');

                        var jsonText = JSON.stringify({ ilist: ListDetails });
                        if (owmin4 != "") {

                            $.ajax({
                                type: "POST",
                                data: jsonText,
                                url: "studentattendancemontly.aspx/InsertupdateMarkDetails",

                                contentType: "application/json; charset=utf-8",
                                dataType: "json",

                                success: function (msg) {
                                    debugger;
                                    $('#Examwait').show();
                                    result = msg.d; add++; counter++;
                                      if(result == 40){
                                          myrows++;
                                                 $('#textexam').empty();
                                            $('#textexam').append(((myrows/myrows1)*100).toFixed(0)+'%');
                                         if(myrows1==myrows){
                                                $('#Examwait').hide();
                                             jAlert(' ✅ Records Updated 🎉', 'Information Message', function (r) {
                                           
                                            $('#Examwait').hide();
                                            location.href = "studentattendancemontly.aspx";});

                                          }
                                      }
                                         else{
                                                    if(result != -2){
                                           myrows++;
                                               $('#textexam').empty();
                                            $('#textexam').append(((myrows/myrows1)*100).toFixed(0)+'%');
                                         if(myrows1==myrows){
                                                    $('#Examwait').hide();
                                             jAlert('✅ Records Records Inserted 🎉', 'Information Message', function (r) {
                                    
                                      
                                            location.href = "studentattendancemontly.aspx";});
                                          }
                                      }
                                              }
                                  

                                },
                                error: function (msg) {
                                    jAlert(' Error occured while inserting', 'Error Message', function (r) {
                                        $('#Examwait').hide();
                                        $('#wait1').hide();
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
        }

    function fninsertmarks(studentcode, RollNumber, Present, control) {
        debugger;

        if ($('#ddlmonth option:selected').val() == "0") {
            jAlert('Please select month', 'Warning Message', function (r) {
                $('#ddlmonth').focus();
            });
            return;
        }
        if ($('#ddlbatch option:selected').val() == "0") {
            jAlert('Please enter Section code', 'Warning Message', function (r) {
                $('#txtbatchno').focus();
            });
            return;
        }
        debugger;
        if ($('#ddldivision option:selected').text() == "") {
            jAlert('Please enter division', 'Warning Message', function (r) {
                $('#ddldivision').focus();
            });
            return;
        }

        var ListDetails =
            [$('#ddlbatch option:selected').val(),
                studentcode,
                RollNumber,
                Present,
                 $('#ddlmonth option:selected').val(),
                $('input[name=radiobutton]:checked').val(),
                $('#ddlclass option:selected').text(), $('#ddldivision option:selected').text(),
                $('input[name=menu]:checked').val()
                ];
        

        var jsonText = JSON.stringify({ ilist: ListDetails });

        //call ajax methode tom update
        $.ajax({
            type: "POST",
            data: jsonText,
            url: "studentattendancemontly.aspx/InsertupdateMarkDetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d != "") {
                    if (msg.d != "Error") {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d == "-2") {
                                $('#' + control.id).focusNextInputField();
                            }
                            else {
                                switch ($('input[name=radiobutton]:checked').val()) {
                                    case "1":
                                        $('#' + control.id).focusNextInputField();
                                        break;
                                    case "2":
                                        $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();
                                                                                jAlert('Attendence record updated.', 'Information Message', function (r) {
                                                                                });
                                                                                break;
                                    default:
                                        jAlert('Attendence  not updated.', 'Information Message', function (r) {
                                        });
                                        break;
                                }
                            }
                        }
                        else {
                            jAlert('Please Click Save  Button', 'Information Message', function (r) {
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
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
                    //ClearForm();
                });
                return;
            }
        });
    }
    function fnGetClass(selectedval) {
        debugger;
//        if (LTrim(RTrim($('#ddlbatch option:selected').val())) != "0") {
//            var loc_array = $('#ddlbatch')[0].value.split('|');
//            {
//                $('#ddlbatch')[0].value = loc_array[0];
//                $('#hiddenBatchID')[0].value = loc_array[5];

//            }

            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetClasswithBatchCode",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    if (msg.d.length > 0) {
                        $('#ddlclass').get(0).options.length = 0
                        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                        $('#hiddenBatchID')[0].value = msg.d[0].BatchID;

                        fngetWorkingDay();
                        $.each(msg.d, function (index, item) {
                            $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
                        });
                        $('#ddlclass').bind("change", function () {
                            $('#ddldivision').focus();
                        });
                        $('#ddlclass').val(selectedval);

                        $('#ddlclass').focus();

                    }
                    else {
                        jAlert('Please create class master', 'Information Message', function (r) {
                            $('#ddlclass').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }
        function fngetexcel() {
            debugger;
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                window.location = 'studentattendancemontly.aspx?Heading=Student List Register&Name=Attendance List For ALL Batches';
            }
            else
                window.location = 'studentattendancemontly.aspx?Heading=Student List Register&Name=Attendance List';
        }            
  

    </script>
    <input type="hidden" id="hiddenSection" value="<%= Session["Section"]%>"  />
    <input type="hidden" id="hiddenStandard" value="<%= Session["Standard"]%>" />
    <input type="hidden" id="hiddenDivision" value="<%= Session["Division"]%>" />    
    <input type="hidden" id="hiddenMonth" value="<%= Session["Month"]%>" />
    <input type="hidden" id="hiddenIsupdate" value="<%= Session["Isupdate"]%>"/>
<input type="hidden" id="hiddenBatchID" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       Examination >>  Monthly Attendence Entry</span>--%>
           <div class="header" style="background-color:#D6E5F;  display:none; color :FloralWhite;">

                
                       <%-- <input type="radio" value="9" id="rbtdaily"  class="inputRadio" name="menu" 
                        onclick="window.open('Attendence.aspx','_self');" />&nbsp;&nbsp;Daily Attendence
                  &nbsp;&nbsp;--%>
             
          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 
                        <input type="radio" value="10" id="rbtmonthly" checked="checked" class="inputRadio" name="menu" 
                        onclick="window.open('studentattendancemontly.aspx','_self');" />&nbsp;&nbsp;Monthly Attendence
                    &nbsp;&nbsp;
              
          
                </div>
 <div class="header" style="color:FloralWhite;padding-left:0px;">
 <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE</center>
    </div>
    <div class="form">
    <%--<table id="table1" style="width: 100%;" class="table table-striped table-condensed data-table">
            <tr>
                <td class="Label" align="right" style="width:45%">
                    Month&nbsp;&nbsp;
                </td>
                <td align="left" colspan="3">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="onBlurDate(this);" class="inputText" />
                  <input id="txtmonth" onfocus="DoFocus(this);" class="inputText" />


                    <select id="ddlmonth" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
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
            </tr>
            <tr>
                <td class="Label" align="right">
                    Section Code&nbsp;&nbsp;
                </td>
                <td class="Label" colspan="3">
                    <select id="ddlbatch" style="width: 150px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" class="form-control input-sm" style="width:150px">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddldivision" class="ddlbox form-control input-sm" style="width:150px">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <button class="btn btn-primary" id="btnsubmit" value="Get Students" type="button" onclick="GetStudentDetail();"
                        name="search">
                        Get Student</button>
                        <input class="button" id="btnbtndownload" value="Download" type="button" onclick="fngetexcel();" />
                    <button class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);"
                        name="reset">
                        Clear</button>
                    <button class="btn btn-primary" value="Exit" id="btnexit" type="button" onclick="window.location='../Home/HomeDashboard'"
                        name="button">
                        Exit</button>
               
                    <input class="button" id="btnok" value="Update All" type="button" onclick="fnupdateALL();" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td colspan="3" align="right" class="Label">
                    Working Day
                </td>
                <td class="Label" id="tdworkingday" style="width: 10%">
                </td>
            </tr>
        </table>--%>


        <table id="table1" style="width: 100%;" class="table table-striped table-condensed data-table">
        
        <tr class="moti143">
                <td class="Label" align="right" style="width: 35%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                   <select id="ddlbatch" style="width: 150px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 15%; display:none;">
                </td>

                <td class="Label" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                   <select id="ddlclass" class="form-control input-sm" style="width:190px">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
        
        
             <tr class="moti143">
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                   <select id="ddldivision" class="ddlbox form-control input-sm" style="width:150px">
                        <option value="0">Select</option>
                    </select>
                </td>
                  <td class="Label" align="right">
                    Month&nbsp;&nbsp;
                </td>
                   <td class="Label" align="left">
                    <select id="ddlmonth" style="width: 150px;" class="form-control input-sm">
                        
                        
                       
                    </select>
                </td>

           <%--     <td class="Label" align="right" style="width: 15px;">
                    Semester&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select class="form-control input-sm" id="semester" style="width: 190px;">
                    <option selected="selected" >Select</option>
                        <option id="s1" value="3">FIRST UNIT</option>
                        <option id="s2" value="1">FIRST TERM</option>
                       
                    </select>
                </td>--%>
            </tr>
        
        
             <tr class="moti143">
              <td></td>
             <td></td>

                <td class="Label" align="right" style="width: 15px;">
                   Working Day&nbsp;&nbsp;
                </td>
                <td class="Label" id="tdworkingday" align="left" style="width: 35px;">
                 
                   <%-- <input id="txtstudentcode" style="width:148px;" value="YYY" 
        class="form-control input-sm" />--%>
                </td>
            </tr>
                         <%--<tr><td colspan="2" style="color: Red; font-family:Book Antiqua;font-weight:bold; text-align:center;">
                         Note : "Enter AB For Absent Student".</td>
                         --%>
                         <td colspan="2" style="color: Red; font-family:Book Antiqua;font-weight:bold; text-align:center;">Note : Click On Save Button After Filling Data.
                         </td>
                         </tr>

             <tr>
                <td align="center" colspan="6">
                 <button class="btn btn-primary" id="btnsubmit" value="Get Students" type="button" onclick="GetStudentDetail();"
                        name="search">
                        Get Student</button>
                        <%--<input class="button" id="btnbtndownload" value="Download" type="button" onclick="fngetexcel();" />--%>
                    <button class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);"
                        name="reset">
                        Clear</button>
                    <button class="btn btn-primary" value="Exit" id="btnexit" type="button" onclick="window.location='../Home/HomeDashboard'"
                        name="button">
                        Exit</button>
                 <input class="button btn-success" id="btnSave" value="Save" type="button" onclick=" fnSaveRecords();" />
                  
                 
                  
                </td>
            </tr>
        
        </table>






        <table  class="table table-striped table-condensed data-table" id="AttendenceTable" style="width:80%;" align="center">
            <tr style="width: 80%; background-color: #109f97; color: white; font-weight: bold;font-size: 16px; text-transform: uppercase;">
                <td style="width: 5%;  ">
                   Sr No
                </td>
                <td  style="width: 10%;">
                  Std-Div
                </td>
                <td  style="width: 10%; ">
                    Roll Number
                </td>
                <td  align="center" style="width: 20%; ">
                    Student Name
                </td>
                <td id="tdinternal" style="width: 10%;">
                    Attendance
                </td>
            </tr>
        </table>
    </div>
           <div align="center" id="wait">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>

    <div id="Examwait">
    <div class="modal-content">
        <!-- Loader -->
        <div class="loader-container">
            <div class="loader">
               
            </div>
        </div>
   
        <div id="textexam">
            0%
        </div>
    </div>
</div>
</asp:Content>

