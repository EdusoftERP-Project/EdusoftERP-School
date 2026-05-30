<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffUserIDPassword.aspx.cs" Inherits="HR_StaffUserIDPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <!-- SweetAlert2 CSS -->
<link href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css" rel="stylesheet">
<!-- SweetAlert2 JS -->
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.all.min.js"></script>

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
           .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }

.table table-bordered
{
            font-family:Book Antiqua;
        }

    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />

<%--=====================================================================================JavaScript===================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        var username = '<%=Session["UserName"] %>';
        if (username.toLowerCase() !== "superadmin") {
            // Hide Change Password header
            $("#autoTable tr th:last, #autoTable tr td:last").hide();
        }
        GetPostList();
        GetDepartment();
        $('#wait').hide();

        $('#txtName').bind('keyup', function (e) {
            fnStaffDetails($('#txtName'));
        });
        $('#chkselectall').bind('change', function (e) {
            var a;
            var cnt = $('input[class="checkbox1"]:checked').length;
            if ($("#chkselectall").is(':checked')) {
                $('input[class="checkbox1"]').attr("checked", "checked");

            }
            else {
                $('input[class="checkbox1"]').attr("checked", false);
            }
        }); 

    });

     function GetPostList() {

            $.ajax({
                type: "POST",
                data: "{}",
                //url: "Interview.aspx/GetDepartment",
                url: "StaffUserIDPassword.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlPost").append("<option value='YYY'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        // $("#ddlPost").append("<option value='" + obj.GroupName + "'>" + obj.GroupName + "</option>");
                        $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }

        function GetDepartment() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StaffUserIDPassword.aspx/GetDepartment",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlDept").append("<option value='YYY'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlDept").append("<option value='" + obj.Department + "'>" + obj.Department + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                    });
                }
            });
        }

        function fnStaffDetails(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StaffUserIDPassword.aspx/GetStaffName",
                data: "{Name:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#StaffID')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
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

        function Clear() {
            $("#txtName")[0].value = "";
            $("#StaffID")[0].value = "";
        }

        function getStaffData() {
            debugger;
            $('#wait').show();

          $.ajax({
              type: "POST",
              url: "StaffUserIDPassword.aspx/getStaffData",
              data: "{ID:'" + $('#StaffID')[0].value + "',Post:'" + $('#ddlPost option:selected').text() + "',Department:'" + $('#ddlDept option:selected').text() + "'}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg.d.length > 0) {
                      deleteRow("autoTable");
                      $('#wait').hide();

                      addTableRow($('#autoTable'), msg);
                  }
                  else {
                      jAlert('Record not found', 'Information Message', function (r) {
                          $('#wait').hide();

                      });
                  }
              },
              error: function (msg) {
                  jAlert('Error Occured.Please Try again.', 'Error Message', function (r) {
                      $('#wait').hide();

                  });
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

//      function addTableRow(jQtable, msg) {
//          debugger;
//          $('#btnaddmobile').css('display', 'inline');
//          $('#btnaddemail').css('display', 'inline');
//          $('#btnmoti').show();
//          jQtable.each(function () {
//              var $table = $(this);
//              var n = $('tr:last td', this).length + 1;
//              var srno = 1;
//              for (var z = 0; z < msg.d.length; z++) {
//                  var tds;
//                  if (((z + 1) % 2) === 0)
//                      tds = "<tr class='odd'>";
//                  else
//                      tds = "<tr class='even'>";
//                  for (var i = 0; i < n; i++) {
//                      switch (i) {
//                          case 0:
//                              tds += "<td style='width:5%;'align='center'>";
//                              tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + srno + " id='chk_" + srno + "' value='' /> ";
//                              tds += "<input type='hidden' id='hiddenphn_" + srno + "' value='" + msg.d[z].ContactNo + "' enableviewstate='true' />"
//                              tds += "<input type='hidden' id='hiddenchat_" + srno + "' value='" + msg.d[z].Email + "' enableviewstate='true' />"
//                              tds += "<td style='width:10%;'align='center' >";
//                              tds += srno;
//                              tds += "</td>";
//                              srno++;
//                              break;
////                          case 1:
////                              tds += "<td style='width:10%;'align='center' >";
////                              tds += msg.d[z].Applicant;
////                              tds += "</td>";
////                              break;
//                          case 2:
//                              tds += "<td style='width:30%;'align='left' >";
//                              tds += msg.d[z].Name;
//                              tds += "</td>";
//                              break;
//                          case 3:
//                              tds += "<td style='width:15%;'align='left' >";
//                              tds += msg.d[z].GroupName;
//                              tds += "</td>";
//                              break;
//                          case 4:
//                              tds += "<td style='width:15%;'align='center' >";
//                              tds += msg.d[z].UserName;
//                              tds += "</td>";
//                              break;
//                          case 5:
//                              tds += "<td style='width:15%; text-transform:none;'align='center' >";
//                              tds += msg.d[z].Password;
//                              tds += "</td>";
//                              break;
//                          case 6:
//                              tds += "<td style='width:15%; text-transform:none;'align='center' >";
//                              tds += msg.d[z].Email;
//                              tds += "</td>";
//                              break;
//                          case 7:
//                              tds += "<td style='width:15%;'align='center' >";
//                              tds += msg.d[z].ContactNo;
//                              tds += "</td>";
//                              break;
//                      }
//                  }
//                  tds += '</tr>';

//                  if ($('tbody', this).length > 0)
//                      $('tbody', this).append(tds);
//                  else
//                      $(this).append(tds);
//              }
//          });
//      }


    function addTableRow(jQtable, msg) {


        jQtable.each(function () {
            var $table = $(this);
            var srno = 1;

            for (var z = 0; z < msg.d.length; z++) {
                var safePassword = $('<div>').text(msg.d[z].Password.trim()).html();
                var safeUserId = $('<div>').text(msg.d[z].UserName).html();
                var email = msg.d[z].Email; // store email here

                var row = "<tr>";

                // Checkbox + Sr No
                row += "<td align='center'><input type='checkbox' class='checkbox1'data-email='" + email + "' /></td>";
                row += "<td align='center'>" + srno + "</td>";
                row += "<td align='left'>" + msg.d[z].Name + "</td>";
                row += "<td align='left'>" + msg.d[z].GroupName + "</td>";
                row += "<td align='center' class='userIdCell' data-userid='" + safeUserId + "'>" + safeUserId + "</td>";
                row += "<td align='center'>" +
                    "<span class='pwdText' style='text-transform:none!important;'>" + safePassword + "</span>" +
                    "<input type='text' class='form-control pwdInput' value='" + safePassword + "' " +
                    "style='display:none; width:120px; text-transform:none!important;' />" +
                    "</td>";

                // Change Password column - only for Superadmin
                var username = '<%= Session["UserName"] != null ? Session["UserName"].ToString() : "" %>';

                   if (username.toLowerCase() === "superadmin") {
                       row += "<td align='center'>" +
                           "<button type='button' class='btn btn-sm btn-primary btnEdit'>Edit</button> " +
                           "<button type='button' class='btn btn-sm btn-success btnSave' style='display:none;'>Save</button> " +
                           "<button type='button' class='btn btn-sm btn-secondary btnCancel' style='display:none;'>Cancel</button>" +
                           "</td>";
                   }

                   row += "</tr>";
                   srno++;

                   if ($('tbody', this).length > 0)
                       $('tbody', this).append(row);
                   else
                       $(this).append(row);
               }
           });

        bindEditEvents();
        // ✅ Show the SEND E-MAIL button
        $('#btnmoti').show();
    }



    function bindEditEvents() {
        // Edit button
        $(".btnEdit").off().on("click", function () {
            var row = $(this).closest("tr");
            // Get trimmed password from display text
            var trimmedPassword = row.find(".pwdText").text().trim();

            // Set the input value to the trimmed password
            row.find(".pwdInput").val(trimmedPassword);
            row.find(".pwdText").hide();
            row.find(".pwdInput").show().focus();
            row.find(".btnEdit").hide();
            row.find(".btnSave, .btnCancel").show();
        });

        // Cancel button
        $(".btnCancel").off().on("click", function () {
            var row = $(this).closest("tr");
            row.find(".pwdInput").hide();
            row.find(".pwdText").show();
            row.find(".btnSave, .btnCancel").hide();
            row.find(".btnEdit").show();
        });

        // Save button
        $(".btnSave").off().on("click", function () {
            var row = $(this).closest("tr");
            var newPassword = row.find(".pwdInput").val().trim();
            var oldPassword = row.find(".pwdText").text().trim();
            var userId = row.find(".userIdCell").data("userid"); // ✅ safer than eq(4)

            // ❌ Prevent blank passwords
            if (newPassword === "") {
                Swal.fire({
                    icon: 'warning',
                    title: 'Oops!',
                    text: 'Password cannot be empty!',
                    timer: 2000,
                    showConfirmButton: true
                });
                return;
            }

            // ❌ Prevent saving same password again
            if (newPassword === oldPassword) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Oops!',
                    text: 'New password cannot be same as old password!',
                    timer: 2000,
                    showConfirmButton: true
                });
                return;
            }


            $.ajax({
                type: "POST",
                url: "StaffUserIDPassword.aspx/UpdatePassword",
                data: JSON.stringify({ userId: userId, newPassword: newPassword }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d === "OK") {
                        row.find(".pwdText").text(newPassword).show();
                        row.find(".pwdInput").hide();
                        row.find(".btnSave, .btnCancel").hide();
                        row.find(".btnEdit").show();
                        // ✅ SweetAlert popup
                        Swal.fire({
                            icon: 'success',
                            title: 'Success!',
                            text: 'Password updated successfully!',
                            timer: 2000,
                            showConfirmButton: true
                        });
                    } else {
                        Swal.fire({
                            icon: 'error',
                            title: 'Error',
                            text: 'Error updating password!',
                            showConfirmButton: true
                        });
                    }
                },
                error: function (xhr) {
                    console.error(xhr.responseText);
                    Swal.fire({
                        icon: 'error',
                        title: 'Server Error',
                        text: xhr.responseText,
                        showConfirmButton: true
                    });
                }
            });
        });
    }


      function addmobile(tableID, isCheck) {
          try {
              debugger;
              var table = document.getElementById(tableID);
              var rowCount = table.rows.length;
              var phn = "";
              for (var i = 1; i < rowCount; i++) {
                  var row = table.rows[i];
                  if (isCheck == 1) {
                      var chkbox = row.cells[0].childNodes[0];
                      if (null != chkbox && true == chkbox.checked) {
                          var array = chkbox.id.split("_");
                          var phnid = "#hiddenphn_" + array[1];
                          var phoneno = $(phnid)[0].value;
                          if (phn == "")
                              phn = phoneno;
                          else {
                              if (phoneno != "0")
                                  phn = phn + "," + phoneno;
                          }
                          //  phn=phn+"|"+
                          //  table.addmobile(i);
                          // rowCount--;
                          // i--;
                      }
                  }
                  //else {
                  //    table.addmobile(i);
                  //rowCount--;
                  //  i--;
                  // }
              }
              if (phn == "" || phn == "0") {
                  jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                  });
              }
              else {
                  debugger;
                  $.ajax({
                      type: "POST",
                      url: "StaffUserIDPassword.aspx/addTOSessionMobile",
                      data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                      contentType: "application/json; charset=utf-8",
                      dataType: "json",
                      success: function (msg) {
                          if (msg.d[0] == "100")
                              jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
                              });
                          else
                              fnGetPage();

                          //window.open("../SMS/Send_SMS.aspx");
                      },
                      error: function () {
                          debugger;
                          jAlert('Loading Error', 'Error Message', function (r) {
                          });
                      }
                  });
                  //replace text
                  // CheckCellValue(tableID);
              }

          } catch (e) {
              alert(e);
          }
      }      
    function motichatting(tableID, isCheck) {
        $('#wait').show();
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var emails = [];

            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = row.cells[0].childNodes[0];
                    if (chkbox && chkbox.checked) {
                        var email = chkbox.getAttribute("data-email");
                        if (email) emails.push(email.trim());
                    }
                }
            }

            if (emails.length === 0) {
                jAlert('Please Insert Staff Email ID/Valid Email ID', 'Alert', function (r) {
                    $('#wait').hide();
                });
                return;
            }

            var moti_l = emails.join(",");

            $.ajax({
                type: "POST",
                url: "StaffUserIDPassword.aspx/SendMail",
                data: JSON.stringify({ StaffEmailID: moti_l }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == 143) {
                        jAlert('Email Sent Successfully', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                    else if (msg.d == -1) {
                        jAlert('Something is missing', 'Alert', function (r) {
                            $('#wait').hide();
                        });
                    }
                    else {
                        jAlert('Sorry Technical Issue. Please contact administrator', 'Alert', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (xhr) {
                    $('#wait').hide();
                    console.error(xhr.responseText);
                    jAlert('Loading Error: ' + xhr.responseText, 'Error Message');
                }
            });

        } catch (e) {
            $('#wait').hide();
            alert(e);
        }
    }


</script>

    <%--  -------------------------------  aryan_new_code---------------------------------------------%>
    
 <script>
     function onRadioClick(value) {
         if (value === "student") {
             document.getElementById("studentDiv").style.display = "block";
             document.getElementById("staffDiv").style.display = "none";
         } else if (value === "staff") {
             document.getElementById("staffDiv").style.display = "block";
             document.getElementById("studentDiv").style.display = "none";
         }
     }

     // Example placeholder functions
     function searchStudent() {
         let code = document.getElementById("txtStudent").value;
         alert("Searching Student: " + code);
     }

     function searchStaff() {
         let code = document.getElementById("txtStaff").value;
         alert("Searching Staff: " + code);
     }
 </script>
    
    
    
<%--    ------------------------------------------------aryan_new_code-- ------------------------------------------%>




<%--=================================================================================HTML===============================================================--%>

<input type="hidden" id="StaffID" />
     <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
 <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator >> Staff User ID & Password </span>--%>
     <div class="form">

<!-- Staff Div -->
<div id="staffDiv" style="margin-top:20px; font-family:Book Antiqua; font-size:16px;">
         <table style="width: 100%; font-family:Book Antiqua" class="table table-bordered" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 40%;">
                Department
            </td>
            <td style="width: 60%;">
                <select id="ddlDept" class="form-control input-sm" style="width: 225px;">
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Designation
            </td>
            <td >
                <select id="ddlPost" class="form-control input-sm" style="width: 225px;">
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right;padding-right: 10px;">
                Staff Name
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName" value='YYY'/>
            </td>
        </tr>
        <tr>
            <td colspan="2" style="text-align: left;padding-left: 530px;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" onclick="getStaffData();"/>
                <input type="button" class="btn btn-danger  btn-sm" id="btnclear" value="CLEAR"  onclick="location.reload();" />
                <input type="button" class="btn btn-success  btn-sm" id="btnexit" value="EXIT"  onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
     
    </table>
   

    <table style="width: 100%; font-family:Book Antiqua" class="table table-bordered" id="autoTable" align="center" border="0">
    <tr>
        <td style="width: 5%;" align="center"><input id="chkselectall" type="checkbox" /></td>
        <td align="center" style="color:Blue;">Sr. No</td>
        <td align="left" style="color:Blue;">Staff Name</td>
        <td align="left" style="color:Blue;">Designation</td>
        <td align="center" style="color:Blue;">User ID</td>
        <td align="center" style="color:Blue;">Password</td>
        <td align="center" style="color:Blue;">Change Password</td>
    </tr>
</table>
    </div>
       <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%;
        z-index: 9;">
        <table style="width: 100%;">
            <tr>               
                <td class="Label" align="center" style="width: 50%;">                 
                     <input class="button btn btn-success glow-on-hover" style="display: none;" id="btnmoti"  value="SEND E-MAIL" type="button"
                        onclick="motichatting('autoTable', 1);" />  
                </td>
            </tr>             
        </table>
    </div>
    <div align="center" id="wait" style="display: none;">
        <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>

</asp:Content>

