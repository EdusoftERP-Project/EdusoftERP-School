<%@ Page Title="Transport Details" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="busdetails.aspx.cs" Inherits="ParentsLogin_busdetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap" rel="stylesheet">
    <style type="text/css">
        :root {
            --primary-color: #4361ee;
            --secondary-color: #3f37c9;
            --accent-color: #4895ef;
            --bg-light: #f8f9fa;
            --text-main: #2b2d42;
            --text-muted: #6c757d;
            --glass-bg: rgba(255, 255, 255, 0.95);
            --shadow-soft: 0 10px 30px rgba(0, 0, 0, 0.05);
            --card-radius: 16px;
        }

        .notices-page-container {
            padding: 30px;
            background: linear-gradient(135deg, #f0f4ff 0%, #ffffff 100%);
            background-image: radial-gradient(circle at 2px 2px, rgba(67, 97, 238, 0.05) 1px, transparent 0);
            background-size: 30px 30px;
            min-height: calc(100vh - 100px);
            font-family: 'Inter', sans-serif;
        }

        .page-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 30px;
            padding-bottom: 15px;
            border-bottom: 2px solid #eef2ff;
        }

        .header-title {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .header-title i {
            font-size: 28px;
            color: var(--primary-color);
            background: rgba(67, 97, 238, 0.1);
            width: 50px;
            height: 50px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 12px;
        }

        .header-text h1 {
            font-size: 24px;
            font-weight: 700;
            margin: 0;
            color: var(--text-main);
        }

        .header-text p {
            font-size: 14px;
            color: var(--text-muted);
            margin: 0;
        }

        .notices-list {
            display: flex;
            flex-direction: column;
            gap: 25px;
        }

        .transport-card {
            background: var(--glass-bg);
            border: 1px solid rgba(255, 255, 255, 0.3);
            border-radius: var(--card-radius);
            padding: 24px;
            box-shadow: var(--shadow-soft);
            transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            position: relative;
            overflow: hidden;
            display: flex;
            flex-direction: column;
            gap: 20px;
            animation: fadeInUp 0.5s ease forwards;
        }

        .transport-card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 6px;
            height: 100%;
            background: var(--primary-color);
            border-radius: 6px 0 0 6px;
        }

        .transport-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 15px 35px rgba(67, 97, 238, 0.15), 0 5px 15px rgba(0, 0, 0, 0.05);
            border-color: rgba(67, 97, 238, 0.3);
            background: #ffffff;
        }

        .transport-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            border-bottom: 2px dashed #edf2f7;
            padding-bottom: 15px;
        }

        .bus-title {
            font-size: 22px;
            font-weight: 700;
            color: var(--text-main);
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .bus-title i {
            color: var(--primary-color);
            background: #eef2ff;
            padding: 12px;
            border-radius: 10px;
            font-size: 20px;
        }

        .status-badge {
            padding: 6px 16px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }

        .status-active {
            background: #d1fae5;
            color: #059669;
            border: 1px solid #34d399;
        }

        .status-inactive {
            background: #fee2e2;
            color: #dc2626;
            border: 1px solid #f87171;
        }

        .transport-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
        }

        .detail-group {
            display: flex;
            flex-direction: column;
            gap: 5px;
        }

        .detail-label {
            font-size: 12px;
            color: var(--text-muted);
            text-transform: uppercase;
            font-weight: 600;
            letter-spacing: 0.5px;
        }

        .detail-value {
            font-size: 15px;
            color: var(--text-main);
            font-weight: 600;
            display: flex;
            align-items: center;
            gap: 8px;
            word-break: break-word;
        }

        .detail-value i {
            color: var(--accent-color);
            font-size: 14px;
        }

        .personnel-section, .billing-section {
            background: #f8fafc;
            border-radius: 12px;
            padding: 18px;
            border: 1px solid #e2e8f0;
            display: flex;
            flex-direction: column;
            gap: 12px;
        }

        .section-title {
            font-size: 13px;
            font-weight: 700;
            color: #475569;
            margin-bottom: 8px;
            text-transform: uppercase;
            display: flex;
            align-items: center;
            gap: 8px;
            border-bottom: 1px solid #e2e8f0;
            padding-bottom: 8px;
        }

        .section-title i {
            color: var(--secondary-color);
        }

        /* Loading Skeleton */
        .skeleton {
            background: #eee;
            background: linear-gradient(110deg, #ececec 8%, #f5f5f5 18%, #ececec 33%);
            border-radius: 10px;
            background-size: 200% 100%;
            animation: 1.5s shine linear infinite;
        }

        @keyframes shine {
            to {
                background-position-x: -200%;
            }
        }

        .no-data {
            text-align: center;
            padding: 80px 20px;
            background: white;
            border-radius: 20px;
            border: 2px dashed #e2e8f0;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
        }

        .no-data i {
            font-size: 60px;
            color: #cbd5e0;
            margin-bottom: 20px;
        }

        @media (max-width: 768px) {
            .transport-header {
                flex-direction: column;
                align-items: flex-start;
                gap: 15px;
            }
            .status-badge {
                align-self: flex-start;
            }
            .notices-page-container {
                padding: 15px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="notices-page-container">
        <div class="page-header">
            <div class="header-title">
                <i class="fa-solid fa-bus"></i>
                <div class="header-text">
                    <h1>Transport Details</h1>
                    <p>View complete breakdown of bus assignments and schedules</p>
                </div>
            </div>
        </div>

        <div id="transport-container" class="notices-list">
            <!-- Loading Skeleton -->
            <div class="transport-card">
                <div class="transport-header">
                    <div class="skeleton" style="height: 40px; width: 200px;"></div>
                    <div class="skeleton" style="height: 30px; width: 80px; border-radius: 20px;"></div>
                </div>
                <div class="transport-grid">
                    <div class="skeleton" style="height: 50px; width: 100%;"></div>
                    <div class="skeleton" style="height: 50px; width: 100%;"></div>
                    <div class="skeleton" style="height: 50px; width: 100%;"></div>
                    <div class="skeleton" style="height: 50px; width: 100%;"></div>
                </div>
                <div class="transport-grid">
                    <div class="skeleton" style="height: 120px; width: 100%;"></div>
                    <div class="skeleton" style="height: 120px; width: 100%;"></div>
                    <div class="skeleton" style="height: 120px; width: 100%;"></div>
                </div>
            </div>
        </div>
    </div>

    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            getexistingnews();
        });

        function getexistingnews() {
            $.ajax({
                type: "POST",
                url: "busdetails.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#transport-container').empty();
                    
                    if (msg && msg.d && msg.d.length > 0) {
                        $.each(msg.d, function (index, item) {
                            renderTransportCard(item, index);
                        });
                    } else {
                        $('#transport-container').append(`
                            <div class="no-data">
                                <i class="fa-solid fa-bus-slash"></i>
                                <h3>No Transport Details Found</h3>
                                <p>There is no available bus routing information linked to your profile right now.</p>
                            </div>
                        `);
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Error fetching bus details:", error);
                    $('#transport-container').html(`
                        <div class="no-data" style="border-color: #feb2b2; background: #fff5f5;">
                            <i class="fa-solid fa-circle-exclamation" style="color: #f56565;"></i>
                            <h3>Error Loading Details</h3>
                            <p>Something went wrong while fetching the transport details. Please try refreshing.</p>
                        </div>
                    `);
                }
            });
        }

        function renderTransportCard(item, index) {
            const registrationDate = item.Restrict || 'N/A';
            const busNo = item.RMNo || 'N/A';
            const destination = item.Remark4 || 'N/A';
            const driverName = item.Subject || 'N/A';
            const driverNo = item.DriverName || 'N/A';
            const attendantName = item.BusNo || 'N/A';
            const attendantNo = item.Name1 || 'N/A';
            const serviceStart = item.result || 'N/A';
            const startMonth = item.Remark2 || 'N/A';
            const endMonth = item.Retion_C_C || 'N/A';
            const noOfMonth = item.Remark1 || 'N/A';
            const monthlyFee = item.Remark3 || 'N/A';
            const pickTime = item.FatherName || 'N/A';
            const dropTime = item.Mother_Email_Address || 'N/A';
            const status = item.AC || 'N/A';

            let statusClass = 'status-inactive';
            if (status.toUpperCase() === 'ACTIVE' || status.toUpperCase() === 'YES' || status.toUpperCase() === 'APPROVED') {
                statusClass = 'status-active';
            }

            const card = `
                <div class="transport-card" style="animation-delay: ${index * 0.1}s; opacity: 0;">
                    <div class="transport-header">
                        <div class="bus-title">
                            <i class="fa-solid fa-bus-simple"></i>
                            <div>
                                <div style="font-size: 13px; color: var(--text-muted); font-weight: 600; text-transform: uppercase;">Bus Number</div>
                                ${busNo}
                            </div>
                        </div>
                        <div class="status-badge ${statusClass}">${status}</div>
                    </div>

                    <div class="transport-grid" style="border-bottom: 1px dashed #e2e8f0; padding-bottom: 20px;">
                        <div class="detail-group">
                            <span class="detail-label">Destination Route</span>
                            <span class="detail-value"><i class="fa-solid fa-map-location-dot"></i> ${destination}</span>
                        </div>
                        <div class="detail-group">
                            <span class="detail-label">Service Start Date</span>
                            <span class="detail-value"><i class="fa-regular fa-calendar-check"></i> ${serviceStart}</span>
                        </div>
                        <div class="detail-group">
                            <span class="detail-label">Pick Time</span>
                            <span class="detail-value"><i class="fa-regular fa-clock"></i> ${pickTime}</span>
                        </div>
                        <div class="detail-group">
                            <span class="detail-label">Drop Time</span>
                            <span class="detail-value"><i class="fa-solid fa-clock-rotate-left"></i> ${dropTime}</span>
                        </div>
                    </div>

                    <div class="transport-grid">
                        <div class="personnel-section">
                            <div class="section-title"><i class="fa-solid fa-id-card"></i> Driver Info</div>
                            <div class="detail-group">
                                <span class="detail-label">Name</span>
                                <span class="detail-value">${driverName}</span>
                            </div>
                            <div class="detail-group">
                                <span class="detail-label">Contact</span>
                                <span class="detail-value"><i class="fa-solid fa-phone"></i> ${driverNo}</span>
                            </div>
                        </div>

                        <div class="personnel-section">
                            <div class="section-title"><i class="fa-solid fa-user-shield"></i> Attendant Info</div>
                            <div class="detail-group">
                                <span class="detail-label">Name</span>
                                <span class="detail-value">${attendantName}</span>
                            </div>
                            <div class="detail-group">
                                <span class="detail-label">Contact</span>
                                <span class="detail-value"><i class="fa-solid fa-phone"></i> ${attendantNo}</span>
                            </div>
                        </div>

                        <div class="billing-section">
                            <div class="section-title"><i class="fa-solid fa-file-invoice-dollar"></i> Billing Info</div>
                            <div class="detail-group">
                                <span class="detail-label">Duration Cycle</span>
                                <span class="detail-value">${startMonth} to ${endMonth} (${noOfMonth} Months)</span>
                            </div>
                            <div class="detail-group">
                                <span class="detail-label">Monthly Fee</span>
                                <span class="detail-value"><i class="fa-solid fa-indian-rupee-sign"></i> ${monthlyFee}</span>
                            </div>
                        </div>
                    </div>

                    <div style="font-size: 11px; color: #94a3b8; text-align: right; margin-top: -5px;">
                        Registration Date: ${registrationDate}
                    </div>
                </div>
            `;

            $('#transport-container').append(card);
        }
    </script>

    <style>
        @keyframes fadeInUp {
            from {
                opacity: 0;
                transform: translateY(20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }
    </style>
</asp:Content>

