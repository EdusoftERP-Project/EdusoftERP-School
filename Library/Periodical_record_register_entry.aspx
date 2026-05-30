<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Periodical_record_register_entry.aspx.cs" Inherits="Library_Periodical_record_register_entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="/js/jquery.inputmask.js">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
<script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.inputmask/3.1.60/inputmask/jquery.inputmask.js"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            fngetRacknumber();
            //            fngetBoottype();
            fngetPublication();
            fnGetCategory();
            $('#rbtnew').prop('checked', 'checked');
            $('#txtbooktitle').bind('keyup', function (e) {
                debugger;
                if ($('#txtbooktitle')[0].value != "") {
                    if ($('#txtbooktitle')[0].value.length >= 1) {
//                        fngetBookcode($('#txtbooktitle'));
                    }
                }
            });
            $('#tableUpdation').hide();
            $("#txtcategory").change(function () {
                debugger;
                fngetBookcode($('#txtcategory'));
            });

            $("#txtfrom").blur(function () {
                return validateDate($("#txtfrom")[0].value, $("#txtfrom"));
            });
            $("#txtto").blur(function () {
                return validateDate($("#txtto")[0].value, $("#txtto"));
            });
            $("#txtdate").blur(function () {
                return validateDate($("#txtdate")[0].value, $("#txtdate"));
            });
            $("#txtdateofrecipt").blur(function () {
                return validateDate($("#txtdateofrecipt")[0].value, $("#txtdateofrecipt"));
            });
            $("#txtdate1").blur(function () {
                return validateDate($("#txtdate1")[0].value, $("#txtdate1"));
            });
            $('#txtfrom')[0].value = fngetDate();
            $('#txtto')[0].value = fngetDate();
            $('#txtdate')[0].value = fngetDate();
            $('#txtdateofrecipt')[0].value = fngetDate();
            $('#txtdate1')[0].value = fngetDate();

            $("#txtfrom").inputmask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtto").inputmask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").inputmask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdateofrecipt").inputmask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate1").inputmask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

        });

         function fngetRacknumber() {
             debugger;
             $.ajax({
                 type: "POST",
                 url: "Periodical_record_register_entry.aspx/GetrackDetails",
                 data: "{}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d.length > 0) {
                         $('#txtracknumber').get(0).options.length = 0
                         $('#txtracknumber').get(0).options[0] = new Option("Select", "0");
                         $.each(msg.d, function (index, item) {
                             $('#txtracknumber').get(0).options[$('#txtracknumber').get(0).options.length] = new Option(item.Category, item.ID);
                         });
                     }
                     else {
                         jAlert('Please create rack category master', 'Information Message', function (r) {
                             $('#txtracknumber').focus();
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

//         function fngetBoottype() {
//             debugger;
//             $.ajax({
//                 type: "POST",
//                 url: "Periodical_record_register_entry.aspx/GetBooktypeDetails",
//                 data: "{}",
//                 contentType: "application/json; charset=utf-8",
//                 dataType: "json",
//                 success: function (msg) {
//                     if (msg.d.length > 0) {
//                         $('#txtbooktitle').get(0).options.length = 0
//                         $('#txtbooktitle').get(0).options[0] = new Option("Select", "0");
//                         $.each(msg.d, function (index, item) {
//                             $('#txtbooktitle').get(0).options[$('#txtbooktitle').get(0).options.length] = new Option(item.Category, item.ID);
//                         });
//                     }
//                     else {
//                         jAlert('Please create booktilte category master', 'Information Message', function (r) {
//                             $('#txtbooktitle').focus();
//                         });
//                     }
//                 },
//                 error: function (msg) {
//                     jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
//                         $('#txtbooktitle').focus();
//                     });
//                     return;
//                 }
//             });
//         }

         function fngetPublication() {
             debugger;
             $.ajax({
                 type: "POST",
                 url: "Periodical_record_register_entry.aspx/GetpublicationDetails",
                 data: "{}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d.length > 0) {
                         $('#txtpublication').get(0).options.length = 0
                         $('#txtpublication').get(0).options[0] = new Option("Select", "0");
                         $.each(msg.d, function (index, item) {
                             $('#txtpublication').get(0).options[$('#txtpublication').get(0).options.length] = new Option(item.Category, item.ID);
                         });
                     }
                     else {
                         jAlert('Please create publication category master', 'Information Message', function (r) {
                             $('#txtpublication').focus();
                         });
                     }
                 },
                 error: function (msg) {
                     jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                         $('#txtpublication').focus();
                     });
                     return;
                 }
             });
         }

         function fnGetCategory() {
             debugger;
             $.ajax({
                 type: "POST",
                 url: "Periodical_record_register_entry.aspx/GetCategoryDetails",
                 data: "{}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d.length > 0) {
                         $('#txtcategory').get(0).options.length = 0
                         $('#txtcategory').get(0).options[0] = new Option("Select", "0");
                         $.each(msg.d, function (index, item) {
                             $('#txtcategory').get(0).options[$('#txtcategory').get(0).options.length] = new Option(item.Category, item.ID);
                         });
                     }
                     else {
                         jAlert('Please create category master', 'Information Message', function (r) {
                             $('#txtcategory').focus();
                         });
                     }
                 },
                 error: function (msg) {
                     jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                         $('#txtcategory').focus();
                     });
                     return;
                 }
             });
         }

         function OnRadioClick(ratio) {
             debugger;
             if (ratio.value == "1") {

                 $('#rbtnew').attr('checked', 'checked');
                 $('#rbtexisting').prop('checked', null);
             
                 $('#tableUpdation').hide();
                 $('#table2').show();
             }
             else {
                 $('#rbtexisting').attr('checked', 'checked');
                 $('#rbtnew').prop('checked', null);
                 UpdateBookmaster();
                 $('#tableUpdation').show();
                 $('#table2').hide();
                 
             }
         }

         function UpdateBookmaster() {
             debugger;
             $.ajax({
                 type: "POST",
                 data: "{}",
                 // url: "StockTypeMaster.aspx/GetProductTypes",
                 url: "Periodical_record_register_entry.aspx/ShowDataonTable",
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     $("#tableUpdation").find("tbody").empty();
                     var data = JSON.parse(msg.d);
                     $.each(data, function (index, obj) {
                         debugger;
                         //  $("#tableUpdation").show();
                         // $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.category_id + "</td><td>" + obj.categoryname + "</td><td>" + obj.booktype + "</td><td>" + obj.bookdescription + "</td><td><a href='javascript:void(0);' onclick = Delete('" + JSON.stringify(obj) + "') style='text-decoration: none;'><i class='fa fa-remove' style='color: red;'>Delete</i></a></td><td><a href='javascript:void(0);' onclick = Edit('" + JSON.stringify(obj) + "') style='text-decoration: none;'><i class='fa fa-remove' style='color: blue;'>Edit</i></a></td></tr>");
                         //                      $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Appointmentmode + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");
                         var newRowContent = "<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.SrNo + "</td><td>" + obj.Priodicaly + "</td><td>" + obj.book_title + "</td><td>" + obj.Faundation + "</td><td><a href='javascript:void(0);' onclick = Delete('" + obj.SrNo  +"') style='text-decoration: none;'><i class='fa fa-remove' style='color: red;'>Delete</i></a></td><td><a href='javascript:void(0);' onclick = Edit('" + obj.SrNo + "') style='text-decoration: none;'><i class='fa fa-remove' style='color: blue;'>Edit</i></a></td></tr>";
                         $(newRowContent).appendTo($("#tableUpdation"));
                     });
                 },
                 error: function (msg) {
                     jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                     });
                     return;
                 }
             });
         }
         function Delete(SrNo) {
             debugger;
             jConfirm('Edit?', 'Confirm Action', function (r) {
                 if (r) {
                     Delete2(SrNo);
                 }
             });
         }
         function Edit(SrNo) {
             debugger;
             jConfirm('Edit?', 'Confirm Action', function (r) {
                 if (r) {
                     Edit2(SrNo);
                 }
             });
         }

         function Delete2(SrNo) {
             debugger;
             $("#rbtexisting").attr("checked", true);
             $("#tableUpdation").hide();
             //  $("#txtdate").attr("disabled", true);
             $("#btnsubmit").val('Update');
             //   $('#hiddenCode')[0].value = SrNo;
             $('#table2').show();
             Delete3(SrNo);
         }

         function Delete3(SrNo) {
             debugger;
             $.ajax({
                 type: "POST",
                 data: "{category_id: '" + SrNo + "'}",
                 //  url: "VendorMaster.aspx/EditVendor3",
                 url: "Periodical_record_register_entry.aspx/DeleteBookmaster",
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     debugger;
                     if (msg != null) {
                         jAlert('Entry Has Deleted Succesfully', 'Information Message', function (r) {
                           
                         });
                     }
                 },
                 error: function (msg) {
                     console.log(msg);
                 }
             });
         }


         function Edit2(SrNo) {
             debugger;
             $("#rbtexisting").attr("checked", true);
             $("#tableUpdation").hide();
             //  $("#txtdate").attr("disabled", true);
             $("#btnsubmit").val('Update');
             //   $('#hiddenCode')[0].value = SrNo;
             $('#table2').show();
             Edit3(SrNo);
         }


         function Edit3(SrNo) {
             debugger;
             $.ajax({
                 type: "POST",
                 data: "{category_id: '" + SrNo + "'}",
                 //  url: "VendorMaster.aspx/EditVendor3",
                 url: "Periodical_record_register_entry.aspx/EditBookmaster",
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     debugger;
                     //                     $('#ddlcategoryname').children('option').remove();
                     //                     //append("<option>" + (JSON.parse(msg.d)[0].Appointmentmode) + "</option>").attr("disabled", "disabled");
                     $('#txtsrno').val(JSON.parse(msg.d)[0].SrNo);
                     // $('#txtcategory').append("<option>" + (JSON.parse(msg.d)[0].Book_category) + "</option>").attr("Selected", "Selected");

                     $('#txtcategory').val(JSON.parse(msg.d)[0].Book_category);

                     $('#txtpriodcaly').val(JSON.parse(msg.d)[0].Priodicaly);                       //1
                     $('#txtbooktitle').val(JSON.parse(msg.d)[0].book_title);                     //2
                     $('#txtsubscription').val(JSON.parse(msg.d)[0].subscription);               //3
                     $('#txtfrom').val(JSON.parse(msg.d)[0].from);                    //4
                     $('#txtto').val(JSON.parse(msg.d)[0].to);                     //5

                     //  $('#txtpublication').append("<option>" + (JSON.parse(msg.d)[0].publication) + "</option>").attr("Selected", "Selected");
                     $('#txtpublication').val(JSON.parse(msg.d)[0].publication);

                     $('#txtsource').val(JSON.parse(msg.d)[0].sources);                   //7
                     $('#txtorder').val(JSON.parse(msg.d)[0].order_No);                  //8
                     $('#txtfoundation').val(JSON.parse(msg.d)[0].faundation);               //9
                     $('#txtdate').val(JSON.parse(msg.d)[0].date1);                //10
                     $('#txtsubscription1').val(JSON.parse(msg.d)[0].subscription1);          //11
                     $('#txtbillno').val(JSON.parse(msg.d)[0].Bill_No);                 //12
                     $('#txtamount').val(JSON.parse(msg.d)[0].amount);                  //13
                     $('#txtpaidon').val(JSON.parse(msg.d)[0].paid_on);                   //14
                     // $('#txtcategory').append("<option>" + (JSON.parse(msg.d)[0].magzin_type) + "</option>").attr("Selected", "Selected");
                     // $('#txtcategory').val(JSON.parse(msg.d)[0].magzin_type);
                     if (JSON.parse(msg.d)[0].magzin_type == "1") {
                         $('#rdxjournal').attr('checked', true);
                         $('#rdxjournal').val(1);
                     }
                     else {
                         $('#rdxjournal').attr('checked', false);
                         $('#rdxjournal').val(0);
                     }
                     if (JSON.parse(msg.d)[0].magzin_type == "2") {
                         $('#rdxmagzin').attr('checked', true);
                         $('#rdxmagzin').val(2);
                     }
                     else {
                         $('#rdxmagzin').attr('checked', false);
                         $('#rdxmagzin').val(0);
                     }
                     if (JSON.parse(msg.d)[0].magzin_type == "3") {
                         $('#rdxnewspaper').attr('checked', true);
                         $('#rdxnewspaper').val(3);
                     }
                     else {
                         $('#rdxnewspaper').attr('checked', false);
                         $('#rdxnewspaper').val(0);
                     }


                   //  $('input[name=radiobutton]:checked').val(), //15
                  $('#txtnewsletter').val(JSON.parse(msg.d)[0].news_letter);                  //16
                     $('#txtdate1').val(JSON.parse(msg.d)[0].date2);                             //18
                     $('#txtnumber').val(JSON.parse(msg.d)[0].number);                               //19
                     $('#txtdateofrecipt').val(JSON.parse(msg.d)[0].date_of_receipt);                        //20
                     $('#txtlibrariant').val(JSON.parse(msg.d)[0].librariant_initiated);                              //21
                     $('#txtremarks').val(JSON.parse(msg.d)[0].remarks);                                  //22

                     //  $('#txtracknumber').append("<option>" + (JSON.parse(msg.d)[0].racknumber) + "</option>").attr("Selected", "Selected");
                     $('#txtracknumber').val(JSON.parse(msg.d)[0].racknumber);

                     $('#txtcdfacility').val(JSON.parse(msg.d)[0].CD_facility);                          //24
                     $('#txtnoofcd').val(JSON.parse(msg.d)[0].CD_No);                         //25
                     // $('#txtjournaltype').append("<option>" + (JSON.parse(msg.d)[0].journal_type) + "</option>").attr("Selected", "Selected");
                     $('#txtjournaltype').val(JSON.parse(msg.d)[0].journal_type);
                 },
                 error: function (msg) {
                     console.log(msg);
                 }
             });
         }

         function OnRadioClick1(rate) {
             debugger;
             if (rate.value == "1") {

                 $('#rdxjournal').attr('checked', 'checked');
                 $('#rdxmagzin').prop('checked', null);
                 $('#rdxnewspaper').prop('checked', null);

                 $("#txtjournaltype")[0].selectedIndex = 1;

                 
             }
             else if (rate.value == "2") {

                 $('#rdxmagzin').attr('checked', 'checked');
                 $('#rdxjournal').prop('checked', null);
                 $('#rdxnewspaper').prop('checked', null);

                 $("#txtjournaltype")[0].selectedIndex = 2;

             }
             else if (rate.value == "3") {
                 $('#rdxnewspaper').attr('checked', 'checked');
                 $('#rdxmagzin').prop('checked', null);
                 $('#rdxjournal').prop('checked', null);

                 $("#txtjournaltype")[0].selectedIndex = 3;
               
             }
         }


         function fninsert() {
             debugger;
//             if ($('#txtcategory')[0].value == "") {
//                 jAlert('Please enter student code or new', 'Warning Message', function (r) {
//                     $('#txtapplicant').focus();
//                 });
//                 return;
//             }

//             if ($('#txtbookcodename')[0].value == "") {
//                 jAlert('Please enter bookname.', 'Warning Message', function (r) {
//                     $('#txtbookcodename').focus();
//                 });
//                 return;
//             }
//             if ($('#txtbooktaken')[0].value == "") {
//                 jAlert('Please enter No. Of Book taking', 'Warning Message', function (r) {
//                     $('#txtbooktaken').focus();
//                 });
//                 return;
//             }
            
             $('#btnsubmit').attr('disabled', 'disabled');
             var ListDetails = [
              $('#txtcategory option:selected').val(),             //0
               $('#txtpriodcaly')[0].value,                       //1
                $('#txtbooktitle')[0].value,                     //2
                 $('#txtsubscription')[0].value,                //3
                  $('#txtfrom')[0].value,                      //4
                   $('#txtto')[0].value,                      //5
                    $('#txtpublication option:selected').val(),//6
                    $('#txtsource')[0].value,                  //7
                    $('#txtorder')[0].value,                   //8
                    $('#txtfoundation')[0].value,              //9
                    $('#txtdate')[0].value,                    //10
                    $('#txtsubscription1')[0].value,           //11
                    $('#txtbillno')[0].value,                  //12
                    $('#txtamount')[0].value,                  //13
                    $('#txtpaidon')[0].value,                  //14
                   $('input[name=radiobutton]:checked').val(), //15
                  $('#txtnewsletter')[0].value,                 //16
                $('#txtsrno')[0].value,                           //17
              $('#txtdate1')[0].value,                              //18
            $('#txtnumber')[0].value,                                //19
           $('#txtdateofrecipt')[0].value,                           //20
          $('#txtlibrariant')[0].value,                              //21
          $('#txtremarks')[0].value,                                 //22
           $('#txtracknumber option:selected').val(),                //23
             $('#txtcdfacility')[0].value,                          //24
               $('#txtnoofcd')[0].value,                           //25
                 $('#txtjournaltype option:selected').val(),     //26
                 $('input[name=radiobutton1]:checked').val()     //27
               ];

             var jsonText = JSON.stringify({ ilist: ListDetails });

             //call ajax methode tom update
             $.ajax({
                 type: "POST",
                 data: jsonText,
                 url: "Periodical_record_register_entry.aspx/InsertupdateBook",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d != "") {
                         if (msg.d != "Error") {
                             if (msg.d != "null" && msg.d != null) {
                                 if (msg.d == "-2") {
                                     jAlert('Priodical already issued.', 'Information Message', function (r) {
                                         $('#btnsubmit').prop('disabled', null);
                                       
                                     });
                                 }
                                 else if (msg.d == "-10") {
                                     jAlert('Priodical Entry Updated.', 'Information Message', function (r) {
                                         $('#btnsubmit').prop('disabled', null);
                                        
                                     });
                                 }
                                 else {
                                     switch ($('input[name=radiobutton1]:checked').val()) {
                                         case "1":
                                             jAlert('Priodical issued. Entry Number:' + msg.d, 'Information Message', function (r) {
                                                 //ClearForm();
                                              
                                                 $('#btnview').prop('disabled', null);
                                             });
                                             break;
                                         case "2":
                                             jAlert('Priodical returned.', 'Information Message', function (r) {
                                                 $('#btnview').prop('disabled', null);
                                             });
                                             break;
                                         default:
                                             jAlert('Book issue details not updated.', 'Information Message', function (r) {

                                             });
                                             break;
                                     }
                                 }
                             }
                             else {

                                 jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
                                   
                                 });
                                 return;

                             }
                         }
                         else {
                             jAlert('Error occured while inserting book issue details', 'Error Message', function (r) {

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
           
         function fngetBookcode(control) {
             debugger;
             $.ajax({
                 type: "POST",
                 url: "Periodical_record_register_entry.aspx/GetBookswithcategory",
                 data: "{BookName:'" + $(control)[0].value + "',category:'" + $('#txtcategory option:selected').val() + "'}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     debugger;
                     if (msg.d.length > 0) {
                    
                         AssignvalueTextBoxesReceiptDetails1(msg.d[0]);

                     }
                     else {
                         jAlert('Record not found', 'Information Message', function (r) {
                            
                         });
                     }
                 },
                 error: function (msg) {
                     jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                         control.focus();
                     });
                     return;
                 }
             });
         }
         function AssignvalueTextBoxesReceiptDetails1(item) {
             debugger;
             $('#txtbooktitle')[0].value = item.Author;
         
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
    </script>

    <div class="RightColumn">
    <input type="hidden" value="Library" class="pageHead" /> 
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Periodical Record Register Entry </span>--%>
        <input type="hidden" id="hiddenCategoryID" enableviewstate="true" />

        <div class="header"  style="color:White;padding-left:0px;font-family:Book Antiqua;">
        <center>
        <table  id="table1">
            <tr>
                <td colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio1" name="radiobutton1"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp;
                    <input type="radio" value="2"
                            id="rbtexisting" class="inputRadio1" name="radiobutton1" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE&nbsp;
                </td>
            </tr>
            </table></center>    
        </div>
    

            <table class="  data-table" width="100%" id="table2" style=" font-family:Book Antiqua;">
            <tr>
                <td align="right" style="width: 150px; ">
                    Category:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; ">
                    <%--<input id="txtcategory" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />--%>
                     <select id="txtcategory" style="width: auto;">
                        <option value="0">Select</option>
                    </select>
                </td>
                 <td align="right" style="width: 205px;  ">
                    Priodicaly:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; ">
                  <input id="txtpriodcaly" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>

                 <td align="right" style="width: 150px; ">
                    Book Title:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 153px;  ">
                    <input id="txtbooktitle" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                   <%-- <select id="txtbooktitle" style="width: auto;">
                        <option value="0">Select</option>--%>
                </td>
              <td style="width: 62px;"></td>
            </tr>
            <tr>
                <td align="right" style="width: 150px; ">
                  Subscription:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; ">
                    <input id="txtsubscription" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>

                 <td align="right" style="width: 200px; ">
                    From:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;" id="classjun;">
                    <input id="txtfrom" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" value="10" data-inputmask="'mask': '999'"/>
                </td>

                <td align="right"  style="width: 160px; ">
                    To:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; ">
                    <input id="txtto" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" placeholder: "dd/mm/yyyy"/>
                </td>
            </tr>
            <tr>
                <td align="right" style="width: 150px;">
                    Publication:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;">
                   <%-- <input id="txtpublication" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />--%>
                    <select id="txtpublication" style="width: auto;">
                        <option value="0">Select</option>
                </td>

                 <td align="right" style="width: 200px; ">
                    Source:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;">
                    <input id="txtsource" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                      />
                </td>

                <td align="right" style="width: 160px; ">
                    Order No.:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; ">
                    <input id="txtorder" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                         />
                </td>
            </tr>

             <tr>
                <td align="right" style="width: 150px;">
                    Foundation:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;">
                    <input id="txtfoundation" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                 <td align="right" style="width: 200px;  ">
                  Date:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; ">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        placeholder: "dd/mm/yyyy"/>
                </td>

                <td align="right" style="width: 160px; ">
                    Subscription:&nbsp;&nbsp;
                </td>
                <td style="width: 150px;">
                    <input id="txtsubscription1" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                       />
                </td>
            </tr>

             <tr>
                <td align="right" style="width: 150px;">
                    Bill No.:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;">
                    <input id="txtbillno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>

                 <td align="right" style="width: 200px; ">
                    Amount:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;">
                    <input id="txtamount" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                         />
                </td>

                <td align="right" style="width: 160px;">
                    Paid On:&nbsp;&nbsp;
                </td>
                <td style="width: 150px;">
                    <input id="txtpaidon" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                      placeholder: "dd/mm/yyyy" />
                </td>
            </tr>
            <tr><td align="right" >Select:</td><td align="center" class="" colspan="1" valign="middle" style="width: 231px;padding-left: -13px;">
                    <input type="radio" value="1" id="rdxjournal" checked="checked" class="inputRadio" name="radiobutton" onclick="OnRadioClick1(this);">Journal
                          <input type="radio" value="2" id="rdxmagzin" checked="checked" class="inputRadio" name="radiobutton" onclick="OnRadioClick1(this);">Magazine
                    <input type="radio" value="3" id="rdxnewspaper" class="inputRadio" name="radiobutton" onclick="OnRadioClick1(this);">NewsPaper

                </td>
                  <td align="right" style="width: 23px;">
                   New Letter:
                </td>
                <td align="left" style="width: 150px;">
                    <input id="txtnewsletter" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm">
                </td>
                <td align="right" style="width: 150px;">
                    SR.No:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;">
                    <input id="txtsrno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" readonly="readonly"/>
                </td>
            </tr>
            <tr>
                 <td align="right" style="width: 200px;">
                  Date:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; ">
                    <input id="txtdate1" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                       placeholder: "dd/mm/yyyy" />
                </td>

                <td  align="right" style="width: 160px;;">
                    Number:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; ">
                    <input id="txtnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" />
                </td>
                       <td align="right" style="width: 150px; ">
                    Date of Recipt:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; ">
                    <input id="txtdateofrecipt" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"  placeholder: "dd/mm/yyyy"/>
                </td>
            </tr>
            <tr>
           
                 <td align="right" style="width: 200px; ">
                  librariant initieds:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;">
                    <input id="txtlibrariant" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                       />
                </td>

                <td align="right" style="width: 160px;  ">
                    Remarks:&nbsp;&nbsp;
                </td>
                <td style="width: 150px;">
                    <input id="txtremarks" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        />
                </td>
                 <td align="right" style="width: 100px;" >
                    Rack Number:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; ">
                    <%--<input id="txtracknumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />--%>
                    <select id="txtracknumber" style="width: auto;">
                        <option value="0">Select</option>
                </td>
            </tr>
            <tr>
                 <td align="right" style="width: 100px;">
                  CD fecility:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px;">
                    <input id="txtcdfacility" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                       />
                </td>

                <td  align="right" style="width: 160px;  ">
                    No. of CD:&nbsp;&nbsp;
                </td>
                <td style="width: 150px;  ">
                    <input id="txtnoofcd" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        />
                </td>
                 <td  align="right" style="width: 160px; ">
                   Journal Type:&nbsp;&nbsp;
                </td>
                <td style="width: 150px;  ">
               <%--     <input id="txtjournaltype" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" />--%>
                       <select id="txtjournaltype" style="width: auto;">
                        <option value="0">Select</option>
                        <option value="1">Journal</option>
                         <option value="2">Magazine</option>
                          <option value="3">NewsPaper</option>
                          
                </td>
                </tr>
             <tr><td></td><td></td>
                <td >
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="window.location='../Library/Periodical_record_register_entry.aspx'"/>
                    <input class="btn btn-worning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'"/>
                </td>
            </tr>
        </table>
     <table id="tableUpdation" class="table table-condensed table-bordered data-table" align="center" style="width:80%;display: none;">
            
           <thead>
             <tr style="color:Blue;">
                <td align="center" style="width: 5%;">
                    <b>Sr No</b>
                </td>               
                <td align="center" style="width: 5%;">
                   <b> Book ID</b>
                </td>               
                <td align="center" style="width: 5%;">
                <b>Book Name</b>
                </td>
                <td align="center" style="width: 5%;">
                <b>Book Type</b>
                </td>
                <td align="center" style="width: 5%;">
                <b>Book Description</b>
                </td>
                 <td align="center" style="width: 5%;">
                <b>Delete</b>
                </td>
                 <td align="center" style="width: 5%;">
                <b>Edit</b>
                </td>
            </tr></thead>
            <tbody></tbody>

             
             
        </table>

</asp:Content>

