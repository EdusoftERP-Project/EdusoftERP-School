<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="FirstAid.aspx.cs" Inherits="FirstAid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.4.0/css/font-awesome.min.css">
   
    <script type="text/javascript">
        var from = "#txtAId";
      
        $(document).ready(function () {
            debugger;
           
         
          //  fnImagesave();

          
            const queryString = window.location.search;
            debugger;
            if (queryString != '') {
                var cleanString = queryString.substring(1);
                debugger;

                getdata(cleanString);
                $('#txtapplicant').prop('disabled', 'disabled');
            }
            else {
                Getstaff();
                GetInjured();
                GetClassroom();
                Getparent();
            }
  
          
            $('#txtCurrentTime').mask("99:99 am", { placeholder: "__:__ am" });
            $('#txtAidTimee').mask("99:99 am", { placeholder: "__:__ am" });
            $('#txtAidparent').mask("99:99 am", { placeholder: "__:__ am" });
            $('#txtreportedme').mask("99:99 am", { placeholder: "__:__ am" });
            $('#txtreportedime').mask("99:99 am", { placeholder: "__:__ am" });
            $('#txtreportedTimem').mask("99:99 am", { placeholder: "__:__ am" });


            $('.Datim').datepicker({
                dateFormat: 'dd/mm/yy',
                defaultDate: "getDate"
            });
            $('.Datim').keypress(function () {
                debugger;
                if ($(this).val().length == 2) {
                    $(this).val($(this).val() + "/");
                } else if ($(this).val().length == 5) {
                    $(this).val($(this).val() + "/");
                }
                else if ($(this).val().length === 10) { return false; }
            });

           


            $('#txtapplicant').bind('keyup', function (e) {
                debugger;
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length >= 1) {
                        fngetStudentCode($('#txtapplicant'));
                    }
                }
            });
            $('#txtapplicant').bind('keypress', function (e) {
                debugger;
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length >= 1) {
                       fngetStudentCode($('#txtapplicant'));
                    }
                }
            });
     
                //$('#txtapplicant').on('input', function () {
                //    const value = $(this).val();
                //    if (value.length >= 1) {
                //        fngetStudentCode($(this));
                //    }
                //});
            

            $(function () {
                debugger;
                

                function ConfirmationBox(id) {
                    var result = confirm('Are You Sure To Delete (' + id + ') Details');
                    if (result) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }




                //                window.onload = function () {
                //                    debugger;
                // $('#itfee').hide();
                //  $('#itfee1').hide();
                $('#trcon').hide();
                $("#Textarea1").hide();
                $("#change1").hide();
                $("#card").hide();
                $("#txtd1").hide();

                $('#card1').hide();
                $("#txtdd1").hide();
                $("#txtdd2").hide();
                $('#chkdiscount').attr('disabled', 'disabled');
                $('#radio1').attr('checked', 'checked');
                $('#radio2').prop('checked', null);
                $('#radio3').prop('checked', null);
                $('#rbtdd').prop('checked', null);
                //window.oncontextmenu = function () {
                //    return false;
                //}

                // var session_value = '<%=Session["UserName"]%>';


                //  }

                var User = '<%=Session["UserName"]%>';
                if (User.toLowerCase().trim() !== "admin" && User.toUpperCase().trim() !== "SUPERADMIN" && User.toLowerCase().trim() !== "superadmin") {
                    debugger;
                    $('#rbtexisting').attr('disabled', 'disabled');
                }

                //   if (User !== "Shiwani" && User !== "Irisschool") {
                debugger;
                //                $('#itfee').hide();
                //                $('#itfee1').hide();
                //                } else {
                //                    $('#itfee').show();
                //                    $('#itfee1').show();
                //                }

                if (User.toLowerCase() == "admin" || User.toLowerCase() == "principal" || User.toLowerCase() == "superadmin") {
                    debugger;
                    //  $('#Checkbox2').attr('disabled', 'disabled');
                    //                    $("#txttrustdiscount").removeAttr("disabled");
                    //code by madhuri
                    $('#chkcon').on('change', function () {
                        debugger;
                        if (this.checked) {
                            $('#trcon').show();
                            $("#txttrustdiscount").removeAttr("disabled");
                        }
                        else {
                            $('#trcon').hide();
                            $("#txttrustdiscount").attr("disabled", "disabled");
                        }
                    });

                    //code by madhuri
                  

                } else {
                    //  $("#Checkbox2").removeAttr("disabled");
                    //                    $("#txttrustdiscount").attr("disabled", "disabled");
                    $("#txttrustdiscount").attr("disabled", "disabled");

                }
                //                 $('#tdRTE').hide();

                //                   $("#Checkbox3").click(function () {
                //                    if ($(this).is(":checked")) {
                //                         $('#tdRTE').show();
                //                    } else {
                //                         $('#tdRTE').hide();
                //                    }
                //                });
                //            });




                $('#tdRTE').hide();
                $("#Checkbox3").click(function () {
                    if ($('#Checkbox3').is(":checked")) {
                        //  alert("Hello! I am an alert box!!");
                        $('#tdRTE').show();
                    } else {
                        $('#tdRTE').hide();
                    }
                });




                $("#Checkbox2").click(function () {
                    if ($(this).is(":checked")) {
                        $("#Checkbox4").prop('checked', false);
                        $("#txtfeepaid").val('0.00');
                        //                        $("#txttrustdiscount").removeAttr("disabled");
                        $("#txttrustdiscount").removeAttr("disabled");
                        $("#Textarea1").show();
                        $("#txttrustdiscount").focus();
                    } else {
                        $("#txttrustdiscount").attr("disabled", "disabled");
                        $("#Textarea1").hide();
                    }
                });
            });

            $("#rbtnew").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change").show();
                    $("#change1").hide();

                }

            });

            $('#rtedicount').click(function () {
                ($(this).is(":checked"))
                {
                    $("#chkdiscount").prop('disabled', false);
                }
            });

            $("#rbtexisting").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change1").show();
                    $("#change").hide();
                    $("#txtapplicant").prop('disabled', true);
                    $("#txtsurname").prop('disabled', true);
                    $("#txtname").prop('disabled', true);
                    $("#txtfathername").prop('disabled', true);

                }

            });


            $('#txtbank').hide();
            $('#txtrefund').hide();

            //$('#sdf').hide();
            $('#Charitable').hide();
            $('#Security').hide();
            $('#Deposit').hide();
            // $('#deve').hide();
            $('#Fees').hide();
            $('#txtdd').hide();
            $('#txtformnumber').focus();
            $('#txtAId').mask("99/99/9999", { placeholder: "dd/MM/yyyy" });
    
            fngetbatchcode($('input[name=Chknewupdate]:checked').val());

            $('#Checkboxcomp').on('change', function () {
                if (this.checked) {
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "1") {
                        if ($('#Checkboxcomp').prop("checked") == true && $('#Checkboxcomp').prop("checked") == true)
                            $('#txtitfee')[0].value = parseFloat($('#hiddenitlabfee')[0].value) + parseFloat($('#hiddenIDcard')[0].value);
                        else
                            $('#txtitfee')[0].value = $('#hiddenitlabfee')[0].value;
                    }
                    if ($('input[name=name="Chknewupdate"]:checked').val() == "2") {

                    }


                }
                else {

                }
            });

  
          /*  fnImagesave();*/
            
            //$("#txtAId").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#tdremarks').empty();
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "");
           /* fnGetUniformType();*/
            //fnAccessApply(Controlarr);
            //$('#txtdate')[0].value = fngetDate();
            //$('#txtapplicant').bind('keyup', function (e) {
            //    if ($('#txtapplicant')[0].value != "") {
            //        if ($('#txtapplicant')[0].value.length >= 1) {
            //            fngetStudentCode($('#txtapplicant'));
            //        }
            //    }
            //});
            $('#txtreceiptno').bind('keyup', function (e) {
                if ($('#txtreceiptno')[0].value != "") {
                    if ($('#txtreceiptno')[0].value.length > 0) {
                        fngetReceiptNo($('#txtreceiptno'));
                    }
                }
            });
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $("#txtchequedate").blur(function () {
                return validateDate($("#txtchequedate")[0].value, "#txtchequedate");
            });
            $("#txtduedate").blur(function () {
                return validateDate($("#txtduedate")[0].value, "#txtduedate");
            });

            $('#ddlbatch').blur(function () {
                onblurCalculation(0);
                $('#ddlclass').focus();
            });
            $('#txtapplicant').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please enter applicant', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else {
                        //fnGetStudentRef();

                    }
                }
            });
            $('#ddlclass').blur(function () {
                $('#ddldivision').focus();
            });
            //$('#ddlclass').bind("change", function () {                
            //    if ($(this).val() != "0") {
            //        fnGetAdmissionOpenCheck();
            //        fnGetBookType();
            //        fnGetDivision();                    
            //        $('#ddldivision').focus();                    
            //    }                
            //});
            $('#txtchequeno').blur(function () {
                if ($('#txtchequeno')[0].value != "6" && $('#txtchequeno')[0].value != "" && $('#txtchequeno')[0].value != "0") {
                    //  checkLength($('#txtchequeno'));
                }
            });

            $('#txtchequeno').blur(function () {
                if ($('#txtchequeno')[0].value != "" && $('#txtchequeno')[0].value != "0" && $('#txtchequeno')[0].value.length >= "4") {
                    $('#txtbankname').focus();
                }
            });
            $('#txtbankname').blur(function () {
                if ($('#txtbankname')[0].value == "" && $('#txtchequeno')[0].value != "" && $('#txtchequeno')[0].value != "0") {
                    jAlert('Please enter bank name', 'Information Message', function (r) {
                        $('#txtbankname').focus();
                    });
                }
            });
            $('#txtmothername').blur(function () {
                if ($('#txtmothername')[0].value == "") {
                    jAlert('Please enter mother name', 'Information Message', function (r) {
                        $('#txtmothername').focus();
                    });
                }
            });
            $('#txtbranch').blur(function () {
                if ($('#txtbankname')[0].value != "" && $('#txtchequeno')[0].value != "" && $('#txtchequeno')[0].value != "0") {
                    if ($('#txtbranch')[0].value == "") {
                        jAlert('Please enter branch', 'Information Message', function (r) {
                            $('#txtbranch').focus();
                        });
                    }
                }
            });

            $('#ddldivision').bind("change", function () {
                debugger;
                if ($(this).val() != "0") {
                    fngebatch($('#ddlbatch option:selected')[0].text, $('#ddlclass option:selected')[0].text, $('#ddldivision option:selected')[0].text);


                }
            });
            //if (item.Imagepath != null && item.Imagepath != "null" && item.Imagepath != "NULL" && item.Imagepath != "")
            //    $('#img1')[0].src = item.Imagepath;
            //$('#HiddenPhoto')[0].value = item.Imagepath;

            $('#txtreceiptno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtreceiptno')[0].value == "") {
                        jAlert('Please enter receipt no', 'Information Message', function (r) {
                            $('#txtreceiptno').focus();
                        });
                        return;
                    }
                    else {
                        fnGetExistingReceiptDetails();

                    }
                }
            });
            $('#txtbookset').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbookset')[0].value != "")
                        $('#txtfeepaid').focus();
                }
            });
            $('#txtbookset').blur(function () {
                if ($('#txtbookset')[0].value != "")
                    $('#txtfeepaid').focus();
            });

            $('#ddldivision').blur(function () {
                if ($('#ddldivision')[0].value != "")
                    if ($('#ddlbatch option:selected').val() != "0")
                        if ($('#ddlclass option:selected').val() != "0")
                            GetRollNumber($('#txtnetpayable')[0]);
                if ($('#txtapplicant')[0].value == 'new' || $('#txtapplicant')[0].value == 'NEW') {
                    // GetFormNumber();
                }
                else {
                    //GetFormNumber();
                }
            });
            $('#txtapplicant').focus();
            $("#txtapplicant").live("keydown", function (e) {
                if (e.which == 9)
                    $('#txtapplicant').prop('disabled', true);
            });

            $('#txtapplicant').live("keydown", function (e) {
                if (e.keyCode == 13) {
                    debugger;
                    var keyCode = e.which;
                    //alert("Enter pressed");
                    if ($('#txtapplicant')[0].value == "new") {
                        $('#txtapplicant').prop('disabled', true);
                    }
                    else {
                        //jAlert('Please enter proper code');
                        //$('#txtapplicant').focus();


                    }
                    fngetStudentCode1($('#txtapplicant'));
                    // return false; // prevent the button click from happening
                }
            });
            $('#txtsurname').click(function (e) {

                $('#txtapplicant').prop('disabled', true);
            });
            $('#txtname').click(function (e) {

                $('#txtapplicant').prop('disabled', true);
            });
            $('#txtfathername').click(function (e) {

                $('#txtapplicant').prop('disabled', true);
            });
            $('#txtmothername').click(function (e) {

                $('#txtapplicant').prop('disabled', true);
            });


            //            if(<%= Session["UserName"] %> == "admin")
            //            {
            //            $("#txtdate").attr('disabled',true);
            //            }
        });
        var discountamount = 0;
        function OnblurApplicant(fld) {
            //            fld.className = 'normalfld';
            if (LTrim(RTrim(('#txtapplicant')[0].value)) != "")
                fnenternewkeyword()
            else
                $('#txtapplicant').focus();
        }


        function fnenternewkeyword() {
            if ($('#txtapplicant')[0].value.length < 5) {
                if ($('input[name="Chknewupdate"]:checked').val() == "1")
                    getdata();
            }
        }


      
        function Getstaff(value,no) {

            debugger;
            
            $.ajax({
                type: "post",
                url: "FirstAid.aspx/Getstaff",
                data: "{value:'" + value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (no == '1') {
                        $('#ddlaccompanied').empty();
                        $('#ddlaccompanied').append(msg.d);
                    }
                    else if (no == '2') {
                        $('#ddlparent').empty();
                        $('#ddlparent').append(msg.d);
                    }
                    else {
                        $('#ddlaccompanied').empty();
                        $('#ddlparent').empty();
                        $('#ddlaccompanied').append(msg.d);

                        $('#ddlparent').append(msg.d);
                    }
                   
                }

            });

        }
        //function fnImagesave() {
        //    debugger;
        //    var button = $('#img1'), interval;
        //    $.ajax_upload(button,
        //        {
        //            action: 'FileHandler.ashx',
        //            name: 'myfile',
        //            onSubmit: function (file, ext) {
        //            },
        //            onComplete: function (file, response) {
        //                debugger;
        //                button.removeClass('hover');
        //                window.clearInterval(interval);
        //                $('#img1').show();
        //                $('#img1')[0].src = "../Images/" + file;
        //                $('#HiddenPhoto')[0].value = "../Images/" + file;
        //            }
        //        });
        //}

        function getdata(id) {
            debugger;
            $.ajax
                ({
                    type: "POST",
                    url: "FirstAid.aspx/GetStudentdata",
                    data: "{id:'" + id + "'}",

                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        debugger;
                      
                        if (response.d && response.d.length > 0) {
                            var data = response.d[0];
                            debugger;
                            $('#txtapplicant').val(data.StudentCode);
                            $('#txtapplican1')[0].value = data.Occupation;
                            $('#txtclass')[0].value = data.ClassFor;
                            $('#txtfathername')[0].value = data.FatherName;
                            $('#txtadmission')[0].value = data.FormNumber;
                            $('#txtmobileno')[0].value = data.ContactNo;
                            $('#txtDOB')[0].value = data.BirthDate;
                            $('#txtAId')[0].value = data.FirstUnitMin;
                            $('#txtplace')[0].value = data.option_A;
                            $('#txtCurrentTime')[0].value = data.Pincode;
                            $('#txtother')[0].value = data.Other_G_Name;
                            $('#ddlclass')[0].value = data.Blood_Gr;
                            $('#txtfirst')[0].value = data.option_B;
                            $('#txtAidTimee')[0].value = data.option_c;
                            $('#txtAidparent')[0].value = data.ServiceTax;
                            $('#txtinfo')[0].value = data.HandicapId;
                            $('#txtiinfo')[0].value = data.Medium;
                            $('#txtQuantity')[0].value = data.Quantity;
                            $('#txtinfoo')[0].value = data.option_D;
                            $('#txtinform')[0].value = data.Mother_Email_Address;
                            $('#txtinformat')[0].value = data.DanceType;
                            $('#txtreportedme')[0].value = data.RailLocal;
                            $('#txtreportedime')[0].value = data.RailNative;
                            $('#txtreportedTimem')[0].value = data.Access;
                            $('#txtinformai')[0].value = data.AdditionalFeeTypeStr;
                            $('#txtinforma')[0].value = data.FatherOccupation;
                            data.InternalMax = data.InternalMax.replace("'", "xx");
                            GetInjured(data.InternalMax);
                            data.ClassGroup = data.ClassGroup.replace("'", "xx");
                            GetClassroom(data.ClassGroup);
                            data.ORAL = data.ORAL.replace("'", "xx");
                            Getparent(data.ORAL);
                            data.PRACT = data.PRACT.replace("'", "xx");
                            Getstaff(data.PRACT, 1);
                            data.ParentName = data.ParentName.replace("'", "xx");
                            Getstaff(data.ParentName, 2);
                        }
                    },

                    error: function (xhr, status, error) {
                        console.error("Error fetching student data:", status, error);
                        $('#errorMessage').text("An error occurred while fetching student data. Please try again later.");
        }
                });
        }



      



        function fngetStudentCode1(control) {
            debugger;
            const studentId = $(control)[0].value;
            const value = studentId.split('|');
            $(control).val(value[0]);
            if (!studentId) {
                alert("Please enter a valid student ID.");
                return;
            }

            $.ajax({
                type: "POST",
                url: "FirstAid.aspx/GetStudentCode_Newwithstudencode1",
                data: JSON.stringify({
                    isCondition: 0,
                    surname: $(control).val()
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d && msg.d.length > 0) {
                        debugger;
                        const loc_array = msg.d[0].split('|');
                        $('#txtapplicant').val(loc_array[0].trim());
                        $('#txtapplican1').val(loc_array[1].trim());
                        $('#txtfathername').val(loc_array[2].trim());
                        $('#txtadmission').val(loc_array[3].trim());
                        $('#txtmobileno').val(loc_array[4].trim());
                        $('#txtclass').val(loc_array[5].trim());
                        $('#txtDOB').val(loc_array[6].trim());
                        $('#img1').attr('src', loc_array[7].trim());
                    } else {
                        alert("Please Enter The Proper Student Code ");
                    }
                },
                error: function (xhr, status, error) {
                    console.error("AJAX Error: ", status, error);
                    alert("An error occurred while retrieving data. Please try again later.");
                }
            });
        }

        
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "FirstAid.aspx/GetStudentCode_Newwithstudencode",
                data: JSON.stringify({
                    isCondition: 0,
                    surname: $(control).val()
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    debugger;
                    $(control).autocomplete({
                        source: response.d,
                        select: function (event, ui) {
                            debugger;
                           // var loc_array = ui.item.value.split('|');
                           // $('#txtapplicant').val(loc_array[0].trim());
                           // $('#txtapplican1').val(loc_array[1].trim());
                           // $('#txtfathername').val(loc_array[2].trim());
                           // $('#txtadmission').val(loc_array[3].trim());
                           // $('#txtmobileno').val(loc_array[4].trim());
                           // $('#txtclass').val(loc_array[5].trim());
                           // $('#txtDOB').val(loc_array[6].trim());
                           ///// $('#img1').val(loc_array[7].trim());
                           // $('#img1').attr('src', ''+loc_array[7].trim()+'');


                            return false;
                        }
                    });
                },
                error: function (xhr, status, error) {
                    alert('Error Description: ' + error);
                }
            });
        }

               


        function fnGetStudentRef() {
            debugger;
            //alert('crap');
            $.ajax({
                type: "POST",
                url: "FirstAid.aspx/GetStudentCodeFromRef",
                data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "-10") {
                        jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                        });
                    }
                    else {
                        var studentcode = msg.d;
                        $('#txtapplicant')[0].value = studentcode;
                        fngetdataOnStudentCodeEnter();
                    }
                },
                error: function (msg) {
                }
            });

        }

        function GetInjured(value) {
            debugger;
            $('#ddlinjuredarea').empty();
            $.ajax({
                type: "post",
                url: "FirstAid.aspx/GetInjured",
                data: "{value:'"+value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                  
                    $('#ddlinjuredarea').append(msg.d);
        
                  
                }

            });

        } 

        function GetClassroom(value) {
            $('#ddlclassroom').empty();
            debugger;
            $.ajax({
                type: "post",
                url: "FirstAid.aspx/GetClassroom",
                data: "{value:'" + value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                   
                    $('#ddlclassroom').append(msg.d);


                }

            });

        }

        function Getparent(value) {
            $('#ddlparentcommunication').empty();
            debugger;
            $.ajax({
                type: "post",
                url: "FirstAid.aspx/Getparent",
                data: "{value:'" + value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                   
                    $('#ddlparentcommunication').append(msg.d);


                }

            });

        }





        function fnGetStudentRef() {
            debugger;
            //alert('crap');
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/GetStudentCodeFromRef",
                data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "-10") {
                        jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                        });
                    }
                    else {
                        var studentcode = msg.d;
                        $('#txtapplicant')[0].value = studentcode;
                        fngetdataOnStudentCodeEnter();
                    }
                },
                error: function (msg) {
                }
            });

        }
        function fnGetBookType(selectval) {
            $.ajax
		({
		    type: "POST",
            url: "FirstAid.aspx/GetBookTypeWithClass",
		    data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',classname:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddlbooktype').get(0).options.length = 0
		            $('#ddlbooktype').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlbooktype').get(0).options[$('#ddlbooktype').get(0).options.length] = new Option(item.BookType, item.ID);
		            });
		            $('#ddlbooktype').bind("change", function () {
		                if ($(this).val() != "0") {
		                    fnGetbookfees();
		                }
		            });
		            $('#ddlbooktype').val(selectval);
		            $('#ddlbooktype').focus();
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error in book type', 'Error Message', function (r) {
		            $('#ddlbooktype').focus();
		        });
		        return;
		    }
		});
        }
        function fnGetDivision(selectval) {
            $.ajax
		({
		    type: "POST",
            url: "FirstAid.aspx/GetDivision",
		    data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',classname:'" + $('#ddlclass option:selected')[0].text + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddldivision').get(0).options.length = 0
		            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
		            });
		            $('#ddldivision').val(selectval);
		            $('#ddldivision').focus();
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error in book type', 'Error Message', function (r) {
		            $('#ddldivision').focus();
		        });
		        return;
		    }
		});
        }
        function fnGetAdmissionOpenCheck(selectval) {
            $.ajax
                ({
                    type: "POST",
                    url: "FirstAid.aspx/GetAdmissiondata",
                    data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',classname:'" + $('#ddlclass option:selected')[0].text + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {                        
                        if (msg.d == "1")
                        {
                            $('#btnsubmit').attr('disabled', null);
                            $('#ddlbatch').attr('disabled', null);
                            $('#ddlclass').attr('disabled', null);
                            $('#ddldivision').attr('disabled', null);
                        }                       
                        else
                        {
                            jAlert('This Standard is Admission  Closed', 'Information Message', function (r) {
                                $('#btnsubmit').attr('disabled', 'disabled');
                                //$('#ddlbatch').attr('disabled', 'disabled');
                                //$('#ddlclass').attr('disabled', 'disabled');
                                //$('#ddldivision').attr('disabled', 'disabled');
                            });
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error', 'Error Message', function (r) {
                            $('#ddlclass').focus();
                        });
                        return;
                    }
                });
        }        

        //function fnGetBankName() {
        //    debugger;
        //    $.ajax({
        //        type: "POST",
        //        data: "{}",
        //        url: "FirstAid.aspx/getbankname",
        //        contentType: "application/json;charset=utf-8",
        //        dataType: "json",
        //        success: function (msg) {
        //            debugger;
        //            //                    $("#ddlstaandard").empty();
        //            //                   $("#ddlstaandard").append("<option value='0'>--STANDARD--</option>");
        //            $.each(JSON.parse(msg.d), function (index, obj) {
        //                $("#txtbankname").append("<option value='" + obj.bankname + "'>" + obj.bankname + "</option>");
        //            });
        //        },
        //        error: function (msg) {
        //            jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
        //            });
        //        }
        //    });
        //}




        function fngebatch(Batch, Standard, division) {
            debugger;
            $.ajax({
                type: "POST",
                url: "FirstAid.aspx/getlimitofstudent",
                data: "{Batch:'" + Batch + "',standard:'" + Standard + "',division:'" + division + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "1") {

                    }
                    if (msg.d == "2") {
                        jAlert('Division is Full Select Other Division.', 'Information Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                }
            });
        }

        function fnenternewkeyword() {
            if (RTrim(LTrim($('#txtapplicant')[0].value.toLowerCase())) == "new") {
                $('#txtsurname').prop("disabled", null);
                $('#txtfathername').prop("disabled", null);
                $('#txtmothername').prop("disabled", null);
                $('#txtname').prop("disabled", null);
                $('#txtsurname').addClass('inputText');
                $('#txtfathername').addClass('inputText');
                $('#txtmothername').addClass('inputText');
                $('#txtname').addClass('inputText');
                $('#txtsurname').css("background-color", "#FFFFFF");
                $('#txtfathername').css("background-color", "#FFFFFF");
                $('#txtmothername').css("background-color", "#FFFFFF");
                $('#txtname').css("background-color", "#FFFFFF");
                $('#txtsurname').focus();
            }
            else {
                if ($('#txtapplicant')[0].value.length > 5)
                    fngetdataOnStudentCodeEnter();
                else
                    $('#ddlbatch').focus();
            }
        }

        function GetRollNumber(control) {
            $.ajax
		({
		    type: "POST",
		    data: "{BatchID:'" + $('#ddlbatch option:selected').val() + "',ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
            url: "FirstAid.aspx/GetRollNumber",
		    contentType: "application/json;charset=utf-8",
		    success: function (msg) {
		        $('#txtrollnumber')[0].value = msg.d;
		    },
		    error: function (msg) {
		    }
		});
        }
  //      function fnImagesave() {
  //          debugger;
  //          var button = $('#img1'), interval;
  //          $.ajax_upload(button,
		//{
		//    action: 'FileHandler.ashx',
		//    name: 'myfile',
		//    onSubmit: function (file, ext) {
		//    },
		//    onComplete: function (file, response) {
		//        button.removeClass('hover');
		//        window.clearInterval(interval);
		//        $('#img1').show();
		//        $('#img1')[0].src = "../Images/Student/" + file;
		//        $('#HiddenPhoto')[0].value = "../Images/Student/" + file;
		//    }
		//});
  //      }
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }



        function fnCheckDuplicateNEW() {
            $.ajax
		({
		    type: "POST",
            url: "FirstAid.aspx/CheckDuplicateStudentCodeNEW",
		    data: "{StudentCode:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d == "1") {
		            jAlert('Student Code already exists.Due to chechk Bounce cannot take The admission.please pay the Bounce panulty of RS.500 and  then proceed.', 'Information Message', function (r) {

		                $('#hiddenstudentcode')[0].value = $('#txtapplicant')[0].value;
		                jConfirm('Student Code Acitivation?', 'Confirm Action', function (r) {
		                    if (r) {
		                        fnCheckadmissioncancelcheque($('#hiddenstudentcode')[0].value);
		                    }
		                });
		                OnRadioClick(2);
		                $('#txtapplicant').focus();
		            });
		        }
		        else if (msg.d == "0") {
		            // OnRadioClick(2);
		            $('#txtapplicant').focus();
		        }
		        else {
		            jAlert('Student Code already exists Contact to admin.', 'Information Message', function (r) {
		                OnRadioClick(2);
		                $('#txtapplicant').focus();
		            });
		        }
		    },
		    error: function (msg) {
		    }
		});
        }

        function fnCheckadmissioncancelcheque(dsgf) {
            $.ajax
		({
		    type: "POST",
            url: "FirstAid.aspx/CheckDuplicateStudentCodeNEW1",
		    data: "{StudentCode:'" + dsgf + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d == "1") {
		            jAlert('Student Has Been Activeted.', 'Information Message', function (r) {
		                OnRadioClick(2);
		                $('#txtapplicant').focus();
		            });
		        }
		        else {
		            jAlert('Student Has Not Active Contact to admin.', 'Information Message', function (r) {
		                OnRadioClick(2);
		                $('#txtapplicant').focus();
		            });
		        }
		    },
		    error: function (msg) {
		    }
		});
        }


        
        function fninsert() {
            debugger;
            // Uncomment and use validation as needed
            
            if ($("#txtapplicant").val() === "") {
                jAlert('Please Enter Student Name', 'Information Message', function () {
                    $('#txtapplicant').focus();
                });
                return;
            }

            if ($("#txtAId").val() === "") {
                jAlert('Please Enter FirstAid Date', 'Information Message', function () {
                    $('#txtAId').focus();
                });
                return;
            }



            if ($("#txtplace").val() === "") {
                jAlert('Please Enter Occured Place', 'Information Message', function () {
                    $('#txtplace').focus();
                });
                return;
            }

            if ($("#txtCurrentTime").val() === "") {
                jAlert('Please Enter Incident Time', 'Information Message', function () {
                    $('#txtCurrentTime').focus();
                });
                return;
            }

            //if ($('#ddlclassroom option:selected').text() === "0" || $('#ddlclassroom option:selected').text() === "Select") {
            //    jAlert('Please select classroom.', 'Information Message', function () {
            //        $('#ddlclassroom').focus();
            //    });
            //    return;
            //}
            


            $('#btnsubmit').attr('disabled', true);

    
            var ListDetails1 = [
                $('#txtapplicant').val(),    //0
                $('#txtAId').val(),          //1
                $('#txtplace').val(),        //2
                $('#txtCurrentTime').val(),  //3
                $('#ddlclassroom').val(),

                $('#ddlinjuredarea option:selected').text(),

                $('#txtother').val(),        //4
                $('#ddlclass').val(),
                $('#txtfirst').val(),
                //5

                $('#txtAidTimee').val(),     //6
                $('#ddlparent option:selected').text(),
                $('#txtAidparent').val(),    //7
                $('#txtinfo').val(),         //8
                $('#txtiinfo').val(),        //9
                $('#txtQuantity').val(),     //10
                $('#txtinfoo').val(),        //11
                $('#ddlparentcommunication').val(), //22
                $('#txtinform').val(),       //12
                $('#txtinformat').val(),     //13
                $('#ddlaccompanied').val(),  //23
                $('#txtreportedme').val(),   //14
                $('#txtreportedime').val(),  //15
                $('#txtreportedTimem').val(),//16
                $('#txtinformai').val(),     //17
                $('#txtinforma').val(),      //18
                $('#HiddenPhoto').val()
                //19
                  //20
                     //21
              
          

            ];


            var ListDetails = ListDetails1.map(item => (item === undefined || item === '') ? "0" : item.trim());


            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                url: "FirstAid.aspx/InsertupdateAdmissionForm",
                data: jsonText,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d !== "") {

                        if (response.d == "100") {
                            jAlert('Data Inserted Successfully', 'Success', function (response) {
                                window.location.href = '../Infirmary_Management/FirstAidEntryGrid.aspx';
                            });
                        }
                        else if (response.d == "101") {
                            jAlert('Data Updated Successfully', 'Success', function (response) {
                                window.location.href = '../Infirmary_Management/FirstAidEntryGrid.aspx';
                            });
                        }
                        else {

                            jAlert('Please Enter Proper Details', 'alert', function (response) {
                              
                            });
                        }
                       

                       
                    } else {
                        jAlert('Operation not executed, contact administrator.', 'Error Message');
                    }
                },
                error: function (xhr, status, error) {
                    jAlert('Error Description: ' + error, 'Error Message');
                },
                complete: function () {
    
                    $('#btnsubmit').attr('disabled', false);
                }
            });
        }




    

        function fngetClassDetails() {
            debugger;
            $.ajax
		({
		    type: "POST",
		    url: "FirstAid.aspx/GetClassDetails",
		    data: "{Batchcode:'" + $('#ddlbatch option:selected').val() + "',Class:'" + $('#ddlclass option:selected')[0].text + "',Code:'" + $('#txtapplicant')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            AssignvalueTextBoxes(msg.d[0]);
		        }
		        else {
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error ' + msg.d, 'Error Message', function (r) {
		            $('#ddluniformtype').focus();
		        });
		        return;
		    }
		});
        }

        function isNumberKey(evt) { 
	var charCode = (evt.which) ? evt.which : evt.keyCode
            if (charCode != 46 && charCode > 31
                && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
        
    </script>
    <style> 

        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
        .ui-corner-all
        {
            border-radius: 0px;
            padding: 0px;
            margin: 0px;
        }
        .style1
        {
            width: 177px;
        }


  .fontgrd{
  font-size: 15px;
  background: -webkit-linear-gradient(red,#D91656 , #6256CA);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  
}

html, body {
  height: 100%;
  margin: 0;
}

main {
  height: inherit;
  display: flex;
  justify-content: center;
  align-items: center;
}

/* Label and input styling */
label {
  display: block;
  font-size: 24px;
  font-weight: 700;
  margin-bottom: 8px;
}

input[type=text] {
  display: block;
  width: 500px;
  height: 30px;
  padding: 0 8px;
  border: 3px solid light-gray;
}

input[type=text]:focus {
  outline: none;
  border: 3px solid transparent;
  background-image: linear-gradient(white, white), linear-gradient(315deg, rgb(236, 160, 255), rgb(170, 178, 255), rgb(132, 255, 201));
  background-origin: border-box;
  background-clip: padding-box, border-box;
  animation: bg-hue 2s linear infinite;
}
.ddlclass{
    outline: none;
  border: 3px solid transparent;
  background-image: linear-gradient(white, white), linear-gradient(315deg, rgb(236, 160, 255), rgb(170, 178, 255), rgb(132, 255, 201));
  background-origin: border-box;
  background-clip: padding-box, border-box;
  animation: bg-hue 2s linear infinite;
}
.ddlclass {
    display: block;
    width: 500px;
    height: 30px;
    padding: 0 8px;
    border: 3px solid light-gray;
}

/* @keyframes for the gradient animation */
@keyframes bg-hue {
  100% {
    filter: hue-rotate(360deg);
  }
}
         
    </style>
    <input type="hidden" id="hiddenuniformtotal" enableviewstate="true" />
       <input type="hidden" id="hiddenstudentcode" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformsize" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformid" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformset" enableviewstate="true" />
    <input type="hidden" id="hiddenuniform" enableviewstate="true" />
    <input type="hidden" id="hiddenDate" enableviewstate="true" />
    <input type="hidden" id="hiddenIDcard1" enableviewstate="true" />
    <input type="hidden" id="hiddenAmount" enableviewstate="true" />
    <input type="hidden" id="hiddebterm1" enableviewstate="true" />
    <input type="hidden" id="hiddebterm2" enableviewstate="true" />
    <input type="hidden" id="hiddenIDcard" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
    <input type="hidden" id="Hiddennoofset" enableviewstate="true" />
    <input type="hidden" id="Hiddentotal" enableviewstate="true" />
    <input type="hidden" id="Hiddenbatchtotal" enableviewstate="true" />
    <input type="hidden" id="hiddenmonthfee" enableviewstate="true" />
    <input type="hidden" id="hiddenitlabfee" enableviewstate="true" />
     <input type="hidden" id="hiddenexam" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Infirmary Management >> Student Infirmary </span>
    
   <div class="form" style="background-color: #F6F5F2;">
        
     
       &nbsp; <table id="table10" style="width: 100%;" class="data-table"; >



             <tr style="background-color: #E7FBE6;">
                
                  <td style="width: 280px; text-align:left;">
                       
                  <font style="font-size:larger; font-weight:bold"> Enter Student Code </font>
                    </td>
          
                 <td>
                        <input id="txtapplicant" class="form-control input-sm"  type="text" style="width: 180px;" autocomplete="off"/></td> 
                 <td  class="fontgrd"> <font style="font-size:larger; color:red; font-weight:bold; text-align:right;"> Note: Press Downkey & then Enter After Entering Student Name/Student Code </font>
                  </td>
              
                   

                 </tr>
            </table>
             <table id="table1" style="width: 100%; border: 1px solid;" class="data-table">
            <tr>
                 <td rowspan="2" style="width: 170px; text-align:right; font-family :Cursive;">
                      
                       <font style="font-size:larger; font-weight:bold" >  Student Details  </font>
                    </td>
         
                    <td rowspan="2" style="width: 170px;"   >
<img style="width: 120px; height: 120px; border: 1px dotted #1593c7;" alt="" id="img1"
                            src="../Images/Student/boy_100x100.jpg"  />

                    </td>


          

                 <td style="width: 170px; text-align:right; padding:10px;" >
                        Student Name
                     
                    </td>
                    <td style="width: 170px;" >
                        <input id="txtapplican1" class="form-control input-sm"  type="text" style="width: 180px;" disabled/>
                    </td>
                 
                 
                 <td class="col-sm-2" align="right" style="width: 18%">
                     Admission No&nbsp;&nbsp;&nbsp;
                    </td>
                    <td style="width: 205px;">
                        <input id="txtadmission" class="form-control input-sm" maxlength="6" style="width: 180px;" disabled />
                    </td>
                    <td class="col-sm-2" align="right" style="width: 18%">
                        Class &nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;
                       
                    </td>
                   <td style="width: 170px;" >
                        <input id="txtclass" class="form-control input-sm"   style="width: 180px;" disabled/>
                    </td>
                 
              
                </tr>

             <tr>  
              
                 <td style="width: 180px; text-align:right;" >
                        Father Name
                       
                    </td>
                    <td style="width: 180px;" >
                        <input id="txtfathername" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" style="width: 180px;" disabled/>
                    </td> 
               <td class="col-sm-2" align="right" style="width: 18%">
                       Mobile Number
                      
                 </td>
                 <td style="width: 205px;" >
                        <input id="txtmobileno" style="width: 180px;" class="form-control input-sm"   maxlength="10" onkeydown="fnNumericvalidation(this);" disabled />
                 </td>
                   <td class="col-sm-2" align="right" style="width: 12%">
                  Date of Birth
                
                </td>
                 <td style="width: 205px;" >
                        <input id="txtDOB" style="width: 180px;" class="form-control input-sm"   maxlength="10" onkeydown="fnNumericvalidation(this);"  disabled/>
                 </td>

              
                

                 </tr>
                        </table>
        <table id="table2" style="width: 100%;  " class="data-table" >
            <tr ><th colspan="6" style="font-size:larger; padding: 10px;"> First Aid Details</th></tr>
            <tr>
        
                    <td class="col-sm-2" align="right" style="width: 12%; text-align:left;padding: 10px;  " >
    
      <font color="#333333" style="font-size:larger; font-weight:bold"> First Aid Date </font>  
                         <font color="#333333" style="font-size:larger; color:red; font-weight:bold">*</font>  
</td>
<td style="width: 205px;">

<input id="txtAId" style="width: 180px;" type="text" class="form-control input-sm" placeholder="DD/MM/YYYY" />
</td>

        <td style="width: 170px; text-align:left;padding: 10px;" >
                       
                        <font color="#333333" style="font-size:larger; font-weight:bold"> Occured Place </font>
             <font color="#333333" style="font-size:larger; color:red; font-weight:bold">*</font>  
</td>
                    </td>
                    <td style="width: 170px;" >
                        <input id="txtplace" style="width: 180px;" type="text" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" autocomplete="off" / />
                    </td>

                <td class="col-sm-2" align="right" style="width: 12%; text-align:left;padding: 10px;">
    
    <font color="#333333" style="font-size:larger; font-weight:bold"> Incident Time </font>
                     <font color="#333333" style="font-size:larger; color:red; font-weight:bold">*</font>  
</td>
</td>
<td style="width: 205px;">
    <input type="text" id="txtCurrentTime" class="text-right form-control input-sm inputText" placeholder="__:__" style="width: 180px;" autocomplete="off">
   
</td>

            </tr>

            <tr>
                <td class="col-sm-2" align="right" style="width: 12%; text-align:left;padding: 10px;">
    
       <font color="#333333" style="font-size:larger; font-weight:bold"> Classroom </font>
</td>
               <td style="width: 205px;" >
                        <select id="ddlclassroom" style="width: 180px;"  class="form-control input-sm" autocomplete="off">
                           <%-- <option value="0">Select Classroom</option>--%>
                        
                        </select>
                    </td>

                <td class="col-sm-2" align="right" style="width: 12%; text-align:left;padding: 10px;">
    
      <font color="#333333" style="font-size:larger; font-weight:bold"> Injured Area </font>
</td>
                <td style="width: 205px;" >
                        <select id="ddlinjuredarea" style="width: 180px;" onchange="fngetClassDetails();" class="form-control input-sm">
                           <%-- <option value="0">Select Injured Area</option>--%>
                        
                        </select>
                    </td>
              
                 <td class="col-sm-2" align="right" style="width: 12%; text-align:left;padding: 10px;">
    
    <font color="#333333" style="font-size:larger; font-weight:bold"> Other Specify </font>
</td>

                   <td style="width: 170px;" >
                        <input id="txtother" class="form-control input-sm" type="text" onKeyPress="return ValidateAlpha(event);" style="width: 180px;" autocomplete="off"/>
                    </td>
                  
            </tr>

            <tr>
                   </td>
                 <td class="col-sm-2" align="right" style="width: 12%; text-align:left;padding: 10px;">
    
    <font color="#333333" style="font-size:larger; font-weight:bold"> Was It Bleeding? </font>
</td>
                 <td style="width: 205px;" >
                        <select id="ddlclass" style="width: 180px;" onchange="fngetClassDetails();" class="form-control input-sm">
                            <option value="0">Select</option>
                            <option value="1">Yes</option>
                            <option value="2">No</option>
                        </select>
                    </td>
                <td class="col-sm-2" align="right" style="width: 12%; text-align:left;padding: 10px;">
    
     <font color="#333333" style="font-size:larger; font-weight:bold"> First Aid Given By </font>
</td>
                 <td style="width: 170px;" >
                        <input id="txtfirst" class="form-control input-sm" type="text" onKeyPress="return ValidateAlpha(event);" style="width: 180px;" autocomplete="off"/>
                    </td>

                <td class="col-sm-2" align="right" style="width: 12%; text-align:left;padding: 10px;">
    
    <font color="#333333" style="font-size:larger; font-weight:bold"> First Aid Given Time </font>
</td>
                 <td style="width: 205px;">
                         <input type="text" id="txtAidTimee" class="text-right form-control input-sm inputText" placeholder="__:__" style="width: 180px"; autocomplete="off">

</td>
            </tr>
            <tr>
                 <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
    
    <font color="#333333" style="font-size:larger; font-weight:bold"> Informed Parent By </font>
</td>
                  <td style="width: 205px;" >
                        <select id="ddlparent" style="width: 180px;"  class="form-control input-sm">
                            <option value="0">Select</option>
                         
                          
                        </select>
                    </td>

                 <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
   
    <font color="#333333" style="font-size:larger; font-weight:bold">  Informed Parent By Time </font>
</td>
                 <td style="width: 205px;">
                      <input type="text" id="txtAidparent" class="text-right form-control input-sm inputText" placeholder="__:__" style="width: 180px"; autocomplete="off">
   
</td>

                 <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
    
   <font color="#333333" style="font-size:larger; font-weight:bold">  Taken To Hospital </font>
</td>
                 <td style="width: 170px;" >
                        <input id="txtinfo" class="form-control input-sm" type="text" onKeyPress="return ValidateAlpha(event);" style="width: 180px;" autocomplete="off"/>
                    </td>
            </tr>
            </table>
        <table id="table3" style="width: 100%;" class="data-table">
            <tr><th colspan="6"style="font-size:larger; padding: 10px;"> Medicine Details </th></tr>
            <tr>
                  <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
    
    <font color="#333333" style="font-size:larger; font-weight:bold" >  Medicine </font>
</td>
                 <td style="width: 170px;" >
                        <input id="txtiinfo" class="form-control input-sm" type="text" onKeyPress="return ValidateAlpha(event);" style="width: 180px;" autocomplete="off"  placeholder="" />
                    </td>

                  <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
    
     <font color="#333333" style="font-size:larger; font-weight:bold">  Quantity </font>
</td>
<td style="width: 205px;">
    <input id="txtQuantity" style="width: 180px;" class="form-control input-sm" type="text" onkeypress="return isNumberKey(event);" maxlength="2" autocomplete="off"/>
<%--<input id="txtQuantity" style="width: 180px;" class="form-control input-sm"   maxlength="2" onkeydown="fnNumericvalidation(this);"  />--%>

</td>


                  <td class="col-sm-2" align="right" style="width: 18%; text-align:left;">
     
     <font color="#333333" style="font-size:larger; font-weight:bold">  Description </font>
</td>
                 <td style="width: 170px;" >
                        <input id="txtinfoo" class="form-control input-sm" type="text" onKeyPress="return ValidateAlpha(event);" style="width: 180px;" autocomplete="off"/>
                    </td>
            </tr>
    

           </table>     
   <table id="table4" style="width: 100%;" class="data-table">
        <tr><th colspan="6" style="font-size:larger; padding: 10px;"> Communication Details</th></tr>
       <tr>
           <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
     
    <font color="#333333" style="font-size:larger; font-weight:bold"> Parent Communication </font>
</td>
                 <td style="width: 205px;" >
                        <select id="ddlparentcommunication" style="width: 180px;" onchange="fngetClassDetails();" class="form-control input-sm">
                          <%--  <option value="0">Select Parent Communication Type</option>--%>
                        </select>
                    </td>

           <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
     
  <font color="#333333" style="font-size:larger; font-weight:bold"> Other </font>
</td>
                 <td style="width: 170px;" >
                        <input id="txtinform" class="form-control input-sm" type="text" onKeyPress="return ValidateAlpha(event);" style="width: 180px;" autocomplete="off"/>
                    </td>

           <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
     
    <font color="#333333" style="font-size:larger; font-weight:bold"> Attended By Dr </font>
</td>
                 <td style="width: 170px;" >
                        <input id="txtinformat" class="form-control input-sm" type="text" onKeyPress="return ValidateAlpha(event);" style="width: 180px;" autocomplete="off"/>
                    </td>
       </tr>

       <tr>
<td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
       <font color="#333333" style="font-size:larger; font-weight:bold"> Accompanied By </font>
    
</td>
                 <td style="width: 205px;" >
                        <select id="ddlaccompanied" style="width: 180px;" class="form-control input-sm">
                            <option value="0">Select </option>
                        </select>
                    </td>

            <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">

                <font color="#333333" style="font-size:larger; font-weight:bold"> Reported To Principal At </font>
</td>
                 <td style="width: 205px;">
        <input type="text" id="txtreportedme" class="text-right form-control input-sm inputText" placeholder="__:__" style="width: 180px;" autocomplete="off">

 
</td>

           
            <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
   <font color="#333333" style="font-size:larger; font-weight:bold"> Parent Came At </font>
  
</td>
                 <td style="width: 205px;">
   <input type="text" id="txtreportedime" class="text-right form-control input-sm inputText" placeholder="__:__" style="width: 180px;" autocomplete="off">


</td>
           </tr>
       <tr>
            <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">

                <font color="#333333" style="font-size:larger; font-weight:bold"> Reported To Management At </font>
   
</td>
                 <td style="width: 205px;">
                        <input type="text" id="txtreportedTimem" class="text-right form-control input-sm inputText" placeholder="__:__"  style="width: 180px;" autocomplete="off">

</td>

           <td class="col-sm-2" align="right" style="width: 18%; text-align:left;padding: 10px;">
     
                 <font color="#333333" style="font-size:larger; font-weight:bold"> Treatment Given </font>
    
</td>
                 <td style="width: 170px;" >
                        <input id="txtinformai" class="form-control input-sm" type="text" onkeypress="returnValidateAlpha(event);" style="width: 180px;" autocomplete="off"/>
                    </td>
           <td class="col-sm-2" align="right" style="width: 18%; text-align:left; padding: 10px;">
                <font color="#333333" style="font-size:larger; font-weight:bold">  Parent Took Family Doctor </font>

  
</td>
                 <td style="width: 170px;" >
                        <input id="txtinforma" class="form-control input-sm" type="text" onkeypress="return ValidateAlpha(event);" style="width: 180px;" autocomplete="off"/>
                    </td>
       </tr>

       <tr>

                    <td colspan="8" align="center" >
                 <%-- <input  class="button" style=" width:20%; align-items: center; margin: 10px;" id="btnsubmit" value="Save" type="button" onclick="fninsert();" />--%>

                        <input 
    class="button" 
    id="btnsubmit" 
    value="Save" 
    type="button" 
    style="width: 15%; align-items: center; margin: 10px; padding: 10px; border: none; border-radius: 5px; background: linear-gradient(135deg, #6a11cb, #2575fc); color: white; font-size: 22px; cursor: pointer;" 
    onmouseover="this.style.background='linear-gradient(135deg, #2575fc, #6a11cb)'; this.style.transform='scale(1.05)';" 
    onmouseout="this.style.background='linear-gradient(135deg, #6a11cb, #2575fc)'; this.style.transform='scale(1)';" 
    onclick="fninsert();" 
/>

                
                                    
                        <%--<input class="button" id="btnclear" value="Clear" type="button" onclick="window.location='../Entry/AdmissionEntry.aspx'" />--%>
                    
                        <input  style="width: 15%; align-items: center; margin: 10px; padding: 10px; border: none; border-radius: 5px; background: linear-gradient(135deg, #ff0000, #ff00ff); color: white; font-size: 22px; cursor: pointer;" 
    onmouseover="this.style.background='linear-gradient(135deg, #ff00ff, #6a11cb)'; this.style.transform='scale(1.05)';" 
    onmouseout="this.style.background='linear-gradient(135deg, #6a11cb, #ff00ff)'; this.style.transform='scale(1)';" 
    onclick="fninsert();"class="button" id="btnexit" value="Cancel" type="button" onclick="window.location='../Home/HomeDashboard'" />
                       
                    </td>
                </tr>



   </table>
             
                     
         
         
           
    </div>
</asp:Content>
