<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="noticeentry.aspx.cs" Inherits="Home_noticeentry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">      
  
     <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script> 
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>   
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>	
    <script type="text/javascript" src="../Javascript/jquery.maskedinput.min.js"></script> 

  <script type="text/javascript" language="javascript">
      $(document).ready(function () {
          //moti
          $('#tblnoticeupdate').show();
          $('#btnsubmit')[0].value = "Update";
          $('#tableAdd').hide();
          getexistingnews();
          fnImagesave();
          //end
          $('#chkisselected').prop('checked', true);
          $('#txtdate')[0].value = fngetDate();

          $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

          $("#txtdate").click(function () {
              return validateDate($("#txtdate")[0].value, "#txtdate");
          });
          $("#txtdate").blur(function () {

              if ($("#txtdate")[0].value != "")
                  return validateDate($("#txtdate")[0].value, "#txtdate");
              else
                  $("#txtdate").focus();
          });
        
          fngetbatchcode("3");
          $('#ddlbatch').bind('change', function () {
              if ($(this).val() != "0") {
                  fngetStandard($('#ddlbatch option:selected').text());
              }
          });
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
      });
      function validateDate(FromDate, FieldName) {
          if (FromDate != "") {
              var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
              if (filter.test(FromDate)) {
              }
              else {
                  jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                      $(FieldName).focus();
                  });                  
              }
          }
      }
      function fnImagesave() {
          debugger;
          var button = $('#img1'), interval;
          $.ajax_upload(button,
         {
             action: 'FileHandlerStudentNotice.ashx',
             name: 'myfile',
             onSubmit: function (file, ext) {
             },
             onComplete: function (file, response) {
                 button.removeClass('hover');
                 debugger;
                 window.clearInterval(interval);
                 $('#img1').show();
                 $('#img1')[0].src = "../TeacherAssigment/Homework/" + file;
                 $('#HiddenimagePathPhoto')[0].value = "../TeacherAssigment/Homework/" + file;
                 $("#hiddenFileNameimg")[0].value = file;
             }
         });
      }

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
                          $('#ddlbatch').children('option').remove();
                        //  $("#ddlbatch").append('<option value="0">Select</option>');
                          for (var i = 0; i < msg.d.length; i++) {
                              $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                          }
                      }
                  }
                  else if (parseInt(radio) == "2") {
                      if (msg.d.length > 0 || msg.d[0] != "") {
                          $('#ddlbatchcode').children('option').remove();
                         // $("#ddlbatchcode").append('<option value="0">Select</option>');
                          for (var i = 0; i < msg.d.length; i++) {
                              $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                          }
                      }
                  }
                  else if (parseInt(radio) == "3") {
                      if (msg.d.length > 0 || msg.d[0] != "") {
                          $('#ddlbatch').children('option').remove();
                         // $("#ddlbatch").append('<option value="0">Select</option>');
                          $("#ddlbatch").append('<option value="1">ALL</option>');
                          for (var i = 0; i < msg.d.length; i++) {
                              $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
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

      function fngetStudentCode(control) {
          $.ajax({
              type: "POST",
              //                url: "../MasterPage/Default.aspx/GetStudentCode",
              //                data: "{isCondition:1}",
              url: "../Home/Announcement.aspx/GetStudentCode_Newwithstudencode",
              data: "{isCondition:24,surname:'" + control + "'}",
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
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append("<option>" + (LTrim(RTrim(loc_array[7]))).toUpperCase() + "</option>");

                            $('#ddlclass').children('option').remove();
                            $("#ddlclass").append("<option>" + (LTrim(RTrim(loc_array[6]))).toUpperCase() + "</option>");

                            $('#ddldivision').children('option').remove();
                            $("#ddldivision").append("<option>" + (LTrim(RTrim(loc_array[8]))).toUpperCase() + "</option>");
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

//      var IsActive = 0;
//      if ($('#chkisselected')[0].checked == true) {

//          IsActive = 1;
//      }
   



      debugger;
      //var notice = $('#txtnoticearea')[0].text();
     
//      function fngetdata() {
//          debugger;
//          $('#wait').show();
//          $.ajax({
//              type: "post",
//              url: "noticeentry.aspx/insertnotice",
//              data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').text() + "' , Division:'" + $('#ddldivision option:selected').text() + "' , student:'" + $('#txtapplicant')[0].value + "',IsActive:'" + IsActive + "',date:'" + $('#txtdate')[0].value + "', Notice:'" + $('#txtnoticearea').val() + "',Isupdate:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
//              contentType: "application/json;charset=utf-8",
//              dataType: "json",
//              success: function (msg) {
//                  debugger;
//                  //  if (msg.d != -100) {
//                  //  if (msg.d == 3) {

//                  if (msg.d == 1) {
//                      debugger;

//                      jAlert(' Record Inserted Successfully', 'Information Message', function (r) {
//                          $('#txtdate').focus();
//                      });
//                  }
//                  else if (msg.d == 2) {

//                      jAlert('Record Updated Successfully ', 'Information Message', function (r) {
//                      });
//                  }
//                  else {

//                      jAlert(' Record Already Exists', 'Information Message', function (r) {
//                      });
//                  }

//              },
//              error: function () {
//              }
//          });
      //        }


      function fngetdata() {
            debugger;
            var IsActive = "0";
            if ($('#txtdate')[0].value == "" || $('#txtdate')[0].value == null) {
                jAlert('Please enter date.', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            //if ($('#txtnoticearea')[0].value == "" || $('#txtnoticearea')[0].value == null) {
            //    jAlert('Please enter Notice.', 'Information Message', function (r) {
            //        $('#txtnoticearea').focus();
            //    });
            //    return;
            //}
            if (!$.trim($("#txtnoticearea").val())) {
                jAlert('Please enter Notice', 'Information Message', function (r) {
                    $('#txtnoticearea').focus();
                });
                return;
            }
            fnImagesave();           
            if ($('#chkisselected').is(':checked')) {
              
                // var IsActive = "1";
                var IsActive = "0";
            }
            else {
                //var IsActive = "1";
                var IsActive = "0";
            }
            var ListDetails = [
        $('#txtdate')[0].value,//0
        $('#ddlbatch option:selected').text(),//1
        $('#ddlclass option:selected').text(),//2
        $('#ddldivision option:selected').text(),//3
        $('#txtapplicant')[0].value,//4
        $('#txtnoticearea')[0].value,//5
         IsActive,//6
        $('input[name=Chknewupdate]:checked').val(),//7
       $('#txtsubject')[0].value,
       $('#HiddenimagePathPhoto')[0].value,//9
       $('#hiddenFileNameimg')[0].value//10       
        ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "noticeentry.aspx/insertnotice",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == 1) {
                        debugger;

                        jAlert('Record Inserted Successfully', 'Information Message', function (r) {
                            $('#txtdate').focus();
                            window.location.reload();
                        });
                    }
                    else if (msg.d == 2) {
                        jAlert('Record Updated Successfully ', 'Information Message', function (r) {
                            window.location.reload();
                        });
                    }
                    else {
                        jAlert(' Record Already Exists', 'Information Message', function (r) {
                            window.location.reload();
                        });
                    }

                },
                error: function () {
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


        function OnRadioClick(radio) {
            debugger;
            $('#tableAdd input:text,textarea').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
                //$('#img1')[0].src = "../Images/boy_100x100.jpg"
                $('#img1')[0].src = "../Images/Upload.png"
            });
            $('#HiddenimagePathPhoto')[0].value = "";
            if (radio.value == 1) {
                fngetbatchcode("3");
                $('#tableAdd').show();
                $('#tblnoticeupdate').hide();
                $('#btnsubmit')[0].value = "Submit";
                cleartext();
                $('#txtapplicant')[0].value = "ALL";
                $('#txtdate')[0].value = fngetDate();

                $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

                $("#txtdate").click(function () {
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                });
                $("#txtdate").blur(function () {

                    if ($("#txtdate")[0].value != "")
                        return validateDate($("#txtdate")[0].value, "#txtdate");
                    else
                        $("#txtdate").focus();
                });
            }
            else {
                debugger;
                $('#tblnoticeupdate').show();
                $('#btnsubmit')[0].value = "Update";
                $('#tableAdd').hide();
                getexistingnews();
            }
        }

        function getexistingnews() {
            debugger;
            $.ajax({
                type: "POST",
                url: "noticeentry.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg !== "") {
                        if (msg.d != "" && msg.d != null) {
                            $('#tblnoticeupdate').find("tr:gt(0)").remove();
                            $.each(msg.d, function (index, item) {
                                if (item.AccountId == "1") {
                                    var status = "Active";
                                }
                                else {
                                    var status = "De-Active";
                                }
                                $('#tblnoticeupdate').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + (item.Date).toUpperCase() + "</td><td align='center'>" + (item.Time).toUpperCase() + "</td><td align='center'>" + (item.Subject).toUpperCase() + "</td><td>" + (item.School).toUpperCase() + "</td><td>" + (item.Applicant).toUpperCase() + "</td><td>" + (item.Name1) + "</td><td>" + item.GRNumber + "</td><td align='center'><button type='button' class='btn btn-primary' style='width:70px' onclick='updateannouncenews(" + item.ID + ")'>Update</button></td><td align='center'><button type='button' class='btn btn-danger' style='width:70px' onclick='ConfirmDelete(" + item.ID + ")'>Delete</button></td></tr>");
                            });
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message');
                    }
                },
                error: function (msg) {
                    jAlert('Error Describe', 'Error Message');
                }
            });
        }


        function ConfirmDelete(control) {
            jConfirm("Are you sure you want to delete?", "Warning", function (r) {
                if (r) {
                    fnDelete(control);
                }
            });
        }

        function fnDelete(control) {
            debugger;

            $.ajax({
                type: "POST",
                data: "{ID:" + control + "}",
                url: "noticeentry.aspx/DeleteMssg",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Record deleted Successfully", "Message", function () {
                            getexistingnews();
                        });
                    }
                    else {
                        jAlert("Error Occured.Please try again", "Message", function () {
                            getexistingnews();
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured", "Message", function () {
                    });
                }
            });
        }

        function updateannouncenews(code) {
            debugger;
            $('#tblnoticeupdate').hide();
            $('#tableAdd').show();
            $('#rbtexisting').attr('checked', 'checked');
            $.ajax({
                type: "POST",
                url: "noticeentry.aspx/fetchdetails",
                data: "{Id:" + code + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        $('#txtdate')[0].value = msg.d[0].Date;
                       // $('#ddlbatch')[0].text = msg.d[0].Time;
                        $('#ddlbatch').children('option').remove();
                        $("#ddlbatch").append("<option value='" + msg.d[0].Time + "'>" + (msg.d[0].Time) + "</option>");

                        $('#ddlclass').children('option').remove();
                        $("#ddlclass").append("<option value='" + msg.d[0].Subject + "'>" + (msg.d[0].Subject) + "</option>");
                        //$('#ddlclass')[0].text = msg.d[0].Subject;
                       // $('#ddldivision')[0].text = msg.d[0].School;

                        $('#ddldivision').children('option').remove();
                        $("#ddldivision").append("<option value='" + msg.d[0].School + "'>" + (msg.d[0].School) + "</option>");

                        $('#txtapplicant')[0].value = msg.d[0].Applicant;
                        $('#txtnoticearea')[0].value = msg.d[0].GRNumber;
                        $('#txtsubject')[0].value = msg.d[0].Name1;
                        
                        if (msg.d[0].Imagepath != null && msg.d[0].Imagepath != "null" && msg.d[0].Imagepath != "NULL" && msg.d[0].Imagepath != "")
                            $('#img1')[0].src = msg.d[0].Imagepath;
                        $('#HiddenimagePathPhoto')[0].value = msg.d[0].Imagepath;
                        $('#hiddenFileNameimg')[0].value = msg.d[0].ImagepathF;

                        if (msg.d[0].AccountId == "1") {
                            $('#chkisselected').attr('checked', 'checked');
                        }
                        else {
                            $('#chkisselected').attr('checked', 'checked');
                        }
                        $('#btnsubmit')[0].value = "Update";
                    }
                },
                error: function () {
                    jAlert('Error Description', 'Information Message');
                }
            });
        }

        function cleartext() {
            debugger;
            $('#txtdate')[0].value = "",
            $('#ddlbatch option:selected').val(),
            //$('#ddlclass option:selected').val(),
            //$('#ddldivision option:selected').val(),
            $('#ddlclass option:selected').remove(),           
            $('#ddlclass').append('<option value="0">ALL</option>');
            $('#ddldivision option:selected').remove(),
            $('#ddldivision').append('<option value="0">ALL</option>');
            $('#txtnoticearea')[0].value = "";
            //$('#txtapplicant')[0].value = "";
            $('#txtsubject')[0].value = "";
            
      
        }
  </script>
        
        

    <input type="hidden" id="HiddenimagePathPhoto" enableviewstate="true" />
    <input type="hidden" id="hiddenFileNameimg" enableviewstate="true" /> 
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
 Mobile App >> Give Notice To Students 
</span>

 <div class="header" style="color:White;color:White;padding-left:0px;font-family:Book Antiqua">
        <center><label for="rbtnew">
            <input type="radio" value="1" id="rbtnew"  class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" checked="checked" onclick="OnRadioClick(this);"
                    name="Chknewupdate" />&nbsp;&nbsp;PREVIOUS MESSAGES</label></center>
    </div>

<table style="width: 80%; font-family:Book Antiqua" class="table table-bordered" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <input type="text" class="input-sm form-control inputText" style="width: 120px;"
                    id="txtdate" placeholder="DD/MM/YYYY" />
            </td>
            <td colspan="2" style=" font-family:Book Antiqua; font-size:large; color:Red; text-align:center;">Notice&nbsp;<span style="color:red;">*</span>
            </td>
        </tr>
         <tr>
                <td  align="right" class="Label" style="width: 44%;">
                    Section
                </td>
                <td>
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td  rowspan="3"><textarea class="input-sm" style="width: 500px; height:150px;" rows="3" id="txtnoticearea"></textarea>
                </td>
             <td rowspan="3" style="width: 275px;" align="center">
                 <img style="width: 130px; height: 130px; border: 1px dotted #1593c7;" alt="" id="img1" src="../Images/Upload.png" />
                 <input type="file" name="myfile" style="position: absolute; margin: 0px; padding: 0px; width: 220px; opacity: 0; top: 108.375px; left: -113px;" />

          </td>
            </tr>
         
            <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Standard
                </td>
                <td>
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">All</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">All</option>
                    </select>
                </td>
            </tr>
              <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Student Code
                </td>
                <td style="width: 66px; height: 31px;">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="ALL"
                        class="form-control input-sm" class="inputText" style="width: 140px" />
                </td>
                <td id="txtname" align="left" style="height: 31px">

                </td>
            </tr>

         <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                    Subject
                </td>
                <td colspan="3">
                    <input type="text" style="width: 445px;"  id="txtsubject" />
                </td>
              
            </tr>
             <tr style="display:none;">
             <td align="right" class="Label" style="width: 44%;">
                    IsActive
                </td>
                 <td>
                <input type="checkbox" id="chkisselected" name="active"/>
            </td>
             <td align="left" style="height: 31px">

                </td>
            </tr>
     
          
              <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                 
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" onclick="getdeatils();"
                        disabled="disabled" />--%>
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="window.location='../Home/noticeentry.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>

        </table>
          <table id="tblnoticeupdate" class="table table-bordered" style="display: none; font-family:Book Antiqua">
        <tr style="color:Blue">
            <td align="center">
                Sr.no
            </td>
            <td align="center">
                Date
            </td>
            <td align="center">
                Section
            </td>
            <td align="center">
                Standard
            </td>
            <td align="center">
                Division
            </td>
            <td align="center">
                StudentCode
            </td>
               <td align="center">
                Subject
            </td>
             <td align="center" style="width:200px; height:30px;">
                Notice
            </td>
            <td align="center">
                Update
            </td>
            <td>
            Delete
            </td>
        </tr>
    </table>
</asp:Content>

