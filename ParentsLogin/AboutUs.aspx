<%@ Page Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="AboutUs.aspx.cs"
    Inherits="ParentsLogin_AboutUs" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap"
            rel="stylesheet">

        <script type="text/javascript">
            $(document).ready(function () {
                fnGetExistingDetails();
            });

            function fnGetExistingDetails() {
                $.ajax({
                    type: "POST",
                    url: "AboutUs.aspx/GetExistingBoardDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d && msg.d.length > 0) {
                            $('#aboutContent').html(msg.d[0].Code.replace(/\n/g, '<br/>'));
                        } else {
                            $('#aboutContent').html('<p class="no-data">Information is currently being updated. Please check back later.</p>');
                        }
                    },
                    error: function () {
                        $('#aboutContent').html('<p class="error-text">Unable to load school information. Please refresh the page.</p>');
                    }
                });
            }
        </script>

        <div class="about-container">
            <div class="about-card">
                <div class="about-header">
                    <div class="header-icon">
                        <i class="fas fa-school"></i>
                    </div>
                    <div class="header-text">
                        <h2>About Our School</h2>
                    </div>
                </div>

                <div class="about-body">
                    <div class="content-section">
                        <div id="aboutContent" class="dynamic-content">
                            <!-- Content loaded via AJAX -->
                            <div class="skeleton-loader"></div>
                            <div class="skeleton-loader" style="width: 80%;"></div>
                            <div class="skeleton-loader" style="width: 90%;"></div>
                        </div>
                    </div>

                    <div class="info-grid">
                        <div class="info-item">
                            <i class="fas fa-lightbulb"></i>
                            <h3>Our Vision</h3>
                            <p>To be a leading educational institution that empowers students to reach their full
                                potential.</p>
                        </div>
                        <div class="info-item">
                            <i class="fas fa-bullseye"></i>
                            <h3>Our Mission</h3>
                            <p>To provide high-quality education in a supportive and inclusive environment.</p>
                        </div>
                        <div class="info-item">
                            <i class="fas fa-heart"></i>
                            <h3>Our Values</h3>
                            <p>Integrity, Excellence, Respect, and Continuous Growth in everything we do.</p>
                        </div>
                    </div>
                </div>

                <div class="about-footer">
                    <p>&copy; <%= DateTime.Now.Year %> Edusoft ERP. All rights reserved.</p>
                </div>
            </div>
        </div>

        <style>
            :root {
                --primary: #2979FF;
                --primary-dark: #1C54B2;
                --secondary: #64748B;
                --bg-light: #F8FAFC;
                --white: #FFFFFF;
                --text-main: #1E293B;
                --text-muted: #64748B;
                --shadow-sm: 0 1px 3px rgba(0, 0, 0, 0.12), 0 1px 2px rgba(0, 0, 0, 0.24);
                --shadow-md: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
                --shadow-lg: 0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -2px rgba(0, 0, 0, 0.05);
                --radius: 16px;
            }

            .about-container {
                padding: 11px 20px;
                margin: 0 auto;
                font-family: 'Inter', sans-serif;
            }

            .about-card {
                background: var(--white);
                border-radius: var(--radius);
                box-shadow: var(--shadow-lg);
                overflow: hidden;
                border: 1px solid rgba(226, 232, 240, 0.8);
                animation: slideUp 0.6s ease-out;
            }

            @keyframes slideUp {
                from {
                    opacity: 0;
                    transform: translateY(20px);
                }

                to {
                    opacity: 1;
                    transform: translateY(0);
                }
            }

            .about-header {
                background: linear-gradient(135deg, var(--primary), var(--primary-dark));
                color: white;
                display: flex;
                align-items: center;
                gap: 25px;
            }

            .header-icon {
                width: 5%;
                border-radius: 20px;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 1.5rem;
            }

            .header-text h1 {
                font-size: 2.2rem;
                font-weight: 800;
                margin: 0;
                letter-spacing: -0.02em;
            }

            .header-text p {
                margin: 5px 0 0;
                opacity: 0.9;
                font-size: 1.1rem;
                font-weight: 300;
            }

            .about-body {
                padding: 40px;
            }

            .content-section {
                margin-bottom: 40px;
                line-height: 1.8;
                color: var(--text-main);
                font-size: 1.1rem;
            }

            .dynamic-content {
                min-height: 100px;
                white-space: pre-wrap;
            }

            .info-grid {
                display: grid;
                grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
                gap: 20px;
                margin-top: 20px;
            }

            .info-item {
                background: var(--bg-light);
                padding: 25px;
                border-radius: 12px;
                text-align: center;
                transition: transform 0.3s ease, box-shadow 0.3s ease;
                border: 1px solid #E2E8F0;
            }

            .info-item:hover {
                transform: translateY(-5px);
                box-shadow: var(--shadow-md);
                border-color: var(--primary);
            }

            .info-item i {
                font-size: 2rem;
                color: var(--primary);
                margin-bottom: 15px;
                display: block;
            }

            .info-item h3 {
                font-size: 1.25rem;
                font-weight: 700;
                margin-bottom: 10px;
                color: var(--text-main);
            }

            .info-item p {
                font-size: 0.95rem;
                color: var(--text-muted);
                margin: 0;
            }

            .about-footer {
                padding: 20px 40px;
                border-top: 1px solid #F1F5F9;
                background: #F8FAFC;
                text-align: center;
                color: var(--text-muted);
                font-size: 0.9rem;
            }

            .no-data,
            .error-text {
                text-align: center;
                padding: 20px;
                color: var(--secondary);
                font-style: italic;
            }

            /* Skeleton Loader */
            .skeleton-loader {
                height: 20px;
                background: #E2E8F0;
                border-radius: 4px;
                margin-bottom: 12px;
                animation: pulse 1.5s infinite ease-in-out;
            }

            @keyframes pulse {
                0% {
                    opacity: 0.6;
                }

                50% {
                    opacity: 1;
                }

                100% {
                    opacity: 0.6;
                }
            }

            @media (max-width: 768px) {
                .about-header {
                    flex-direction: column;
                    text-align: center;
                    padding: 30px 20px;
                }

                .header-text h1 {
                    font-size: 1.8rem;
                }

                .about-body {
                    padding: 30px 20px;
                }
            }
        </style>
    </asp:Content>