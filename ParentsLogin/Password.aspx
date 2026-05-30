<%@ Page Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Password.aspx.cs" Inherits="Parent_Password"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Google Fonts & FontAwesome -->
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">

    <style>
        :root {
            --primary-color: #4f46e5;
            --primary-gradient: linear-gradient(135deg, #4f46e5, #0ea5e9);
            --card-bg: #ffffff;
            --text-main: #1e293b;
            --text-muted: #64748b;
            --input-bg: #f8fafc;
            --input-border: #e2e8f0;
            --input-focus: #4f46e5;
            --error-color: #ef4444;
            --success-color: #10b981;
            --shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1), 0 10px 10px -5px rgba(0, 0, 0, 0.04);
            --radius-lg: 20px;
            --radius-md: 12px;
        }

        .password-page-container {
            font-family: 'Inter', sans-serif;
            padding: 40px 15px;
            min-height: 80vh;
            display: flex;
            justify-content: center;
            align-items: flex-start;
            background-color: #f1f5f9;
        }

        .password-card {
            background: var(--card-bg);
            width: 100%;
            max-width: 480px;
            border-radius: var(--radius-lg);
            box-shadow: var(--shadow);
            overflow: hidden;
            animation: slideUp 0.6s ease-out;
        }

        @keyframes slideUp {
            from { opacity: 0; transform: translateY(30px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .card-header {
            background: var(--primary-gradient);
            padding: 40px 30px;
            text-align: center;
            color: white;
        }

        .card-header i {
            font-size: 3rem;
            margin-bottom: 15px;
            display: block;
            text-shadow: 0 4px 10px rgba(0,0,0,0.1);
        }

        .card-header h2 {
            margin: 0;
            font-size: 1.75rem;
            font-weight: 700;
            letter-spacing: -0.025em;
        }

        .card-header p {
            margin: 8px 0 0;
            opacity: 0.9;
            font-weight: 300;
            font-size: 0.95rem;
        }

        .card-body {
            padding: 40px 35px;
        }

        .form-group {
            margin-bottom: 24px;
            position: relative;
        }

        .form-group label {
            display: block;
            margin-bottom: 8px;
            font-weight: 600;
            color: var(--text-main);
            font-size: 0.9rem;
        }

        .input-container {
            position: relative;
            display: flex;
            align-items: center;
        }

        .input-container i {
            position: absolute;
            left: 16px;
            color: var(--text-muted);
            font-size: 1.1rem;
            transition: color 0.3s;
        }

        .inputText, .inputPassword {
            width: 100% !important;
            padding: 14px 16px 14px 48px !important;
            background: var(--input-bg) !important;
            border: 2px solid var(--input-border) !important;
            border-radius: var(--radius-md) !important;
            font-family: inherit !important;
            font-size: 1rem !important;
            color: var(--text-main) !important;
            transition: all 0.3s ease !important;
            box-sizing: border-box !important;
            outline: none !important;
        }

        .inputText:disabled {
            background: #f1f5f9 !important;
            color: #94a3b8 !important;
            cursor: not-allowed;
            border-style: dashed !important;
        }

        .inputContainer:focus-within i {
            color: var(--input-focus);
        }

        .inputText:focus, .inputPassword:focus {
            border-color: var(--input-focus) !important;
            background: white !important;
            box-shadow: 0 0 0 4px rgba(79, 70, 229, 0.1) !important;
        }

        .submit-btn-container {
            margin-top: 32px;
        }

        .btn-primary-gradient {
            width: 100%;
            background: var(--primary-gradient);
            color: white;
            border: none;
            padding: 16px;
            border-radius: var(--radius-md);
            font-size: 1.05rem;
            font-weight: 700;
            cursor: pointer;
            transition: all 0.3s;
            box-shadow: 0 10px 15px -3px rgba(79, 70, 229, 0.3);
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 10px;
        }

        .btn-primary-gradient:hover {
            transform: translateY(-2px);
            box-shadow: 0 15px 20px -5px rgba(79, 70, 229, 0.4);
            filter: brightness(1.1);
        }

        .btn-primary-gradient:active {
            transform: translateY(0);
        }

        .toggle-password {
            position: absolute;
            right: 16px;
            cursor: pointer;
            color: var(--text-muted);
            z-index: 10;
        }
        
        .toggle-password:hover {
            color: var(--text-main);
        }

        @media (max-width: 480px) {
            .password-page-container {
                padding: 20px 10px;
            }
            .card-body {
                padding: 30px 20px;
            }
        }
    </style>

    <script type="text/javascript">
        function fnRequiredConfirmPassword() {
            var Isvalid = true;
            var userName = $('#txtUserName').val().trim();
            var oldPass = $('#txtOldPassword').val().trim();
            var newPass = $('#txtNewPassword').val().trim();
            var confirmPass = $('#txttConfirmPassword').val().trim();

            if (userName == '') {
                jAlert('Please enter user name', 'Validation Error', function() { $('#txtUserName').focus(); });
                return false;
            }
            if (oldPass == '') {
                jAlert('Please enter current password', 'Validation Error', function() { $('#txtOldPassword').focus(); });
                return false;
            }
            if (newPass == '') {
                jAlert('Please enter new password', 'Validation Error', function() { $('#txtNewPassword').focus(); });
                return false;
            }
            if (confirmPass == '') {
                jAlert('Please enter confirm password', 'Validation Error', function() { $('#txttConfirmPassword').focus(); });
                return false;
            }

            if (newPass != confirmPass) {
                jAlert('Password and confirm password mismatch', 'Validation Error', function() { $('#txttConfirmPassword').focus(); });
                return false;
            }

            ChangePassword();
        }

        function ChangePassword() {
            // Show loading state if button was clicked
            var btn = $('#btnsubmit');
            var originalVal = btn.val();
            btn.val('Processing...').prop('disabled', true);

            $.ajax({
                type: "POST",
                url: "../ParentsLogin/Password.aspx/Changepassword",
                data: JSON.stringify({
                    Username: $('#txtUserName').val().trim(),
                    oldpassword: $('#txtOldPassword').val().trim(),
                    newpassword: $('#txtNewPassword').val().trim()
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    btn.val(originalVal).prop('disabled', false);
                    switch (msg.d) {
                        case 100:
                            jAlert('Password changed successfully!', 'Success', function (r) {
                                location.href = "../frmLogin.aspx";
                            });
                            break;
                        case 50:
                            jAlert('User name does not exist', 'Error', function() { $('#txtUserName').focus(); });
                            break;
                        case -1:
                            jAlert('Invalid user name', 'Error', function() { $('#txtUserName').focus(); });
                            break;
                        case -2:
                            jAlert('Incorrect current password', 'Error', function() { $('#txtOldPassword').focus(); });
                            break;
                        default:
                            jAlert('Error occurred. Please try again.', 'Error', function() { $('#txtUserName').focus(); });
                            break;
                    }
                },
                error: function() {
                    btn.val(originalVal).prop('disabled', false);
                    jAlert('A server error occurred. Please try again later.', 'Error');
                }
            });
        }

        function togglePasswordVisibility(id, iconId) {
            var input = $("#" + id);
            var icon = $("#" + iconId);
            if (input.attr("type") === "password") {
                input.attr("type", "text");
                icon.removeClass("fa-eye").addClass("fa-eye-slash");
            } else {
                input.attr("type", "password");
                icon.removeClass("fa-eye-slash").addClass("fa-eye");
            }
        }
    </script>

    <div class="password-page-container">
        <div class="password-card">
            <div class="card-header">
                <i class="fas fa-shield-halved"></i>
                <h2>Security Settings</h2>
                <p>Update your password to keep your account safe</p>
            </div>

            <div class="card-body">
                <div class="form-group">
                    <label>User Name</label>
                    <div class="input-container">
                        <i class="fas fa-user-circle"></i>
                        <input type="text" id="txtUserName" value='<%=Session["StudentCode"]%>' class="inputText" disabled="disabled" />
                    </div>
                </div>

                <div class="form-group">
                    <label>Current Password</label>
                    <div class="input-container">
                        <i class="fas fa-key"></i>
                        <input type="password" id="txtOldPassword" class="inputPassword" placeholder="Enter current password" />
                        <i class="fas fa-eye toggle-password" id="eyeOld" onclick="togglePasswordVisibility('txtOldPassword', 'eyeOld')"></i>
                    </div>
                </div>

                <div class="form-group">
                    <label>New Password</label>
                    <div class="input-container">
                        <i class="fas fa-lock"></i>
                        <input type="password" id="txtNewPassword" class="inputPassword" placeholder="Enter new password" />
                        <i class="fas fa-eye toggle-password" id="eyeNew" onclick="togglePasswordVisibility('txtNewPassword', 'eyeNew')"></i>
                    </div>
                </div>

                <div class="form-group">
                    <label>Confirm Password</label>
                    <div class="input-container">
                        <i class="fas fa-lock-check"></i>
                        <input type="password" id="txttConfirmPassword" class="inputPassword" placeholder="Confirm your new password" />
                        <i class="fas fa-eye toggle-password" id="eyeConfirm" onclick="togglePasswordVisibility('txttConfirmPassword', 'eyeConfirm')"></i>
                    </div>
                </div>

                <div class="submit-btn-container">
                    <button type="button" id="btnsubmit" class="btn-primary-gradient" onclick="fnRequiredConfirmPassword()">
                        <i class="fas fa-check-circle"></i> Update Password
                    </button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>