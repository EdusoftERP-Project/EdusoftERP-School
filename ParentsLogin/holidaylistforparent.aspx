<%@ Page Title="Academic Holidays" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="holidaylistforparent.aspx.cs" Inherits="ParentsLogin_holidaylistforparent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap" rel="stylesheet">
    <style type="text/css">
        :root {
            --primary-color: #6366f1;
            --secondary-color: #4f46e5;
            --accent-color: #f43f5e;
            --bg-light: #f8fafc;
            --text-main: #1e293b;
            --text-muted: #64748b;
            --card-radius: 20px;
            --shadow-soft: 0 10px 25px rgba(0, 0, 0, 0.05);
        }

        .holiday-page-container {
            padding: 30px;
            background: #f1f5f9;
            min-height: calc(100vh - 100px);
            font-family: 'Inter', sans-serif;
            background-image: radial-gradient(rgba(99, 102, 241, 0.05) 1px, transparent 1px);
            background-size: 20px 20px;
        }

        .page-header {
            margin-bottom: 40px;
            text-align: left;
            border-left: 5px solid var(--primary-color);
            padding-left: 20px;
        }

        .page-header h1 {
            font-size: 28px;
            font-weight: 800;
            color: var(--text-main);
            margin: 0;
            letter-spacing: -0.5px;
        }

        .page-header p {
            color: var(--text-muted);
            margin: 5px 0 0 0;
            font-size: 15px;
        }

        .holidays-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(380px, 1fr));
            gap: 25px;
        }

        .holiday-card {
            background: #ffffff;
            border-radius: var(--card-radius);
            padding: 0;
            box-shadow: var(--shadow-soft);
            display: flex;
            overflow: hidden;
            transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            border: 1px solid #e2e8f0;
            position: relative;
        }

        .holiday-card:hover {
            transform: translateY(-8px) scale(1.02);
            box-shadow: 0 20px 40px rgba(99, 102, 241, 0.12);
            border-color: var(--primary-color);
        }

        /* Date Section */
        .holiday-date-bx {
            background: linear-gradient(180deg, var(--primary-color) 0%, var(--secondary-color) 100%);
            color: white;
            min-width: 120px;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            padding: 15px;
            text-align: center;
            gap: 2px;
        }

        .date-day {
            font-size: 34px;
            font-weight: 800;
            line-height: 1;
        }

        .date-month {
            font-size: 14px;
            font-weight: 700;
            text-transform: uppercase;
            opacity: 0.95;
            letter-spacing: 0.5px;
        }

        .date-year {
            font-size: 13px;
            font-weight: 500;
            opacity: 0.8;
            margin-top: 2px;
        }

        .holiday-info-bx {
            flex: 1;
            padding: 25px;
            display: flex;
            flex-direction: column;
            justify-content: center;
            background: #fff;
        }

        .holiday-day-tag {
            font-size: 11px;
            font-weight: 700;
            color: var(--secondary-color);
            text-transform: uppercase;
            background: #eef2ff;
            padding: 4px 12px;
            border-radius: 50px;
            display: inline-block;
            width: fit-content;
            margin-bottom: 10px;
        }

        .holiday-name {
            font-size: 19px;
            font-weight: 700;
            color: var(--text-main);
            margin: 0;
            line-height: 1.3;
        }

        /* Loading Skeletons */
        .skeleton {
            background: #eee;
            background: linear-gradient(110deg, #ececec 8%, #f5f5f5 18%, #ececec 33%);
            border-radius: 10px;
            background-size: 200% 100%;
            animation: 1.5s shine linear infinite;
        }

        @keyframes shine {
            to { background-position-x: -200%; }
        }

        .no-data {
            grid-column: 1 / -1;
            text-align: center;
            padding: 80px 20px;
            background: white;
            border-radius: 20px;
            border: 2px dashed #cbd5e1;
        }

        .no-data i {
            font-size: 50px;
            color: #94a3b8;
            margin-bottom: 15px;
        }

        @keyframes fadeInUp {
            from { opacity: 0; transform: translateY(20px); }
            to { opacity: 1; transform: translateY(0); }
        }

        @media (max-width: 600px) {
            .holiday-card {
                flex-direction: row;
            }
            .holiday-date-bx {
                min-width: 90px;
                padding: 15px;
            }
            .date-day { font-size: 24px; }
            .holidays-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="holiday-page-container">
        <div class="page-header">
            <h1>Academic Calendar</h1>
            <p>Important holidays and observances for the current academic year</p>
        </div>

        <div id="holiday-list-container" class="holidays-grid">
            <!-- Skeletons -->
            <div class="holiday-card"><div class="skeleton" style="width:100%;height:120px;"></div></div>
            <div class="holiday-card"><div class="skeleton" style="width:100%;height:120px;"></div></div>
            <div class="holiday-card"><div class="skeleton" style="width:100%;height:120px;"></div></div>
        </div>
    </div>

    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            existhlydetail("0");
        });

        function existhlydetail(id) {
            $.ajax({
                type: "POST",
                url: "holidaylistforparent.aspx/existholydetail",
                data: JSON.stringify({ ID: id }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#holiday-list-container').empty();
                    
                    if (msg && msg.d && msg.d.length > 0) {
                        $.each(msg.d, function (index, item) {
                            renderHolidayCard(item, index);
                        });
                    } else {
                        $('#holiday-list-container').append(`
                            <div class="no-data">
                                <i class="fa-solid fa-umbrella-beach"></i>
                                <h3>No Holidays Scheduled</h3>
                                <p>There are no upcoming holidays listed at this time.</p>
                            </div>
                        `);
                    }
                },
                error: function (xhr, status, error) {
                    console.error("AJAX Error:", error);
                    $('#holiday-list-container').empty().append(`
                        <div class="no-data" style="border-color: #fca5a5; background: #fef2f2;">
                            <i class="fa-solid fa-triangle-exclamation" style="color: #ef4444;"></i>
                            <h3>Unable to load data</h3>
                            <p>Please check your connection or try again later.</p>
                        </div>
                    `);
                }
            });
        }

        function renderHolidayCard(item, index) {
            // Mapping from BusinessEntities:
            // bussiness.BatchFor = date (dd/mm/yyyy)
            // bussiness.ClassFor = today (Name of the day)
            // bussiness.ClassGroup = subject (Holiday Name)
            
            const fullDate = item.BatchFor || '';
            const dayOfWeek = item.ClassFor || '';
            const holidayName = item.ClassGroup || '';

            // Extract Day, Month, and Year from dd/mm/yyyy
            let day = '00';
            let month = 'MMM';
            let year = 'YYYY';
            if (fullDate && fullDate.includes('/')) {
                const parts = fullDate.split('/');
                day = parts[0];
                const monthNum = parseInt(parts[1]) - 1;
                const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                month = months[monthNum] || 'Month';
                let yearVal = parts[2] || 'YYYY';
                if (yearVal.length === 2) yearVal = '20' + yearVal;
                year = yearVal;
            }

            const card = `
                <div class="holiday-card" style="animation: fadeInUp 0.4s ease forwards; animation-delay: ${index * 0.08}s; opacity: 0;">
                    <div class="holiday-date-bx">
                        <span class="date-day">${day}</span>
                        <span class="date-month">${month}</span>
                        <span class="date-year">${year}</span>
                    </div>
                    <div class="holiday-info-bx">
                        <span class="holiday-day-tag"><i class="fa-regular fa-clock"></i> ${dayOfWeek}</span>
                        <h3 class="holiday-name">${holidayName}</h3>
                    </div>
                </div>
            `;
            
            $('#holiday-list-container').append(card);
        }
    </script>
</asp:Content>

