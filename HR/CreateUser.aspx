<%@ Page  Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    EnableEventValidation="false" AutoEventWireup="true" CodeFile="CreateUser.aspx.cs"
    Inherits="Groupanduser_CreateUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {

         $('#trQualification').hide();

            //            $('#txtUserName').focus();
            //            $('#txtFirstName').prop('disabled', null);

             getadmindetails();            
            $('#<%= txtFirstName.ClientID %>').bind('keyup', function () {
               
                if ($('#<%=txtFirstName.ClientID %>').val() != "") {
                    if (document.getElementById("<%=txtFirstName.ClientID%>").value.length > 0) {
                        fngetStaffdetails();
                    }
                }
            });

            BindGroupName();
            //         onclickMenu("");
        });      
     
     function BindGroupName()
     {
        $.ajax
        ({
             type: "POST",
             url: "CreateUser.aspx/GetGroups",
             data: "{}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function(msg) 
             {
                 $('#<%= ddlGroup.ClientID %>').get(0).options.length = 0;
                 $('#<%= ddlGroup.ClientID %>').get(0).options[0] = new Option("Select", "-1");
                 $.each(msg.d, function(index, item)
                 {
                     $('#<%= ddlGroup.ClientID %>').get(0).options[$('#<%= ddlGroup.ClientID %>').get(0).options.length] = new Option(item.GroupName, item.GroupId);
                 });                 
                 $('#<%= ddlGroup.ClientID %>').bind("change", function() 
                 {
                     document.getElementById('<%=HiddenGroupID.ClientID %>').value=$(this).val();
                 })
                 document.getElementById('<%=ddlGroup.ClientID %>').value = document.getElementById('<%=HiddenGroupID.ClientID %>').value;
             },
             error: function()
             {
                 alert("Failed to load group name.");
             }
         });
     }
     function fngetStaffdetails() {
         $.ajax
            ({
                type: "POST",
                url: "CreateUser.aspx/GetStaffDetails",
                data: "{Staff:'" + $('#<%=txtFirstName.ClientID %>').val() + "',GroupID:'" + $('#<%=HiddenGroupID.ClientID %>').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#<%=txtFirstName.ClientID %>').autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            document.getElementById("<%=txtFirstName.ClientID%>").value = LTrim(RTrim(loc_array[1]));
                            document.getElementById('<%=HiddenStaffid.ClientID %>').value = LTrim(RTrim(loc_array[0]));
                            fngetdataOnStaffCodeEnter();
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
        function fngetdataOnStaffCodeEnter() {
            $.ajax({
                type: "POST",
                data: "{Staff:'" + $('#<%=HiddenStaffid.ClientID %>').val() + "'}",
                url: "CreateUser.aspx/GetdetailsOnStafftEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
//                                $('#txtFirstName')[0].value = msg.d[0].Name;

//GetUserdetails();

                                document.getElementById('<%=txtLastName.ClientID %>').value = msg.d[0].SurName;
                                document.getElementById('<%=txtHighestQualificaiton.ClientID %>').value = msg.d[0].HighestQualification;
                                document.getElementById('<%=txtAddress1.ClientID %>').value = msg.d[0].Address;
                                document.getElementById('<%=txtEmailID.ClientID %>').value = msg.d[0].Email;
                                document.getElementById('<%=txtMobileNO.ClientID %>').value = msg.d[0].SelfMobile;

                                 document.getElementById('<%=txtUserName.ClientID %>').value = msg.d[0].UserName;
                                document.getElementById('<%=txtPassword.ClientID %>').value = msg.d[0].Password;
                                document.getElementById('<%=txtConfirmPassword.ClientID %>').value = msg.d[0].Password;
                                $('#<%=txtUserName.ClientID%>').focus();
                            }
                        }
                    }
                },
                error: function (msg) {

                }
            });
        }        
     function ClearForm()
     {
        document.getElementById("<%=txtFirstName.ClientID%>").value = "";
        document.getElementById("<%=txtLastName.ClientID%>").value = "";
        document.getElementById("<%=txtHighestQualificaiton.ClientID%>").value = "";
        document.getElementById("<%=txtUserName.ClientID%>").value = "";
        document.getElementById("<%=txtPassword.ClientID%>").value = "";
        document.getElementById("<%=txtConfirmPassword.ClientID%>").value = "";
        document.getElementById("<%=txtEmailID.ClientID%>").value = "";
        document.getElementById("<%=txtMobileNO.ClientID%>").value = "";
        document.getElementById("<%=ddlGroup.ClientID%>").value = document.getElementById('<%=HiddenGroupID.ClientID %>').value=="" ? "-1":document.getElementById('<%=HiddenGroupID.ClientID %>').value;
        document.getElementById("<%=txtAddress1.ClientID%>").value = "";
        document.getElementById("<%=HiddenUserID.ClientID%>").value=""        
        readonlyFalse();        
        var trconfirm =  document.getElementById("<%=trLblconfirmPassword.ClientID%>")
        var trpassword =  document.getElementById("<%=trLblPassword.ClientID%>")
        $('input[value="Modify"]').val("Submit");
        $('#<%=txtFirstName.ClientID %>').focus();
        window.location='DisplayGroup.aspx';
    }
    
    function readonlyTrue()
    {
         $('#<%=txtFirstName.ClientID %>').attr("disabled", true);
         $('#<%=txtLastName.ClientID %>').attr("disabled", true);
         $('#<%=txtHighestQualificaiton.ClientID %>').attr("disabled", true);
         $('#<%=txtUserName.ClientID %>').attr("disabled", true);
         $('#<%=txtPassword.ClientID %>').attr("disabled", true);
         $('#<%=txtConfirmPassword.ClientID %>').attr("disabled", true);
         $('#<%=txtEmailID.ClientID %>').attr("disabled", true);
         $('#<%=txtMobileNO.ClientID %>').attr("disabled", true);
         $('#<%=txtAddress1.ClientID %>').attr("disabled", true);
    }
    function readonlyFalse()
    {
         $('#<%=txtFirstName.ClientID %>').attr("disabled", false);
         $('#<%=txtLastName.ClientID %>').attr("disabled", false);
         $('#<%=txtHighestQualificaiton.ClientID %>').attr("disabled", false);
         $('#<%=txtUserName.ClientID %>').attr("disabled", false);
         $('#<%=txtPassword.ClientID %>').attr("disabled", false);
         $('#<%=txtConfirmPassword.ClientID %>').attr("disabled", false);
         $('#<%=txtEmailID.ClientID %>').attr("disabled", false);
         $('#<%=txtMobileNO.ClientID %>').attr("disabled", false);
         $('#<%=txtAddress1.ClientID %>').attr("disabled", false);
         $('input[value="Submit"]').value="Submit";
    }    

    function GetUserdetails(strUserID)
    {
       $.ajax
       ({
                type:"POST",
                url:"CreateUser.aspx/GetuserDetails",
                data:"{UserID:'"+strUserID+"'}",
                contentType:"application/json; charset=utf-8",
                dataType:"json",
                success:function(msg)
                {
                    OnSuccessUserDetails(msg.d);
                },
                error: function(){
                     jAlert('Error occured while deleting record.', 'Error occured', function(r) {}); 
                }
           });
    }
    function OnSuccessUserDetails(response) 
    {
    debugger;
        if (response[0].UserId != 1) 
        {
        
            $('input[value="Submit"]').val("Modify");
        
            document.getElementById("<%=txtFirstName.ClientID%>").value = response[0].Name;
            document.getElementById("<%=txtLastName.ClientID%>").value = response[0].SurName;
            document.getElementById("<%=txtHighestQualificaiton.ClientID%>").value =response[0].HighestQualification;
            document.getElementById("<%=txtUserName.ClientID%>").value = response[0].UserName;
            document.getElementById("<%=txtPassword.ClientID%>").value = response[0].Password;
            document.getElementById("<%=txtConfirmPassword.ClientID%>").value = response[0].Password;
            document.getElementById("<%=txtEmailID.ClientID%>").value = response[0].Email;
            document.getElementById("<%=txtMobileNO.ClientID%>").value = response[0].ContactNo;
            document.getElementById("<%=ddlGroup.ClientID%>").value = response[0].GroupId; 
            document.getElementById("<%=txtAddress1.ClientID%>").value = response[0].Address;
            document.getElementById("<%=HiddenUserID.ClientID%>").value= response[0].UserId;
            
            if(response[0].Status == "1")
                document.getElementById("<%=chkActive.ClientID%>").checked = true;
            else
                document.getElementById("<%=chkActive.ClientID%>").checked = false;
                
        
            var trconfirm =  document.getElementById("<%=trLblconfirmPassword.ClientID%>")
            var trpassword =  document.getElementById("<%=trLblPassword.ClientID%>")
            if(trconfirm!=null)
                trconfirm.style.display = "none";
            if(trpassword!=null)
               trpassword.style.display="none" ;
               
            $('#<%=txtFirstName.ClientID %>').focus();

             if(<%= Session["UserID"] %>==1)
         {
         debugger;
            $("#<%=txtFirstName.ClientID%>").prop('disabled',false);
            $("#<%=txtLastName.ClientID%>").prop('disabled',false);
            $("#<%=txtHighestQualificaiton.ClientID%>").prop('disabled',false);
            $("#<%=txtUserName.ClientID%>").prop('disabled',false);
            $("#<%=txtPassword.ClientID%>").prop('disabled',false);
            $("#<%=txtConfirmPassword.ClientID%>").prop('disabled',false);
            $("#<%=txtEmailID.ClientID%>").prop('disabled',false);
            $("#<%=txtMobileNO.ClientID%>").prop('disabled',false);
            $("#<%=ddlGroup.ClientID%>").prop('disabled',false);
            $("#<%=txtAddress1.ClientID%>").prop('disabled',false);
         }
         else{
            $('#<%=txtUserName.ClientID %>').attr("disabled", true);
            }
        }
    }
    
    function InsertUpdateUserDetails()
    {
         var status;
        $('#btnsubmit').prop('disabled','disabled');
         if(document.getElementById("<%=chkActive.ClientID%>").checked == true)
            status=1;
         else
            status = 0;   
            $('#btnsubmit').prop('disabled','disabled');

         PageMethods.InsertUpdateUserDetails(document.getElementById('<%=txtFirstName.ClientID%>').value,document.getElementById('<%=txtLastName.ClientID%>').value,
                                    document.getElementById('<%=txtHighestQualificaiton.ClientID%>').value ,document.getElementById('<%=txtAddress1.ClientID%>').value,
                                    document.getElementById('<%=txtMobileNO.ClientID%>').value ,document.getElementById('<%=txtUserName.ClientID%>').value,
                                    document.getElementById('<%=txtEmailID.ClientID%>').value,document.getElementById('<%=txtPassword.ClientID%>').value,
                                    document.getElementById('<%=HiddenGroupID.ClientID%>').value,document.getElementById('<%=HiddenUserID.ClientID%>').value,status, Onsuccess)
    }
    function Onsuccess(response)
    {
         var trconfirm =  document.getElementById("<%=trLblconfirmPassword.ClientID%>")
         var trpassword =  document.getElementById("<%=trLblPassword.ClientID%>")
        switch(response)
        {
            case 150:
                jAlert('User already exists', 'Information Message', function(r) {
                });
                break;
            case 100:
                jAlert('User details submitted successfully', 'Information Message', function(r) {
                  BindGroupName();
                  readonlyTrue();  
                  location.href = "../home/DisplayGroup.aspx";
                });
                break;
            case 50:
                jAlert('User details updated successfully', 'Information Message', function(r) {
                         BindGroupName();
                         readonlyTrue();
                        if(trconfirm!=null)
                            trconfirm.style.display = "none";
                        if(trpassword!=null)
                            trpassword.style.display="none" ;
                });            
                break;
            case -1:
            case 0:
                jAlert('User details not submitted/updated.', 'Information Message', function(r) {}); 
                break;
        }
    }
    function OnBlurUserName(control)
    {        
//        var data="";
//        if(document.getElementById("ctl00_ContentPlaceHolder1_HiddenUserID").value != "")
//        {
//            data="{Username:'"+$('#<%=txtUserName.ClientID %>').val()+"',code: '" + document.getElementById("<%=HiddenUserID.ClientID%>").value + "'}";
//        }
//        else
//        {
//            data="{Username:'"+$('#<%=txtUserName.ClientID %>').val()+"',code: '" + 0 + "'}";
//        }
        $.ajax({
            type:"POST",
            url:"CreateUser.aspx/CheckUserName",
            data:"{Username:'"+$('#<%=txtUserName.ClientID %>').val()+"',code: '" + document.getElementById("<%=HiddenUserID.ClientID%>").value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType:"json",
            success:function(msg)
            {
                if(msg!="" && msg!=null && msg.d!="null")
                {
                    if(msg.d!="" && msg.d!="null" && msg.d!=null)
                    {
                        if(msg.d==100)
                        {
                            jAlert('User already exists.', 'Information Message', function(r) { $('#<%=txtUserName.ClientID %>').focus(); });
                        }    
                        else if(msg.d==-2)
                        {
                            InsertUpdateUserDetails();
                        }    
                    }
                    else
                    {
                        jAlert('User details not loading', 'Error Message', function(r) {});
                    }
                }
                else
                {
                    jAlert('User details error in loading', 'Error Message', function(r) {});
                }
            },
            error:function()
            {
                jAlert('User details not load', 'Error Message', function(r) {});
            }
        });
    }
     function OnBlurEmail(control)
    {        
        var data="";
        if(document.getElementById("<%=HiddenUserID.ClientID%>").value != "")
        {
            data="{Emailid:'"+$('#<%=txtEmailID.ClientID %>').val()+"',code: '" + document.getElementById("<%=HiddenUserID.ClientID%>").value + "'}";
        }
        else
        {
            data="{Emailid:'"+$('#<%=txtEmailID.ClientID %>').val()+"',code: '" + 0 + "'}";
        }
        
        $.ajax({
            type:"POST",
            url:"CreateUser.aspx/CheckEmail",
            data: data,
            contentType: "application/json; charset=utf-8",
            dataType:"json",
            success:function(msg)
            {
                if(msg!="" && msg!=null && msg.d!="null")
                {
                    if(msg.d!="" && msg.d!="null" && msg.d!=null)
                    {
                        if(msg.d==100)
                        {
                            jAlert('Email ID already exists','Error Message', function(r) { $('#<%=txtEmailID.ClientID %>').focus(); });
                            
                        }    
                        else if(msg.d==-2)
                        {                            
                            OnBlurUserName($('#<%=txtUserName.ClientID %>'));
                        }    
                    }
                    else
                    {
                        jAlert('Error Occured in Email Loading', 'Error Message', function(r) {});
                    }
                }
                else
                {
                    
                }
            },
            error:function()
            {
                jAlert('Error Occured in Email Load', 'Error Message', function(r) {});
            }
        });
    }
    
    function OnBlurMobile(control)
    {        
        var data="";
        if(document.getElementById("<%=HiddenUserID.ClientID%>").value != "")
        {
            data="{MobileNO:'"+$('#<%=txtMobileNO.ClientID %>').val()+"',code: '" + document.getElementById("<%=HiddenUserID.ClientID%>").value + "'}";
        }
        else
        {
            data="{MobileNO:'"+$('#<%=txtMobileNO.ClientID %>').val()+"',code: '" + 0 + "'}";
        }
        $.ajax({
            type:"POST",
            url:"CreateUser.aspx/CheckMobile",
            data: data,
            contentType: "application/json; charset=utf-8",
            dataType:"json",
            success:function(msg)
            {
                if(msg!="" && msg!=null && msg.d!="null")
                {
                    if(msg.d!="" && msg.d!="null" && msg.d!=null)
                    {
                        if(msg.d==100)
                        {
                            jAlert('Contact No. already exists.','Loading Error', function(r) { $('#<%=txtMobileNO.ClientID %>').focus(); });
                        }    
                        else if(msg.d==-2)
                        {
                            OnBlurEmail($('#<%=txtEmailID.ClientID %>'));
                        }    
                    }
                    else
                    {
                        jAlert('Error Occured in Contact No. Loading', 'Loading Error', function(r) {});
                    }
                }
                else
                {
                    
                }
            },
            error:function()
            {
                jAlert('Error Occured in Contact No. Load', 'Loading Error', function(r) {});
            }
        });
    }

    function getadmindetails()
    {
    debugger;
     if( <%= Session["UserID"] %>==1)
     {
      $("txtLastName").prop('disabled', false);
      $("txtHighestQualificaiton").prop('disabled', false);
      $("txtAddress1").prop('disabled', false);
      $("txtEmailID").prop('disabled', false);
      $("txtMobileNO").prop('disabled', false);
      
        }
     }
     

    function Redirectpage()
    {
        $.ajax({
            type:"POST",
            url:"CreateUser.aspx/CheckuserExistsInGroup",
            data:"{username:'"+$('#<%=txtUserName.ClientID %>').val()+"'}",
            contentType: "application/json; charset=utf-8",
            dataType:"json",
            success:function(msg)
            {
                if(msg!=null && msg!="null" && msg!="")
                {
                    jAlert('User Doesnt Exists', 'Information Message', function(r) {});
                }
                else
                {
                    jAler
                    ('User already exists', 'Information Message', function(r) {});
                }
            },
            error:function(){
                jAlert('User details not load', 'Error Message', function(r) {});
            }
        });
    }
    
    </script>

    <script language="javascript" type="text/javascript">


        function fnRequiredUser() {
            debugger;
            var firstName = document.getElementById('<%=txtFirstName.ClientID%>');
            var lastName = document.getElementById('<%=txtLastName.ClientID %>');
            var highestQualification = document.getElementById('<%=txtHighestQualificaiton.ClientID %>');
            var address1 = document.getElementById('<%=txtAddress1.ClientID%>');
            var userName = document.getElementById('<%=txtUserName.ClientID %>');
            var password = document.getElementById('<%=txtPassword.ClientID %>');
            var confirmPassword = document.getElementById('<%=txtConfirmPassword.ClientID%>');
         //   var emailid =document.getElementById('<%=txtEmailID.ClientID%>'); 
            var MobileNumber = document.getElementById('<%=txtMobileNO.ClientID%>');     
            var gn = document.getElementById('<%=txtMobileNO.ClientID%>');            
            if (LTrim(RTrim(firstName.value)) == '') 
            {
                 jAlert('Plz enter first name.', 'Enter first name', function(r) 
                 {
                    $('#<%=txtFirstName.ClientID %>').focus();
                 });
                return;
            } 
//             if (LTrim(RTrim(lastName.value)) == '') 
//             {
//                     jAlert('Plz select last name.', 'Enter last name', function(r) {
//                        $('#<%=txtLastName.ClientID %>').focus();
//                     });
//                     return;
//            } 
            if (LTrim(RTrim(highestQualification.value)) == '') 
            {
                     jAlert('Plz enter qualification.', 'Enter Qualification', function(r) {
                        $('#<%=txtHighestQualificaiton.ClientID %>').focus();
                     });
                     return;
            } 
            if (LTrim(RTrim(address1.value)) == '') 
            {
                     jAlert('Plz enter addresss.', 'Enter address', function(r) {
                        $('#<%=txtAddress1.ClientID %>').focus();
                     });
                     return;
            } 
            if (LTrim(RTrim(userName.value)) == '')
            {
                 jAlert('Plz enter user name.', 'Enter user name', function(r) 
                 {
                    $('#<%=txtUserName.ClientID %>').focus();
                 });
                  return;
            }
            if (LTrim(RTrim(MobileNumber.value)) == '') 
            {
                 jAlert('Plz enter mobile no..', 'Enter mobile number', function(r) 
                 {
                    $('#<%=txtMobileNO.ClientID %>').focus();
                 });
                 return;
             }
            if (LTrim(RTrim(password.value)) == '') 
            {
                 jAlert('Plz enter password.', 'Enter password', function(r) 
                 {
                    $('#<%=txtPassword.ClientID %>').focus();
                 });
                 return;
             }
            if (LTrim(RTrim(confirmPassword.value)) == '') 
            {
                 jAlert('Plz enter confirm password.', 'Enter confirm password', function(r) {
                    $('#<%=txtConfirmPassword.ClientID %>').focus();
                 });
                 return;
            }
            if (LTrim(RTrim(gn.value)) == '') 
            {
                 jAlert('Plz select group name.', 'Select Group Name', function(r) {
                    $('#<%=ddlGroup.ClientID %>').focus();
                 });
                 return;
            }
            if (LTrim(RTrim(confirmPassword.value)) == '') 
            {
                 jAlert('Plz enter confirm password.', 'Enter confirm password', function(r) {
                    $('#<%=txtConfirmPassword.ClientID %>').focus();
                 });
                 return;
            }
            if (LTrim(RTrim(password.value)).length < 6) 
            {
                 jAlert('Password should be six character or more.', 'Enter password', function(r) 
                 {
                     $('#<%=txtPassword.ClientID %>').focus();
                 });
                 return;
            }
            if (LTrim(RTrim(password.value)) != LTrim(RTrim(confirmPassword.value))) 
            {
                 jAlert('Password and confirm password mismatch.', 'Enter confirm password', function(r) 
                 {
                     $('#<%=txtConfirmPassword.ClientID %>').focus();
                 });
                 return;
            }
//            if (LTrim(RTrim(emailid.value)) == '') 
//            {
//                jAlert('Plz enter email id  If you forgot your password.', 'Enter email', function(r)
//                {
//                    $('#<%=txtEmailID.ClientID %>').focus();
//                });
//                return;
//            }
//            if(validateEmail(emailid.value.toLowerCase())==false) {
//          
//                 jAlert('Plz enter valid email id.', 'Enter valid email', function(r) 
//                 {
//                    $('#<%=txtEmailID.ClientID %>').focus();
//                 });
//                 return;
//            }

             OnBlurMobile($('#<%=txtMobileNO.ClientID %>'));
        }
    </script>

    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" EnableViewState="true">
    </asp:ScriptManager>
    <asp:HiddenField ID="HiddenStaffid" runat="server" EnableViewState="true" />
    <asp:HiddenField ID="HiddenCode" runat="server" EnableViewState="true" />
    <asp:HiddenField ID="HiddenGroupID" runat="server" EnableViewState="true" />
    <asp:HiddenField ID="HiddenUserID" runat="server" EnableViewState="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator Tools >> User Creation</span>--%>
    <div class="header" style="background-color:#20b2aa;color:FloralWhite;">
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right">
                    First Name&nbsp;&nbsp;
                </td>
                <td>
                    <input type="text" id="txtFirstName"  runat="server" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 215px;" onKeyPress="return ValidateAlpha(event);"/>
                </td>
            </tr>
            <tr style="display:none;">
                <td class="Label" align="right">
                    Last Name&nbsp;&nbsp;
                </td>
                <td>
                    <input type="text" id="txtLastName" disabled="disabled" runat="server" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 215px;" onKeyPress="return ValidateAlpha(event);"/>
                </td>
            </tr>
            <tr id='trQualification'>
                <td class="Label" align="right">
                    Qualification&nbsp;&nbsp;
                </td>
                <td>
                    <input type="text"  id="txtHighestQualificaiton" runat="server" onfocus="DoFocus(this);"
                        onblur="DoBlur(this);" class="form-control input-sm" style="width: 215px;" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Address&nbsp;&nbsp;
                </td>
                <td>
                    <input type="text" disabled="disabled" id="txtAddress1" runat="server" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 215px;" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Email Address &nbsp;&nbsp;
                </td>
                <td>
                    <input type="text" disabled="disabled" id="txtEmailID" runat="server" class="form-control input-sm" style="text-transform: lowercase;
                        width: 215px;" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Mobile Number&nbsp;&nbsp;
                </td>
                <td>
                    <input type="text" disabled="disabled" id="txtMobileNO" runat="server" onfocus="DoFocus(this);" 
                        class="form-control input-sm" style="width: 215px;" maxlength="10" onkeydown="fnNumericvalidation(this);"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Group Name&nbsp;&nbsp;
                </td>
                <td align="left">
                    <asp:DropDownList ID="ddlGroup" disabled="disabled" runat="server" Width="215px" class="form-control input-sm" EnableViewState="true">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    User ID&nbsp;&nbsp;
                </td>
                <td>
                    
                <input type="text" id="txtUserName" runat="server" onfocus="DoFocus(this);" 
                        class="form-control input-sm" style="width: 215px; text-transform: none;" disabled/></td>
            </tr>
            <tr id="trLblPassword" runat="server">
                <td class="Label" align="right">
                    Password&nbsp;&nbsp;
                </td>
                <td>
                    <input type="password" id="txtPassword" runat="server" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 215px; text-transform: none;"  disabled/>
                </td>
            </tr>
            <tr runat="server" id="trLblconfirmPassword">
                <td class="Label" align="right">
                    Confirm Password&nbsp;&nbsp;
                </td>
                <td>
                    <input type="password" id="txtConfirmPassword" runat="server" onfocus="DoFocus(this);"
                        onblur="DoBlur(this);" class="form-control input-sm" style="width: 215px; text-transform: none;"  disabled/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Active&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <asp:CheckBox ID="chkActive" runat="server" Checked="true" />
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="4" align="left">
                <%--OnBlurMobile--%>
                <input type="button" onclick="fnRequiredUser();" id="btnsubmit" value="Submit" class="button" />
                   
                    <%--<input type="button" onclick="ClearForm();" value="Clear" class="button" />--%>
                    <input type="button" onclick="ClearForm();" value="Back" class="button" />
                  <%--  <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="window.location='../Home/DisplayGroup.aspx'">--%>
                   <%-- <input type="button" onclick="window.location='HomPg.aspx'" value="Exit" class="button" />--%>
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'">
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
