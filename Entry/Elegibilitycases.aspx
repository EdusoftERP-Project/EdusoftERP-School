<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Elegibilitycases.aspx.cs" Inherits="Entry_Elegibilitycases"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        $(document).ready(function() {
            fngetbatchcode("1");
            //Get class_name on batch bind
            $('#txtbatchcode').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetBatchCode($('#txtbatchno option:selected').text());
                    
                }
            });



            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtfilleddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtcertificatedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtdate")[0].value = fngetDate();

           // fngetBatchCode($('#txtbatchno'));
           // fngetStudentCode($('#txtapplicant'));

            $('#txtbatchno').bind('keyup', function(e) {
                if($('#txtbatchno')[0].value!=""){
                   if($('#txtbatchno')[0].value.length  >=1 ){
                        fngetBatchCode($('#txtbatchno'));
                    }    
                }
            });
            
            $('#txtbatchcode').bind('keyup', function(e) {
                if($('#txtbatchcode')[0].value!=""){
                   if($('#txtbatchcode')[0].value.length  >=1 ){
                        fngetBatchCode($('#txtbatchcode'));
                    }
                }
            });
            
            $('#txtapplicant').bind('keyup', function(e) {
                if($('#txtapplicant')[0].value!=""){
                   if($('#txtapplicant')[0].value.length  >=1 ){
                        fngetStudentCode($('#txtapplicant'));
                    }
                }
            });

            $('#txtbatchcode').bind('change', function (e) {
                       if($('#txtbatchcode')[0].value!=""){
                            if($('#txtbatchcode')[0].value.length < 3){
                                fngetdataOnBatchCodeEnter();
                            }
                            else 
                                fngetdataforEntry();
                       }
                
            });

            
           // $('#txtbatchno').focus();
            $("#txtdate").blur(function() {
                if ($("#txtdate")[0].value == "") {
                    jAlert('Please Enter date', 'Enter Date', function(r) {
                        $("#txtdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtdate")[0].value, $("#txtdate"));
                }
            });
            $("#txtfilleddate").blur(function() {
                if ($("#txtfilleddate")[0].value == "") {
                    jAlert('Please Enter date', 'Enter Date', function(r) {
                        $("#txtfilleddate").focus();
                    });
                }
                else {
                    return validateDate($("#txtdate")[0].value, $("#txtdate"));
                }
            });
            $("#txtcertificatedate").blur(function() {
                if ($("#txtcertificatedate")[0].value == "") {
                    jAlert('Please Enter date', 'Enter Date', function(r) {
                        $("#txtcertificatedate").focus();
                    });
                }
                else {
                    return validateDate($("#txtdate")[0].value, $("#txtdate"));
                }
            });

                        
//            $('#txtapplicant').bind('keydown', function(e) {
//                var key = e.which;
//                if (key == 13) {
//                    e.preventDefault();
//                    if ($('input[name=radiobutton]:checked').val() == "2") {
//                        if ($('#txtapplicant')[0].value != "") {
//                            var loc_array = $('#txtapplicant')[0].value.split('|');
//                            if (loc_array.length > 0) 
//                                $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
//                                
//                            fnGetExistingDetails();
//                        }
//                    }
//                    else{
//                        var loc_array = $('#txtapplicant')[0].value.split('|');
//                            if (loc_array.length > 0) 
//                                $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
//                                
//                        OnEnterStudentCode($('#txtapplicant'));
//                    }
//                }
//            });

            $('#txtbatchcode').focus();
        });

        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#txtbatchcode').children('option').remove();
                              $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#txtbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#txtbatchcode').children('option').remove();
                              $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#txtbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#txtbatchcode').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            $("#txtbatchcode").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#txtbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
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
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetStudentCode(control) {
            debugger;
            $.ajax({
                type: "POST",
//                url: "../MasterPage/Default.aspx/GetStudentCode",
//                data: "{isCondition:3}",
                url: "../MasterPage/Default.aspx/GetStudentCodeonEnterstudentcodewithBatchcode",
                data: "{isCondition:3,studentcode:'"+$(control)[0].value+"',batchid:'"+$('#hiddenBatchId')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));

                                $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[1])) + "  " + LTrim(RTrim(loc_array[2])) + "  " + LTrim(RTrim(loc_array[3]));
                                $('#txtgrnumber')[0].innerHTML = LTrim(RTrim(loc_array[4]));
                                $('#txtrollnumber')[0].innerHTML = LTrim(RTrim(loc_array[5]));
                                $('#tdcontact')[0].innerHTML = "(Self) : " + LTrim(RTrim(loc_array[6])) + " (Father) : " + LTrim(RTrim(loc_array[7])) + " (Mother) : " + LTrim(RTrim(loc_array[8]));

                                $('#trgrnumber').show();
                                $('#trrollnumber').show();
                                $('#trcontact').show();
                            }
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        function fngetBatchCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                data: "{BatchCode:'" + $('#txtbatchno option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {

                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                                $('#hiddenBatchId')[0].value = LTrim(RTrim(loc_array[7]));
                                $('#tdstd')[0].innerHTML = LTrim(RTrim(loc_array[2]));
                                $('#tddivision')[0].innerHTML = LTrim(RTrim(loc_array[3]));
                            }
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function OnRadioClick(ratio) {
            debugger;
            $('#table1 input:text,textarea').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });

            $('#btnsubmit').prop('disabled', null);

            $('#txtname')[0].innerHTML = "";
            $('#txtgrnumber')[0].innerHTML = "";
            $('#txtrollnumber')[0].innerHTML = "";
            $('#tdcontact')[0].innerHTML = "";
            $('#txtbatchfor')[0].innerHTML ="";
            $('#tdstd')[0].innerHTML = "";
            $('#tddivision')[0].innerHTML = "";
            $('#trgrnumber').hide();
            $('#trrollnumber').hide();
            $('#trcontact').hide();
            $("#txtdate")[0].value = fngetDate();
            
            $('#table1').hide();
            $('#table2').show();
            $('#autocompleteTable').hide();
            
            if (ratio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);

                $('#btnsubmit')[0].value = "Update";
               
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $("#txtdate")[0].value = fngetDate();

            }
            $('#txtbatchcode').focus();
        }

        function fninsertPrivateDetails() {
            debugger;
            if ($('#txtdate')[0].value == "") {
                jAlert('Please enter date', 'Warning Message', function(r) {
                    $('#txtdate').focus();
                });
                return;
            }

            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Warning Message', function(r) {
                    $('#txtapplicant').focus();
                });
                return;
            }

            var ListDetails = [
            //$('#hiddenBatchId')[0].value,
            $('#txtbatchno')[0].value,  
                $('#txtapplicant')[0].value, //1
                $('#txtname')[0].innerHTML,
                $('#txtgrnumber')[0].innerHTML,
                $('#txtrollnumber')[0].innerHTML,
                $('#tdstd')[0].innerHTML,
                $('#tddivision')[0].innerHTML, //6
                $('#txtfilleddate')[0].value,   //7   date
                $('#txtcertificateno')[0].value,
                $('#txtcertificatedate')[0].value,  //9 Date
                $('#txtremarks1')[0].value,
                $('#txtremarks2')[0].value,
                $('#txtremarks3')[0].value,
                $('input[name=fillednotfilled]:checked').val(),
                $('input[name=givennotgiven]:checked').val(),
                $('input[name=radiobutton]:checked').val()                
                ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Elegibilitycases.aspx/InsertupdateElegibilitystudentDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Elegibility cases student already exists.', 'Information Message', function(r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtapplicant').focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Elegibility cases student details inserted.. Student Code:' + msg.d, 'Information Message', function(r) {
                                               // $('#txtcode')[0].value = msg.d;
                                            });
                                            break;
                                        case "2":
                                            jAlert('Elegibility cases student details updated.', 'Information Message', function(r) {
                                                $('#txtapplicant').focus();
                                            });
                                            break;
                                        default:
                                            jAlert('Elegibility cases student details  not updated.', 'Information Message', function(r) {
                                                $('#txtapplicant').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting elegibility cases student details', 'Error Message', function(r) {
                                    $('#txtapplicant').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting elegibility cases student details', 'Error Message', function(r) {
                                $('#txtapplicant').focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                        });
                        return;
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
        function fnGetExistingDetails() {
            debugger;
            
            //var a = "{BatchID:'" + $('#hiddenbatchcode')[0].value + "',StudentCode:'" + $('#txtapplicant')[0].value + "'}";
            var a = "{BatchID:'" + $('#hiddenBatchId')[0].value + "',StudentCode:'" + $('#txtapplicant')[0].value + "'}";

            $.ajax({
                type: "POST",
                url: "Elegibilitycases.aspx/GetExistingPrivateDetails",
                //data: "{BatchID:'" + $('#hiddenbatchcode')[0].value + "',StudentCode:'" + $('#txtapplicant')[0].value + "'}",
                data: "{BatchID:'" + $('#hiddenBatchId')[0].value + "',StudentCode:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function(r) {
                            $('#txtapplicant').focus();
                        });
                    }
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { $('#txtapplicant').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;

            if (item.Isfilled) {//if its filled
                fnClickFilled($('#chkfilled')[0]);
            }
            else {
                fnClickFilled($('#chknotfilled')[0]);
            }

            if (item.Isgiven) {//if its filled
                fnClickGiven($('#chkgiven')[0]);
            }
            else {
                fnClickGiven($('#chknotgiven')[0]);
            }
            debugger;
            $('#txtdate')[0].value = item.Date;
            $('#txtfilleddate')[0].value=item.FilledDate;
            $('#txtcertificateno')[0].value=item.EnrollNo;
            $('#txtcertificatedate')[0].value=item.GivenDate;
            
            $('#txtremarks1')[0].value=item.Remark1;
            $('#txtremarks2')[0].value=item.Remark2;
            $('#txtremarks3')[0].value=item.Remark3;

            $('#txtbatchno')[0].value = item.BatchFor;
            
            //$('#txtbatchfor')[0].innerHTML = item.BatchFor;
            $('#tdstd')[0].innerHTML = item.ClassGroup;
            $('#tddivision')[0].innerHTML = item.Division;
            
            $('#txtname')[0].innerHTML = item.Name;
            $('#txtgrnumber')[0].innerHTML = item.GRNumber;
            $('#txtrollnumber')[0].innerHTML = item.RollNumber;
            $('#tdcontact')[0].innerHTML = "(Self) : " + item.SelfMobile + " (Father) : " +item.FatherMobile + " (Mother) : " + item.MotherMobile;

            $('#trgrnumber').show();
            $('#trrollnumber').show();
            $('#trcontact').show();            
            
        }
        function fnClickFilled(control) {
            if (control.value == "1") {
                $('#tdfilled').show();
                $('#tddate').show();
                //trenrollmencheckedt
                $('#chkfilled').attr('checked', 'checked');
                $('#chknotfilled').prop('checked', null);
                $('#txtfilleddate')[0].value = "";
                $('#txtfilleddate').focus();
            } else {

                $('#chknotfilled').attr('checked', 'checked');
                $('#chkfilled').prop('checked', null);

                $('#tdfilled').hide();
                $('#tddate').hide();
            }
        }
        function fnClickGiven(control) {
            if (control.value == "1") {
                $('#trenrollment').show();

                $('#chkgiven').attr('checked', 'checked');
                $('#chknotgiven').prop('checked', null);
                $('#txtcertificateno')[0].value = "";
                $('#txtcertificateno').focus();
            } else {

                $('#chknotgiven').attr('checked', 'checked');
                $('#chkgiven').prop('checked', null);

                $('#trenrollment').hide();
            }
        }
        //on batchcode enter
        function fngetdataforEntry() {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            
            var loc_array =$('#txtbatchcode')[0].value.split('|');
            $('#txtbatchcode')[0].value = loc_array[0];
            
                        var url;
            if($('input[name=radiobutton]:checked').val()=="1")
                url= "Elegibilitycases.aspx/GetStudentDetailsBatchwise";
            else
                url= "Elegibilitycases.aspx/GetstudentDetailsDetailsOnUpdation" ; 
                
            $.ajax({
                type: "POST",
                url: url,
                data: "{BatchCode:'" + $('#txtbatchcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable',msg);                            
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchcode').focus();
                                });
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtbatchcode').focus();    
                }
            });
        }   
        
        
        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            
            var loc_array =$('#txtbatchcode')[0].value.split('|');
            $('#txtbatchcode')[0].value = loc_array[0];
            
            var url;
            if($('input[name=radiobutton]:checked').val()=="1")
                url= "Elegibilitycases.aspx/GetstudentDetailsOnEnter";
            else
                url= "Elegibilitycases.aspx/GetstudentDetailsForUpdationOnEnter" ; 
                
            $.ajax({
                type: "POST",
                url: url,
                data: "{BatchCode:'" + $('#txtbatchcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                               
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchcode').focus();
                                });
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtbatchcode').focus();    
                }
            });
        }               
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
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
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                           
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].BatchCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].GRNumber;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;' >";
                            tds += msg.d[z].ClassGroup;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Division;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].SelfMobile;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[z].Board;
                            tds += "</td>";
                            break;

                        case 9:
                            debugger;

                            tds += "<td style='width:5%;'align='center' >";
                            tds += "<a href='#' onclick='OnEditClick(" + msg.d[z].StudentCode + "," + msg.d[z].ID + ")' class='table-edit'></a>Edit"
                            debugger;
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
        //on enter of student code
        function OnEnterStudentCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "Elegibilitycases.aspx/GetstudentDetailsDetailsOnEnter",
                data: "{StudentCode:'" + $(control)[0].value + "',BatchID:'" + $('#hiddenbatchcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#txtname')[0].innerHTML = msg.d[0].Name + "  " + msg.d[0].FatherName + "  " + msg.d[0].SurName;
                                $('#txtgrnumber')[0].innerHTML = msg.d[0].GRNumber;
                                $('#txtrollnumber')[0].innerHTML = msg.d[0].RollNumber;
                                $('#tdcontact')[0].innerHTML = "(Self) : " + msg.d[0].SelfMobile + " (Father) : " + msg.d[0].FatherMobile + " (Mother) : " + msg.d[0].MotherMobile;
                                $('#txtbatchfor')[0].innerHTML = msg.d[0].BatchFor;
                                $('#tdstd')[0].innerHTML = msg.d[0].ClassGroup;
                                $('#tddivision')[0].innerHTML = msg.d[0].Division;

                                $('#trgrnumber').show();
                                $('#trrollnumber').show();
                                $('#trcontact').show();
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $(control).focus();
                                    $('#txtname')[0].innerHTML = "";
                                    $('#txtgrnumber')[0].innerHTML = "";
                                    $('#txtrollnumber')[0].innerHTML = "";
                                    $('#tdcontact')[0].innerHTML = "";
                                    $('#txtbatchfor')[0].innerHTML = "";
                                    $('#tdstd')[0].innerHTML = "";
                                    $('#tddivision')[0].innerHTML = "";
                                    $('#trgrnumber').hide();
                                    $('#trrollnumber').hide();
                                    $('#trcontact').hide();
                                });
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $(control).focus();
                                $('#txtname')[0].innerHTML = "";
                                $('#txtgrnumber')[0].innerHTML = "";
                                $('#txtrollnumber')[0].innerHTML = "";
                                $('#tdcontact')[0].innerHTML = "";
                                $('#txtbatchfor')[0].innerHTML = "";
                                $('#tdstd')[0].innerHTML = "";
                                $('#tddivision')[0].innerHTML = "";
                                $('#trgrnumber').hide();
                                $('#trrollnumber').hide();
                                $('#trcontact').hide();
                            });
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $(control).focus();
                            $('#txtname')[0].innerHTML = "";
                            $('#txtgrnumber')[0].innerHTML = "";
                            $('#txtrollnumber')[0].innerHTML = "";
                            $('#tdcontact')[0].innerHTML = "";
                            $('#txtbatchfor')[0].innerHTML = "";
                            $('#tdstd')[0].innerHTML = "";
                            $('#tddivision')[0].innerHTML = "";
                            $('#trgrnumber').hide();
                            $('#trrollnumber').hide();
                            $('#trcontact').hide();
                        });
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $(control).focus();
                    $('#txtname')[0].innerHTML = "";
                    $('#txtgrnumber')[0].innerHTML = "";
                    $('#txtrollnumber')[0].innerHTML = "";
                    $('#tdcontact')[0].innerHTML = "";
                    $('#txtbatchfor')[0].innerHTML = "";
                    $('#tdstd')[0].innerHTML = "";
                    $('#tddivision')[0].innerHTML = "";
                    $('#trgrnumber').hide();
                    $('#trrollnumber').hide();
                    $('#trcontact').hide();
                }
            });   
        }
        //on click edit button
        function OnEditClick(StudentCode, BatchID) {
            debugger;
            $('#hiddenbatchcode')[0].value = '<%= Session["000"] %>';  
            var yourSessionValue ='<%= Session["000"] %>';

            $.ajax({
                type: "POST",
                url: "Elegibilitycases.aspx/GetBatchCode",
                data: "{BatchID:'" + BatchID + "',BatchID1:'" + yourSessionValue + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#txtbatchno')[0].value=msg.d;
                },
                error:function(msg){
                }
            });
            $('#hiddenBatchId')[0].value=BatchID;        
            $('#txtname')[0].innerHTML = "";
            $('#txtgrnumber')[0].innerHTML = "";
            $('#txtrollnumber')[0].innerHTML = "";
            $('#tdcontact')[0].innerHTML = "";
            $('#txtbatchfor')[0].innerHTML = "";
            $('#tdstd')[0].innerHTML = "";
            $('#tddivision')[0].innerHTML = "";
                                        
            $('#txtbatchno')[0].value=$('#txtbatchcode')[0].value
            $('#txtapplicant')[0].value=StudentCode;
            
            $('#table1').show();
            $('#table2').hide();
            $('#autocompleteTable').hide();
                
            fngetBatchCode($('#txtbatchno'));
            if($('input[name=radiobutton]:checked').val()=="1")
                OnEnterStudentCode($('#txtapplicant'));
            else
                fnGetExistingDetails(); 
        }        
    </script>

    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
      <input type="hidden" id="hiddenbatchcode" enableviewstate="true" />
    <input type="hidden" id="Studentcode" enableviewstate="true" />
<%--    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>ENTRY</a></li>
            <li><a href="#" style="z-index: 8;">ELEGIBILITY STUDENT ENTRY</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>--%>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table class="data-table" width="100%" id="table3">
            <tr>
                <td align="center" class="pageheader" colspan="4" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION<input type="radio" value="2"
                            id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
        </table>
        <table class="data-table" width="100%" id="table1" style="display: none;">
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 10%;">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td style="width: 15%;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Section&nbsp;&nbsp;
                </td>
                <td class="Label">
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" disabled="disabled" />
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Student&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" disabled="disabled"/>
                </td>
                <td id="txtname" class="Label" align="left" colspan="2">
                </td>
            </tr>
            <tr id="trgrnumber" style="display: none;">
                <td class="Label" align="right">
                    GR Number&nbsp;&nbsp;
                </td>
                <td id="txtgrnumber" class="Label">
                </td>
                <td class="Label" align="right">
                    Roll No&nbsp;&nbsp;
                </td>
                <td id="txtrollnumber" class="Label">
                </td>
            </tr>
            <tr id="trrollnumber" style="display: none;">
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td id="tdstd" class="Label" align="left">
                </td>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" id="tddivision">
                </td>
            </tr>
            <tr id="trcontact" style="display: none;">
                <td class="Label" align="right">
                    Contact Number&nbsp;&nbsp;
                </td>
                <td class="Label" id="tdcontact" align="left" colspan="3">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Submission of Eligibility Form&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="checkbox" id="chknotfilled" name="fillednotfilled" value="0" checked="checked"
                        onclick="fnClickFilled(this);" />&nbsp;&nbsp;Not Filled&nbsp;&nbsp;<input type="checkbox"
                            id="chkfilled" name="fillednotfilled" value="1" onclick="fnClickFilled(this);" />&nbsp;&nbsp;Filled
                </td>
                <td class="Label" align="right" style="display: none; width: 20%;" id="tdfilled">
                    Filled Date&nbsp;&nbsp;
                </td>
                <td align="left" style="display: none;" id="tddate">
                    <input id="txtfilleddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Elegibility Certificate&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="checkbox" id="chknotgiven" name="givennotgiven" value="0" checked="checked"
                        onclick="fnClickGiven(this);" />&nbsp;&nbsp;Not Given&nbsp;&nbsp;<input type="checkbox"
                            id="chkgiven" name="givennotgiven" value="1" onclick="fnClickGiven(this);" />&nbsp;&nbsp;Given
                </td>
                <td>
                </td>
                <td>
                </td>
            </tr>
            <tr id="trenrollment" style="display: none;">
                <td class="Label" align="right">
                    Elegibility Certificate Number&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtcertificateno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" align="right">
                    Given Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtcertificatedate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 32%;">
                    Remarks
                </td>
                <td colspan="3" rowspan="2">
                    <table>
                        <tr>
                            <td>
                                <input type="text" id="txtremarks1" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                    class="inputText" style="width: 400px;" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" id="txtremarks2" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                    class="inputText" style="width: 400px;" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" id="txtremarks3" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                    class="inputText" style="width: 400px;" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td align="left" colspan="3">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertPrivateDetails();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='entrymenu.aspx'" />
                </td>
            </tr>
        </table>
        
               <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td  class="Label" align="right">
                    Section &nbsp;&nbsp;
                </td>
                <td  style="
    width: 160px;
">
                  <select id="txtbatchcode" class="text-uppercase form-control input-sm ddlbox" style="width: 141px;">
                        <option>select</option>
                    </select>
            <%--        <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />--%>
                </td>
                <td style="
    color: red;
">Select Section</td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr align="center">
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 7%;">
                    Section 
                </td>
                <td style="width: 15%;">
                    Student Name
                </td>
                <td style="width: 7%;">
                    GR No
                </td>
                <td style="width: 8%;">
                   Roll Number
                </td>
                <td style="width: 5%;">
                    Standard
                </td>
                <td style="width: 5%;">
                    Division
                </td>
                <td style="width: 10%;">
                    Contact
                </td>
                 <td style="width: 15%;">
                    Board
                </td>
                <td style="width: 7%;">
                Edit
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
