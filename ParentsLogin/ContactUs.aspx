<%@ Page Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="ContactUs.aspx.cs" Inherits="ParentsLogin_ContactUs" %>


    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap"
            rel="stylesheet">
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">

        <script type="text/javascript">
            $(document).ready(function () {
                fnGetExistingDetails();
            });

            function fnGetExistingDetails() {
                $.ajax({
                    type: "POST",
                    url: "ContactUs.aspx/GetExistingBoardDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d && msg.d.length > 0) {
                            AssignvalueTextBoxes(msg.d[0]);
                        } else {
                            console.error('Contact details not found');
                            $('.contact-cards-container').html('<div class="no-data-msg">Contact information is currently unavailable.</div>');
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error('AJAX Error: ' + error);
                    }
                });
            }

            function AssignvalueTextBoxes(item) {
                $('#txtaddress').html(item.Address);
                $('#txtSchoolName').html(item.Name);
                $('#txtNumber').html(item.ContactNo);
                $('#txtNumber1').html(item.ContactNo1);
                $('#txtSchoolEmail').html(item.Email);
                $('#txtManager').html(item.AC1);
                $('#txtManagerNumber').html(item.AC);

                // Set href for contact links if they exist
                if (item.Email) $('#emailLink').attr('href', 'mailto:' + item.Email);
                if (item.ContactNo) $('#phoneLink1').attr('href', 'tel:' + item.ContactNo);
                if (item.ContactNo1) $('#phoneLink2').attr('href', 'tel:' + item.ContactNo1);
            }
        </script>

        <style>
            :root {
                --primary-gradient: linear-gradient(135deg, #4f46e5, #0ea5e9);
                --card-bg: #ffffff;
                --text-heading: #1e293b;
                --text-body: #475569;
                --bg-page: #f8fafc;
                --accent: #0ea5e9;
                --shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -2px rgba(0, 0, 0, 0.05);
                --border-radius: 16px;
            }

            .contact-page-container {
                font-family: 'Inter', sans-serif;
                padding: 4px;
                background-color: var(--bg-page);
                min-height: 80vh;
                animation: fadeIn 0.8s ease-out;
            }

            @keyframes fadeIn {
                from {
                    opacity: 0;
                    transform: translateY(10px);
                }

                to {
                    opacity: 1;
                    transform: translateY(0);
                }
            }

            .main-card {
                background: var(--card-bg);
                border-radius: var(--border-radius);
                box-shadow: var(--shadow);
                overflow: hidden;
                margin: 0 auto;
                border: 1px solid rgba(226, 232, 240, 0.8);
            }

            .card-header {
                background: var(--primary-gradient);
                text-align: center;
                color: white;
                position: relative;
            }

            .card-header h1 {
                font-size: 2.5rem;
                font-weight: 800;
                margin: 0;
                letter-spacing: -0.025em;
            }

            .card-header p {
                font-size: 1.1rem;
                opacity: 0.9;
                margin-top: 10px;
                font-weight: 300;
            }

            .card-body {
                padding: 40px;
            }

            .school-info-section {
                display: flex;
                align-items: center;
                gap: 20px;
                margin-bottom: 40px;
                padding-bottom: 25px;
                border-bottom: 1px solid #eef2f6;
            }

            .school-logo-frame {
                width: 80px;
                height: 80px;
                background: #f1f5f9;
                border-radius: 12px;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 2.5rem;
                color: var(--accent);
                flex-shrink: 0;
            }

            .school-name-display h2 {
                font-size: 1.15rem !important;
                color: var(--text-heading);
                margin: 0;
                font-weight: 700;
            }

            .school-name-display p {
                margin: 5px 0 0;
                color: var(--accent);
                font-weight: 500;
                text-transform: uppercase;
                font-size: 0.9rem;
                letter-spacing: 0.05em;
            }

            .info-grid {
                display: grid;
                grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
                gap: 24px;
            }

            .info-card {
                background: #fdfdfd;
                border: 1px solid #f1f5f9;
                border-radius: 12px;
                padding: 24px;
                transition: all 0.3s ease;
                position: relative;
                overflow: hidden;
            }

            .info-card:hover {
                transform: translateY(-5px);
                border-color: var(--accent);
                box-shadow: 0 4px 12px rgba(14, 165, 233, 0.1);
            }

            .info-card i {
                display: block;
                font-size: 1.5rem;
                color: var(--accent);
                margin-bottom: 16px;
            }

            .info-card .label {
                font-size: 0.85rem;
                color: var(--text-body);
                text-transform: uppercase;
                font-weight: 600;
                letter-spacing: 0.03em;
                margin-bottom: 8px;
            }

            .info-card .value {
                font-size: 0.95rem !important;
                color: var(--text-heading);
                font-weight: 500;
                line-height: 1.6;
                margin: 0;
            }

            .full-width {
                grid-column: 1 / -1;
            }

            .manager-badge {
                background: #f0f9ff;
                border-left: 4px solid var(--accent);
                padding: 15px;
                margin-top: 20px;
                border-radius: 0 8px 8px 0;
            }

            .contact-links a {
                color: var(--accent);
                text-decoration: none;
                transition: opacity 0.2s;
            }

            .contact-links a:hover {
                opacity: 0.7;
            }

            @media (max-width: 640px) {
                .card-header h1 {
                    font-size: 1.8rem;
                }

                .card-body {
                    padding: 25px;
                }

                .school-info-section {
                    flex-direction: column;
                    text-align: center;
                }

                .info-grid {
                    grid-template-columns: 1fr;
                }
            }
        </style>

        <div class="contact-page-container">
            <div class="main-card">
                <div class="card-header">
                    <h2>Contact Us</h2>
                </div>

                <div class="card-body">
                    <div class="school-info-section">
                        <div class="school-logo-frame">
                            <i class="fas fa-university"></i>
                        </div>
                        <div class="school-name-display">
                            <h2 id="txtSchoolName">Loading...</h2>
                            <p>Education Portal | Secure Communication</p>
                        </div>
                    </div>

                    <div class="info-grid">
                        <!-- Address Card -->
                        <div class="info-card full-width">
                            <i class="fas fa-location-dot"></i>
                            <div class="label">Locate Us</div>
                            <div class="value" id="txtaddress">Fetching address details...</div>
                        </div>

                        <!-- Email Card -->
                        <div class="info-card">
                            <i class="fas fa-envelope-open-text"></i>
                            <div class="label">Official Email</div>
                            <div class="value contact-links">
                                <a id="emailLink" href="javascript:void(0)"><span
                                        id="txtSchoolEmail">Loading...</span></a>
                            </div>
                        </div>

                        <!-- Contact Card 1 -->
                        <div class="info-card">
                            <i class="fas fa-phone-volume"></i>
                            <div class="label">Office Number (Primary)</div>
                            <div class="value contact-links">
                                <a id="phoneLink1" href="javascript:void(0)"><span id="txtNumber">Loading...</span></a>
                            </div>
                        </div>

                        <!-- Contact Card 2 -->
                        <div class="info-card">
                            <i class="fas fa-headset"></i>
                            <div class="label">Office Number (Secondary)</div>
                            <div class="value contact-links">
                                <a id="phoneLink2" href="javascript:void(0)"><span id="txtNumber1">Loading...</span></a>
                            </div>
                        </div>

                        <!-- Manager Card -->
                        <div class="info-card">
                            <i class="fas fa-user-tie"></i>
                            <div class="label">Manager Information</div>
                            <div class="value">
                                <div id="txtManager" style="font-weight: 700; color: var(--text-heading);">Loading...
                                </div>
                                <div class="manager-badge">
                                    <i class="fas fa-phone"
                                        style="font-size: 0.9rem; display: inline; margin-right: 8px;"></i>
                                    <span id="txtManagerNumber" style="font-size: 0.95rem;">Loading...</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Content>