<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BonafiedCertificate.aspx.cs" Inherits="Document_BonafiedCertificate" 
     %>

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
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#note').hide();
            $('#Text1').prop('disabled', 'disabled');
            $('#ddlbatch').focus();
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            $('#ddlbatch').val("0");
            $('#txtreason').prop('disabled', 'disabled');
            $('#txtreason').hide();
            $('#lbl_other_text').hide();
            var student = "0";
            student = '<%=Session["student_for_bonafide"]%>';
            
            if (student != "0") {
                $('#txtstudent')[0].value = student;
                fnrecord(student);                
                $('#g44').hide();
                $('#g45').hide();
                fngetStudentmoti1(student);
            }
            else {
                fngetbatchcode("1");
                jAlert('Put Student code in textbox then press down key', 'Information Message', function (r) {
                    $("#txtstudent").focus();
                });
            }
            
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            //            $('#txtstudent').bind('keyup', function (e) {
            //                //debugger;
            //                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
            //                    if ($('#ddlbatch option:selected').val() != "0") {
            //                        if ($('#txtstudent')[0].value.length >= 1) {
            //                            fngetStudentCode($('#txtstudent'));
            //                        }
            //                    }
            //                }
            //            });

            $('#ddlbonafied').bind("change", function () {
                debugger;
                if ($(this).val() == "2") {

                    $('#txtreason').prop('disabled', null);
                    $('#txtreason').show();
                    $('#lbl_other_text').show();
                }
                else {
                    $('#txtreason').prop('disabled', 'disabled');
                    $('#txtreason').hide();
                    $('#lbl_other_text').hide();
                }
            });


            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            //            $('#ddlbonafied').bind("change", function () {
            //                //debugger;
            //                if ($(this).value() == "1") {

            //                    $('#txtreason').hide;
            //                }
            //                else { $('#txtreason').show; }
            //            });


            //            $('#ddlclass').bind("change", function () {
            //                if ($(this).val() != "0") {
            //                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            //                }
            //            });

            //            $('#txtstudent').bind('keydown', function(e) {
            //                var key = e.which;
            //                if (key == 13) {
            //                    e.preventDefault();
            //                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase()!="yyy") {
            //                        fngetStudentCodeOnEnter($('#txtstudent'));
            //                    }   
            //                }
            //            });

            $('#txtstudent').bind('keyup', function (e) {
                //debugger;
                if (($('#txtstudent')[0].value).toLowerCase() != "yyy") {
                    fngetStudentCode($('#txtstudent')[0].value);


                }
            });

            //            $('#txtstudent').bind('keydown', function (e) {
            //                //debugger;
            //                var key = e.which;
            //                if (key == 13) {
            //                    //debugger;
            //                  
            //                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
            //                        fnchkduplicate($('#txtstudent')[0].value);
            //                    }
            //                }
            //            });

        });


        function fnchkduplicate(control) {
            //debugger;
            $.ajax({
                type: "POST",
                url: "BonafiedCertificate.aspx/chkduplicate",
                data: "{isCondition:24,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    //debugger;
                    if (msg.d[0] == "1") {
                        jAlert('Bonafied Alredy Genreted For Student:-' +control, 'Information Message', function (r) {
                            $('#txtstudentCode').focus();
//                            $('#btnsubmit').prop('disabled', 'disabled');
                        });
                        //location.reload();
                    }
                    else {

                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
              
            });


        }
        function fngetStudentmoti1(moticode1) {
            debugger;
            $.ajax({
                type: "POST",
                url: "BonafiedCertificate.aspx/Getstudentmoti",
                data: "{moticode:'" + moticode1 + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    var name = msg.d[0].Name;
                    $('#txtname').html(name);
                    $('#ddlbatch').children('option').remove();
                    $('#ddlbatch').append("<option>" + (msg.d[0].BatchCode) + "</option>");
                    $('#ddlclass').children('option').remove();
                    $('#ddlclass').append("<option>" + (msg.d[0].Caste) + "</option>");
                    $('#ddldivision').children('option').remove();
                    $('#ddldivision').append("<option>" + (msg.d[0].Division) + "</option>");
                },              
            });
        }
        function fnrecord(control) {
            deleteRow('autocompleteTable');
            //debugger;
            $.ajax({
                type: "POST",
                url: "BonafiedCertificate.aspx/fnrecord",
                data: "{isCondition:24,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#autocompleteTable').show();
                    deleteRow('autocompleteTable');
                    addTableRow('#autocompleteTable', msg);
//                    if (msg != null) {
//                    if (msg.d != null) {
//                 if (msg.d.length > 0) {
//                 $('#autocompleteTable').show();
//                 addTableRow('#autocompleteTable', msg);
//                       
//                 }
//                }
//                    }
//                     else {

//                    }

                           
                
                        
                   
                    
                   
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }

            });


        }

         function fngetStudentCodeOnEnter(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'"+$(control)[0].value+"',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                   if(msg!=null)
                        if(msg.d!="" && msg.d!=null){
                            if(msg.d.length>0){
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML=msg.d[0].Name+' '+msg.d[0].FatherName+' '+msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;                            
                                $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                $('#txtbatchfor')[0].innerHTML =msg.d[0].BatchFor;
                                //fnGetClass(msg.d[0].Class);
//                                $('#txtdivision')[0].value=msg.d[0].Division;
                                
                            }
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }

        function fngetStudentCode(control) {
            //debugger;
            $.ajax({
                type: "POST",
                //                url: "../MasterPage/Default.aspx/GetStudentCode",
                //                data: "{isCondition:1}",
                url: "../Home/Announcement.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:24,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    //debugger;
                    $($('#txtstudent')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            //debugger;
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtstudent')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append("<option>" + (LTrim(RTrim(loc_array[7]))).toUpperCase() + "</option>");

                            $('#ddlclass').children('option').remove();
                            $("#ddlclass").append("<option>" + (LTrim(RTrim(loc_array[6]))).toUpperCase() + "</option>");

                            $('#ddldivision').children('option').remove();
                            $("#ddldivision").append("<option>" + (LTrim(RTrim(loc_array[8]))).toUpperCase() + "</option>");

                            if ($('input[name=radiobutton]:checked').val()=="1")
                            {
                                fnchkduplicate($('#txtstudent')[0].value);

                            }
                            fnrecord($('#txtstudent')[0].value);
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
         
         
         
         
         
         
                   
                
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                data: "{BatchCode:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                                $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
                               // fnGetClass(0);
                               $('#ddlclass').focus();
                             }
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                        //$('#trstd').hide();
                    });
                    return;
                }
            });
        }





        //code by madhuri
        function fnegnrateLC99() {
            debugger;
            if ($('input[name=radiobutton]:checked').val() == "1") {
                debugger;
                fnGreesheet();
            }
            fnGetLeavingRequests();
        }
        function fnGreesheet() {
            debugger;
            if ($('#ddlbonafied option:selected').val() == "0") {
                jAlert('Please select Bonafide Type', 'Information Message', function (r) {
                    $('#ddlbonafied').focus();
                });
                return;
            }
            $('#wait').show();


            $.ajax({
                type: "POST",
                url: "BonafiedCertificate.aspx/CreateBonafiedRequestForm1",
                data: "{studentcode:'" + $('#txtstudent')[0].value + "',Type:'" + $('#ddlbonafied option:selected').val() + "',BonName:'" + $('#ddlbonafied option:selected').text() + "',BonReason:'" + $('#txtreason')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                $('#btnsubmit').attr('disabled', 'disabled');
                                var madhuri = msg.d;
                                $('#txtbn')[0].value = madhuri;
                                //addTableRow('#autocompleteTable', msg);
                                //enable download button    
                                $('#wait').hide();
                                //                                 jAlert('Bonafied is:"' + madhuri + '"', 'Information Message', function (r) {
                                //                                 });                               
                               // var student_code = $('#txtstudent')[0].value
                                fnchkduplicate($('#txtstudent')[0].value);
                                fnrecord($('#txtstudent')[0].value);
                            }
                            else {
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');

                                }); return;
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');

                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#wait').hide();
                        }); return;
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');

                    });
                    return;
                }
            });
        }


        function fnGetLeavingRequests() {            
            debugger;
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Information Message', function (r) {

                    $('#ddlbatch').focus();
                    //$('#btnsubmit').prop('disabled', null);
                });
                return;
            }

            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select class', 'Information Message', function (r) {

                    $('#ddlclass').focus();
                    //$('#btnsubmit').prop('disabled', null);
                });
                return;
            }
            if ($('#ddlbonafied option:selected').val() == "0") {
                jAlert('Please select Bonafide Type', 'Information Message', function (r) {
                    $('#ddlbonafied').focus();                   
                });
                return;
            }
            $('#wait').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "BonafiedCertificate.aspx/GetstudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "',Isupdate:'" + $('input[name=radiobutton]:checked').val() + "',year:'" + $('#ddlyear option:selected').val() + "',BonafideType:'" + $('#ddlbonafied option:selected').val() + "',reason:'" + $('#txtreason')[0].value + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if (msg.d[0].AC == "-2") {
                                    jAlert(msg.d[0].Amount + ' Fess is pending', 'Information Message', function (r) {
                                        $('#wait').hide();
                                    });
                                    return;
                                }

                                else {
                                    $('#autocompleteTable').show();
                                   /// addTableRow('#autocompleteTable', msg);
                                    //enable download button
                                    $('#btndownload').prop('disabled', null);
                                    $('#wait').hide();
                                }

                            }

                            else {
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    jAlert('Student Code  Already Exists  .', 'Information Message', function (r) {
                                        $('#btndownload').prop('disabled', null);
                                        $('#wait').hide();
                                    }); return;
                                }
                                else {
                                    $('#wait').hide();
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        //disabled download button
                                        $('#btndownload').attr('disabled', 'disabled');

                                    }); return;
                                }
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');

                            }); return;
                        }
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');

                        }); return;
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error occured while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');

                    });
                    return;
                }
            });
        }










        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
            var count = table.rows.length;
            jQtable.each(function() {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                 
                    for (var i = 0; i < n+1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:2%;'align='lef'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:

                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                               
                            case 2:

                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Stdand;
                                tds += "</td>";
                                break;


                               
                            case 3:

                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;

                               
                            case 4:

                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                           
                            case 5:

                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AccountType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='Center' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 7:

                                tds += "<td style='width:20%;'align='left' >";
                                //tds += msg.d[z].StudentCode;
                                tds += "<input value='" + msg.d[z].Address + "' id='text_" + msg.d[z].GRNumber + "'class='form-control input-sm ui-autocomplete-input'  disabled='disabled' style='width:500px' autocomplete='off' role='textbox' aria-autocomplete='list' aria-haspopup='true'>";
                                tds += "</td>";
                                break;
                              
                            case 8:
                                tds += "<td style='width:5%;'align='Center' >";
                                tds += "<a href='#' onclick='fndownload(" + msg.d[z].StudentCode + "," + msg.d[z].GRNumber + ");' class='table-edits' title='Download File'></a>"
                                tds += "</td>";
                                break;
                            case 9:

                                tds += "<td style='width:5%;'align='Center' >";
                                if (msg.d[z].num == "1")
                                {
                                    tds += "<a disabled='disabled' href='#' onclick='fnedit(" + msg.d[z].GRNumber + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                }
                                else
                                {
                                  tds += "<a href='#' onclick='fnedit(" + msg.d[z].GRNumber + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"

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
            });
        }
        $('#autocompleteTable input:text').each(function (index) {
            debugger;
            var textbox = $(this)[0];
            fnkeydown(textbox);
        });
        }
        function fnkeydown(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;
                var id = e.id;

                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "") {
                        debugger;
                        var id = control.id;
                        ///fninsertmarks(control.id, control.value, control);
                        fnreasonupdate(splitValue[1], control.value);
                    }
                }
            });
        }
        function fnreasonupdate(BonNo, reason) {

            var ListDetails = [

                             BonNo,
                             reason

                           ];

            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BonafiedCertificate.aspx/UpdateBonReason",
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
                                    //                                    jAlert('GR Number Inserted.', 'Information Message', function(r) {
                                    //                                        $(control).focus();
                                    //                                    });
                                }
                                if (msg.d == "101") {
                                    jAlert('Student code does not exist.', 'Information Message', function (r) {
                                    });
                                }
                                if (msg.d == "10") {
                                    jAlert('Reason Already Existed.', 'Information Message', function (r) {
                                    });
                                }
                                if (msg.d == "102") {
                                    jAlert('Student code does not exist, GR Number Already Existed.', 'Information Message', function (r) {
                                        $(control)[0].value = ""; control.focus();
                                    });
                                }
                                if (msg.d == "103") {
                                    jAlert('Reason Updated.', 'Information Message', function (r) {
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            $('#' + control.id).focusNextInputField();
                                            $(control).css("background-color", "#ffffcc");
                                            break;
                                        case "2":
                                            $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();  
                                            $(control).css("background-color", "#ffffcc");
                                            break;
                                        default:
                                            jAlert('Reason not updated.', 'Information Message', function (r) {
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while updated gr number', 'Error Message', function (r) {
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while  updated gr number', 'Error Message', function (r) {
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
     
        function ClearForm() 
        {          
            deleteRow('autocompleteTable');          
            $('#txtstudent')[0].value = "YYY";
            fngetbatchcode("1");
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");   
             $('#ddlbatch').val("0");
            $('#ddldivision').get(0).options.length=0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#ddlbatch').focus();
        }
        function fndownload(studentcode,bonno) {
            debugger
            $('#wait').show();
        var pqr = $('#ddlbonafied option:selected').val();
           $.ajax
           ({
                type: "POST",
                url: "BonafiedCertificate.aspx/CreateBonafiedCertificateForm",
                data: "{studentcode:'" + studentcode + "',type:'" + pqr + "',other:'" + $('#txtreason')[0].value + "',Isupdate:'" + $('input[name=radiobutton]:checked').val() + "',bonno:'" + bonno + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $('#wait').hide();
                    if(msg!=null)
                    {
                        if(msg.d!="")
                        {
                            if(msg.d=="Success")
                            {
                                jAlert('  File Created.', 'Information Message', function(r) {
                                    //                                    window.open("BonafideCertificateCrystalReport.aspx");
                                    window.open('../reports/ReportViewer.aspx?FileName=BonafideCertificate.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                                });
                            }
                            else
                            {
                                jAlert('Error while creating file.', 'Information Message', function(r) 
                                {
                                });
                            }    
                        }
                        else
                        {
                             jAlert('Error Occured', 'Information Message', function(r) {
                             });
                        }   
                    }
                    else{
                         jAlert('Error Occured', 'Information Message', function(r) {
                         });
                    }    
                },
                error: function() {
                }
            });
        }

        function fnedit(stud_code) {
            debugger;
            var id = '#' + 'text_' + stud_code;
            var d = id;
           // $(id).attr('disabled', 'false');
            $(id).removeAttr("disabled");
            $('#note').show();
            $(id).focus();
        }
        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0;//encodeURI(FileId);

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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=BonafideCertificate.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

      
        function OnChangecheckbox(checkbox)
        {
            if(checkbox.value == "3") 
            {
                $('#rbtprimary').attr('checked', 'checked');
                $('#rbtsecondary').prop('checked', null);
                fngetBatchCode($('#ddlbatch'),"3,4,5,6");
            }
            else
            {
                $('#rbtsecondary').attr('checked', 'checked');
                $('#rbtprimary').prop('checked', null);
                fngetBatchCode($('#ddlbatch'),"7,8,9,10,11,12");
            }
            $('#ddlclass').focus();
        }
        
       
        function OnRadioClick(radio)
        {
            var textbox = $(this)[0];
            if (textbox.alt == "")
                textbox.value = "";
            else
                textbox.value = "000";
                
            var Access = '<%= Session["Access"] %>';
            if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                $('#btnsubmit').prop('disabled',null);                    
            $('#ddlclass').val("0");    
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");   
            $('#ddldivision').val("0");    
            $('#ddldivision').get(0).options.length=0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");     
            if (radio.value == "2") 
            {
                $('#ddlbatch').focus();
                $('#rbtexisting').attr('checked','checked');
                $('#rbtnew').prop('checked',null); 
                
            }
            else 
            {
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#ddlclass').get(0).options.length=0
                $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            }
             $('#btnsubmit').prop('disabled',null);
        }       
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
           Documents >> Bonafide Certificate </span>
        <div class="header" style="padding-left: 36%;">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" style="display: none;">
                    <a href="BonafiedRequestForm.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('BonafiedRequestForm.aspx','_self');" />&nbsp;&nbsp;Bonafide Request Form
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="BonafiedCertificate.aspx">
                        <input type="radio" checked="checked" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('BonafiedCertificate.aspx','_self');" />&nbsp;&nbsp;Bonafide Certificate
                        &nbsp;&nbsp;</a>
                </td>
                <td id="g45" <%--style="display: none;"--%>>
                    <a href="BonafiedReport.aspx">
                        <input type="radio" value="13" id="Radio3" class="inputRadio"
                            name="menu" onclick="window.open('BonafiedReport.aspx','_self');" />&nbsp;&nbsp;Bonafide Report
                        &nbsp;&nbsp;</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color:#D6E5F5;padding-left: 34%; display:none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;NEW CERTIFICATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;DUPLICATE
        CERTIFICATE
    </div>
    
    <div class="form">
        <table class="data-table" width="90%" id="table1">

            <tr>
                <td class="Label" align="right" style="width: 466px">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="3">
                </td>
            </tr>
           <%-- <tr>
                <td align="justify" colspan="4" valign="middle" style="padding-left: 300px;">
                    <input name="degreejunior" type="checkbox" id="rbtprimary" checked="checked" value="3"
                        onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;PRIMARY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                            type="checkbox" name="degreejunior" id="rbtsecondary" value="4" onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;SECONDARY
                </td>
            </tr>--%>

             <tr>
                <td class="Label" align="right" style="width: 466px">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width:140px"/>
                </td>
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>


            <tr>
                <td class="Label" align="right" style="width: 466px">
                    Section &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm" disabled="disabled">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 466px">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 140px; " class="form-control input-sm" disabled="disabled">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td class="Label" align="right" style="width: 466px" >
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm" disabled="disabled">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
           
              <tr>
            <td class="Label" align="right" style="width: 466px" >
                    Bonafide Type&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlbonafied" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                        <option value="1">leaving certificate</option>
                        <option value="2">Other</option>
                        <%--   <option value="3">Aadhar Card</option>--%>
                        <%--<option value="4"></option>
                        <option value="5"></option>--%>

                    </select>
                </td>
                 <td class="Label" id="lbl_other_text" align="right" style="width: 203px" >
                 Other Bonafide Type&nbsp;&nbsp;
                </td>
                  <td class="Label" style="width: 25%;">
                    <input id="txtreason" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        placeholder="Type For Other" style="width:140px"/>
                     <input type="hidden" id="txtbn" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        placeholder="Type For Other" style="width:140px"/>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr style="width:100%">
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnegnrateLC99();" />
                    <%-- <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />--%>
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fndownload();" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr id="note">
                <td class="Label" colspan="4" style="text-align:right;">
               <h6 style="color:red;">*PRESS ENTER KEY AFTER REASON PLACE IN TEXT BOX
               </h6> 
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: auto; text-align:center;">
            <tr>
                <td class="Label" align="left"  style="width: 5px;color:#2A11CB ;font-weight: bold ;">
                    Sr No
                </td>
                <td class="Label" align="left" style="width: 10px;color:#2A11CB ;font-weight: bold ;">
                      Student Code
                </td>
                <td class="Label" align="left" style="width: 10px;color:#2A11CB ;font-weight: bold ;">
                    Standard/Div
                </td>
                <td class="Label" align="left" style="width: 5px;color:#2A11CB ;font-weight: bold ">
                   Roll No 
                </td>
                <td class="Label" align="left" style="width: 20px;color:#2A11CB ;font-weight: bold ">
                   Student Name  
                </td>
                <td class="Label" align="left" style="width: 20px;color:#2A11CB ;font-weight: bold ">
                   Bonafide Type   
                </td>
                <td class="Label" align="left" style="width: 20px;color:#2A11CB ;font-weight: bold ">
                   Bonafide Number
                </td>
                  <td class="Label" style="width: 20px;color:#2A11CB ;font-weight: bold ">
                  Reason 
                </td>
                <td class="Label" style="width: 10px;color:#2A11CB ;font-weight: bold ">
                    Download
                </td>
                <td class="Label" style="width: 10px;color:#2A11CB ;font-weight: bold ">
                    EDIT
                </td>
               <%-- <td class="Label" style="text-align:center;color:#2A11CB ;>
                update
                </td>--%>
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
