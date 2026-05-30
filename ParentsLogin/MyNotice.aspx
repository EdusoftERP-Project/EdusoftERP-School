<%@ Page Title="School Notices" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="MyNotice.aspx.cs" Inherits="ParentsLogin_MyNotice" %>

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

        .notices-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(350px, 1fr));
            gap: 25px;
        }

        .notice-card {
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
            gap: 15px;
        }

        .notice-card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 5px;
            height: 100%;
            background: var(--primary-color);
            border-radius: 5px 0 0 5px;
        }

        .notice-card:hover {
            transform: translateY(-8px);
            box-shadow: 0 20px 40px rgba(67, 97, 238, 0.15), 0 5px 15px rgba(0, 0, 0, 0.05);
            border-color: rgba(67, 97, 238, 0.3);
            background: #ffffff;
        }

        .notice-badge {
            position: absolute;
            top: 15px;
            right: 15px;
            background: #eef2ff;
            color: var(--primary-color);
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            text-transform: uppercase;
        }

        .notice-date {
            display: flex;
            align-items: center;
            gap: 8px;
            font-size: 13px;
            color: var(--text-muted);
            font-weight: 500;
        }

        .notice-date i {
            color: var(--accent-color);
        }

        .notice-subject {
            font-size: 18px;
            font-weight: 700;
            color: var(--text-main);
            margin: 0;
            line-height: 1.4;
        }

        .notice-body {
            font-size: 14px;
            color: #4a5568;
            line-height: 1.6;
            flex-grow: 1;
            white-space: pre-wrap;
        }

        .notice-image-container {
            margin-top: 10px;
            border-radius: 12px;
            overflow: hidden;
            border: 1px solid #edf2f7;
            background: #f7fafc;
        }

        .notice-image {
            width: 100%;
            height: 180px;
            object-fit: cover;
            cursor: pointer;
            transition: transform 0.3s ease;
        }

        .notice-image:hover {
            transform: scale(1.05);
        }

        .notice-footer {
            margin-top: auto;
            padding-top: 15px;
            border-top: 1px solid #f1f5f9;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }

        .school-tag {
            font-size: 12px;
            color: var(--text-muted);
            display: flex;
            align-items: center;
            gap: 5px;
        }

        /* Lightbox Style */
        .lightbox-overlay {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.9);
            z-index: 9999;
            justify-content: center;
            align-items: center;
            backdrop-filter: blur(5px);
        }

        .lightbox-content {
            max-width: 90%;
            max-height: 90%;
            position: relative;
        }

        .lightbox-content img {
            max-width: 100%;
            max-height: 90vh;
            border-radius: 8px;
            box-shadow: 0 0 50px rgba(0,0,0,0.5);
        }

        .lightbox-close {
            position: absolute;
            top: -40px;
            right: 0;
            color: white;
            font-size: 30px;
            cursor: pointer;
            transition: color 0.2s;
        }

        .lightbox-close:hover {
            color: var(--accent-color);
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
            grid-column: 1 / -1;
            text-align: center;
            padding: 100px 20px;
            background: white;
            border-radius: 20px;
            border: 2px dashed #e2e8f0;
        }

        .no-data i {
            font-size: 60px;
            color: #cbd5e0;
            margin-bottom: 20px;
        }

        @media (max-width: 768px) {
            .notices-grid {
                grid-template-columns: 1fr;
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
                <i class="fa-solid fa-bullhorn"></i>
                <div class="header-text">
                    <h1>School Notices</h1>
                    <p>Stay updated with the latest announcements and news</p>
                </div>
            </div>
        </div>

        <div id="notices-container" class="notices-grid">
            <!-- Loading Skeletons -->
            <div class="notice-card">
                <div class="skeleton" style="height: 20px; width: 40%"></div>
                <div class="skeleton" style="height: 30px; width: 80%"></div>
                <div class="skeleton" style="height: 60px; width: 100%"></div>
            </div>
            <div class="notice-card">
                <div class="skeleton" style="height: 20px; width: 40%"></div>
                <div class="skeleton" style="height: 30px; width: 80%"></div>
                <div class="skeleton" style="height: 60px; width: 100%"></div>
            </div>
            <div class="notice-card">
                <div class="skeleton" style="height: 20px; width: 40%"></div>
                <div class="skeleton" style="height: 30px; width: 80%"></div>
                <div class="skeleton" style="height: 60px; width: 100%"></div>
            </div>
        </div>
    </div>

    <!-- Lightbox -->
    <div id="image-lightbox" class="lightbox-overlay">
        <div class="lightbox-content">
            <span class="lightbox-close" onclick="closeLightbox()">&times;</span>
            <img id="lightbox-img" src="" alt="Full Screen Notice">
        </div>
    </div>

    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            getexistingnews();

            // Lightbox closing on overlay click
            $('#image-lightbox').click(function(e) {
                if (e.target === this) closeLightbox();
            });
        });

        function getexistingnews() {
            $.ajax({
                type: "POST",
                url: "MyNotice.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#notices-container').empty();
                    
                    if (msg && msg.d && msg.d.length > 0) {
                        $.each(msg.d, function (index, item) {
                            renderNoticeCard(item, index);
                        });
                    } else {
                        $('#notices-container').append(`
                            <div class="no-data">
                                <i class="fa-solid fa-folder-open"></i>
                                <h3>No Notices Found</h3>
                                <p>There are no active notices at the moment. Please check back later.</p>
                            </div>
                        `);
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Error fetching notices:", error);
                    $('#notices-container').html(`
                        <div class="no-data" style="border-color: #feb2b2; background: #fff5f5;">
                            <i class="fa-solid fa-circle-exclamation" style="color: #f56565;"></i>
                            <h3>Error Loading Notices</h3>
                            <p>Something went wrong while fetching the notices. Please try refreshing the page.</p>
                        </div>
                    `);
                }
            });
        }

        function renderNoticeCard(item, index) {
            const dateStr = item.Date || 'N/A';
            const subject = (item.Subject || 'No Subject').toUpperCase();
            const message = item.School || ''; 
            const imagePath = item.Imagepath || '';

            // Format date string (assuming dd/mm/yyyy from backend)
            let formattedDate = dateStr;
            if (dateStr && dateStr.includes('/')) {
                const parts = dateStr.split('/');
                const day = parts[0];
                const monthNum = parseInt(parts[1]) - 1;
                const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                const monthName = months[monthNum] || 'MMM';
                let year = parts[2] || 'YYYY';
                if (year.length === 2) year = '20' + year;
                formattedDate = `${day} ${monthName} ${year}`;
            }
            
            let imageHtml = '';
            if (imagePath && imagePath.trim() !== "") {
                imageHtml = `
                    <div class="notice-image-container">
                        <img src="${imagePath}" class="notice-image" onclick="openLightbox('${imagePath}')" alt="Notice Attachment">
                    </div>
                `;
            }

            const card = `
                <div class="notice-card" style="animation: fadeInUp 0.5s ease forwards; animation-delay: ${index * 0.1}s; opacity: 0;">
                    <span class="notice-badge">Announcement</span>
                    <div class="notice-date">
                        <i class="fa-regular fa-calendar-check"></i>
                        <span>${formattedDate}</span>
                    </div>
                    <h3 class="notice-subject">${subject}</h3>
                    <div class="notice-body">${message}</div>
                    ${imageHtml}
                    <div class="notice-footer">
                        <div class="school-tag">
                            <i class="fa-solid fa-school-flag"></i>
                            <span>Official Communication</span>
                        </div>
                    </div>
                </div>
            `;
            
            $('#notices-container').append(card);
        }

        function openLightbox(src) {
            $('#lightbox-img').attr('src', src);
            $('#image-lightbox').css('display', 'flex').hide().fadeIn(300);
            $('body').css('overflow', 'hidden');
        }

        function closeLightbox() {
            $('#image-lightbox').fadeOut(300, function() {
                $(this).css('display', 'none');
                $('body').css('overflow', 'auto');
            });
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


