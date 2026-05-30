<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="LiabraryManagement.aspx.cs" Inherits="Entry_LiabraryManagement" Title="Smt. Hiraben Manilal Nanavati English High School" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>


<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        fnGetCategory();


        $('#bookcodee').hide();
        //           $('#tddays').hide();
        $('#txtapplicant').focus();
        $('#txtdate')[0].innerHTML = fngetDate();
        //            onclickMenu(1);
        $('#txtapplicant').bind('keyup', function (e) {
            if ($('#txtapplicant')[0].value != "") {
                if ($('#txtapplicant')[0].value.length >= 1) {
                    fngetStudentCode($('#txtapplicant'));
                }
            }
        });

        $('#ddlcategory').bind('change', function () {
            debugger;
            fngetbookname();
        });

        var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "#btnview", "");
        fnAccessApply(Controlarr);

        $('#txtduedate')[0].value = fngetDate();
        $("#txtduedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtreturndate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtduedate").blur(function () {
            return validateDate($("#txtduedate")[0].value, $("#txtduedate"));
        });
        $("#txtreturndate").blur(function () {
            return validateDate($("#txtreturndate")[0].value, $("#txtreturndate"));
        });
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

        $('#txtbookcodename').bind('keydown', function (e) {
            var key = e.which;
            if (key == 13) {
                e.preventDefault();
                if ($('#txtbookcodename')[0].value != "") {
                    fnGetavailableBooks();
                }
            }
        });
        $('#txtapplicant').bind('keydown', function (e) {
            var key = e.which;
            if (key == 13) {
                e.preventDefault();
                if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value != "NEW") {
                    GetDetailsOnStudentCode($('#txtapplicant'));
                }
            }
        });
        $('#txtreceiptno').bind('keyup', function (e) {
            if ($('#txtreceiptno')[0].value != "") {
                if ($('#txtreceiptno')[0].value.length >= 1) {
                    fngetReceiptNo($('#txtreceiptno'));
                }
            }
        });
        $('#txtbookcodename').bind('keyup', function (e) {
            if ($('#txtbookcodename')[0].value != "") {
                if ($('#txtbookcodename')[0].value.length >= 1) {
                    fngetBookcode($('#txtbookcodename'));
                }
            }
        });
    });
         function fngetReceiptNo(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/Getstudentforreceiptdetails",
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

        function fngetbookname() {
            debugger;
            $.ajax({
                type: "post",
                url: "LiabraryManagement.aspx/bookname",
                data: "{BookName:'" + $('#ddlcategory option:selected').val() + "'}",
                contentType: "application/json;charset=utf-8",
                datatType: "json",
                success: function (msg) {
                },
                error: function () {
                }
            });
        }
        function fnGetCategory() {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetCategoryDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) {
                        $('#ddlcategory').get(0).options.length=0
                        $('#ddlcategory').get(0).options[0] = new Option("Select", "0");
                       $.each(msg.d, function(index, item) {
                            $('#ddlcategory').get(0).options[$('#ddlcategory').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                        $('#ddlcategory').bind('change', function () {
                            debugger;
                            fngetBookcode($('#txtbookcodename'));
                           
                        });
//                       $('#ddlcategory').bind("change",function(){
//                            $('#txtbookcodename')[0].value="";
//                            if($(this).val()!="0"){
////                                $('#txtbookcodename').bind('keyup', function(e) {
////                                    if($('#txtbookcodename')[0].value!=""){
////                                       if($('#txtbookcodename')[0].value.length  >=1 ){
////                                            fngetBookcode($('#txtbookcodename'));
////                                        }
////                                    }
////                                });
////                                $('#txtbookcodename').focus();
////                            }
//                                                  
//                       });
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
                data: "{BookName:'" + $(control)[0].value + "',category:'" + $('#ddlcategory option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;


                    $('#txtbookcodename').get(0).options.length = 0
                    $('#txtbookcodename').get(0).options[0] = new Option("Select", "0");
                    $.each(msg.d, function (index, item) {
                        $('#txtbookcodename').get(0).options[$('#txtbookcodename').get(0).options.length] = new Option(item.BookName, item.ID);
                        $('#txtbookcodename').bind('change', function () {
                            debugger;
                            $('#bookcodeee')[0].value = item.BookType;
                           $('#txtbookcodename').value = item.BookName;
                            $('#tdbooktitle')[0].innerHTML = item.BookName;
                            $('#tdauthor')[0].innerHTML = " - " + item.Author + " - " + item.PublishYear;
                            fnGetavailableBooks();
                        });
                    });




                    //                    $(control).autocomplete({ source: msg.d,
                    //                        select: function (event, ui) {
                    //                            var loc_array = ui.item.value.split('|');
                    //                            $('#bookcodeee')[0].value = LTrim(RTrim(loc_array[0]));
                    //                            $(control)[0].value = LTrim(RTrim(loc_array[1]));

                    //                            $('#tdbooktitle')[0].innerHTML = LTrim(RTrim(loc_array[0]));
                    //                        
                    //                            $('#tdauthor')[0].innerHTML = " - " + LTrim(RTrim(loc_array[4])) + " - " + LTrim(RTrim(loc_array[3]));

                    //                            return false;
                    //                        }
                    //                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }        
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCodeonEnterstudentcode",
                data: "{isCondition:2,studentcode:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({ 
                        source: msg.d,
                        select: function(event, ui) 
                        {
                                var  loc_array =ui.item.value.split('|');

                                $(control)[0].value=LTrim(RTrim(loc_array[0]));
                                
                                $('#txtsurname')[0].value=LTrim(RTrim(loc_array[1]));
                                $('#txtname')[0].value=LTrim(RTrim(loc_array[2]));
                                $('#txtfathername')[0].value=LTrim(RTrim(loc_array[3]));

                                $('#txtbatchno')[0].innerHTML = LTrim(RTrim(loc_array[4]));
                                
                                $('#txtgrnumber')[0].innerHTML=LTrim(RTrim(loc_array[5]));
                                //$('#txtbatchfor')[0].innerHTML=LTrim(RTrim(loc_array[6]));
                                $('#txtrollnumber')[0].innerHTML=LTrim(RTrim(loc_array[6]));
//                                $('#txtclass')[0].innerHTML=LTrim(RTrim(loc_array[7]));
//                                $('#txtdivisions')[0].innerHTML=LTrim(RTrim(loc_array[8]));
                                $('#txtfeepaid').focus();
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

        function fnGetExistingReceiptDetails() 
        {        
            var loc_array = $('#txtreceiptno')[0].value.split('|');
            $('#txtreceiptno')[0].value = LTrim(RTrim(loc_array[0]));
            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetExistingFeeEntryDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0)
                    {
                        //$('#hiddenBatchID')[0].value = msg.d[0].ID;
                        AssignvalueTextBoxesReceiptDetails(msg.d[0]);
                    }
                    else 
                    {
                        OnRadioClick(2);
                        jAlert('Record Not Found.' + msg.d, 'Error Message', function(r) 
                        {
                            $('#txtreceiptno').focus();
                        });
                        return;
                    }
                },
                error: function(msg) 
                {
                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) 
                    {
                        $('#txtreceiptno').focus();
                    });
                    return;
                }
            });
        }      
        function fnGetavailableBooks() {
            debugger;
            if($('#ddlcategory option:selected').val()=="0"){
                jAlert('Please select book category', 'Information Message', function(r) 
                {
                       $('#ddlcategory').focus();
                });
                return;
            }
//            var loc_array = $('#txtbookcodename')[0].value.split('|');
//            $('#txtbookcodename')[0].value = LTrim(RTrim(loc_array[0]));


            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetavailableBooks",
                data: "{Bookcode:'" + $('#txtbookcodename option:selected').text() + "',category:'" + $('#ddlcategory option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {

//                        $('#txtbookcodename')[0].innerHTML = msg.d[0].Access;
                        $('#tdstock')[0].innerHTML = msg.d[0].Remark1;
                        $('#tdborrowed')[0].innerHTML = msg.d[0].Remark2;
                        $('#tdracknumber')[0].innerHTML = msg.d[0].Remark3;
                        $('#tdavailablestock')[0].innerHTML = parseFloat(msg.d[0].Remark1 == "" ? "0" : msg.d[0].Remark1) - parseFloat(msg.d[0].Remark2 == "" ? "0" : msg.d[0].Remark2);
                        var date = new Date();
                        date.setMonth(date.getMonth() + 1);
                        var currentMonth = (date.getMonth());
                        var currentDate = date.getDate() + 2;
                        var currentYear = date.getFullYear();
                        if (currentDate <= 9)
                            currentDate = '0' + currentDate;
                        if (currentMonth <= 9)
                            currentMonth = '0' + currentMonth;

                        var dd = (currentDate + '/' + currentMonth + '/' + currentYear);
                        //                        $('#txtduedate')[0].value = dd;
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
        function AssignvalueTextBoxesReceiptDetails(item)
         {
            $('#txtdate')[0].innerHTML = item.CreatedDate;
            $('#txtbatchno')[0].innerHTML = item.BatchCode;

            $('#txtreceiptno')[0].value = item.AccountId;
            $('#txtrollnumber')[0].innerHTML = item.RollNumber;
            $('#txtapplicant')[0].value = item.Applicant;
            $('#txtsurname')[0].value = item.SurName;
            $('#txtname')[0].value = item.Name;
            $('#txtfathername')[0].value = item.FatherName;
            //$('#hiddenBatchID')[0].value = item.ID;
            $('#txtgrnumber')[0].innerHTML = item.GRNumber;
            $('#txtamount')[0].value = item.PaidFee;
            $('#txtclass')[0].innerHTML=item.BatchFor;
            $('#txtdivision')[0].innerHTML =item.Division;
             $('#tdbooktitle')[0].innerHTML = item.Title;
            $('#tdauthor')[0].innerHTML = item.Author+" - "+  item.PublishYear;
            $('#tdborrowed')[0].innerHTML =item.Remark2;
            $('#tdavailablestock')[0].innerHTML =parseFloat(item.Remark1)-parseFloat(item.Remark2);
                $('#tdstock')[0].innerHTML=item.Remark1;
               $('#txtbookcodename')[0].value=item.BookName;
               $('#ddlcategory').val(item.Category);
               $('#tdracknumber')[0].innerHTML=item.Remark3;
               $('#txtduedate')[0].value=item.DueDate;
               if(parseInt(item.NO) > 0)
               {
                    $('#tddays').show();
                    $('#tddays')[0].innerHTML=item.NO;
               }
               else
               {
                    $('#tddays').hide();
                    $('#tddays')[0].innerHTML="";     
               }
               $("#txtreturndate")[0].value = fngetDate();
//                $('#tddays').show();
               $('#txtreturndate').focus()
        }

        function OnRadioClick(ratio) {
            $('#table1 input:text,textarea').each(function(index) {
                var textbox = $(this)[0];

                textbox.value = "";

            });
            $('#ddlcategory').val("0");
           $('#txtdivision')[0].innerHTML="";
            $('#txtclass')[0].innerHTML = "";
            $('#tdbooktitle')[0].innerHTML = "";
            $('#tdauthor')[0].innerHTML = "";
            $('#tdborrowed')[0].innerHTML = "";
            $('#tdavailablestock')[0].innerHTML = "";
            $('#tdracknumber')[0].innerHTML = "";
            $('#tddays')[0].innerHTML = "0";
            $('#tdstock')[0].innerHTML = "0";
            $('#txtbatchno')[0].innerHTML = "";
            $('#txtreceiptno').attr('disabled', 'disabled');
            $('#txtgrnumber')[0].innerHTML = "";
            $('#txtrollnumber')[0].innerHTML = "";
            $('#hiddenBatchID')[0].value="";
             var Access = '<%= Session["Access"] %>';
            if(Access.toLowerCase()=="f" ||Access.toLowerCase()=="m")
                $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") 
            {
                $('#txtreceiptno').prop('disabled', false);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Get Return";
                $('#trreturndate').show(); $('#tramount').show();
                $('#txtreceiptno').focus();
            }
            else 
            {
                $('#btnsubmit')[0].value = "Issue";
                $('#txtreceiptno')[0].value = '000';
                $('#txtreceiptno').attr('disabled', 'disabled');
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#trreturndate').hide(); $('#tramount').hide();
                $('#txtdate')[0].innerHTML = fngetTodaysDate();
                $('#txtreturndate')[0].value=fngetDate();
                $('#txtapplicant').focus();
            }
        }
        function onBlurvalidation(obj) {
         obj.className = 'normalfld';
          if(obj.value==""){
              if(obj.id=="txtfeepaid"){
                  jAlert('Please enter full amount.', 'Information Message', function(r) {
                        $('#txtfeepaid').focus();
                  });
                  return
              }   
          }
        }
        function fninsert() {
            debugger;
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Information Message', function(r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if($('#txtbookcodename')[0].value==""){
                jAlert('Please enter bookname.', 'Information Message', function(r) {
                    $('#txtbookcodename').focus();
                });
                return;
            }
            
            if($('input[name=name="Chknewupdate"]:checked').val()=="2")
            {
                if(parseInt($('#tddays')[0].innerHTML) > "0")
                {
                    if ($('#txtamount')[0].value == "" || parseFloat($('#txtamount')[0].value) == "0.00" || parseFloat($('#txtamount')[0].value) == "0") {
                            jAlert('Please enter penalty fee.', 'Information Message', function(r) {
                                $('#txtamount').focus();
                            });
                            return;
                        }
                }
            }
                
            if($('input[name=name="Chknewupdate"]:checked').val()=="2"){
            
                if($('#txtreturndate')[0].value=="" || $('#txtreturndate')[0].value=="dd/mm/yyyy"){
                    jAlert('Please enter return date.', 'Information Message', function(r) {
                            $('#txtreturndate').focus();
                    });
                    return;
                }
                
//                if($('#tddays')[0].innerHTML <= "0" && $('#tddays')[0].innerHTML != "" && $('#tddays')[0].innerHTML != "-1"){
//                    if ($('#txtamount')[0].value == "" || $('#txtamount')[0].value == "0.00" || $('#txtamount')[0].value == "0") {
//                        jAlert('Please enter penalty fee.', 'Information Message', function(r) {
//                            $('#txtamount').focus();
//                        });
//                        return;
//                    }
//                } 
                   
            }
            else{
                if($('#tdavailablestock')[0].innerHTML=="" || $('#tdavailablestock')[0].innerHTML=="0"){
                    jAlert('No stock available for selected book. Create Library Book Master.', 'Information Message', function(r) {
                        $('#txtbookcodename').focus();
                    });
                    return;
                }             
            }            
//            $('#btnsubmit').attr('disabled', 'disabled');
            var ListDetails = [
               $('#txtapplicant')[0].value,
               $('#txtgrnumber')[0].innerHTML,
               $('#txtbatchno')[0].innerHTML,//2
               $('#txtrollnumber')[0].innerHTML,
               $('#txtamount')[0].value,//4
               "Late Return Fine",
               16,
               $('#txtbookcodename')[0].value,//7
               $('#ddlcategory option:selected').val(),//8
               $('#tdracknumber')[0].innerHTML,
               $('#txtduedate')[0].value,
               $('#txtreturndate')[0].value,
               $('#tddays')[0].innerHTML,//12
               $('#txtreceiptno')[0].value,
               $('input[name=name="Chknewupdate"]:checked').val(),
               $('#txtclass')[0].innerHTML,//15
               $('#txtdivision')[0].innerHTML,
               $('#bookcodeee')[0].value
              
               ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "LiabraryManagement.aspx/InsertupdateBook",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                    if (msg.d != "") 
                    {
                        if (msg.d != "Error") 
                        {
                            if (msg.d != "null" && msg.d != null)
                            {
                                if (msg.d == "-2") 
                                {
                                    jAlert('Book already issued.', 'Information Message', function(r) 
                                    {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtapplicant').focus();
                                    });
                                }
                                else 
                                {
                                    switch ($('input[name=Chknewupdate]:checked').val()) 
                                    {
                                        case "1":
                                            jAlert('Book issued. Entry Number:' + msg.d, 'Information Message', function(r) 
                                            {
                                                $('#txtreceiptno')[0].value = msg.d;
                                               
                                                 $('#btnview').prop('disabled',null);
                                            });
                                            break;
                                            
                                        case "2":
                                            jAlert('Book returned.', 'Information Message', function(r) 
                                            {
                                                 $('#btnview').prop('disabled',null);
                                            });
                                            break;
                                        default:
                                            jAlert('Book issue details not updated.', 'Information Message', function(r)
                                            {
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
        function ShowmodaldialogueBox() {
          $.ajax({
                type: "POST",
                url: "MissExpEntry.aspx/ViewFile",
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

        function GetDetailsOnStudentCode(control) {
            debugger;
            var  loc_array =$(control)[0].value.split('|');
            $(control)[0].value=loc_array[0]

            $.ajax({
                type: "POST",
                url: "LiabraryManagement.aspx/GetDetailsOnStudentCode",
                data: "{Code:'"+$(control)[0].value+"',studentcode:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                                    $('#txtsurname')[0].value = msg.d[0].SurName;
                                    $('#txtname')[0].value = msg.d[0].Name;
                                    $('#txtfathername')[0].value = msg.d[0].FatherName;
                                    $('#txtbatchno')[0].innerHTML = msg.d[0].BatchCode;
                                    $('#txtgrnumber')[0].innerHTML = msg.d[0].GRNumber;
                                    $('#txtrollnumber')[0].innerHTML = msg.d[0].RollNumber;
                                    $('#txtclass')[0].innerHTML = msg.d[0].strClass;
                                    $('#txtdivision')[0].innerHTML = msg.d[0].Division;

                                    getdated();
                                    $('#ddlcategory').focus();
                                }
                                else {


                                    AssignvalueTextBoxesReceiptDetails(msg.d[0]);
                                     }
                            }
                            else {
                                jAlert('Record not found', 'Information Message', function (r) {
                                    $(control).focus();
                                    $(control)[0].value = "";
                                    $('#txtsurname')[0].value = "";
                                    $('#txtname')[0].value = "";
                                    $('#txtfathername')[0].value = "";
                                    $('#txtbatchno')[0].innerHTML = "";
                                    $('#txtgrnumber')[0].innerHTML = "";
                                    //                                    $('#txtbatchfor')[0].innerHTML="";
                                    $('#txtrollnumber')[0].innerHTML = "";
                                    $('#hiddenBatchID')[0].value = "";
                                });
                                return;
                            }
                        }
                    }
                },
                error: function (msg) {
                    $(control).focus();
                    $(control)[0].value = "";
                    $('#txtsurname')[0].value = "";
                    $('#txtname')[0].value = "";
                    $('#txtfathername')[0].value = "";
                    $('#txtbatchno')[0].innerHTML = "";
                    $('#txtgrnumber')[0].innerHTML = "";
                    $('#txtrollnumber')[0].innerHTML = "";
                    $('#hiddenBatchID')[0].value = "";
                }
            });
        }        
        function CheckExtraDate()
        {
            var datereturn = new Date($('#txtreturndate')[0].value);
            var datedue = new Date($('#txtduedate')[0].value);
            var diff = Math.floor(datereturn.getTime() - datedue.getTime());
            var day = 1000 * 60 * 60 * 24;
            var days = Math.floor(diff/day);
            alert(days);
        }
    function getdated() 
	{
		var tt = $('#txtdate')[0].innerHTML;
		var d = new Date();
        d.setDate(d.getDate() + 3);
        var s = d;
		var dd="";
	    if(parseInt(d.getDate()) < 10)
	        dd = "0"+ d.getDate();
	    else
	        dd = d.getDate();
	        
		var mm = d.getMonth() + 1;
		var y = d.getFullYear();
        if(parseInt(mm) < "10")
            mm="0" + mm;
		var someFormattedDate = dd + '/' + mm + '/' + y;
		$('#txtduedate')[0].value = someFormattedDate;
	}
        function  CheckExtraDate()
        {
            var fdays = "";
            var datereturn = $('#txtreturndate')[0].value;
            var datedue = $('#txtduedate')[0].value;
            var birthdate =datereturn;
            var todaydate = datedue;
            var x = birthdate.split("/");    
            var y = todaydate.split("/");
            var  bmonths= x[1];
            var bdays = x[0];
            var byear = x[2];
            var smonths = y[1];
            var  sdays= y[0];
            var syear = y[2];
            if(bdays > sdays)
                fdays = bdays - sdays;
            else
                fdays = 0;
            if(smonths < bmonths)
            {
                smonths = parseInt(smonths) + 12;
                syear = syear - 1;
                var fmonths = smonths - bmonths;
            }
            else
            {
                var fmonths = smonths - bmonths;
            }
            var fyear = syear - byear;
//            $('#tddays')[0].innerHTML=fdays;             
//            if($('#tddays')[0].innerHTML < "0" && $('#tddays')[0].innerHTML != "" && $('#tddays')[0].innerHTML != "-1")
//            {
//                if ($('#txtamount')[0].value == "" || $('#txtamount')[0].value == "0.00" || $('#txtamount')[0].value == "0") 
//                {
//                    jAlert('Please enter penalty fee.', 'Information Message', function(r)
//                    {
//                        $('#txtamount').focus();
//                    });
//                    return;
//                }
//            }             
        }
    </script>

    <input type="hidden" id="hiddenDate" enableviewstate="true" />
    <input type="hidden" id="hiddenAmount" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       Entry >> Library Book Entry </span>
    <div class="header" style="background-color:#060613;color:FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;BOOK ISSUE&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;BOOK
        RETURN
    </div>
    <div class="form">
    
        <table width="100%" class="data-table" id="table1">
            <tr>
                      <td id="bookcodee">
                     <input id="bookcodeee" onfocus="DoFocus(this);"
                        class="inputText" disabled="disabled"  style="width: 129px"/>
                        </td>

                <td class="col-md-1" align="right">
                    Date&nbsp;
                </td>
                <td class="Label" id="txtdate" style="height: 25px;" colspan="2">
                </td>
                <td align="left" colspan="3" rowspan="2">
                    <table>
                        <tr>
                            <td class="summary-sky-color">
                                Enter student code for existing student details applicant textbox.
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="right" class="col-md-1">
                    Entry No&nbsp;
                </td>
                <td class="col-md-1">
                    <input id="txtreceiptno" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" disabled="disabled" value="000" style="width: 129px"/>
                </td>
            </tr>
            <tr>
                <td class="col-md-1" align="right">
                    Student Code&nbsp;                 </td>
                <td class="col-md-1">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="inputText" style="width: 129px"/>
                </td>
                <td>
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 168px; background-color: #FFFFCC;" />
                </td>
              
                <td>
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 168px; background-color: #FFFFCC;" />
                </td>
                <td>
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" disabled="disabled"
                        style="width: 168px; background-color: #FFFFCC;" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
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
            <tr>
                <td class="col-md-1" align="right">
                    Section&nbsp;
                </td>
                <td id="txtbatchno" class="Label">
                </td>
                <td colspan="3" align="left">
		<table>
			<tr>
				<td class="col-md-1" align="left" style="left: 0px; top: 0px; width: 76px">
					Roll No &nbsp;&nbsp;
				</td>
				<td id="txtrollnumber" class="Label" align="left">
				</td>
			</tr>
		</table>
	</td>
            </tr>
             <tr>
                <td class="col-md-1" align="right">
                    Standard
                </td>
                <td id="txtclass" class="Label">
                </td>
                <td colspan="3" align="left">
		<table>
			<tr>
				<td class="col-md-1" align="left" style="left: 0px; top: 0px; width: 76px">
					Division &nbsp;&nbsp;
				</td>
				<td id="txtdivision" class="Label" align="left">
				</td>
			</tr>
		</table>
	</td>
            </tr>
            <tr>
                <td class="col-md-1" align="right">
                    GR No&nbsp;
                </td>
                <td id="txtgrnumber" class="Label">
                </td>
            </tr>
            <tr>
                <td class="col-md-1" align="right" style="width: 40%;">
                    Book Category&nbsp;
                </td>
                <td align="left">
                    <select id="ddlcategory" style="width: 130px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
         
            <tr>
                <td class="col-md-1" align="right">
                    Book Name&nbsp;
                </td>
                <td align="left">
                  <%--  <input type="text" id="txtbookcodename" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="inputText" style="width: 129px" />--%>

                        <select id="txtbookcodename" style="width:130%;">
                       <%-- <option value="0">Select</option>--%>
                        </select>
                </td>
                <td colspan="3" align="left">
                    <table style="width:100%;">
                        <tr>
                            <td id="tdbooktitle" class="Label" align="right">
                            </td>
                            <td id="tdauthor" class="Label" align="left">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="col-md-1" align="right">
                    Book Stock&nbsp;
                </td>
                <td id="tdstock" class="Label" align="left">
                </td>
                <td colspan="3" align="left">
                    <table>
                        <tr>
                            <td class="col-md-1" align="left" style="width: 151px">
                                Borrowed Book&nbsp;&nbsp;
                            </td>
                            <td id="tdborrowed" class="Label" align="left">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="col-md-1" align="right">
                    Available Stock&nbsp;
                </td>
                <td class="Label" align="left" id="tdavailablestock">
                </td>
                <td colspan="3" align="left">
                    <table>
                        <tr>
                            <td class="col-md-1" align="left" style="left: 0px; top: 0px; width: 105px">
                                Rack No&nbsp;&nbsp;
                            </td>
                            <td id="tdracknumber" class="Label" align="left">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="col-md-1" align="right">
                    Due Date&nbsp;
                </td>
                <td>
                    <input id="txtduedate" disabled="disabled" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 129px" class="inputText" />
                </td>
            </tr>
            <tr id="trreturndate" style="display: none;">
                <td class="col-md-1" align="right">
                    Return Date&nbsp;
                </td>
                <td>
                    <input id="txtreturndate" onfocus="CheckExtraDate();" style="width: 129px" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td colspan="2" align="left">
                    <table>
                        <tr>
                            <td class="Label" align="right">
                                Days&nbsp;&nbsp;
                            </td>
                            <td class="Label" align="left" id="tddays">
                                0
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="tramount" style="display: none;">
                <td class="col-md-1" align="right">
                    Fine Amount&nbsp;
                </td>
                <td>
                    <input id="txtamount" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        onkeydown="fnNumericvalidation(this);" alt="int" style="width: 129px"/>
                </td>
            </tr>
            <tr>
                <td colspan="5" style="height: 20px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="4" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="button" id="btnview" value="Display & Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px; display: none;" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input type="button" value="Exit" id="btnexit" class="button" onclick="window.location='../Home/HomeDashboard'"/>
                    <%--<input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
