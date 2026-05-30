<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DeleteExamRelatedData.aspx.cs" Inherits="Examination_DeleteExamRelatedData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            debugger;
            $('#OtpDiv').hide();
            fngetbatchcode("3");

            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    debugger;
                    fnget_standard_for_coursemaster();

                }

            });

            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetall(0);
                }
            });

        });


            function fnget_standard_for_coursemaster() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "subject_master_update.aspx/fnget_standard_for_coursemaster",

                    data: "{ batchcode:'" + $('#ddlbatch option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#ddlclass").empty();
                        $("#ddlclass").append("<option value='0'>SELECT</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
        }

        function fngetsem_() {
            debugger;
            $.ajax({
                type: "POST",
                url: "../Examination/MarksEntry.aspx/fngetsem_",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlsemester').children('option').remove();
                        $("#ddlsemester").append("<option value='0' >YYY</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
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


        function fndeletedataCourse() {
            debugger;
            const userOtp = getOtp();

            if (userOtp.length < 6) {
                alert("Please enter complete OTP");
                return;
            }


            $.ajax({
                type: "POST",
                url: "DeleteExamRelatedData.aspx/DataCourse",
                data: "{Standerd:'" + $('#ddlclass option:selected').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "',month:'" + $('#monthSelect option:selected').val() + "',StudentCode:'" + $('#txtStudentCode').text() + "',Condition:'" + $('#hiddenValue').val() + "',Otp:'" + userOtp+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == '0') {
                        /* alert("Incorrect OTP! Please try again.");*/
                        clearAllInputs();
                        jAlert("Incorrect OTP! Please try again.", 'Message', function (r) {
                            $('#OtpDiv').hide();
                        });
                        return;
                    } else {
                        $('#OtpDiv').hide();
                        jAlert(msg.d, 'Message', function (r) {
                           
                        });
                    }
                  
                },
                error: function (msg) {
                    jAlert('Please contact the Administrator.', 'Error Message', function (r) {
                        $('#OtpDiv').hide();
                    });
                }


            });
        }

        function GetSendOTP() {
            debugger;
           
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "DeleteExamRelatedData.aspx/GetSendOTP",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#wait').hide();
                    debugger;
                    if (msg.d == '143') {
                        $('#wait').hide();
                        clearAllInputs();
                            $('#OtpDiv').show();
                    } else {
                        jAlert('Please contact the Administrator.', 'Error Message', function (r) {
                            $('#OtpDiv').hide();
                      
                        });
                    }
                  
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Please contact the Administrator.', 'Error Message', function (r) {
                        $('#OtpDiv').hide();
                    });
                }


            });
        }

        function fngetall(av) {
            debugger;
            $('#Button1').hide();
            $('#Button2').hide();
            $('#Button3').hide();
            $('#Button4').hide();
            $('#Button5').hide();
            $('#Button6').hide();
            $('#Button7').hide();

            $('#semdiv').hide();
            $('#monthDiv').hide();
            $('#codediv').hide();
            if (av == 0) {
                $('#Button1').show();
                $('#Button2').show();
                $('#Button3').show();
                $('#txtalert').css('color', 'black');
                $('#txtalert').text('What do you Want To Delete ' + $('#ddlclass option:selected').text() + '  Standard??');
                document.getElementById("overlay").style.display = "flex";
            }
            else if (av == 1) {
                $('#Button4').show();
                $('#Button5').show();
                $('#txtalert').css('color', 'red');
                $('#hiddenValue').val('Subject');
                $('#txtalert').text('Are you sure you want to delete the Subject Master of  ' + $('#ddlclass option:selected').text() + '  Standard?? ');
            }
            else if (av == 1) {
                $('#Button4').show();
                $('#Button5').show();
                $('#txtalert').css('color', 'red');
                $('#txtalert').text('Please enter OTP.');
            }
            else if (av == 1) {
                $('#Button4').show();
                $('#Button5').show();
                $('#txtalert').css('color', 'Blue');
                $('#txtalert').text('Please enter OTP.');
            }

            else if (av == 4) {
                GetSendOTP();
                closeOverlay();
               // $('#OtpDiv').show();
            }

            else if (av == 2) {
                $('#semdiv').show();
                $('#codediv').show();
                $('#Button6').show();
                fngetsem_();
                $('#txtalert').css('color', 'Blue');
                $('#txtalert').text('');
            }
            else if (av == 6) {
                $('#Button4').show();
                $('#Button5').show();
                $('#txtalert').css('color', 'red');
                $('#hiddenValue').val('Marks');
                $('#txtalert').text('Are you sure you want to delete the student Marks  of  ' + $('#ddlclass option:selected').text() + '  Standard??');
            }
            else if (av == 3) {
                $('#monthDiv').show();
                $('#codediv').show();
                $('#Button7').show();
                $('#txtalert').css('color', 'Blue');
                $('#txtalert').text('');
            }
            else if (av == 7) {
                $('#Button4').show();
                $('#Button5').show();
                $('#txtalert').css('color', 'red');
                $('#hiddenValue').val('Attendence');
                $('#txtalert').text('Are you sure you want to delete the student attendance of Standard' + $('#ddlclass option:selected').text() + '  ?  <br> ');
            }
        }

        function fnGreesheet() {
            fngetall(0);
        }
     

        function closeOverlay() {
            document.getElementById("overlay").style.display = "none";
        }



        function handleInput(el) {
            const val = el.value;
            // Allow only digits 0-9
            if (!/^\d$/.test(val)) {
                el.value = "";
                return;
            }
            // Move to next input if exists
            if (el.nextElementSibling && el.nextElementSibling.tagName === 'INPUT') {
                el.nextElementSibling.focus();
            }
        }

        function handleKeyDown(e, el) {
            if (e.key === "Backspace" && !el.value) {
                // Move focus to previous input if exists on backspace when empty
                if (el.previousElementSibling && el.previousElementSibling.tagName === 'INPUT') {
                    el.previousElementSibling.focus();
                }
            }
        }

        function getOtp() {
            const inputs = document.querySelectorAll('#OtpDiv input[type="text"]');
            let otp = "";
            inputs.forEach(input => otp += input.value);
            return otp;
        }

        function clearAllInputs() {
            const inputs = document.querySelectorAll("input[type='text']");
            inputs.forEach(input => {
                input.value = "";
            });
        }
    </script>
    <style>

#overlay1 {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
  display: none;
  justify-content: center;
  align-items: center;
}

.alert-box {
  background-color: white;
  padding: 20px;
  border-radius: 5px;
  text-align: center;
}

.close-btn {
  position: absolute;
  top: 8px;
  right: 12px;
  font-size: 26px;
  font-weight: bold;
  cursor: pointer;
  color: black;
}
.close-btn:hover {
  color: red;
}

button {
  margin: 10px;
  padding: 10px 20px;
  border: none;
  color: white;
  cursor: pointer;
}

button:nth-of-type(2) {
  background-color: #f44336;
}

button:nth-of-type(1) {
  background-color: #4CAF50;
}


   #overlay {
      position: fixed;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background-color: rgba(0, 0, 0, 0.5);
      display: none;
      justify-content: center;
      align-items: center;
    }

    .alert-box {
      background-color: white;
      padding: 20px;
      border-radius: 5px;
      text-align: center;
    }

    button {
      margin: 10px;
      padding: 10px 20px;
      background-color: #4CAF50;
      border: none;
      color: white;
     /* cursor: pointer;*/
    }

    button:nth-of-type(2) {
      background-color: #f44336;
    }

          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    .style1
    {
        font-size: small;
        color: #000000;
        font-weight: 500;
        font-family: Verdana;
        font-style: normal;
        line-height: normal;
        font-variant: normal;
        text-transform: none;
        height: 20px;
    }
    </style>
      <input type="hidden" value="0"  id="hiddenValue" enableviewstate="true" />
    <table width="50%" id="table1" class="data-table" style="width:50%;">
        <tr class="header"> <td colspan="4" align="center"><b> DELETE ALL MASTER AND MARKS TO STANDARD</b></td></tr>
        <tr>
            <td class="Label" align="right" style="width: 35%;">Section&nbsp;
            </td>
            <td style="width: 15%;">

                <select id="ddlbatch" style="width: 134px;">
                    <option value="0">Select</option>
                </select>
            </td>
            <td class="Label" align="right">Standard&nbsp;&nbsp;
            </td>
            <td class="Label" align="left">
                <select id="ddlclass" style="width: 135px;" class="form-control input-sm">
                    <option value="0">Select</option>
                </select>
            </td>
        </tr>
        <tr> <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    
                    <input style="display:none" class="button" id="btndownload" value="Download" type="button" disabled="disabled"
                        onclick="fndownload();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td></tr>


    </table>


    <div id="overlay" class="overlay" style="display: none;">
    <div class="alert-box" style="position: relative;">
         <span class="close-btn" onclick="closeOverlay()">×</span>
      <p style="font-size: 20px; color: black;" id="txtalert">Do you want to delete?</p>

         <div id="semdiv" style="display: flex; align-items: center; margin: 10px 0;">
      <label for="selectOption" style="width: 150px; font-weight: bold; color: black;">Semester :</label>
      <select id="ddlsemester" class="form-control input-sm" style="flex: 1;  font-size: 16px;">
        <option value="0">YYY</option></select>
    </div>


        <div id="monthDiv" style="display: flex; align-items: center; margin: 10px 0;">
  <label for="monthSelect" style="width: 150px; font-weight: bold; color: black;">Select Month:</label>
  <select id="monthSelect" class="form-control input-sm"  style="flex: 1; font-size: 16px;">
    <option value="0">YYY</option>
    <option value="01">January</option>
    <option value="02">February</option>
    <option value="03">March</option>
    <option value="04">April</option>
    <option value="05">May</option>
    <option value="06">June</option>
    <option value="07">July</option>
    <option value="08">August</option>
    <option value="09">September</option>
    <option value="10">October</option>
    <option value="11">November</option>
    <option value="12">December</option>
  </select>
</div>




        <div id="codediv" style="display: flex; align-items: center; margin: 10px 0;">
      <label for="inputText"  style="width: 150px; font-weight: bold; color: black;">Student For :</label>
      <input type="text" class="form-control input-sm" id="txtStudentCode" placeholder="YYY" style="flex: 1; padding: 8px; font-size: 16px;" />
    </div>


   
       

          <button class="btn btn-primary" id="Button1" value="Submit" type="button" onclick="fngetall(1);" style="background-color: #f56161;">Subject Master</button>
        <button class="btn btn-primary" id="Button2" value="Submit" type="button" onclick="fngetall(2);" style="background-color: #3b7df1;">Student Marks</button>
         <button class="btn btn-primary" id="Button3" value="Submit" type="button" onclick="fngetall(3);" style="background-color: #2fd32f;">Student Attendence</button>
         <button class="btn btn-primary" id="Button4" value="Submit" type="button" onclick="fngetall(4);" style="background-color: red;">Yes</button>
         <button class="btn btn-primary" id="Button5" value="Submit" type="button" onclick="fngetall(5);" style="background-color: Green;">No</button>
         <button class="btn btn-primary" id="Button6" value="Submit" type="button" onclick="fngetall(6);" style="background-color: Green;">Submit</button>
         <button class="btn btn-primary" id="Button7" value="Submit" type="button" onclick="fngetall(7);" style="background-color: Green;">Submit</button>
   
    </div>
  </div>













<div id="OtpDiv" style="background: #7f7caf; padding: 30px; border-radius: 10px; width: 350px; margin: auto; color: white; font-family: Arial, sans-serif; text-align: center;">
  <div style="margin-bottom: 15px;">
    <div style="background: white; width: 50px; height: 50px; margin: auto; border-radius: 50%; display: flex; align-items: center; justify-content: center; margin-bottom: 10px;">
      <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" fill="#6c63ff" viewBox="0 0 24 24"><path d="M20 4H4a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2V6a2 2 0 0 0-2-2zm0 2v.511l-8 5.11-8-5.11V6h16zM4 18V8.311l7.447 4.755a1 1 0 0 0 1.106 0L20 8.311V18H4z"/></svg>
    </div>
    <h2 style="margin: 0; font-weight: bold;">Verify Your Email</h2>
    <p style="margin-top: 5px; font-size: 14px; color: #e0e4ff;">
      Please Enter The Verification Code <br>
    </p>
  </div>

  <div style="display: flex; justify-content: center; gap: 10px; margin-bottom: 20px;">
    <input type="text" maxlength="1" inputmode="numeric" style="width: 40px; height: 40px; font-size: 20px; text-align: center; border-radius: 6px; border: none; outline: none;color: black;" oninput="handleInput(this)" onkeydown="handleKeyDown(event, this)" />
    <input type="text" maxlength="1" inputmode="numeric" style="width: 40px; height: 40px; font-size: 20px; text-align: center; border-radius: 6px; border: none; outline: none;color: black;" oninput="handleInput(this)" onkeydown="handleKeyDown(event, this)" />
    <input type="text" maxlength="1" inputmode="numeric" style="width: 40px; height: 40px; font-size: 20px; text-align: center; border-radius: 6px; border: none; outline: none;color: black;" oninput="handleInput(this)" onkeydown="handleKeyDown(event, this)" />
     <input type="text" maxlength="1" inputmode="numeric" style="width: 40px; height: 40px; font-size: 20px; text-align: center; border-radius: 6px; border: none; outline: none;color: black;" oninput="handleInput(this)" onkeydown="handleKeyDown(event, this)" />
     <input type="text" maxlength="1" inputmode="numeric" style="width: 40px; height: 40px; font-size: 20px; text-align: center; border-radius: 6px; border: none; outline: none;color: black;" oninput="handleInput(this)" onkeydown="handleKeyDown(event, this)" />
     <input type="text" maxlength="1" inputmode="numeric" style="width: 40px; height: 40px; font-size: 20px; text-align: center; border-radius: 6px; border: none; outline: none;color: black;" oninput="handleInput(this)" onkeydown="handleKeyDown(event, this)" />
  </div>

  <input style="background-color: #39c1b3; border: none; text-align:center;padding: 12px 0; width: 100%; border-radius: 8px; color: white; font-weight: bold; font-size: 16px; cursor: pointer; box-shadow: 0 4px 8px rgba(108, 99, 255, 0.4);" onclick="fndeletedataCourse();" value="Confirm"/>

 
</div>


</asp:Content>

