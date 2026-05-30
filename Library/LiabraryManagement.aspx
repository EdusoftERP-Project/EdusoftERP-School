<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="LiabraryManagement.aspx.cs" Inherits="Entry_LiabraryManagement" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
  <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {

            $('#txtbooktitle').hide();
            $('#txtauthor').hide();
            $('#txtAddress').hide();
            $('#txtMobile').hide();
            fnGetCategory();
            fnGetExistingReceiptDetails1();
           // fnGetExistingRegistationnoDetails();

            $('#txtoutofbook')[0].innerHTML = 4;
            $('#txtapplicant').focus();
            $('#txtdate')[0].innerHTML = fngetDate();
            //fngetStudentCode($('#txtapplicant'));

            $('#txtapplicant').bind('keyup', function (e) {
                debugger;
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length >= 1) {
                        if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                            fngetStudentCode1($('#txtapplicant'));
                        } else {
                            fngetStudentCode($('#txtapplicant'));
                        }
                       
                    }
                }
            });      $('#nameforstaff').hide();
            $('#staffcode').hide();

      
            $('#txtbookcodename').bind('keyup', function (e) {
                debugger;
                if ($('#txtbookcodename')[0].value != "") {
                    if ($('#txtbookcodename')[0].value.length >= 1) {
                        fngetBookcode($('#txtbookcodename'));
                    }
                }
            });

            $("#txtduedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtreturndate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtduedate").blur(function () {
                return validateDate($("#txtduedate")[0].value, $("#txtduedate"));
            });
            $("#txtreturndate").blur(function () {
                return validateDate($("#txtreturndate")[0].value, $("#txtreturndate"));
            });
            $('#txtreceiptno').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtreceiptno')[0].value == "") {
                        jAlert('Please enter value', 'Warning Message', function (r) {
                            $('#txtreceiptno').focus();
                        });
                        return;
                    }
                    else {
                        if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                            fnGetExistingReceiptDetails2($('#txtreceiptno'));
                        } else {
                             fnGetExistingReceiptDetails($('#txtreceiptno'));
                        }
                       
                    }
                }
            });

            $('#txtbookcodename').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbookcodename')[0].value == "") {
                        jAlert('Please enter value', 'Warning Message', function (r) {
                            $('#txtbookcodename').focus();
                        });
                        return;
                    }
                    else {
                        fnGetavailableBooks();
                    }
                }
            });

            $('#txtapplicant').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value != "NEW") {
                        if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                            gewtstaffDetails($('#txtapplicant'));
                        } else {
                            GetDetailsOnStudentCode($('#txtapplicant'));
                        }
                    }
                }
            });

            $("#txtapplicant").blur(function () {
                debugger;
                if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value != "NEW") {
                    if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                        gewtstaffDetails($('#txtapplicant'));
                    } else {
                        GetDetailsOnStudentCode($('#txtapplicant'));
                    }
                }
            });
            $('#txtreceiptno').bind('keyup', function (e) {
                if ($('#txtreceiptno')[0].value != "") {
                    if ($('#txtreceiptno')[0].value.length >= 1) {
                        if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                            fngetReceiptNo1($('#txtreceiptno'));
                        } else {
                            fngetReceiptNo($('#txtreceiptno'));
                        }
                        
                    }
                }
            });
            $('#txtbookcodename').bind('keyup', function (e) {
                debugger;
                if ($('#txtbookcodename')[0].value != "") {
                    if ($('#txtbookcodename')[0].value.length >= 1) {
                        fngetBookcode($('#txtbookcodename'));
                    }
                }
            });
        });


        function fngetStudentCode1(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetStudentCodeon",
                data: "{isCondition:2,studentcode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtbatchno')[0].innerHTML = LTrim(RTrim(loc_array[4]));
                         //   $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[3]));
                            $('#txtrollnumber')[0].innerHTML = LTrim(RTrim(loc_array[2]));
                            $('#txtfeepaid').focus();
                            if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                                fungetnoofbooktaken1();
                            } else {
                                fungetnoofbooktaken();
                            }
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

        function fngetReceiptNo1(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetStaffforreceiptdetails",
                data: "{isCondition:11,surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));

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

        function fngetReceiptNo(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/Getstudentforreceiptdetails",
                data: "{isCondition:11,surname:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));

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


        function fnGetExistingReceiptDetails1() {
            debugger;

            $.ajax({
                type: "POST",
                data: "{}",
                url: "LiabraryManagement.aspx/fnGetExistingReceiptDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#txtreceiptno").find("option").empty();
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#txtreceiptno")[0].value = obj.ID;
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

//        function fnGetExistingRegistationnoDetails() {
//            debugger;
//            debugger;
//            $.ajax({
//                type: "POST",
//                data: "{}",
//                url: "LiabraryManagement.aspx/fnGetExistingRegistationnoDetails",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    $("#txtregister").find("option").empty();
//                    var branch = JSON.parse(msg.d);
//                    $.each(branch, function (index, obj) {
//                        $("#txtregister")[0].value = obj.Reg_ID;
//                    });
//                },
//                error: function (msg) {
//                    console.log(msg);
//                }
//            });
//        }         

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
        function fnGetCategory() {
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetCategoryDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#ddlcategory').get(0).options.length=0
                        $('#ddlcategory').get(0).options[0] = new Option("Select", "0");
                       $.each(msg.d, function(index, item) {
                            $('#ddlcategory').get(0).options[$('#ddlcategory').get(0).options.length] = new Option(item.Category, item.ID);
                       });
                       $('#ddlcategory').bind("change",function(){
                            $('#txtbookcodename')[0].value="";
                            if($(this).val()!="0"){
                                $('#txtbookcodename').bind('keyup', function(e) {
                                    if($('#txtbookcodename')[0].value!=""){
                                       if($('#txtbookcodename')[0].value.length  >=1 ){
                                            fngetBookcode($('#txtbookcodename'));
                                        }
                                    }
                                });
                                $('#txtbookcodename').focus();
                            }
                                                  
                       });
                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function(r) {
                            $('#ddlcategory').focus();
                        });
                    }
                },
                error: function(msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }        
        function fngetBookcode(control) {
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetBookswithcategory",
                data: "{BookName:'"+$(control)[0].value+"',category:'"+$('#ddlcategory option:selected').val()+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    
                    $(control).autocomplete({ source: msg.d,
                    select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#ttxtbooktitle').hide();
                            $('#txtdauthor').show();
                            $('#txtbookcodename')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtbookcode')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtbooktitle')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                            $('#txtstock')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtauthor')[0].innerHTML = LTrim(RTrim(loc_array[2]));
                           // $('#tdauthor')[0].innerHTML=LTrim(RTrim(loc_array[4]))+" - "+LTrim(RTrim(loc_array[3]));
                            return false;
                        }
                     });
                },
                error: function(msg) {
                    jAlert('Error Description:'+msg.d, 'Error Message', function(r) {control.focus();
                    });
                    return;
                }
            });
        }

        function fngetStudentCode(control) {
           debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCodeonEnterstudentcode",
                data: "{isCondition:2,studentcode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));

                            $('#txtsurname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtname')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtfathername')[0].value = LTrim(RTrim(loc_array[3]));

                            $('#txtbatchno')[0].innerHTML = LTrim(RTrim(loc_array[4]));
                            $('#txtregister')[0].innerHTML = LTrim(RTrim(loc_array[5]));
                          //  $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));
                            $('#txtrollnumber')[0].innerHTML = LTrim(RTrim(loc_array[7]));
                            $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[8]));
                            $('#txtfeepaid').focus();
                            if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                                fungetnoofbooktaken1();
                            }
                            else {
                                fungetnoofbooktaken();
                            }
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

       function fnGetExistingReceiptDetails2(sontr) {
            debugger;
        
        var loc_array = $('#txtreceiptno')[0].value.split('|');
          $('#txtreceiptno')[0].value = LTrim(RTrim(loc_array[0]));
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetExistingEnterStaffDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#hiddenBatchID')[0].value = msg.d[0].ID;
                        AssignvalueTextBoxesReceiptDetails1(msg.d[0]);
                        
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function(r) {
                            $('#txtreceiptno').focus();
                        });
                    }
                },
                error: function(msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                        $('#txtreceiptno').focus();
                    });
                    return;
                }
            });
        }
         function AssignvalueTextBoxesReceiptDetails1(item) {
         debugger;
            $('#txtdate')[0].innerHTML = item.CreatedDate;
            $('#txtbatchno')[0].innerHTML = item.BatchFor;
//            $('#txtbatchfor')[0].innerHTML = item.BatchFor;
            $('#txtrollnumber')[0].innerHTML = item.BatchCode;
            $('#txtapplicant')[0].value = item.Applicant;
//            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
//            $('#txtfathername')[0].value = item.FatherName;
            $('#hiddenBatchID')[0].value = item.ID;
            $('#txtregister')[0].value = item.GRNumber;
            $('#txtbooktaken')[0].value = item.FormNumber;
            $('#txtamount')[0].value = item.PaidFee;
            
            $('#txtbooktitle').hide();
            $('#txtauthor').hide();
              $('#txtbookcodename')[0].value = item.Title;
               $('#txtauthor')[0].innerHTML = item.Author+" - "+  item.PublishYear;
               $('#txtborrowed')[0].innerHTML =item.Remark2;
               $('#txtavailablestock')[0].innerHTML =parseFloat(item.Remark1)-parseFloat(item.Remark2);
               $('#txtstock')[0].innerHTML=item.Remark1;
               $('#txtbookcode')[0].value = item.GivenDate;
               $('#ddlcategory').val(item.Category);
               $('#tdracknumber')[0].innerHTML=item.Remark3;
               $('#txtduedate')[0].value=item.DueDate;
               
               $('#txtdays')[0].innerHTML=item.NO;
               $("#txtreturndate")[0].value = fngetDate();

               $('#txtreturndate').focus()
        }
        function fnGetExistingReceiptDetails(sontr) {
            debugger;
        
        var loc_array = $('#txtreceiptno')[0].value.split('|');
          $('#txtreceiptno')[0].value = LTrim(RTrim(loc_array[0]));
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetExistingFeeEntryDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#hiddenBatchID')[0].value = msg.d[0].ID;
                        AssignvalueTextBoxesReceiptDetails(msg.d[0]);
                        
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function(r) {
                            $('#txtreceiptno').focus();
                        });
                    }
                },
                error: function(msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                        $('#txtreceiptno').focus();
                    });
                    return;
                }
            });
        }

        function fnGetavailableBooks() {
            debugger;
            if($('#ddlcategory option:selected').val()=="0"){
                jAlert('Please select book category', 'Information Message', function(r) {
                       $('#ddlcategory').focus();
                });
                return;
            }
            var loc_array = $('#txtbookcodename')[0].value.split('|');
            $('#txtbookcodename')[0].value = LTrim(RTrim(loc_array[0]));
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetavailableBooks",
                data: "{Bookcode:'" + $('#txtbookcodename')[0].value + "',category:'" + $('#ddlcategory option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#txtstock')[0].innerHTML = msg.d[0].Remark4;
                        $('#txtborrowed')[0].innerHTML = msg.d[0].Remark2;
                        $('#txtracknumber')[0].innerHTML = msg.d[0].Remark3;
                        $('#txtavailablestock')[0].innerHTML = msg.d[0].Remark1;

                        var date = new Date();
                        date.setMonth(date.getMonth() + 1);
                        var currentMonth = (date.getMonth());
                        var currentDate = date.getDate() + 15;
                        var currentYear = date.getFullYear();
                        if (currentDate <= 9)
                            currentDate = '0' + currentDate;
                        if (currentMonth <= 9)
                            currentMonth = '0' + currentMonth;

                        var dd = (currentDate + '/' + currentMonth + '/' + currentYear);
                        $('#txtduedate')[0].value = dd;
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtbookcodename').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#txtbookcodename').focus();
                    });
                    return;
                }
            });
        }
        function AssignvalueTextBoxesReceiptDetails(item) {
        debugger;
            $('#txtdate')[0].innerHTML = item.CreatedDate;
            $('#txtbatchno')[0].innerHTML = item.BatchCode;

          //  $('#txtbatchfor')[0].innerHTML = item.BatchFor;
            $('#txtrollnumber')[0].innerHTML = item.RollNumber;
            $('#txtapplicant')[0].value = item.Applicant;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            $('#hiddenBatchID')[0].value = item.ID;
            $('#txtregister')[0].value = item.GRNumber;
            $('#txtbooktaken')[0].value = item.FormNumber;
            $('#txtamount')[0].value = item.PaidFee;
            
            $('#tdbooktitle').hide();
            $('#txtauthor').show();
              $('#txtbookcodename')[0].value = item.Title;
               $('#txtauthor')[0].innerHTML = item.Author + " - " + item.PublishYear;
               $('#txtborrowed')[0].innerHTML =item.Remark2;
               $('#txtavailablestock')[0].innerHTML =parseFloat(item.Remark1)-parseFloat(item.Remark2);
               $('#txtstock')[0].innerHTML=item.Remark1;
               $('#txtbookcode')[0].value = item.GivenDate;
               $('#ddlcategory').val(item.Category);
               $('#txtracknumber')[0].innerHTML=item.Remark3;
               $('#txtduedate')[0].value=item.DueDate;
               
               $('#txtdays')[0].innerHTML=item.NO;
               $("#txtreturndate")[0].value = fngetDate();

               $('#txtreturndate').focus()
        }

        function OnRadioClick(ratio) {
            debugger;
            $('#table2 input:text,textarea').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#ddlcategory').val("0");
            $('#txtbooktitle').hide();
            $('#txtauthor').hide();
            $('#txtbooktitle')[0].innerHTML = "";
            $('#txtauthor')[0].innerHTML = "";
            $('#txtborrowed')[0].innerHTML = "";
            $('#txtavailablestock')[0].innerHTML = "";
            $('#txtracknumber')[0].innerHTML = "";
            $('#txtdays')[0].innerHTML = "0";
            $('#txtstock')[0].innerHTML = "0";
            $('#txtbatchno')[0].innerHTML = "";
          //  $('#txtbatchfor')[0].innerHTML = "";
            $('#txtrollnumber')[0].innerHTML = "";
            $('#hiddenBatchID')[0].value="";
            $('#btnsubmit').prop('disabled', null);
            //$('#btnview').attr('disabled','disabled');
            if (ratio.value == "2") {
                $('#txtreceiptno').prop('readonly', null);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
              //  txtreceiptno.Attributes.Remove("readonly")
                $('#btnsubmit')[0].value = "Get Return";
                $('#trreturndate').show(); 
                $('#tramount').show();
                $('#txtdate')[0].innerHTML = fngetDate();
                $('#txtreturndate')[0].value = fngetDate();
                $('#txtreceiptno').focus();
            }
            else {
                $('#btnsubmit')[0].value = "Issue";
                $('#txtreceiptno')[0].value = '0';
                $('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#trreturndate').hide(); 
                $('#tramount').hide();
                $('#txtdate')[0].innerHTML = fngetDate();
                $('#txtreturndate')[0].value=fngetDate();
                $('#txtapplicant').focus();
            }
        }


        function OnRadioClick1(ratr) {
            debugger;
            if (ratr.value == "4") {
                $('#txtreceiptno').prop('readonly', 'readonly');
                if ($('input[name=Chknewupdate]:checked').val() == "2") {
                    $('#rbtexisting').prop('checked', 'checked');
                    $('#rbtnew').prop('checked', null);
                    $('#txtreceiptno').prop('readonly', null);
                    $('#trreturndate').show();
                    $('#tramount').show();
                }
                else {
                    $('#rbtnew').prop('checked', 'checked');
                    $('#rbtexisting').prop('checked', null);
                    $('#trreturndate').hide();
                    $('#tramount').hide();
                }
                $('#nameforstaff').show();
                $('#staffcode').show();
                $('#nameforstd').hide();
                $('#stdcode').hide();
                $('#Address').show();
                $('#Mobile').show();
                $('#Td1').hide();
                $('#batch').hide();
                
                $('#txtreceiptno').focus();
            }
            else {
                $('#txtreceiptno')[0].value = '';
                $('#txtreceiptno').attr('readonly', 'readonly');
                if ($('input[name=Chknewupdate]:checked').val() == "2") {
                    $('#rbtexisting').prop('checked', 'checked');
                    $('#rbtnew').prop('checked', null);
                    $('#txtreceiptno').prop('readonly', null);
                    $('#trreturndate').show();
                    $('#tramount').show();
                }
                else {
                    $('#rbtnew').prop('checked', 'checked');
                    $('#rbtexisting').prop('checked', null);
                    $('#trreturndate').hide();
                    $('#tramount').hide();
                }
                $('#nameforstaff').hide();
                $('#staffcode').hide();
                $('#nameforstd').show();
                $('#stdcode').show();
                $('#Address').hide();
                $('#Mobile').hide();
                $('#Td1').show();
                $('#batch').show();
                $('#txtdate')[0].innerHTML = fngetDate();
                $('#txtreturndate')[0].value = fngetDate();
                $('#txtreceiptno').focus();
            }
        }
//        function onBlurvalidation(obj) {
//         obj.className = 'normalfld';
//          if(obj.value==""){
//              if(obj.id=="txtfeepaid"){
//                  jAlert('Please enter paid fee.', 'Warning Message', function(r) {
//                        $('#txtfeepaid').focus();
//                  });
//                  return
//              }   
//          }
//        }
        function fninsert() {
            debugger;
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code or new', 'Warning Message', function(r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
            
            if($('#txtbookcodename')[0].value==""){
                jAlert('Please enter bookname.', 'Warning Message', function(r) {
                    $('#txtbookcodename').focus();
                });
                return;
            }
            if ($('#txtbooktaken')[0].value == "") {
                jAlert('Please enter No. Of Book taking', 'Warning Message', function (r) {
                    $('#txtbooktaken').focus();
                });
                return;
            }
                
            if($('input[name=name="Chknewupdate"]:checked').val()=="2"){
                if($('#txtreturndate')[0].value=="" || $('#txtreturndate')[0].value=="dd/mm/yyyy"){
                    jAlert('Please enter return date.', 'Warning Message', function(r) {
                            $('#txtreturndate').focus();
                    });
                    return;
                }
                
                if($('#txtdays')[0].innerHTML != "0" && $('#tddays')[0].innerHTML != "" && $('#tddays')[0].innerHTML != "-1"){
                    if ($('#txtamount')[0].value == "" || $('#txtamount')[0].value == "0.00" || $('#txtamount')[0].value == "0") {
                        jAlert('Please enter penalty fee.', 'Warning Message', function(r) {
                            $('#txtamount').focus();
                        });
                        return;
                    }
                } 
                   
            }
            else{
                if($('#txtavailablestock')[0].innerHTML=="" || $('#txtavailablestock')[0].innerHTML=="0"){
                    jAlert('No stock available for select book.', 'Warning Message', function(r) {
                        $('#txtbookcodename').focus();
                    });
                    return;
                }
            }            
          // $('#btnsubmit').attr('disabled', 'disabled');
            var ListDetails = [
               $('#txtreceiptno')[0].value,
               $('#txtdate')[0].innerHTML,
               $('#txtapplicant')[0].value,
               $('#hiddenBatchID')[0].value,
               $('#txtrollnumber')[0].innerHTML,
               $('#txtamount')[0].value,
               "Late Return Fine",
               10,
               $('#txtbookcodename')[0].value,
               $('#ddlcategory option:selected').val(),
               $('#txtregister')[0].value,
               $('#txtbooktaken')[0].value,
               $('#txtracknumber')[0].innerHTML,
               $('#txtbookcode')[0].value,
               $('#txtauthor')[0].innerHTML,
               $('#txtstock')[0].innerHTML,
               $('#tdborrowed')[0].innerHTML,
               $('#txtavailablestock')[0].innerHTML,
               $('#tdracknumber')[0].innerHTML,
               $('#txtduedate')[0].value,
               $('#txtreturndate')[0].value,
               $('#txtdays')[0].innerHTML,
               $('input[name=Chknewupdate]:checked').val(),
               $('input[name=Chknewupdate1]:checked').val()
               ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "LiabraryManagement.aspx/InsertupdateBook",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Book already issued.', 'Information Message', function(r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtapplicant').focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=Chknewupdate]:checked').val()) {
                                        case "1":
                                            jAlert('Book issued. Entry Number:' + msg.d, 'Information Message', function(r) {
                                                //ClearForm();
                                                $('#txtreceiptno')[0].value = msg.d;
                                                 $('#btnview').prop('disabled',null);
                                            });
                                            break;
                                        case "2":
                                            jAlert('Book returned.', 'Information Message', function(r) {
                                                 $('#btnview').prop('disabled',null);
                                            });
                                            break;
                                        default:
                                            jAlert('Book issue details not updated.', 'Information Message', function(r) {

                                            });
                                            break;
                                    }
                                }
                            }
                            else {

                                jAlert('Error occured, please restart the application.', 'Error Message', function(r) {
                                    $('#txtapplicant').focus();
                                });
                                return;

                            }
                        }
                        else {
                            jAlert('Error occured while inserting book issue details', 'Error Message', function(r) {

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
        function DoBlur1(rate) {
            debugger;
            var taken = parseFloat($("#hiddenNoofbooktaken")[0].value); //from database
            var enter = parseFloat($("#txtbooktaken")[0].value); //enter for book
            var outoff = parseFloat($('#txtoutofbook')[0].innerHTML); //ouooff
            //   $('#txtoutofbook')[0].innerHTML = 4;
            var Alltakent=taken+enter;


            if (Alltakent <= outoff) {
                $("#txtbooktaken")[0].value = Alltakent;
                $('#txtduedate').focus();
            }
            else {
                $("#txtbooktaken")[0].value = taken;
                jAlert('You Have Allready takken 4 Book', 'Warning Message', function (r) {
                    $('#txtduedate').focus();
                });
                return;
            }

        }


        function fungetnoofbooktaken1() {
            debugger;
            //             var batchcode="";
            //            $('#txtbatchno')[0].innerHTML = batchcode;
            $.ajax({
                type: "POST",
                data: "{StudentCode:'" + $('#txtapplicant')[0].value + "'}",
                url: "LiabraryManagement.aspx/fungetnoofbooktaken1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                   
                    $("#hiddenNoofbooktaken").find("option").empty();
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#hiddenNoofbooktaken")[0].value = obj.Takenbook;

                    });
                },
                error: function (msg) {
                    console.log(msg);
                    
                }
            });
        }         

        function fungetnoofbooktaken() {
            debugger;
//             var batchcode="";
//            $('#txtbatchno')[0].innerHTML = batchcode;
            $.ajax({
                type: "POST",
                data: "{StudentCode:'" + $('#txtapplicant')[0].value + "',BatchCode:'" + $('#hiddenBatchID')[0].value + "'}",
                url: "LiabraryManagement.aspx/fungetnoofbooktaken",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#hiddenNoofbooktaken").find("option").empty();
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#hiddenNoofbooktaken")[0].value = obj.Takenbook;

                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }         
        function ShowmodaldialogueBox() {
          //window.open('../Entry/ReceiptViewer.aspx?FileName=misfeereceipt.txt', null, 'status:no;dialogWidth:450px;dialogHeight:380px;dialogHide:true;help:no;scroll:no');
          $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/ViewFile",
                data:"{ReceiptNo:'"+$('#txtreceiptno')[0].value+"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../Entry/ReceiptViewer.aspx?FileName=misfeereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function() {
                   // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function gewtstaffDetails(control) {
            debugger;
            var loc_array = $(control)[0].value.split('|');
            if (loc_array.length == 1) {
                $.ajax({
                    type: "POST",
                    url: "LiabraryManagement.aspx/gewtstaffDetails",
                    data: "{Code:'" + $(control)[0].value + "',Iscondition:0}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg != null) {
                            if (msg.d != null) {
                                if (msg.d.length > 0) {
                                    $('#txtsurname')[0].value = msg.d[0].SurName;
                                    $('#txtname')[0].value = msg.d[0].Name;
                                    $('#txtfathername')[0].value = msg.d[0].FatherName;
                                    $('#txtbatchno')[0].innerHTML = msg.d[0].BatchCode;
                                //    $('#txtbatchfor')[0].innerHTML = msg.d[0].BatchFor;
                                    $('#txtrollnumber')[0].innerHTML = msg.d[0].GRNumber;
                                    $('#hiddenBatchID')[0].value = msg.d[0].ID;


                                } else {
                                    jAlert('Record not found', 'Information Message', function (r) {

                                    });
                                    return;
                                }
                            } else {
                                jAlert('Record not found', 'Information Message', function (r) {

                                });
                                return;
                            }
                        } else {
                            jAlert('Record not found', 'Information Message', function (r) {

                            });
                            return
                        }
                    },
                    error: function (msg) {

                    }
                });
            }
        }  

        function GetDetailsOnStudentCode(control) {
            debugger;
            var  loc_array =$(control)[0].value.split('|');
            if(loc_array.length==1){
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetDetailsOnStudentCode",
                data:"{Code:'"+$(control)[0].value+"',Iscondition:0}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if(msg!=null){
                        if(msg.d!=null){
                            if(msg.d.length > 0){
                                $('#txtsurname')[0].value=msg.d[0].SurName;
                                $('#txtname')[0].value=msg.d[0].Name;
                                $('#txtfathername')[0].value=msg.d[0].FatherName;

                                $('#txtbatchno')[0].innerHTML = msg.d[0].BatchCode;
                                $('#txtregister')[0].innerHTML = msg.d[0].GRNumber;
                               // $('#txtbatchfor')[0].innerHTML=msg.d[0].BatchFor;
                               
                                $('#hiddenBatchID')[0].value = msg.d[0].ID;

                                fungetnoofbooktaken1();  
                                 
                              
                            }else{
                                 jAlert('Record not found', 'Information Message', function(r) {
                                   
                                 });
                                 return;
                            }
                        }else{
                                 jAlert('Record not found', 'Information Message', function(r) {
                               
                                 });
                                 return;
                        }
                    }else{
                                 jAlert('Record not found', 'Information Message', function(r) {
                                
                                 });
                                 return
                    }
                },
                error: function(msg) {
                
                }
            });
         } 
        }        
    </script>

    <input type="hidden" id="hiddenDate" enableviewstate="true" />
    <input type="hidden" id="hiddenAmount" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
     <input type="hidden" id="hiddenNoofbooktaken" enableviewstate="true" />
  
<%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Library Management </span>--%>
    <div>
        <table cellpadding="1" cellspacing="1" width="100%" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;BOOK ISSUE<input type="radio" value="2" id="rbtexisting"
                            class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;BOOK RETURN
                </td>
            </tr>
         </table>
    
       <table cellpadding="1" cellspacing="1" width="100%" id="table3" >
             <tr >
                <td align="center" class="pageheader" colspan="5" valign="middle" style="background-color: brown;">
                    <input type="radio" value="3" id="Radio1" checked="checked" class="inputRadio1" onclick="OnRadioClick1(this);"
                        name="Chknewupdate1" />&nbsp;&nbsp;STUDENT<input type="radio" value="4" id="Radio2"
                            class="inputRadio1" onclick="OnRadioClick1(this);" name="Chknewupdate1" />&nbsp;&nbsp;STAFF
                </td>
            </tr>
         </table>
 <table cellpadding="1" cellspacing="1" width="80%" id="table2">
            <tr>
                <td style="text-align:  right;">
                    Date:&nbsp;&nbsp;
                </td>
                <td class="" id="txtdate" style="height: 25px;">
                </td>
               <%-- <td align="" colspan="3" rowspan="2">
                    <table>
                        <tr>
                            <td class="notes">
                                Enter student code for existing student details applicant textbox.
                            </td>
                        </tr>
                    </table>
                </td>--%>
<%--            </tr>
            <tr>--%>
                <td align="right" class="">
                    Entry No:&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtreceiptno" 
                        class="inputText" readonly="readonly" value="000" />
                </td>
            </tr>
            <tr>
                <td class="" align="right" id="stdcode">
                    Student Code:&nbsp;&nbsp;
                </td>

                 <td class="" align="right" id="staffcode">
                    Staff ID:&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtapplicant" onfocus="DoFocus(this);" 
                        class="inputText" />
                </td>

                <td>
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; background-color: #FFFFCC;" />
                </td>
               
                <td>
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; background-color: #FFFFCC;" />
                </td>

                <td>
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; background-color: #FFFFCC;" />
                </td>
            </tr>
            <tr id="nameforstd">
                <td>
                </td>
             
                <td align="center">
                    SurName&nbsp;&nbsp;
                </td>
                <td align="center">
                    Student Name&nbsp;&nbsp;
                </td>
                <td align="center">
                    Father Name&nbsp;&nbsp;
                </td>
            </tr>
             <tr id="nameforstaff">
                <td>
                </td>
           
                <td align="center">
                    SurName&nbsp;&nbsp;
                </td>
                <td align="center">
                    Staff Name&nbsp;&nbsp;
                </td>
                <td align="center">
                    Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="" align="right" id="txtAddress">
                    ADDRESS:&nbsp;&nbsp;
                </td>
                <td class="" align="right" id="batch">
                    Batch Code:&nbsp;&nbsp;</td>
                   
                 <%--   <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 200px; background-color: #FFFFCC;" />--%>
                         <td id="txtbatchno" class="">
                </td>
               
               
               <%-- <td class="" id="txtbatchfor">
                </td>--%>
            </tr>
          <%--  <tr>
                <td class="" align="right">
                    GR No&nbsp;&nbsp;
                </td>
                <td id="txtgrnumber" class="">
                </td>
            </tr>--%>
            <tr>
                 <td class="" align="right" id="Td1">
                    Roll No:&nbsp;&nbsp;
                </td>
                
                <td id="txtrollnumber" class="">
                </td>
            </tr>

            <tr>
                <td class="" align="right" style="width: 40%;">
                    Book Category:&nbsp;&nbsp;
                </td>
                <td align="">
                    <select id="ddlcategory" style="width: 130px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                  <td align="right">
                    Registration No.&nbsp;&nbsp;
                </td>
                <td>
                    <td id="txtregister" 
                        class="" style="width: 50px;" readonly="readonly"/>
                 </td>
              
              
                 <td align="left">
                    No.of Book Taken:&nbsp;
                    <input type="text" id="txtbooktaken" 
                        class="inputText" style="width: 50px;" onblur="DoBlur1(this);"/> /
                <td  id="txtoutofbook">
                </td>

                </td>
            </tr>
            <tr>
                <td class="" align="right">
                    Book Title:&nbsp;&nbsp;
                </td>
                <td align="">
                    <input type="text" id="txtbookcodename" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" />
                    
                </td>
                 <td class="Label" align="center" >
                    <b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Accession No:</b>&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtbookcode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="width: 118px;"/>


                </td>
                <%--<td colspan="3" align="">
                    <table>
                        <tr>
                            <td id="tdbooktitle" class="" align="" style="width: 50%;">
                            </td>
                            <td id="tdauthor" class="">
                            </td>
                            
                        </tr>
                    </table>
                </td>--%>
           
                <tr><td id="txtbooktitle" class="" align="" style="width: 50%; display:none;"></td>
                 <input type="text" id="txtautherName" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" />
              <td style="padding-left: 223px;">Author Name</td>  <td id="tdauthor" class="" style=" display:none"></td></tr>
            <tr>
                <td class="" align="right">
                    Book Stock:&nbsp;&nbsp;
                </td>
                <td id="txtstock" class="" align="">
                </td>
                <td colspan="2" align="">
                    <table>
                        <tr>
                            <td class="" align="">
                                <b>Borrowed Book:</b>&nbsp;&nbsp;
                            </td>
                            <td id="txtborrowed" class="" align="">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="" align="right">
                    Available Stock:&nbsp;&nbsp;
                </td>
                <td class="" align="" id="txtavailablestock">
                </td>
                <td colspan="2" align="">
                    <table>
                        <tr>
                            <td class="" align="right">
                                <b>Rack Number:</b>&nbsp;&nbsp;
                            </td>
                            <td id="txtracknumber" class="" align="">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="" align="right">
                    Due Date:&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtduedate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr id="trreturndate" style="display: none;">
                <td class="" align="right">
                    Return Date:&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtreturndate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td colspan="2" align="">
                    <table>
                        <tr>
                            <td class="" align="right">
                                Extra Days:&nbsp;&nbsp;
                            </td>
                            <td class="" align="" id="tddays">
                                0
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="tramount" style="display: none;">
                <td class="" align="right">
                    Fine Amount:&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtamount" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        onkeydown="fnNumericvalidation(this);" alt="int" />
                </td>
            </tr>
            <tr>
                <td colspan="5" style="height: 20px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="4" align="">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="button" id="btnview" value="Display & Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px; display: none;" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location='../Library/LiabraryManagement.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
