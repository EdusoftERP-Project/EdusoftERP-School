<%@ Page Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Examtimetable.aspx.cs" Inherits="Document_Examtimetable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
    
    <style type="text/css">
        :root {
            --primary: #4361ee;
            --primary-light: rgba(67, 97, 238, 0.1);
            --success: #06d6a0;
            --warning: #ffd166;
            --danger: #ef476f;
            --card-bg: #ffffff;
            --text-main: #1e293b;
            --text-muted: #64748b;
            --border: #eef2f7;
        }

        .exam-container {
            padding: 30px;
            background: #f8fafc;
            min-height: calc(100vh - 80px);
            font-family: 'Inter', sans-serif;
            background-image: radial-gradient(#e2e8f0 1px, transparent 1px);
            background-size: 20px 20px;
        }

        .header-section {
            margin-bottom: 30px;
        }

        .title-box h1 {
            font-size: 24px;
            font-weight: 800;
            color: var(--text-main);
            margin: 0;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .title-box h1 i {
            color: var(--primary);
            background: var(--primary-light);
            padding: 10px;
            border-radius: 12px;
        }

        .selection-card {
            background: var(--card-bg);
            border-radius: 24px;
            padding: 24px;
            border: 1px solid var(--border);
            box-shadow: 0 4px 20px rgba(0,0,0,0.03);
            margin-bottom: 30px;
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 20px;
        }

        .input-group {
            display: flex;
            flex-direction: column;
            gap: 8px;
            flex: 1;
            min-width: 200px;
        }

        .input-group label {
            font-size: 12px;
            font-weight: 800;
            color: var(--text-muted);
            text-transform: uppercase;
            letter-spacing: 0.5px;
            margin-left: 4px;
        }

        .modern-select {
            height: 48px;
            border-radius: 12px;
            border: 2px solid var(--border);
            padding: 0 16px;
            font-size: 14px;
            font-weight: 600;
            color: var(--text-main);
            outline: none;
            transition: all 0.2s;
            background: #fcfdfe;
        }

        .modern-select:focus {
            border-color: var(--primary);
            box-shadow: 0 0 0 4px var(--primary-light);
        }

        .btn-modern {
            height: 48px;
            padding: 0 30px;
            border-radius: 12px;
            font-size: 14px;
            font-weight: 700;
            display: flex;
            align-items: center;
            gap: 10px;
            cursor: pointer;
            transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            border: none;
        }

        .btn-primary {
            background: var(--primary);
            color: white;
            box-shadow: 0 10px 20px rgba(67, 97, 238, 0.2);
        }

        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 15px 30px rgba(67, 97, 238, 0.3);
        }

        .btn-download {
            background: #fff;
            color: var(--text-main);
            border: 2px solid var(--border);
        }

        .btn-download:hover {
            background: #f8fafc;
            border-color: var(--primary);
        }

        .timetable-card {
            background: var(--card-bg);
            border-radius: 24px;
            border: 1px solid var(--border);
            overflow: hidden;
            box-shadow: 0 4px 20px rgba(0,0,0,0.03);
            display: none;
        }

        .modern-table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
        }

        .modern-table th {
            background: #f8fafc;
            padding: 20px 24px;
            text-align: left;
            font-size: 12px;
            font-weight: 800;
            color: var(--text-muted);
            text-transform: uppercase;
            letter-spacing: 1px;
            border-bottom: 2px solid var(--border);
            position: sticky;
            top: 0;
            z-index: 10;
        }

        .modern-table td {
            padding: 20px 24px;
            font-size: 14px;
            color: var(--text-main);
            border-bottom: 1px solid var(--border);
            transition: background 0.2s;
        }

        .modern-table tr:last-child td {
            border-bottom: none;
        }

        .modern-table tr:hover td {
            background: #fcfdfe;
        }

        .subject-col {
            font-weight: 700;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .subject-icon {
            width: 32px;
            height: 32px;
            background: var(--primary-light);
            color: var(--primary);
            border-radius: 8px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 14px;
        }

        .badge-modern {
            padding: 6px 12px;
            border-radius: 10px;
            font-size: 12px;
            font-weight: 700;
            display: inline-flex;
            align-items: center;
            gap: 6px;
        }

        .badge-date { background: #f1f5f9; color: var(--text-muted); }
        .badge-time { background: #e0f2fe; color: #0284c7; }
        .badge-block { background: #fef3c7; color: #d97706; }

        .empty-state {
            padding: 80px;
            text-align: center;
            background: white;
            border-radius: 30px;
            border: 2px dashed #e2e8f0;
        }

        @keyframes fadeInUp {
            from { opacity: 0; transform: translateY(30px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .animate-up {
            animation: fadeInUp 0.5s ease-out forwards;
        }

        @media (max-width: 768px) {
            .selection-card { flex-direction: column; align-items: stretch; }
            .input-group { width: 100%; }
        }
    </style>

    <div class="exam-container">
        <div class="header-section">
            <div class="title-box">
                <h1><i class="fa-solid fa-calendar-check"></i> Examination Schedule</h1>
                <p style="color: var(--text-muted); margin-top: 5px; font-size: 14px;">Select your term to view the official exam timetable and block details</p>
            </div>
        </div>

        <div class="selection-card">
            <div class="input-group">
                <label>Select Semester / Term</label>
                <select id="ddlsemester" class="modern-select">
                    <option value="3">First Unit Test</option>
                    <option value="1">First Term Exam</option>
                    <option value="4">Second Unit Test</option>
                    <option value="2">Second Term Exam</option>
                </select>
            </div>
            
            <button type="button" class="btn-modern btn-primary" onclick="GetcourseDetail();">
                <i class="fa-solid fa-magnifying-glass"></i> View Timetable
            </button>
            
            <button type="button" id="btndownload" class="btn-modern btn-download" onclick="CreateTimeTable();" style="display:none;">
                <i class="fa-solid fa-file-pdf"></i> Download PDF
            </button>
        </div>

        <div id="timetable-area" class="timetable-card animate-up">
            <table class="modern-table">
                <thead>
                    <tr>
                        <th style="width: 80px;">Sr.No</th>
                        <th>Subject Details</th>
                        <th>Exam Date</th>
                        <th>Exam Timing</th>
                        <th>Block No.</th>
                    </tr>
                </thead>
                <tbody id="ExamTableBody">
                </tbody>
            </table>
        </div>

        <div id="no-data-box" class="empty-state" style="display:none;">
            <i class="fa-solid fa-calendar-times fa-4x" style="color: #cbd5e1; margin-bottom: 20px;"></i>
            <h3 style="color: var(--text-main); font-weight: 700;">No Schedule Found</h3>
            <p style="color: var(--text-muted);">The timetable for the selected term hasn't been posted yet.</p>
        </div>
    </div>

    <!-- Hidden legacy fields for compatibility -->
    <div style="display:none;">
        <select id="ddlbatch"><option value="0">Default</option></select>
        <select id="ddlclass"><option value="0">Default</option></select>
        <input type="hidden" id="hiddenIsEnter" />
    </div>

    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function GetcourseDetail() {
            const semester = $('#ddlsemester').val();
            const datas = JSON.stringify({ semester: semester, exam: 0, IsEnter: 1 });
            
            $('#ExamTableBody').empty();
            $('#timetable-area').hide();
            $('#no-data-box').hide();

            $.ajax({
                type: "POST",
                data: datas,
                url: "Examtimetable.aspx/GetCourseCodeDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg && msg.d && msg.d.length > 0) {
                        $('#btndownload').show();
                        $('#timetable-area').show();
                        $.each(msg.d, function(index, item) {
                            const row = `
                                <tr>
                                    <td><span style="font-weight: 800; color: #cbd5e1;">#${index + 1}</span></td>
                                    <td>
                                        <div class="subject-col">
                                            <div class="subject-icon"><i class="fa-solid fa-book"></i></div>
                                            <span>${item.Title}</span>
                                        </div>
                                    </td>
                                    <td>
                                        <span class="badge-modern badge-date">
                                            <i class="fa-regular fa-calendar"></i>
                                            ${item.Date}
                                        </span>
                                    </td>
                                    <td>
                                        <span class="badge-modern badge-time">
                                            <i class="fa-regular fa-clock"></i>
                                            ${item.Time}
                                        </span>
                                    </td>
                                    <td>
                                        <span class="badge-modern badge-block">
                                            <i class="fa-solid fa-building"></i>
                                            ${item.Name || 'TBA'}
                                        </span>
                                    </td>
                                </tr>
                            `;
                            $('#ExamTableBody').append(row);
                        });
                    } else {
                        $('#btndownload').hide();
                        $('#no-data-box').show();
                    }
                },
                error: function() {
                    alert('Error loading timetable details.');
                }
            });
        }

        function CreateTimeTable() {
            const data = JSON.stringify({ 
                BatchID: "0", 
                semester: $('#ddlsemester').val(), 
                exam: 0, 
                IsEnter: 1, 
                ClassID: "0" 
            });

            $.ajax({
                type: "POST",
                data: data,
                url: "Examtimetable.aspx/CreateTimeTable",  
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if(msg.d === "Success") {
                        getExcelFile(0);
                    } else {
                        alert('Could not generate PDF files.');
                    }
                }
            });
        }

        function getExcelFile(FileId) {
            if (!document.getElementById("fileFrame")) {
                const frame = document.createElement("iframe");
                frame.name = "fileFrame";
                frame.id = "fileFrame";
                frame.style.display = "none";
                document.body.appendChild(frame);
                
                const content = `
                    <form id='frmFile' method='post' action='DownloadFileHandler.ashx?FileName=TimeTable.html'>
                        <input type='hidden' id='fileId' name='fileId' value='0' />
                        <input type='hidden' id='docName' name='docName' value='' />
                    </form>`;
                frame.contentWindow.document.open();
                frame.contentWindow.document.write(content);
                frame.contentWindow.document.close();
            }
            frameWindow = window.frames["fileFrame"];
            frameWindow.document.getElementById("frmFile").submit();
        }
    </script>
</asp:Content>
