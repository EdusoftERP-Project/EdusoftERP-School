<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
   AutoEventWireup="true" CodeFile="StaffSalary.aspx.cs" Inherits="HR_StaffSalary" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
   <script src="../Javascript/json2.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
   <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   <script src="../Javascript/json2.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
   <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
   <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--   <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   <style type="text/css">
      .style1
      {
         width: 18%;
      }
      .style2
      {
         text-transform: uppercase;
         width: 10%;
      }
      .style3
      {
         position: relative;
         min-height: 1px;
         float: left;
         text-transform: uppercase;
         width: 18%;
         padding-left: 15px;
         padding-right: 15px;
         margin-left: 20px;
      }
      
      .ui-menu
      {
         list-style: none;
         padding: 2px;
         margin: 0;
         display: block;
         float: left;
      }
      .ui-menu .ui-menu
      {
         margin-top: -3px;
      }
      .ui-menu .ui-menu-item
      {
         margin: 0;
         padding: 0;
         zoom: 1;
         float: left;
         clear: left;
         width: 100%;
      }
      .ui-menu .ui-menu-item a
      {
         text-decoration: none;
         display: block;
         padding: .2em .4em;
         line-height: 1.5;
         zoom: 1;
      }
      .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
      {
         font-weight: normal;
         margin: -1px;
      }
       .even{background-color:#E5E4E2}
   </style>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   <script type="text/javascript">


       $(document).ready(function () {
           //           var elementName = $('.pageHead').val();
           //           $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
           //           $('#subHead').text('STAFF SALARY Master');

           $('#txtName').bind('keyup', function (e) {
               fnPostdetails($('#txtName'));
           });
           Getname();
           function OnblurPostCode(ld) {
               $('#txtName').blur(function () {
                   if ($('#txtName')[0].value == "") {
                       jAlert('please enter value', 'warning message', function (r) {
                           $('#txtName').focus();
                       });
                       return;
                   }
                   else {
                       if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                           fnPostdetails();
                       }
                   }
               });
           }

           $("#ddlPost").append("<option value='0'>--SELECT--</option>");

           //Start old
           //$("#rbtAddition").attr("selected", true);
           //$("#rbtUpdation").attr("selected", false);
          
           $("#ddlPost").focus();

           //if ($("#rbtAddition").is(":checked")) {
           //    $("#btnUpdate").hide();
           //    $("#btnSubmit").show();
           //    $("#tableUpdate").hide();
           //    $("#tableAdd").show();
           //    $("#automoti").hide();
           //}
           //else {
           //    $("#btnUpdate").show();
           //    $("#btnSubmit").hide();

           //    $("#tableUpdate").show();
           //    $("#tableAdd").hide();
           //}
           //end
           //Add New Aru
           $("#rbtAddition").attr("selected", false);
           $("#rbtUpdation").attr("selected", true);
           if ($("#rbtUpdation").is(":checked")) {
               $("#btnUpdate").show();
               $("#btnSubmit").hide();
               $("#tableShow").hide();
               $("#tableAdd").hide();
               $("#automoti").show();
               DisplayStaffSalary();
           }
           else {
               $("#btnUpdate").hide();
               //$("#btnSubmit").show();
               $("#btnSubmit").hide();
               $("#tableUpdate").hide();
               //$("#tableShow").show();
               $("#tableShow").hide();
               $("#automoti").hide();

           }
           //end New Aru
           $("#rbtAddition").on("click", function () {
               debugger;
               if ($("#rbtAddition").is(":checked")) {
                   $("#btnUpdate").hide();
                   $("#btnSubmit").show();
                   $("#hiddendemo").hide();
                   $("#tableUpdate").hide();
                   $("#tableAdd").show();
                   $("#automoti").hide();
               }

               else {
                   $("#btnUpdate").show();
                   $("#btnSubmit").hide();
                   $("#txtbankname").focus();
                   $("#tableUpdate").show();
                   $("#tableAdd").hide();
                   $("#automoti").hide();
               }
           });

           $("#rbtUpdation").on("click", function () {
               debugger;
               if ($("#rbtUpdation").is(":checked")) {
                   $("#btnUpdate").show();
                   $("#btnSubmit").hide();
                   $("#tableShow").hide();
                   $("#tableAdd").hide();
                   $("#automoti").show();
                   DisplayStaffSalary();                                      
               }
               else {
                   $("#btnUpdate").hide();
                   //$("#btnSubmit").show();
                   $("#btnSubmit").hide();
                   $("#tableUpdate").hide();
                   //$("#tableShow").show();
                   $("#tableShow").hide();
                   $("#automoti").hide();
                   
               }
           });
           function Getname() {
               debugger;
               $.ajax({
                   type: "POST",
                   data: "{}",
                   url: "StaffSalary.aspx/Getmotiname",
                   contentType: "application/json;charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       debugger;
                       //   $("#ddlPost").empty();
                       $("#txtName").append("<option value='0'>--SELECT--</option>");
                       $.each(JSON.parse(msg.d), function (index, obj) {
                           $("#txtName").append("<option value='" + obj.id + "'>" + obj.Name + "</option>");                                                    
                       });
                   },
                   error: function (msg) {
                       jAlert('Sorry Technical Issue.Please inform administrator', 'Error Message', function (r) {
                       });
                   }
               });
           }
           $('#txtName').bind('change', function () {
               debugger;
               if ($(this).val() != "0") {

                   getmotipost1();

               }
               else {
                   jAlert('Please Select<br>Staff Name', 'Alert', function (r) {
                       $('#txtName').focus();
                       $('#txtmoti')[0].value = "";
                   });
                   return;

               }
           });
           function getmotipost1() {
               debugger;
               if ($('#txtName option:selected').val() == "0" || $('#txtName option:selected').text == "Select") {
                   jAlert('Please Select Staff Name   ', 'Warning Message', function (r) {
                       $('#txtName').focus();
                   });
                   return;
               }
               $.ajax({
                   type: "POST",
                   data: "{Motiname:'" + $('#txtName option:selected').text() + "'}",
                   url: "StaffSalary.aspx/Getmotipost",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       debugger;
                       if (msg.d != null && msg.d != "") {
                           if (msg.d.length > 0) {
                               var moti = msg.d.split(':',',');
                               debugger;
                               $('#txtmoti')[0].value = msg.d;
                               //$('#txtid')[0].value = moti[1];
                           }
                           else {
                               jAlert('Record not found.', 'Information Message', function (r) {
                                   //$('#ddlbatch').focus();                                   
                               });
                           }
                       }
                   },
                   error: function (msg) {
                       jAlert('Sorry Technical Issue.Please inform administrator', 'Error Message', function (r) {
                       });
                       return;
                   }
               });
           }
           $("#btnSubmit").click(function () {
               debugger;
               //if ($("#ddlPost").val() == "") {
               //    jAlert('Please select post', 'Information Message', function (r) {
               //        $("#ddlPost").focus();
               //    });
               //    return;
               //}
               if ($("#txtName").val() == "SELECT" || $("#txtName").val() == "0") {
                   jAlert('Please Select Staff Name', 'Information Message', function (r) {
                       $("#ddlPost").focus();
                   });
                   return;
               }
               else if ($("#txtmoti").val() == "" || $("#txtmoti").val() == "0") {
                   jAlert('Enter post ', 'Information Message', function (r) {
                       $("#txtName").focus();
                   });
                   return;
               }
               else if ($("#txtBasic").val() == "" || $("#txtBasic").val() == "0") {
                   jAlert('Enter candidate Basic salary.', 'Information Message', function (r) {
                       $("#txtBasic").focus();
                   });
                   return;
               }
               else if ($("#txthra").val() == "" || $("#txthra").val() == "0") {
                   jAlert('Enter candidate HRA.', 'Information Message', function (r) {
                       $("#txthra").focus();
                   });
                   return;
               }
               else if ($("#txtConveyance").val() == "") {
                   jAlert('Enter candidate Conveyance.', 'Information Message', function (r) {
                       $("#txtConveyance").focus();
                   });
                   return;
               }
               else if ($("#txtSpecial").val() == "" || $("#txtSpecial").val() == "0") {
                   jAlert('Enter Special price.', 'Information Message', function (r) {
                       $("#txtSpecial").focus();
                   });
                   return;
               }
               else if ($("#txttravel").val() == "") {
                   jAlert('Enter candidate CCA.', 'Information Message', function (r) {
                       $("#txttravel").focus();
                   });
                   return;
               }
               else if ($("#txtMedical").val() == "") {
                   jAlert('Enter Medical amount.', 'Information Message', function (r) {
                       $("#txtMedical").focus();
                   });
                   return;
               }
               //else if ($("#txtPhone").val() == "" || $("#txtPhone").val() == "0") {
               //    jAlert('Enter Phone amount.', 'Information Message', function (r) {
               //        $("#txtPhone").focus();
               //    });
               //    return;
               //}
               //else if ($("#txtAddOther").val() == "" || $("#txtAddOther").val() == "0") {
               //    jAlert('Enter Other amount.', 'Information Message', function (r) {
               //        $("#txtAddOther").focus();
               //    });
               //    return;
               //}
               //else if ($("#txtSubOther").val() == "" || $("#txtSubOther").val() == "0") {
               //    jAlert('Enter Subother amount.', 'Information Message', function (r) {
               //        $("#txtSubOther").focus();
               //    });
               //    return;
               //}
               //else if ($("#txtpf").val() == "" || $("#txtpf").val() == "0") {
               //    jAlert('Enter pf amount.', 'Information Message', function (r) {
               //        $("#txtpf").focus();
               //    });
               //    return;
               //}


               else {
                   debugger;

                   var addlist = [

         $("#txtid")[0].value,
         //$("#ddlPost option:selected").text(),
          $("#txtmoti")[0].value,//1
         $("#anumsal")[0].value,
         $("#txtBasic")[0].value,
         $("#txthra")[0].value,
         $("#txtConveyance")[0].value,  //5
         $("#txtspecial")[0].value,
         $("#txttravel")[0].value,
         $("#txtMedical")[0].value,
         $("#txtPhone")[0].value,
         $("#txtAddOther")[0].value,    //10
         $("#txtTotal")[0].value,

        // $("#txtName")[0].value,     
        $("#txtName option:selected").text(),//12
         $("#txtSubOther")[0].value,
         $("#txtpf")[0].value,
         $("#txtesi")[0].value,         //15
         $("#txtprotax")[0].value,
         $("#txttds")[0].value,
         $("#txtlic")[0].value,
         $("#txtSubOther")[0].value,
         $("#txtless")[0].value,        //20
         $("#txtnet")[0].value,

         $("#txtelpl")[0].value,        //22
         $("#txtcl")[0].value,
         $("#txtmlsl")[0].value,
         $("#txtsl")[0].value,          //25
         $("#txtdl")[0].value,
         $("#txtol")[0].value,
         $("#txttotalleave")[0].value,   //28
         $("input[name='CheckScale']:checked").val()
                    ];

                   var jsonText = JSON.stringify({ ilist: addlist });

                   $.ajax({
                       type: "POST",
                       data: jsonText,
                       url: "StaffSalary.aspx/NewStaffSalaryEntry",
                       contentType: "application/json;charset=utf-8",
                       dataType: "json",
                       success: function (msg) {

                           if (msg.d == "-100") {
                               jAlert('Staff Salary already exists', 'Information Message', function (r) {
                                   window.location.replace('StaffSalary.aspx');
                               });
                               return;
                           }
                           else if (msg.d == "100") {
                               jAlert('Staff Salary Added', 'Information Message', function (r) {
                                   window.location.replace('StaffSalary.aspx');
                                   Clear();
                               });
                               return;
                           }
                           else {
                               jAlert('Sorry Technical Issue.Please inform administrator', 'Information Message', function (r) {
                                   window.location.replace('StaffSalary.aspx');
                                   Clear();
                               });
                               return;
                           }
                       },
                       error: function (msg) {
                           console.log(msg);
                       }
                   });
               }
           });

           $("#btnUpdate").click(function () {
               debugger;
               if ($("#txtmoti").val() == "") {
                   jAlert('Please select Post', 'Information Message', function (r) {
                       $("#txtmoti").focus();
                   });
                   return;
               }
               else if ($("#txtName").val() == "") {
                   jAlert('Enter candidate Name.', 'Information Message', function (r) {
                       $("#txtName").focus();
                   });
                   return;
               }


               else {
                   debugger;
                   var addlist = [

         $("#txtid")[0].value,
         $("#txtmoti")[0].value,
         $("#anumsal")[0].value,
         $("#txtBasic")[0].value,
         $("#txthra")[0].value,
         $("#txtConveyance")[0].value,  //5
         $("#txtspecial")[0].value,
         $("#txttravel")[0].value,
         $("#txtMedical")[0].value,
         $("#txtPhone")[0].value,
         $("#txtAddOther")[0].value,    //10
         $("#txtTotal")[0].value,

         $("#txtName")[0].value,        //12
         $("#txtSubOther")[0].value,
         $("#txtpf")[0].value,
         $("#txtesi")[0].value,         //15
         $("#txtprotax")[0].value,
         $("#txttds")[0].value,
         $("#txtlic")[0].value,
         $("#txtSubOther")[0].value,
         $("#txtless")[0].value,        //20
         $("#txtnet")[0].value,

         $("#txtelpl")[0].value,        //22
         $("#txtcl")[0].value,
         $("#txtmlsl")[0].value,
         $("#txtsl")[0].value,          //25
         $("#txtdl")[0].value,
         $("#txtol")[0].value,
         $("#txttotalleave")[0].value   //28
                    ];

                   var jsonText = JSON.stringify({ ilist: addlist });
                   debugger;
                   $.ajax({
                       type: "POST",
                       url: "StaffSalary.aspx/UpdateStaffSalary",
                       //data: "{StaffSalaryId: '" + $("#txtid").val() + "', Basic: '" + $("#txtBasic").val() + "',HR: '" + $("#txtHRA").val() + "', Conveyance: '" + $("#txtConveyance").val() + "' , Books: '" + $("#txtBook").val() + "',CCA: '" + $("#txtCCA").val() + "',ChildEducation: '" + $("#txtChildEducation").val() + "' ,Mediacal: '" + $("#txtMedical").val() + "' ,Telephone: '" + $("#txtTelephone").val() + "' ,Bus: '" + $("#txtBus").val() + "',Others: '" + $("#txtOthers").val() + "' , Total: '" + $("#txtTotal").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "', Id: '" + $("#txtupdateid").val() + "'}",
                       data: jsonText,
                       contentType: "application/json;charset=utf-8",
                       dataType: "json",
                       success: function (msg) {

                           if (msg.d == "-1") {
                               jAlert('Staff Salary details already exists', 'Information Message', function (r) {                                
                                   window.location.replace('StaffSalary.aspx');
                               });
                               return;
                           }
                           else {
                               jAlert('Staff Salary  Details updated', 'Information Message', function (r) {
                                   window.location.replace('StaffSalary.aspx');
                                   Clear();                                  
                               });
                               return;
                           }
                       },
                       error: function (msg) {
                           jAlert('Sorry Technicla issue, please inform administrator', 'Error Message', function (r) {
                               window.location.replace('StaffSalary.aspx');
                           });
                       }

                   });
               }
           });
       });

//      function OnBlurCalculation(amt) {
//         debugger;
//         if ($('#txtOthers')[0].value == "" || $('#txtOthers')[0].value == "0" || $('#txtOthers')[0].value == "0.00") {
//            // $('#txtQuantity').value= "0.00";
//            $('#txtTotal')[0].value = "0.00";
//         }
//         else {
//            debugger;
//            $('#txtTotal')[0].value = parseFloat($('#txtBasic')[0].value) + parseFloat($('#txtHRA')[0].value) + parseFloat($('#txtConveyance')[0].value) + parseFloat($('#txtBook')[0].value) + parseFloat($('#txtCCA')[0].value) + parseFloat($('#txtChildEducation')[0].value) + parseFloat($('#txtMedical')[0].value) + parseFloat($('#txtTelephone')[0].value) + parseFloat($('#txtBus')[0].value) + parseFloat($('#txtOthers')[0].value);
//            $('#txtTotal').show();
//         }
//    }


   
       function CalcGross() {
           debugger;
            //var  totalamount=parseFloat($('#txtBasic')[0].value)+parseFloat($('#txtConveyance')[0].value);
           // $('#txthra')[0].value = (totalamount * 10) / 100;
           //var totalleft= parseFloat($('#txtBasic')[0].value) + parseFloat($('#txthra')[0].value) + parseFloat($('#txtConveyance')[0].value) + parseFloat($('#txtspecial')[0].value) + parseFloat($('#txttravel')[0].value) + parseFloat($('#txtMedical')[0].value) + parseFloat($('#txtPhone')[0].value) + parseFloat($('#txtAddOther')[0].value);
            var totalleft = parseFloat($('#txtBasic')[0].value) + parseFloat($('#txthra')[0].value) + parseFloat($('#txtspecial')[0].value) + parseFloat($('#txtConveyance')[0].value) + parseFloat($('#txttravel')[0].value) + parseFloat($('#txtPhone')[0].value) + parseFloat($('#txtAddOther')[0].value);
              
            $('#txtTotal')[0].value = totalleft;

            $('#txtnet')[0].value = totalleft - parseFloat($('#txtless')[0].value);
            //$('#anumsal')[0].value =12*( totalleft - parseFloat($('#txtless')[0].value));
            $('#anumsal')[0].value = (12 * (totalleft)).toFixed(2);
           }

           function CalcLess() {
               debugger;
               var totalleft = parseFloat($('#txtpf')[0].value) + parseFloat($('#txtesi')[0].value) + parseFloat($('#txtprotax')[0].value) + parseFloat($('#txttds')[0].value) + parseFloat($('#txtlic')[0].value) + parseFloat($('#txtSubOther')[0].value);

               $('#txtless')[0].value = totalleft;

               $('#txtnet')[0].value = parseFloat($('#txtTotal')[0].value) - parseFloat($('#txtless')[0].value);
               //$('#anumsal')[0].value =12*(totalleft - parseFloat($('#txtless')[0].value));
               
           }

           function CalcLeave() {
               // var totalleft = parseFloat($('#txtelpl')[0].value) + parseFloat($('#txtcl')[0].value) + parseFloat($('#txtmlsl')[0].value) + parseFloat($('#txtsl')[0].value) + parseFloat($('#txtdl')[0].value) + parseFloat($('#txtol')[0].value);
               var totalleft = parseFloat($('#txtelpl')[0].value) + parseFloat($('#txtcl')[0].value) +  parseFloat($('#txtsl')[0].value) + parseFloat($('#txtdl')[0].value) + parseFloat($('#txtol')[0].value);

               $('#txttotalleave')[0].value = totalleft;
           }



      function fnPostdetails(control) {
          //debugger;
          $.ajax({
              type: "POST",
              url: "StaffSalary.aspx/StaffSalary",
              data: "{Name:'" + $(control)[0].value + "',Post:'" + $("#ddlPost option:selected").text() + "', State: '" + ($("#rbtAddition").is(":checked") == "1" ? "1" : $("#rbtUpdation").is(":checked") == "1" ? "2" : "0") + "'}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  //debugger;
                  $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            if ($("#rbtAddition").is(":checked")) {
                                $('#txtid')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                                return false;
                                // $('#txtBasic')[0].value = LTrim(RTrim(loc_array[11]));
                            }
                            else if ($("#rbtUpdation").is(":checked")) {
                                $('#txtid')[0].value = LTrim(RTrim(loc_array[20]));

                                if (LTrim(RTrim(loc_array[19])) == "1") {
                                    $("#rbtScale").attr('checked', true);
                                }
                                else if (LTrim(RTrim(loc_array[19])) == "2") {
                                    $("#rbtConsolidate").attr('checked', true);
                                }
                                fnCheckScale();
                                $("#rbtScale").attr('disabled', true);
                                $("#rbtConsolidate").attr('disabled', true);

                                $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));

                                $("#anumsal")[0].value = LTrim(RTrim(loc_array[1]));
                                $('#txtBasic')[0].value = LTrim(RTrim(loc_array[2]));
                                $("#txthra")[0].value = LTrim(RTrim(loc_array[3]));
                                $("#txtConveyance")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#txtspecial")[0].value = LTrim(RTrim(loc_array[5]));
                                $("#txttravel")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtMedical")[0].value = LTrim(RTrim(loc_array[7]));
                                $("#txtPhone")[0].value = LTrim(RTrim(loc_array[8]));
                                $("#txtAddOther")[0].value = LTrim(RTrim(loc_array[9]));
                                $("#txtTotal")[0].value = LTrim(RTrim(loc_array[10]));


                                $("#txtpf")[0].value = LTrim(RTrim(loc_array[11]));
                                $("#txtesi")[0].value = LTrim(RTrim(loc_array[12]));
                                $("#txtprotax")[0].value = LTrim(RTrim(loc_array[13]));
                                $("#txttds")[0].value = LTrim(RTrim(loc_array[14]));
                                $("#txtlic")[0].value = LTrim(RTrim(loc_array[15]));
                                $("#txtSubOther")[0].value = LTrim(RTrim(loc_array[16]));
                                $("#txtless")[0].value = LTrim(RTrim(loc_array[17]));
                                $("#txtnet")[0].value = LTrim(RTrim(loc_array[18]));

                                $("#txtelpl")[0].value = LTrim(RTrim(loc_array[21]));        //22
                                $("#txtcl")[0].value = LTrim(RTrim(loc_array[22]));
                                $("#txtmlsl")[0].value = LTrim(RTrim(loc_array[23]));
                                $("#txtsl")[0].value = LTrim(RTrim(loc_array[24]));          //25
                                $("#txtdl")[0].value = LTrim(RTrim(loc_array[25]));
                                $("#txtol")[0].value = LTrim(RTrim(loc_array[26]));
                                $("#txttotalleave")[0].value = LTrim(RTrim(loc_array[27]));
                                return false;
                            }
                        }
                    });
              },
              error: function (msg) {
                  jAlert('Sorry Technical Issue.Please inform administrator', 'Error Message', function (r) {
                  });
                  return;
              }
          });
      }

      //function DisplayStaffSalary() {

      //   $.ajax({
      //      type: "POST",
      //      data: "{}",
      //      url: "StaffSalary.aspx/DisplayStaffSalary",
      //      contentType: "application/json;charset=utf-8",
      //      dataType: "json",
      //      success: function (msg) {

      //         $("#tableUpdate").find("tbody").empty();
      //         var data = JSON.parse(msg.d);
      //         $.each(data, function (index, obj) {

      //            $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + "</td> <td>" + obj.ContactNo + " </td><td>" + obj.Post + "</td><td>" + obj.Remark + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=EditHR('" + obj.Id + "')>Edit</a></td> <td> <a href='javascript:void(0);' style='text-decoration: none;'>Delete</a>&nbsp; </td></tr>");
      //         });
      //      },
      //      error: function (msg) {
      //         jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
      //         });
      //         return;

      //      }
      //   });
      //}  
      function DisplayStaffSalary() {
          debugger;
          $('#wait').show();
          
          $.ajax({
              type: "POST",
              data: "{}",
              url: "StaffSalary.aspx/DisplayStaffSalary",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg.d.length > 0) {
                      debugger;
                      $('#wait').hide();
                      deleteRow("automoti");
                      addTableRow($('#automoti'), msg);
                      // $('#btnSubmit').prop('disabled', true)
                  }
                  else {
                      $('#wait').hide();
                      jAlert('Record not found', 'Error Message', function (r) {
                      });
                  }
              },
              error: function (msg) {
                  jAlert('Sorry Technical Issue.Please inform administrator.', 'Error Message', function (r) {
                      $('#wait').hide();

                  });
              }
          });
      }

      function addTableRow(jQtable, msg) {
          debugger;
          jQtable.each(function () {
              var $table = $(this);
              var n = $('tr:last td', this).length + 1;
              var moti = 1;
              for (var z = 0; z < msg.d.length; z++) {
                  var tds;
                  if (((z + 1) % 2) === 0)
                      tds = "<tr class='odd'>";
                  else
                      tds = "<tr class='even'>";
                  for (var i = 0; i <= n; i++) {
                      debugger;
                      switch (i) {
                          case 0:
                              tds += "<td style='width:1%;'align='center' >";
                              tds += moti;
                              tds += "</td>";
                              moti++;
                              break;
                          case 1:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].Date;
                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].Applicant;
                              tds += "</td>";
                              break;                          
                          case 3:
                              tds += "<td style='width:10%;'align='center' >";
                              tds += msg.d[z].Name;
                              tds += "</td>";
                              break;
                          case 4:
                              tds += "<td style='width:10%;'align='center' >";
                              tds += msg.d[z].BirthDate;
                              tds += "</td>";
                              break;
                          case 5:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].GroupDescription;
                              tds += "</td>";
                              break;
                          case 6:
                              tds += "<td style='width:3%;'align='center' >";
                              tds += msg.d[z].totalbounce;
                              tds += "</td>";
                              break;
                          case 7:
                              tds += "<td style='width:5%;' align='center'>";
                              tds += "<a href='javascript:void(0);' onclick='fnPostdetails(" + msg.d[z].Applicant + ")'class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                tds += "</td>";
                                break;
                          case 8:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += "<a href='javascript:void(0);' onclick='DeleteHR(" + msg.d[z].Applicant + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"                              
                                tds += "</td>";
                                break;
                        }
                    }
                    tds += '</tr>';

                    if ($('tbody', this).length > 0)
                        $('tbody', this).append(tds);
                    else
                        $(this).append(tds);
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
        function fnPostdetails(motiid) {
            debugger;
            jConfirm('Edit?', 'Confirm Action', function (r) {
                if (r) {
                    motiedit(motiid);
                }
            });
        }
        function motiedit(motiid) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAdd").show();
            $("#automoti").hide();
            $("#btnsubmit").val('Update');


            //$("#rbtUpdation").hide();
            //$("#btnSubmit").show();
            //$("#hiddendemo").hide();
            //$("#tableUpdate").hide();
            //$("#tableAdd").show();
            //$("#automoti").hide();
            motiedit2(motiid);
        }
        function motiedit2(motiid) {
            // string str=msg.d[0].Post;
            debugger;
            $.ajax({
                type: "POST",
                data: "{staffId: '" + motiid + "'}",
                url: "StaffSalary.aspx/Editmoti",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    $("#txtid").val(JSON.parse(msg.d)[0].StaffSalaryId);
                    $('#txtName').children('option').remove();
                    $("#txtName").append("<option>" + (JSON.parse(msg.d)[0].Name) + "</option>").attr("disabled", "disabled");
                   // $("#txtName").val(JSON.parse(msg.d)[0].Name);
                    $("#txtmoti").val(JSON.parse(msg.d)[0].post);
                    $("#anumsal").val(JSON.parse(msg.d)[0].AnumSalary);
                    $("#txtBasic").val(JSON.parse(msg.d)[0].Basic);
                    $("#txthra").val(JSON.parse(msg.d)[0].HRA);
                    $("#txtConveyance").val(JSON.parse(msg.d)[0].Conveyance);
                    $("#txtspecial").val(JSON.parse(msg.d)[0].Special);
                    $("#txtPhone").val(JSON.parse(msg.d)[0].Phone);
                    $("#txtAddOther").val(JSON.parse(msg.d)[0].AddOther);
                    $("#txtTotal").val(JSON.parse(msg.d)[0].GrossSalary);
                    $("#txtpf").val(JSON.parse(msg.d)[0].PF);
                    $("#txtesi").val(JSON.parse(msg.d)[0].ESI);
                    $('#txtprotax').val(JSON.parse(msg.d)[0].ProTax);

                    $("#txttds").val(JSON.parse(msg.d)[0].TDSIT);
                    $("#txtlic").val(JSON.parse(msg.d)[0].LIC);
                    $("#txtSubOther").val(JSON.parse(msg.d)[0].SubOther);

                    $("#txtless").val(JSON.parse(msg.d)[0].TotalLess);
                    $("#txtnet").val(JSON.parse(msg.d)[0].NetSal);

                    $("#txtelpl").val(JSON.parse(msg.d)[0].EL);

                    $("#txtcl").val(JSON.parse(msg.d)[0].CL);
                    $("#txtsl").val(JSON.parse(msg.d)[0].SL);

                    $("#txtdl").val(JSON.parse(msg.d)[0].DL);
                    $("#txtol").val(JSON.parse(msg.d)[0].OL);
                    $("#txttotalleave").val(JSON.parse(msg.d)[0].TotalLeave);
                    //my coding                                                          
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }
      function Clear() {
         $("#txtid").val('');

         $("#ddlPost").val('');
         $("#anumsal").val('');
         $("#txtBasic").val('');
         $("#txthra").val('');
         $("#txtConveyance").val('');
         $("#txtspecial").val('');
         $("#txttravel").val('');
         $("#txtMedical").val('');
         $("#txtPhone").val('');
         $("#txtAddOther").val('');
         $("#txtTotal").val('');

         $("#txtName").val('');
         $("#txtSubOther").val('');
         $("#txtpf").val('');
         $("#txtesi").val('');
         $("#txtprotax").val('');
         $("#txttds").val('');
         $("#txtlic").val('');
         $("#txtSubOther").val('');
         $("#txtless").val('');
         $("#txtnet").val('');

         $("#txtelpl").val('');
         $("#txtcl").val('');
         $("#txtmlsl").val('');
         $("#txtsl").val('');
         $("#txtdl").val('');
         $("#txtol").val('');
         $("#txttotalleave").val('');
     }

     function fnCheckScale() {
         debugger;
         if ($("#rbtScale").is(":checked")) {
             //alert('SS');
             $("#txtBasic").attr('disabled', false);
             $("#txtConveyance").attr('disabled', false);
             $("#txthra").attr('disabled', false);
             $("#txtspecial").attr('disabled', false);
             $("#txtPhone").attr('disabled', false);
         }
         else if ($("#rbtConsolidate").is(":checked")) {
             //alert('CC');
             $("#txtBasic").attr('disabled', true);
             $("#txtConveyance").attr('disabled', true);
             $("#txthra").attr('disabled', true);
             $("#txtspecial").attr('disabled', true);
             $("#txtPhone").attr('disabled', true);

         }
     }

      function GetPostList() {

         $.ajax({
            type: "POST",
            data: "{}",
            url: "OfferLetter.aspx/GetPostList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

               $("#ddlPost").empty();
               $("#ddlPost").append("<option value='0'>--SELECT--</option>");
               $.each(JSON.parse(msg.d), function (index, obj) {
                  $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
               });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
               });
            }
         });
      }
      GetPostList();

   </script>


   <%--===========================================================HTML STarts========================================================================--%>

   <input type="hidden" value="HR" class="pageHead" />
 <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Employee Salary Details Master </span>
         HR >> Salary Package Details </span>--%>
   
   <div class="header" style="color:White;padding-left:0px;">
   <center>
   <table  id="table1" >
      <tr>
         <td colspan="4" >
            <input type="radio" value="1" id="rbtAddition"  class="inputRadio"
               name="Chknewupdate" />
            ADD &nbsp;&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtUpdation" checked="checked" style="display:none;" class="inputRadio" name="Chknewupdate" /><%--UPDATE--%>
         </td>
      </tr>
   </table></center>
   </div>

   <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
      border="0">
      <tr>
         <td colspan="3">
         </td>
         <td>
            <input type="text" style="width: 100px; display:none;" class="form-control input-sm" id="txtid"
               readonly="readonly" />
         </td>
      </tr>
      <tr style=" display:none;">
         <td colspan="4" align="center">
            <input type="radio" value="1" id="rbtScale" class="inputRadio" name="CheckScale" onclick="fnCheckScale();" checked="Checked"/> Scale Pay&nbsp;&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtConsolidate" class="inputRadio" name="CheckScale" onclick="fnCheckScale();" /> Consolidate
         </td>
      </tr>
      <tr>
         
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 20px;">
            Name
            <label style="color: Red; font-size: small; vertical-align: middle;">
               *</label>
         </td>
           <td style="width: 200px;">
            <select id="txtName" class="form-control input-sm" style="width: 250px;">
            </select>
         </td>
       <%--  <td>
            <input type="text" class="form-control input-sm" style="width: 300px;" id="txtName" />
         </td>--%>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
            width: 25%;">
            <%--Post--%>Designation
            <label style="color: Red; font-size: small; vertical-align: middle;">
               *</label>
         </td>
         <%--<td style="width: 200px;">
            <select id="ddlPost" class="form-control input-sm" style="width: 250px;">
            </select>
         </td>--%>
          <td>
            <input type="text" class="form-control input-sm"  id="txtmoti" disabled="disabled"/>
         </td>
      </tr>
      <tr style="display:none;">
         
         <td>
         </td>
         <td colspan="3">
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Basic
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtBasic" value="0" onkeyup="CalcGross()" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Provident Fund
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtpf" value="0" onkeyup="CalcLess()" />
         </td>
      </tr>
       <tr>
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            HRA
            <label style="color: Red; font-size: small; vertical-align: middle;">
            *</label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txthra" value="0" onkeyup="CalcGross()" />
         </td>
       <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; display:none;">
            Grade Pay
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td style="width: 250px;display:none;">
            <input type="text" class="form-control input-sm" style="width: 250px;display:none;" id="t" value="0" onkeyup="CalcGross()" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            E.S.I
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtesi" value="0" onkeyup="CalcLess()" />
         </td>
      </tr>
     
      <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Special
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtspecial" value="0" onkeyup="CalcGross()" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Professional Tax
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtprotax" value="0" onkeyup="CalcLess()" />
         </td>
      </tr>
      <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Conveyance
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
           <%-- <input type="text" class="form-control input-sm" style="width: 250px;" id="txtConveyance" value="0" onkeyup="CalcGross()" />--%>
              <input type="text" class="form-control input-sm" style="width: 250px;" id="txtConveyance" value="0" onkeyup="CalcGross()" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            TDS/IT
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txttds" value="0" onkeyup="CalcLess()" />
         </td>
      </tr>
       <tr>
       <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Phone
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtPhone" value="0" onkeyup="CalcGross()" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
           <%-- LIC--%>Insurance
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtlic" value="0" onkeyup="CalcLess()" />
         </td>
      </tr>
      <tr>
      <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Other
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtAddOther" value="0" onkeyup="CalcGross()" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Other
            <label style="color: Red; font-size: small; vertical-align: middle;display:none;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtSubOther" value="0" onkeyup="CalcLess()" />
         </td>
      </tr>
      <tr style='display:none;'>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Medical
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtMedical" value="0" onkeyup="CalcGross()" />
         </td>
      </tr>
      <tr  style='display:none;'>
      <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Travel
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txttravel" value="0" onkeyup="CalcGross()" />
         </td>
      </tr>
     
      <tr>
      <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Gross Salary
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtTotal" value="0" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Total Less
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtless" value="0" disabled="disabled"/>
            </td>
      </tr>
       <tr>
    <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Salary Per Anum
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="anumsal" value="0" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Net Salary
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtnet" value="0" disabled="disabled" />
            </td>
      </tr>
     

      <tr>
           <td colspan="4" style="height:30px;">Leave Management
         </td>
      </tr>


      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
           <%-- EL--%>PL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtelpl" value="0" onkeyup="CalcLeave()" />
            </td>
             <td colspan="2" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;color:green;">Apply before 7 days ; For Minimum 3 days.
           </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            CL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtcl" value="0" onkeyup="CalcLeave()" />
            </td>
             <td colspan="2" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;color:blue;">
             Apply before 2 days ; For Maximum 4 days.
           </td>
      </tr>
      <tr style="display:none;">
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            ML
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtmlsl" value="0" onkeyup="CalcLeave()" />
            </td>
             <td colspan="2" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;color:orange;">
             Medical certificate is required for more than 2 days.
           </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            SL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtsl" value="0" onkeyup="CalcLeave()" />
            </td>
             <td colspan="2" rowspan='2' class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;color:black;">
             Note: All the leaves should be applied before 1 PM
           </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            ML
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtdl" value="0" onkeyup="CalcLeave()" />
            </td>
            <%-- <td>
           </td>
         <td>
         </td>--%>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            OL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtol" value="0" onkeyup="CalcLeave()" />
            </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Total
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txttotalleave" value="0" disabled="disabled" />
            </td>
        
      </tr>
     

      <tr>
         <td colspan="4" style="text-align: center;">
            <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" />
            <input type="button" class="btn btn-primary" id="btnUpdate" value="UPDATE" />

               <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />                                  
               <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
         </td>
      </tr>
   </table>
   <table id="automoti" class="table table-bordered" align="center" style="width:110% ; text-align:center; font-family: Book Antiqua; ">
     <thead>
        <tr style="text-align:center;">
            <td style="width:1%; color:Blue;">
                Sr.No
            </td>
            <td style="width: 4%; color:Blue;">
               Date
            </td>
            <td style="width: 4%; color:Blue;">
               Staff ID
            </td>
            <td style="width: 4%; color:Blue;">
               Staff Name
            </td>           
            <td style="width: 3%; color:Blue;">
                 Designation
            </td>
            <td style="width: 3%; color:Blue;">
                Total Annual Salary              
            </td>
             <td style="width: 3%; color:Blue;">
                Total Leave              
            </td>
            <td style="width: 2%; color:Blue;">
                Update
            </td>
            <td style="width: 2%;color:Blue;" >
                Delete
            </td>
        </tr>    
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>
