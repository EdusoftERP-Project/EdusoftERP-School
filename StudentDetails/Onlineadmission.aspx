 <%@ Page Language="C#" AutoEventWireup="true" CodeFile="Onlineadmission.aspx.cs" Inherits="StudentDetails_ApplicantDetails" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registration Form</title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta http-equiv="X-UA-Compatible" content="ie=edge" />
      <link rel="stylesheet" href="style.css" />
</head>
<body>

    <form id="form1" runat="server" class="form">
       <input type="hidden" id="hiddenStudentID" value="<%= Session["StudentID"]%>" />
        <input type="hidden" id="hiddenMobile" value="<%= Session["Mobile"]%>" />
        <input type="hidden" id="hiddenEmailID" value="<%= Session["EmailID"]%>" />
        <input type="hidden" id="hiddenclass_name" value="<%= Session["class_name"]%>" />
        <input type="hidden" id="hiddenclass_ID" value="<%= Session["class_ID"]%>" />
<input type="hidden" id="ApplicantPhoto" />
<input type="hidden" id="FamilyPhoto" />
<input type="hidden" id="BirthCertificate" />
<input type="hidden" id="ClassCertificate" />
<input type="hidden" id="DisabilityCertificate" />
<input type="hidden" id="AadharcardCertificate" />
<input type="hidden" id="FileAfileIdentityp" />
<input type="hidden" id="FileAddressProof" />
<input type="hidden" id="parentaadhar" />
<input type="hidden" id="parentaadharback" />
<input type="hidden" id="studentaadharf" />
<input type="hidden" id="studentaadharback" />
            <section class="container">
                
       <header><h2  style="color: #2213ca;">ONLINE ADMISSION PROCESS</h2></header>
   
   <br>
   <span style="color:blue"><b>Student's Information</b></span><%--:  <span style="color:Red; padding-left:30px;">Note: Student Name Must Be As Per Birth Certificate. </span>--%>
  <div class="input-box" >
          <label>Applied In Class</label>
                <div class="select-box" style="background-color:#a5a5a5;">
                  <select class="form-control input-sm" id="ddlClass" disabled="true">
</select>
            </div>
            </div>  
                <div class="column">
        <div class="input-box">
          <label>Student's Name</label>
          <input id="txtName" type="text" placeholder="Enter Student's Name"  />
        </div>
     <div class="input-box" style=" display:none;">
          <label>Student's Name</label>
          <input id="txtMName" type="text" placeholder="Enter Middle Name"  />
        </div>
                <div class="input-box">
          <label> SurName</label>
          <input id="txtLName" type="text" placeholder="Enter SurName"   />
        </div>
   </div>

                 <div class="column">
    <div class="input-box">
          <label>Gender</label>
                <div class="select-box">
                   <select id="ddlGen">
                <option value="0">Select</option>
                <option value="Male">Male</option>
                <option value="Female">Female</option>
                 <option value="Others">Others</option>
              </select>
            </div>
            </div>                
                <div class="input-box">
          <label> Birth Date</label>
           <input type="text" id="txtDate" class="form-control input-sm" placeholder="DD/MM/YYYY" maxlength="10"   />
        </div>
   </div>
                 
    
          <div class="column">
          <div class="input-box">
          <label>Blood Group</label>       
                <div class="select-box">
                    <select class="form-control input-sm" id='ddlBlood'>                           
                        </select>
            </div>
            </div>

           <div class="input-box">
            <label>Aadhar Card No</label>
                    <input id="txtAadhar" class="form-control input-sm"  onfocus="DoFocus(this);"  placeholder="Aadhar Card Number" maxlength="14" />  
               
          </div>
           </div>
           
         
            <div class="input-box">
          <label>Nationality</label>
        </div>
                  <div class="radio-box">
                        <input type="radio" name="nation" onclick="fnradiopaymentIndian(this)"  value="1" checked /><span style="display:inline;">Indian &nbsp;&nbsp;&nbsp;</span><br />
                        <input type="radio" name="nation" onclick="fnradiopaymentIndian(this)" value="2"  style="display:inline;"/><span style="display:inline;">Other</span>
                 </div>

        <div class="input-box">
               <label>Enrollment No</label>
                 
                      <%--<input type="text" id="txtEnrollment" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" placeholder="Enrollment No." class="input100" maxlength="14" />--%>

                   <input id="txtEnrollment" onfocus="DoFocus(this);" class="form-control input-sm"  placeholder="Enrollment No." class="input100" maxlength="19" />

                </div>          
         
             <%--<div class="input-box">
          <label>Email Address</label>
          <input  id="txtemail" type="text" placeholder="Enter Email Address" autocomplete="off" required />                  
        </div>--%>
              <div class="input-box">
          <label>Previous School Attended? *</label>
        </div>
                   <div class="radio-box">
                        <input type='radio' id="IsSchoolpYes" name='School' onclick="moti(this)" value='1' />YES &nbsp;&nbsp;
                        <input type='radio' id="IsSchoolpNo" name='School' onclick="moti(this)" value='0' checked />NO
          </div>

             <div class="input-box" id="txtSchoolYes">
               
                        <label> Previous School Name.</label>
                 <input type="text" id="txtPreSchool" class="form-control input-sm"  placeholder="Previous School Name " />
                  </div>
                <br>


                <span style="color:blue"><b>Are Sibling Studying In This School : *</b></span>
                     <div class="input-box">
          <label>Sibling Studying Here.</label>
        </div>
                   <div class="radio-box">
                      <input type='radio' id="BrotherYes" name='Brother' onclick="moti1(this)" value='0' />YES &nbsp;&nbsp;   
                       <input type='radio' id="BrotherNo" name='Brother' onclick="moti1(this)" value='3' checked />NO                                     
                  </div>                
           
                

      <div class="column" id="brosister">
      <div class="input-box">
          <label> Sibling1 Studying In Which Class</label>
             <input type="text" id="ddlBrother" class="form-control input-sm" placeholder="Enter Class" maxlength="12" />
        </div>
      <div class="input-box">
          <label>  Sibling2 Studying In Which Class  </label>
         <input type="text" id="ddlSis" class="form-control input-sm" placeholder="Enter Class" maxlength="12" />    
        </div>
     <div class="input-box">
         <label> Sibling3 Studying In Which Class</label>
                   
                       <input type="text" id="ddlSibling3class" class="form-control input-sm" placeholder="Enter Class" maxlength="12" />           
                 </div> 
            </div>

        <div class="column" id="brosister1">
                <div class="input-box">
          <label>  Sibling1 Name</label>
                   
                       <input type="text" id="txtbrothername" class="form-control input-sm" placeholder="Sibling1 Name" />
    </div> 

 <div class="input-box">
          <label>   Sibling2 Name  </label>
       <input type="text" id="txtsistername" class="form-control input-sm" placeholder=" Sibling2 Name"  />
            </div> 
             <div class="input-box">
          <label>   Sibling3 Name  </label>
                    <input type="text" id="txtSibling3name" class="form-control input-sm" placeholder=" Sibling3 Name"  />   
                </div> 
                            
                 </div>     
   <br>
        <span style="color:blue"><b>Parent's Information :</b></span>
  
              
          <div class="input-box">
                  <label>Father  Name</label>
                     <input type="text" id="txtFatherName" class="form-control input-sm" placeholder="Father Name" onkeypress="return isCharacter(event);" />
                       </div>

          
                      <div class="input-box">
          <label>Father Occupation *</label>
        </div>
                   <div class="select-box">
                        <select id='ddlOccupation' class="form-control input-sm"  onchange="CheckOccupation();">
                            <option value="0">--Select--</option>
                        </select>
                    </div>

           <div class="input-box">
            <label>Father Contact No</label>
       <input type="text" id="txtPhone" class="form-control input-sm" placeholder="Contact No" maxlength="10" onkeypress="return isNumberKey(event);"  />
                          </div>

        <div class="input-box">
          <label>Family Annual Income</label>
        </div>
                     <div class="select-box">
                        <select  class="form-control input-sm" id='ddlIncome'>
                            <option value="0">--Select--</option>
                        </select>
                   </div>

              <div class="column">
                    <div class="input-box">
                        <label>Guardian's Name</label>
                        <input type="text" id="guardiantxt" class="form-control input-sm" placeholder="Guardian's Name" />
                </div>

                  <div class="input-box">
                       <label>Father Email ID</label>
                        <input type="text" id="txtemail" class="form-control input-sm" placeholder="Email ID" />
      </div>

</div>
               <div class="input-box">
                   <label>Father Qualification</label>
        </div>
                       <div class="select-box"> 
                        <select class="form-control input-sm" id='ddlQualification'>
                            <option value="0">--Select--</option>
                        </select>
                   </div>

                  <div class="column">
                 <div class="input-box">
                <label>Mother Name </label>
                       <input type="text" id="txtmothername" class="form-control input-sm" placeholder="Mother's Name" onkeypress="return isCharacter(event);" />
                    </div>
                  <div class="input-box">
          <label>Mother Contact</label>
                        <input type="text" id="txtmotherphone" class="form-control input-sm" placeholder="Contact No" maxlength="10" onkeypress="return isNumberKey(event);"  />                              
               </div>
                </div>

              
              <div class="input-box">
          <label>Mother Occupation</label>
        </div>
         <div class="select-box">   
                        <select class="form-control input-sm" id='ddlMotherOccupation'  onchange="CheckOccupation();">
                            <option value="0">--Select--</option>
                        </select>
                   </div>

          
                         <div class="input-box">
          <label>Mother Qualification</label>
        </div>
              <div class="select-box">
                        <select class="form-control input-sm" id='ddlMotherQualification'>
                            <option value="0">--Select--</option>
                        </select>
               </div>
     
            <div class="input-box">
          <label>Mother Annual Income</label>
        </div>
                <div class="select-box">
                        <select class="form-control input-sm" id='ddlMotherIncome'>
                            <option value="0">--Select--</option>
                        </select>
                     </div>
             <div class="input-box">
            <label>Mother Email ID</label>
                      <input type="text" id="txtmotheremail" class="form-control input-sm" placeholder="Email ID" />
                  </div>
       
<br>
  <span style="color:blue"><b>Current Address :</b></span>
              <div class="column">
                <div class="input-box">
                    <label>Flat/Building No</label>
                        <input type="text" id="txtCurFlat" class="form-control input-sm" placeholder="Flat/Building No" />
                   </div>
                      <div class="input-box">
          <label>Street Address</label>

                        <input type="text" id="txtCurStreet" class="form-control input-sm" placeholder="Street Address" />
                  </div>     
       <div class="input-box">
          <label>Landmark</label>
                        <input type="text" id="txtCurLocality" class="form-control input-sm" placeholder="Landmark" />
             </div>

               </div> 

                    <div class="column">
                    <div class="input-box">
          <label>Area</label>
                        <input type="text" id="txtCurArea" class="form-control input-sm" placeholder="Area" />
                    </div>


                        <div class="input-box">
                  <label>City</label>
                        <input type="text" id="txtCurCity" class="form-control input-sm" placeholder="City" />
                 </div>
                        <div class="input-box">
                     <label>Pin Code</label>
                        <input type="text" id="ddlCurPin" class="form-control input-sm" placeholder="Pin Code" onkeypress="return isNumberKey(event);"
                            maxlength='6' style='width: 100%;' />
                   </div>
                    </div>

                               <div class="column">
                    <div class="input-box">
                         <label>State </label>
                           <div class="select-box" id="TDddcullindia">
                        <select  class="form-control input-sm" id='ddlCurState'>
                            <option >MAHARASHTRA</option>
                        </select>
               </div>
                          </div>
                    <div class="input-box"  id="TDtxtcurother">
                      <input type="text" id="txtcurstateother" class="form-control input-sm" placeholder="State" />
                   </div>

                    <div class="input-box" id="tdddlcuruntcontryeother">
                    <label>Country</label>
                          <input type="text" id="ddlCurCountry" class="form-control input-sm" value="India" placeholder="State" />
               </div>
                    
                  <div class="input-box" id="tdttxtcuruntcontryeother">
                 <label>Country</label>
                      <input type="text" id="txtcuruntcontryeother" class="form-control input-sm" placeholder="Country" />
                   
                   </div>
                
                        <div class="input-box">
                      <label>Contact No</label>
                   
                          <div style="display: none;">
                        <input type="text" style='width: 25%; ' id="txtPrefix"  maxlength="10" class="form-control input-sm"
                            value='+91' disabled="disabled" />
                  </div>
             
                        <input type="text" style='float: left;' id="txtTeliNo" class="form-control input-sm"   maxlength="10"onkeypress="return isNumberKey(event);"
                            placeholder="Res. Teli No" />
                      </div>
</div>

                <br/>
   <span style="color:blue"><b>Native Address </b></span>:  <span style="color:Red; padding-left:30px;">Same as Above </span> <input type="checkbox" onclick="fncurrentaddress(this)" id="chk1"/>



              <div class="column">
                    <div class="input-box">
              <label>Flat/Building No  </label>
                     
                        <input type="text" id="txtPerFlat" class="form-control input-sm" placeholder="Flat/Building No" />
           </div>
                      <div class="input-box">
                       <label>Street Address</label>
                        <input type="text" id="txtPerStreet" class="form-control input-sm" placeholder="Street Address" />
                    </div>
                   
                     <div class="input-box">
                <label>Landmark</label>
                        <input type="text" id="txtPerLocality" class="form-control input-sm" placeholder="Landmark" />
                </div>

         </div>

                  <div class="column">
                    <div class="input-box">
          <label>Area</label>
                      <input type="text" id="txtPerArea" class="form-control input-sm" placeholder="Area" />
                    </div>

                   <div class="input-box">
                   <label>City</label>
                        <input type="text" id="txtPerCity" class="form-control input-sm" placeholder="City" />
                   </div>
                         <div class="input-box">
                 <label>Pin Code</label>
                        <input type="text" id="txtPinCode" class="form-control input-sm" placeholder="Pin Code" onkeypress="return isNumberKey(event);"
                            maxlength='6' style='width: 100%;' />
             
        </div>
</div>
                <div class="column">
                    <div class="input-box">
                               <label>State </label>
                      
                   <div class="select-box" id='perstateIndia'>
                        <select class="form-control input-sm" id='ddlPerState'>
                            <option>MAHARASHTRA</option>
                        </select>
             </div>
                           </div>
            <div class="input-box" id="perstateOther">
                      <input type="text" id="txtperstateOther" class="form-control input-sm" placeholder="State" />
                </div>

                    <div class="input-box" id="perContryIndia">
                   <label>Country</label>
                          <input type="text" id="ddlPerCountry" class="form-control input-sm" value="India" placeholder="State" />
                </div>
               <div class="input-box" id="perContryOther">
          <label>Country</label>
                      <input type="text" id="txtperContryOther" class="form-control input-sm" placeholder="Country" />
                   
        </div>  
    
</div>  

     <br/>
   <span style="color:blue"><b>Other Details</b></span>
                 <div class="column">
                    <div class="input-box">
                        <label>Religion  </label>
                <div class="select-box">
                        <select  class="form-control input-sm"  id='ddlRel'>
                            <option value="0">--Select--</option>
                        </select>
                 </div>
                          </div>

                      <div class="input-box">
                         <label>Caste</label>
                         <div class="select-box">
                        <select class="form-control input-sm" id='ddlCast'>
                            <option value="0">--Select--</option>
                        </select>
                                   </div>
            </div>
</div>
                <div class="column">
                    <div class="input-box">
                        <label>Category </label>
                         <div class="select-box">
                    <select class="form-control input-sm" id='ddlCategory'>                        
                        </select>
              </div>
                        </div>



               <div class="input-box">
                        <label>Mother Tongue</label>
                        <input type="text" id="txtLan" class="form-control input-sm" placeholder="Mother Tongue" />
                  </div>
                       </div>


           <div class="input-box">
          <label>Does your child have special Need?</label>
        </div>
                <div class="radio-box">
                        <input type='radio' id="SpeclNeedYES" name='Needs' onclick="fnradiopayment(this)" value='1' />YES &nbsp;&nbsp;
                        <input type='radio' id="SpeclNeedno" name='Needs' onclick="fnradiopayment(this)" value='2' checked />NO
                   </div>
                   <div class="input-box" id="trIsSpecialNeedYES">
                     <label>  Special Need you want.</label>
                   
                        <input type="text" id="txtIsSpecialNeedYES" class="form-control input-sm" placeholder="Special Needs" />
             </div>
           <br>
           <span style="color:blue"><b>Student Photo</b></span>:<span style="color:Red; padding-left:3px;font-size: 94%;display:none;">(Upload only jpg,jpeg files,max size allowed is 10KB). </span>
 
          <div class="input-box">
           <input type='file' id='fileApplicant' onchange="fnImagesave(this,'Applicant')" accept=".png, .jpg, .jpeg" />
        </div>
                <%-- <input type='button' style='background-color: green; width: 18%; float: left; color: White;'
                    class="form-control input-sm" value='Submit' id="Save" onclick='fnCheck(200);'/>--%>
                <input type='button' style="height: 55px;width: 100%;color: #fff;font-size: 1rem;font-weight: 400;
margin-top: 30px;border: none;cursor: pointer;   transition: all 0.2s ease;   background: rgb(130, 106, 251);" value='Submit' id="Save" onclick='fnCheck(200);'/>   
    </section>
      <div align="center" id="wait" style="display: none;">    
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
    </form>
</body>  
    <script type="text/javascript" src="../Javascript/json2.js"></script>
    <script src="../Javascript/jquery-1.7.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="../Javascript/bootstrap.min.js" type="text/javascript"></script>    
     <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../js/jquery.js" type="text/javascript"></script>    
    <script src="../js/jquery-ui.min.js" type="text/javascript"></script>

    
<script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
<script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>

    <link href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css" rel='stylesheet'> 
       <script src= "https://ajax.googleapis.com/ajax/libs/jquery/3.1.1/jquery.min.js" >     </script>       
    <script src= "https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js" >     </script> 
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>    
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>

  <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/2.1.2/sweetalert.min.js"> </script>
<script type="text/javascript">

    $(document).ready(function () {
        debugger;
        $('#wait').hide();

        $("#ddlClass").empty();
        $("#ddlClass").append("<option value='" + encodeURIComponent('<%= Request.QueryString["ClassID"] %>') + "'>" + '<%= Request.QueryString["ClassName"] %>' + "</option>");

        document.getElementById('txtAadhar').addEventListener('input', function (e) {
            e.target.value = e.target.value.replace(/[^\dA-Z]/g, '').replace(/(.{4})/g, '$1 ').trim();
        });
        document.getElementById('txtEnrollment').addEventListener('input', function (e) {
            e.target.value = e.target.value.replace(/[^\dA-Z]/g, '').replace(/(.{4})/g, '$1 ').trim();
        });

        $("#txtSchoolYes").hide();
        $("#brosister").hide();
        $("#brosister1").hide();

        //$("#myModal").show();
        $("#trIsSpecialNeedYES").hide();

        $("#perstateOther").hide(); $("#perContryOther").hide();

        $("#TDtxtcurother").hide(); $("#tdttxtcuruntcontryeother").hide();


        //$("#txtDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        //$("#txtDate")[0].value = fngetDate();

        $("#txtDate").keypress(function () {
            if ($(this).val().length == 2) {
                $(this).val($(this).val() + "/");
            } else if ($(this).val().length == 5) {
                $(this).val($(this).val() + "/");
            }
        });
        GetBloodGroup();
        GetState();
        GetReligion();
        GetCaste();
        GetIncome();
        GetOccupation();
        GetQualification();
        GetIncomeMother();
        GetOccupationMother();
        GetQualificationMother();
        GetCategoryMaster();

    });
    //function CheckOccupation() {
    //    if ($("#ddlOccupation option:selected").text() == "NONE OF ABOVE") {
    //        $("#txtEmployer").attr("disabled", true);
    //        $("#txtAddress").attr("disabled", true);
    //        $("#ddlIncome").attr("disabled", true);

    //        $("#txtEmployer")[0].value = "";
    //        $("#txtAddress")[0].value = "";
    //        $("#ddlIncome").val(0);
    //    }
    //    else {
    //        $("#txtEmployer").attr("disabled", false);
    //        $("#txtAddress").attr("disabled", false);
    //        $("#ddlIncome").attr("disabled", false);

    //    }
    //}

    function fnNumericvalidation(control) {
        $(control).bind('keydown', function (e) {
            var key = e.which;
            if ((key >= 48 && key <= 57) && key != 192 && key != 187 && key != 189 ||
                (key >= 96 && key <= 105) || (key == 8) || (key == 9) ||
                (key == 12) || (key == 27) || (key == 37) || (key == 39) || (key == 46)) {
                return true;
            }
            else {
                return false;
            }
        });
    }

    function GetQualification() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayQualification",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlQualification").append("<option>" + obj.education + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    function GetQualificationMother() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayQualification",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlMotherQualification").append("<option>" + obj.education + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    function GetOccupation() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayOccupationfather",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                //   $("#ddlOccupation").append("<option>--Select--</option>");
                $.each(data, function (index, obj) {
                    $("#ddlOccupation").append("<option>" + obj.Service + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    function GetOccupationMother() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayOccupationfather",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                //   $("#ddlOccupation").append("<option>--Select--</option>");
                $.each(data, function (index, obj) {
                    $("#ddlMotherOccupation").append("<option>" + obj.Service + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    function GetIncome() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayIncome",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlIncome").append("<option>" + obj.Income + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    function GetIncomeMother() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayIncome",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlMotherIncome").append("<option>" + obj.Income + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    function GetOccupation() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayOccupation",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlOccupation").append("<option>" + obj.Service + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }

    function GetState() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayState",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlPerState").append("<option>" + obj.States + "</option>");
                    $("#ddlCurState").append("<option>" + obj.States + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }

    function GetReligion() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayReligion",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlRel").append("<option>" + obj.ReligionName + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }


    function GetCaste() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "ApplicantDetails.aspx/DisplayCaste",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlCast").append("<option>" + obj.Caste + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    function GetBloodGroup() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "Onlineadmission.aspx/DisplayBloodGroup",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlBlood").append("<option>" + obj.BloodgroupName + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    function GetCategoryMaster() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            url: "Onlineadmission.aspx/DisplayCategoryMaster",
            success: function (msg) {
                debugger;
                var data = JSON.parse(msg.d);
                $.each(data, function (index, obj) {
                    $("#ddlCategory").append("<option>" + obj.categoryName + "</option>");
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }
    
    function fnCheck(No) {
        //if ($("#txtName")[0].value == "") {
        //    jAlert("Please Enter Name", "Information Message", function (r) {
        //        $('#txtName').focus();
        //    });

        //    return false;
        //}

        //else if ($("#txtLName")[0].value == "") {
        //    jAlert("Please Enter Last Name", "Information Message", function (r) {
        //        $('#txtLName').focus();
        //    });
        //    return false;
        //}
        //else if ($("#ddlGen option:selected").val() == "0") {
        //    jAlert("Please Select Gender", "Information Message", function (r) {
        //        $('#ddlGen').focus();
        //    });
        //    return false;
        //}
        //else if ($("#ddlClass option:selected").val() == "0") {
        //    jAlert("Please Select Class", "Information Message", function (r) {
        //        $('#ddlClass').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtDate")[0].value == "") {
        //    jAlert("Please Enter D.O.B", "Information Message", function (r) {
        //        $('#txtDate').focus();
        //    });
        //    return false;
        //}


        //else if ($("#txtPinCode")[0].value == "") {
        //    jAlert("Please Enter Pin Code", "Information Message", function (r) {
        //        $('#txtPinCode').focus();
        //    });
        //    return false;
        //}

        //else if ($("#txtPerCity")[0].value == "") {
        //    jAlert("Please Enter City", "Information Message", function (r) {
        //        $('#txtPerCity').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtPerArea")[0].value == "") {
        //    jAlert("Please Enter Area", "Information Message", function (r) {
        //        $('#txtPerArea').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtPerLocality")[0].value == "") {
        //    jAlert("Please Enter Locality", "Information Message", function (r) {
        //        $('#txtPerLocality').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtPerStreet")[0].value == "") {
        //    jAlert("Please Enter Street No", "Information Message", function (r) {
        //        $('#txtPerStreet').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtPerFlat")[0].value == "") {
        //    jAlert("Please Enter Flat No/Room No", "Information Message", function (r) {
        //        $('#txtPerFlat').focus();
        //    });
        //    return false;
        //}
        //else if ($("#ddlCurPin")[0].value == "") {
        //    jAlert("Please Enter Pin Code", "Information Message", function (r) {
        //        $('#ddlCurPin').focus();
        //    });
        //    return false;
        //}

        //else if ($("#txtCurCity")[0].value == "") {
        //    jAlert("Please Enter City", "Information Message", function (r) {
        //        $('#txtCurCity').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtCurArea")[0].value == "") {
        //    jAlert("Please Enter Area", "Information Message", function (r) {
        //        $('#txtCurArea').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtCurLocality")[0].value == "") {
        //    jAlert("Please Enter Locality", "Error Message", function (r) {
        //        $('#txtCurLocality').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtCurStreet")[0].value == "") {
        //    jAlert("Please Enter Steet No", "Information Message", function (r) {
        //        $('#txtCurStreet').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtCurFlat")[0].value == "") {
        //    jAlert("Please Enter Flat No/Room No", "Information Message", function (r) {
        //        $('#txtCurFlat').focus();
        //    });
        //    return false;
        //}

        //else if ($("#ddlRel option:selected").val() == "0") {
        //    jAlert("Please Select Religion", "Information Message", function (r) {
        //        $('#ddlRel').focus();
        //    });
        //    return false;
        //}

        //else if ($("#txtTeliNo")[0].value == "") {
        //    jAlert("Please Enter Contact No", "Information Message", function (r) {
        //        $('#txtTeliNo').focus();
        //    });
        //    return false;
        //}

        //else if ($("#ApplicantPhoto")[0].value == "") {
        //    jAlert("Please Add Applicant Photo", "Information Message", function (r) {
        //        $('#ApplicantPhoto').focus();
        //    });
        //    return false;
        //}

        //else if ($("#txtFatherName")[0].value == "") {
        //    jAlert("Please Enter Father Name", "Information Message", function (r) {
        //        $('#txtFatherName').focus();
        //    });
        //    return false;
        //}
        //else if ($("#ddlOccupation option:selected").val() == "0") {
        //    jAlert("Please Select Occupation", "Information Message", function (r) {
        //        $('#ddlOccupation').focus();
        //    });
        //    return false;
        //}
        //else if ($("#ddlQualification option:selected").val() == "0") {
        //    jAlert("Please Select Qualification", "Information Message", function (r) {
        //        $('#ddlQualification').focus();
        //    });
        //    return false;
        //}
        //else if ($("#txtmothername")[0].value == "") {
        //    jAlert("Please Enter Mother Name", "Information Message", function (r) {
        //        $('#txtmothername').focus();
        //    });
        //    return false;
        //}

        //else if ($("#txtPhone")[0].value == "") {
        //    jAlert("Please Enter Phone Number", "Information Message", function (r) {
        //        $('#txtPhone').focus();
        //    });
        //    return false;
        //}

        //else if ($("#txtmotherphone")[0].value == "") {
        //    jAlert("Please Enter Phone No.", "Information Message", function (r) {
        //        $('#txtmotherphone').focus();
        //    });
        //    return false;
        //}
        //else if ($("#ddlMotherOccupation option:selected").val() == "0") {
        //    jAlert("Please Select Mother Occupation", "Information Message", function (r) {
        //        $('#ddlMotherOccupation').focus();
        //    });
        //    return false;
        //}
        //else if ($("#ddlMotherQualification option:selected").val() == "0") {
        //    jAlert("Please Select Mother Qualification", "Information Message", function (r) {
        //        $('#ddlMotherQualification').focus();
        //    });
        //    return false;
        //}
        if ($("#txtName")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Name',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtName').focus();
            });
            return false;
        } else if ($("#txtLName")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Last Name',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtLName').focus();
            });
            return false;
        } else if ($("#ddlGen option:selected").val() == "0") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Select Gender',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ddlGen').focus();
            });
            return false;
        } else if ($("#ddlClass option:selected").val() == "0") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Select Class',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ddlClass').focus();
            });
            return false;
        } else if ($("#txtDate")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter D.O.B',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtDate').focus();
            });
            return false;
        } else if ($("#txtPinCode")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Pin Code',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtPinCode').focus();
            });
            return false;
        } else if ($("#txtPerCity")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter City',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtPerCity').focus();
            });
            return false;
        } else if ($("#txtPerArea")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Area',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtPerArea').focus();
            });
            return false;
        } else if ($("#txtPerLocality")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Locality',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtPerLocality').focus();
            });
            return false;
        } else if ($("#txtPerStreet")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Street No',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtPerStreet').focus();
            });
            return false;
        } else if ($("#txtPerFlat")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Flat No/Room No',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtPerFlat').focus();
            });
            return false;
        } else if ($("#ddlCurPin")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Pin Code',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ddlCurPin').focus();
            });
            return false;
        } else if ($("#txtCurCity")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter City',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtCurCity').focus();
            });
            return false;
        } else if ($("#txtCurArea")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Area',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtCurArea').focus();
            });
            return false;
        } else if ($("#txtCurLocality")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Error Message',
                text: 'Please Enter Locality',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtCurLocality').focus();
            });
            return false;
        } else if ($("#txtCurStreet")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Street No',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtCurStreet').focus();
            });
            return false;
        } else if ($("#txtCurFlat")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Flat No/Room No',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtCurFlat').focus();
            });
            return false;
        } else if ($("#ddlRel option:selected").val() == "0") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Select Religion',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ddlRel').focus();
            });
            return false;
        } else if ($("#txtTeliNo")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Contact No',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtTeliNo').focus();
            });
            return false;
        } else if ($("#ApplicantPhoto")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Add Applicant Photo',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ApplicantPhoto').focus();
            });
            return false;
        } else if ($("#txtFatherName")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Father Name',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtFatherName').focus();
            });
            return false;
        } else if ($("#ddlOccupation option:selected").val() == "0") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Select Occupation',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ddlOccupation').focus();
            });
            return false;
        } else if ($("#ddlQualification option:selected").val() == "0") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Select Qualification',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ddlQualification').focus();
            });
            return false;
        } else if ($("#txtmothername")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Mother Name',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtmothername').focus();
            });
            return false;
        } else if ($("#txtPhone")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Phone Number',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtPhone').focus();
            });
            return false;
        } else if ($("#txtmotherphone")[0].value == "") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Enter Phone No.',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#txtmotherphone').focus();
            });
            return false;
        } else if ($("#ddlMotherOccupation option:selected").val() == "0") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Select Mother Occupation',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ddlMotherOccupation').focus();
            });
            return false;
        } else if ($("#ddlMotherQualification option:selected").val() == "0") {
            Swal.fire({
                icon: 'warning',
                title: 'Information Message',
                text: 'Please Select Mother Qualification',
                showCancelButton: false,
                confirmButtonText: 'OK'
            }).then(() => {
                $('#ddlMotherQualification').focus();
            });
            return false;
        }

        fnSave(No);

    }

    function fnSave(No) {
        //window.location.replace('../StudentDetails/FatherDetails.aspx');
        $('#wait').show();
        debugger;
        var List = [
            $("#txtName")[0].value, //0
            $("#txtMName")[0].value,
            $("#txtLName")[0].value,
            $("#ddlGen option:selected").val(), //3
            $("input[name='nation']:checked").val(),
            $("#ddlClass option:selected").val(),
            $("#txtDate")[0].value, //6


            //   $("#ddlPerCountry option:selected").val(),  //7
            $("#ddlPerCountry")[0].value, //7
            $("#txtPinCode")[0].value,
            $("#ddlPerState option:selected").text(),
            $("#txtPerCity")[0].value,  //10
            $("#txtPerArea")[0].value,
            $("#txtPerLocality")[0].value,
            $("#txtPerStreet")[0].value,
            $("#txtPerFlat")[0].value,  //14


            //  $("#ddlCurCountry option:selected").val(),  //15
            $("#ddlCurCountry")[0].value, //15
            $("#ddlCurPin")[0].value,
            $("#ddlCurState option:selected").text(),
            $("#txtCurCity")[0].value,  //18
            $("#txtCurArea")[0].value,
            $("#txtCurLocality")[0].value,
            $("#txtCurStreet")[0].value,
            $("#txtCurFlat")[0].value,
            $("#txtTeliNo")[0].value,   //23


            $("#ddlRel option:selected").text(),  //24
            $("#ddlCast option:selected").text(),
            $("#txtLan")[0].value,  //26
            $("#ddlBlood option:selected").text(),
            $("input[name='Needs']:checked").val(), //28


            $("#ApplicantPhoto")[0].value,  //[29]
            $("#FamilyPhoto")[0].value,
            $("#BirthCertificate")[0].value,
            $("#txtAadhar")[0].value,   //[32]
            $("#ClassCertificate")[0].value,
            $("#DisabilityCertificate")[0].value,    //[34]
            $("#ddlCategory option:selected").val(),



            $("#txtperContryOther")[0].value,//36
            $("#txtperstateOther")[0].value, //37
            $("#txtcuruntcontryeother")[0].value, //38
            $("#txtcurstateother")[0].value,//39

            $("#txtIsSpecialNeedYES")[0].value,//40
            $("#AadharcardCertificate")[0].value,

            $("#txtFatherName")[0].value, //42
            $("#ddlOccupation option:selected").text(), //43
            $("#txtmothername")[0].value, //44
            $("#ddlIncome option:selected").text(), //45
            $("#guardiantxt")[0].value, //46
            $("#txtPhone")[0].value, //47
            $("#txtemail")[0].value, //48
            $("#FileAfileIdentityp")[0].value, //49  
            $("#FileAddressProof")[0].value,//50
            $("#txtmotherphone")[0].value,//51
            $("#txtmotheremail")[0].value, //52    
            $("#txtEnrollment")[0].value, //53
            $("input[name='School']:checked").val(), //54
            $("#txtPreSchool")[0].value, //55
            $("input[name='Brother']:checked").val(), //56
            $("#ddlBrother")[0].value, //57
            $("#ddlSis")[0].value, //58
            $("#txtbrothername")[0].value, //59
            $("#txtsistername")[0].value, //60
            $("#ddlSibling3class")[0].value, //61
            $("#txtSibling3name")[0].value, //62
            $("#parentaadhar")[0].value, //63
            $("#parentaadharback")[0].value, //64
            $("#studentaadharf")[0].value, //65
            $("#studentaadharback")[0].value, //66          
            $("#ddlQualification option:selected").text(),//67
            $("#ddlMotherOccupation option:selected").text(),//68
            $("#ddlMotherQualification option:selected").text(),//69
            $("#ddlMotherIncome option:selected").text(),//70
            encodeURIComponent('<%= Request.QueryString["UserID"] %>')
        ]

        var jsonText = JSON.stringify({ ilist: List });
        debugger;
        $.ajax({
            type: "POST",
            data: jsonText,
            url: "Onlineadmission.aspx/InsertOnline",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    Swal.fire({
                        icon: 'success',
                        title: 'Information Message',
                        text: 'Details Added Successfully',
                        showCancelButton: false,
                        confirmButtonText: 'OK'
                    }).then(() => {                        
                        window.location.href = "../ProcessComplete.aspx";
                        $('#wait').hide();
                    });                    
                }
                else if (msg.d == "143") {            
                    Swal.fire({
                        icon: 'warning',
                        title: 'Information Message',
                        text: 'Something went wrong. Please try again.',
                        showCancelButton: false,
                        confirmButtonText: 'OK'
                    }).then(() => {
                        $('#Download').attr('disabled', false);
                        $('#Save').attr('disabled', true);
                        $('#wait').hide();
                    });
                    return false;
                }
                else if (msg.d == "-100") {
                    //jAlert("Student Already Exists. Contact Administrator", "Information Message", function (r) {
                    //    $('#Download').attr('disabled', false);
                    //    $('#Save').attr('disabled', true);
                    //    $('#wait').hide();
                    //});
                    Swal.fire({
                        icon: 'warning',
                        title: 'Information Message',
                        text: 'Already Submitted',
                        showCancelButton: false,
                        confirmButtonText: 'OK'
                    }).then(() => {
                        $('#wait').hide();
                        location.reload();
                    });
                    return false;
                }

            },
            error: function (msg) {
                jAlert("Error Occured Load", "Error Message", function (r) {
                    $('#wait').hide();
                });
                return false;
            }
        });
    }


    function changedImage(image, Id, st) {
        var Imagepath = "";
        if (st == 1) {
            Imagepath = image.files[0].name;
            if (image.files && image.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#img_' + Id).attr('src', e.target.result);

                };
                reader.readAsDataURL(image.files[0]);
                $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                fnSetImageid(Id, Imagepath);
            }
        }
    }
    function fnSetImage(Id) {

        $("#img_" + Id).on('click', function () {

            $("#image_" + Id).trigger("click");
        });
    }
    function fnImagesave(image, Type) {
        debugger;

        var fileUpload = $("#" + image.id).get(0);
        var imgpath = fileUpload;
        var img = imgpath.files[0].size;
        var imgsize = img / 1024;                
        debugger;
        var files = fileUpload.files;
        var imags = files[0].name;
        var data = new FormData();
        for (var i = 0; i < files.length; i++) {
            data.append(files[i].name, files[i]);
        }
        debugger;
        $.ajax({
            url: "ApplicantDetailsHandler.ashx",
            type: "POST",
            data: data,
            contentType: false,
            processData: false,
            success: function (file, response) {
                debugger;
                if (Type == "Applicant") { //applicant photo
                    $('#ApplicantPhoto')[0].value = "../Uploads/" + file;
                }                
            },
            error: function (err) {
                alert(err.statusText)
            }
        });
    }
    ////for image
    //function fnImagesave(image, Type) {
    //    debugger;
    //    var fileUpload = $("#" + image.id).get(0);
    //    var imgpath = fileUpload;
    //    var img = imgpath.files[0].size;
    //    var imgsize = img / 1024;
    //    debugger;
    //    //if (imgsize > 10) {


    //    //    if (Type == 'Applicant') {
    //    //        jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
    //    //            $("#fileApplicant").val("");
    //    //        });
    //    //    }
    //    //    else if (Type == 'Birth') {
    //    //        jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
    //    //            $("#fileBirth").val("");
    //    //        });
    //    //    }
    //    //    else if (Type == 'fatherphoto') {
    //    //        jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
    //    //            $("#fileIdentity").val("");
    //    //        });
    //    //    }
    //    //    else if (Type == 'Address') {
    //    //        jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
    //    //            $("#fileAddress").val("");
    //    //        });
    //    //    }
    //    //    else if (Type == 'fatheraadhar') {
    //    //        jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
    //    //            $("#fileFamily").val("");
    //    //        });
    //    //    }
    //    //    else if (Type == 'fatheraadharback') {
    //    //        jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
    //    //            $("#fileaadharCardpp").val("");
    //    //        });
    //    //    }
    //    //    else if (Type == 'studentaadhar') {
    //    //        jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
    //    //            $("#file1").val("");
    //    //        });
    //    //    }
    //    //    else if (Type == 'studentaadharback') {
    //    //        jAlert("Image size is too large please, select image size less than <b>10 kb</b>", "Warning Message", function () {
    //    //            $("#file2").val("");
    //    //        });
    //    //    }


    //    //}

    //    var files = fileUpload.files;
    //    var imags = files[0].name;
    //    var data = new FormData();
    //    for (var i = 0; i < files.length; i++) {
    //        data.append(files[i].name, files[i]);
    //    }
    //    debugger;
    //    $.ajax({
    //        url: "ApplicantDetailsHandler.ashx",
    //        //url: "ApplicantDetails.aspx/ApplicantDetailsHandler.ashx",
    //        type: "POST",
    //        data: data,
    //        contentType: false,
    //        processData: false,
    //        success: function (file, response) {
    //            debugger;
    //            if (Type == "Applicant") {
    //                $('#ApplicantPhoto')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "Family") {
    //                $('#FamilyPhoto')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "Birth") {
    //                $('#BirthCertificate')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "Class") {
    //                $('#ClassCertificate')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "Disability") {
    //                $('#DisabilityCertificate')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "aadharcardpp") {
    //                $('#AadharcardCertificate')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "fatherphoto") {
    //                $('#FileAfileIdentityp')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "Address") {
    //                $('#FileAddressProof')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "fatheraadhar") {
    //                $('#parentaadhar')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "fatheraadharback") {
    //                $('#parentaadharback')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "studentaadhar") {
    //                $('#studentaadharf')[0].value = "../Uploads/" + file;
    //            }
    //            else if (Type == "studentaadharback") {
    //                $('#studentaadharback')[0].value = "../Uploads/" + file;
    //            }

    //        },
    //        error: function (err) {
    //            alert(err.statusText)
    //        }
    //    });
    //}

    function fnradiopayment(ratio) {
        debugger;
        if (ratio.value == "1") {
            $("#trIsSpecialNeedYES").show();
        }
        else {
            $("#trIsSpecialNeedYES").hide();
        }

    }
    function moti(ratio) {
        debugger;
        if (ratio.value == "1") {
            $("#txtSchoolYes").show();
        }
        else {
            $("#txtSchoolYes").hide();
        }

    }
    function moti1(ratio) {
        debugger;
        if (ratio.value == "0") {
            $("#brosister").show();
            $("#brosister1").show();
        }
        else {
            $("#brosister").hide();
            $("#brosister1").hide();
        }

    }


    //    function fncurrentaddress(ratio) {
    //        debugger;
    //        if (ratio.checked == true) {
    //            $("#txtCurFlat")[0].value = $("#txtPerFlat")[0].value;
    //            $("#txtCurStreet")[0].value = $("#txtPerStreet")[0].value;
    //            $("#txtCurLocality")[0].value = $("#txtPerLocality")[0].value;
    //            $("#txtCurArea")[0].value = $("#txtPerArea")[0].value;
    //            $("#txtCurCity")[0].value = $("#txtPerCity")[0].value;
    //            $("#ddlCurPin")[0].value = $("#txtPinCode")[0].value;
    //            $("#ddlCurCountry")[0].value = $("#ddlPerCountry")[0].value;
    //            $("#ddlCurState").empty();

    //            $("#ddlCurState").append("<option value='" + ($("#ddlPerState option:selected").text()) + "'>" + ($("#ddlPerState option:selected").text()) + "</option>");
    //         }
    //        else {
    //            $("#txtCurFlat")[0].value = "";
    //            $("#txtCurStreet")[0].value = "";
    //            $("#txtCurLocality")[0].value = "";
    //            $("#txtCurArea")[0].value = "";
    //            $("#txtCurCity")[0].value = "";
    //            $("#ddlCurPin")[0].value = "";
    //            // $("#ddlCurState")[0].value = "";
    //            $("#ddlCurCountry")[0].value = "";
    //            $("#ddlCurState").empty();

    //            GetState();

    //          
    //        }


    function fncurrentaddress(ratio) {
        debugger;
        if (ratio.checked == true) {
            $("#txtPerFlat")[0].value = $("#txtCurFlat")[0].value;
            $("#txtPerStreet")[0].value = $("#txtCurStreet")[0].value;
            $("#txtPerLocality")[0].value = $("#txtCurLocality")[0].value;
            $("#txtPerArea")[0].value = $("#txtCurArea")[0].value;
            $("#txtPerCity")[0].value = $("#txtCurCity")[0].value;
            $("#txtPinCode")[0].value = $("#ddlCurPin")[0].value;
            $("#ddlPerCountry")[0].value = $("#ddlCurCountry")[0].value;
            $("#ddlPerState").empty();

            $("#ddlPerState").append("<option value='" + ($("#ddlCurState option:selected").text()) + "'>" + ($("#ddlCurState option:selected").text()) + "</option>");
        }
        else {
            $("#txtPerFlat")[0].value = "";
            $("#txtPerStreet")[0].value = "";
            $("#txtPerLocality")[0].value = "";
            $("#txtPerArea")[0].value = "";
            $("#txtPerCity")[0].value = "";
            $("#txtPinCode")[0].value = "";
            $("#ddlPerCountry")[0].value = "";
            $("#ddlPerState").empty();

            GetState();


        }


    }


    function fnradiopaymentIndian(ratio) {
        debugger;
        if (ratio.value == "1") {

            $("#perstateIndia").show();
            $("#perstateOther").hide();


            $("#perContryIndia").show();
            $("#perContryOther").hide();

            //==========

            $("#TDddcullindia").show();
            $("#TDtxtcurother").hide();


            $("#tdddlcuruntcontryeother").show();
            $("#tdttxtcuruntcontryeother").hide();
        }
        else {
            $("#perstateIndia").hide();
            $("#perstateOther").show();


            $("#perContryIndia").hide();
            $("#perContryOther").show();

            //==========

            $("#TDddcullindia").hide();
            $("#TDtxtcurother").show();


            $("#tdddlcuruntcontryeother").hide();
            $("#tdttxtcuruntcontryeother").show();
        }

    }



</script>
</html>
