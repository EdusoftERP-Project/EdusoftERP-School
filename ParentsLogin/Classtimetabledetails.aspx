<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Classtimetabledetails.aspx.cs" Inherits="ParentsLogin_Classtimetabledetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
    
    <style type="text/css">
        :root {
            --primary: #4361ee;
            --primary-light: rgba(67, 97, 238, 0.1);
            --success: #06d6a0;
            --info: #4cc9f0;
            --card-bg: #ffffff;
            --text-main: #1e293b;
            --text-muted: #64748b;
            --border: #eef2f7;
        }

        .timetable-container {
            padding: 30px;
            background: #f8fafc;
            min-height: calc(100vh - 80px);
            font-family: 'Inter', sans-serif;
        }

        .header-section {
            margin-bottom: 30px;
            display: flex;
            justify-content: space-between;
            align-items: center;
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

        .title-box p {
            color: var(--text-muted);
            margin: 5px 0 0 0;
            font-size: 14px;
        }

        /* Modern Table Styling */
        .timetable-wrapper {
            background: var(--card-bg);
            border-radius: 20px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.03);
            border: 1px solid var(--border);
            overflow: hidden;
            margin-bottom: 30px;
        }

        .modern-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }

        .modern-table th {
            background: #f8fafc;
            padding: 16px 20px;
            text-align: center;
            font-size: 12px;
            font-weight: 700;
            color: var(--text-muted);
            text-transform: uppercase;
            letter-spacing: 0.5px;
            border-bottom: 1px solid var(--border);
        }

        .modern-table td {
            padding: 20px;
            border-bottom: 1px solid var(--border);
            text-align: center;
            vertical-align: middle;
            color: var(--text-main);
            font-weight: 500;
            transition: all 0.2s;
        }

        .modern-table tr:last-child td {
            border-bottom: none;
        }

        .modern-table tr:hover td {
            background: #fcfdfe;
        }

        .time-cell {
            background: #f8fafc;
            font-weight: 700 !important;
            color: var(--primary) !important;
            min-width: 120px;
            border-right: 1px solid var(--border);
        }

        .sr-cell {
            color: var(--text-muted) !important;
            font-weight: 600;
            width: 60px;
        }

        .subject-box {
            display: flex;
            flex-direction: column;
            gap: 4px;
        }

        .subject-name {
            font-weight: 700;
            color: var(--text-main);
            font-size: 14px;
        }

        .teacher-name {
            font-size: 12px;
            color: var(--primary);
            font-weight: 600;
            background: var(--primary-light);
            padding: 2px 8px;
            border-radius: 6px;
            display: inline-block;
            margin-top: 4px;
        }

        .empty-cell {
            color: #cbd5e1;
            font-size: 20px;
        }

        /* Actions Section */
        .actions-section {
            display: flex;
            justify-content: center;
            gap: 15px;
            padding: 20px;
            background: var(--card-bg);
            border-radius: 20px;
            border: 1px solid var(--border);
        }

        .btn-download {
            background: var(--primary);
            color: white;
            border: none;
            padding: 12px 30px;
            border-radius: 12px;
            font-weight: 700;
            font-size: 14px;
            display: flex;
            align-items: center;
            gap: 8px;
            cursor: pointer;
            transition: all 0.3s;
            box-shadow: 0 4px 12px rgba(67, 97, 238, 0.2);
        }

        .btn-download:hover {
            background: #3651d1;
            transform: translateY(-2px);
            box-shadow: 0 6px 15px rgba(67, 97, 238, 0.3);
        }

        /* Loading Animation */
        .loading-box {
            padding: 60px;
            text-align: center;
            color: var(--text-muted);
        }

        @media (max-width: 768px) {
            .timetable-wrapper {
                overflow-x: auto;
            }
            .timetable-container {
                padding: 15px;
            }
        }
    </style>

    <div class="timetable-container">
       <%-- <div class="header-section">
            <div class="title-box">
                <h1><i class="fa-solid fa-clock"></i> Weekly Timetable</h1>
                <p>Stay organized with your class schedule and subject timings</p>
            </div>
            <button type="button" class="btn-download" onclick="createfile();">
                <i class="fa-solid fa-download"></i> Download PDF
            </button>
        </div>--%>

        <div class="timetable-wrapper">
            <table id="main-timetable" class="modern-table">
                <thead>
                    <tr id="table-header">
                        <!-- Headers via JS -->
                    </tr>
                </thead>
                <tbody id="table-body">
                    <!-- Rows via JS -->
                    <tr>
                        <td colspan="8" class="loading-box">
                            <i class="fa-solid fa-circle-notch fa-spin fa-2x"></i>
                            <p style="margin-top: 15px;">Loading schedule...</p>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <!-- Hidden Legacy Selects for backend compatibility -->
        <div style="display:none">
            <select id="Bbatch"></select>
            <select id="Bclass"></select>
            <select id="Bdivision"></select>
            <select id="Bacadmic"></select>
        </div>
    </div>

    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            fngettabledetails();
            getdetails(); // Hydrate hidden selects for Download feature
        });

        function fngettabledetails() {
            $.ajax({
                type: "POST",
                url: "Classtimetabledetails.aspx/fngettimetabledetails",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    if (msg && msg.d && msg.d.length > 0) {
                        renderTimetable(msg.d);
                    } else {
                        $('#table-body').html('<tr><td colspan="8" class="loading-box">No timetable records found.</td></tr>');
                    }
                },
                error: function () {
                    $('#table-body').html('<tr><td colspan="8" class="loading-box"><i class="fa-solid fa-triangle-exclamation" style="color:var(--danger)"></i><p>Failed to load timetable.</p></td></tr>');
                }
            });
        }

        function renderTimetable(data) {
            const headerRow = $('#table-header').empty();
            const body = $('#table-body').empty();

            // Render Headers
            headerRow.append('<th>#</th>');
            headerRow.append('<th>Time Slot</th>');
            
            // Days are in Confirm, HandicapId, subject1, subject2, subject3, subject4
            const dayKeys = ['Confirm', 'HandicapId', 'subject1', 'subject2', 'subject3', 'subject4'];
            dayKeys.forEach(key => {
                headerRow.append(`<th>${data[0][key]}</th>`);
            });

            // Render Rows
            data.forEach((row, index) => {
                let html = `<tr>`;
                html += `<td class="sr-cell">${index + 1}</td>`;
                html += `<td class="time-cell">${row.Datenew}</td>`;

                // Columns for each day
                const subjectKeys = ['subject5', 'subject6', 'subject7', 'subject8', 'subject9', 'subject10'];
                const teacherKeys = ['N', 'P', 'Q', 'R', 'L', 'K'];

                subjectKeys.forEach((sKey, i) => {
                    const subject = row[sKey];
                    const teacher = row[teacherKeys[i]];
                    
                    if (subject && subject !== "━") {
                        html += `
                            <td>
                                <div class="subject-box">
                                    <span class="subject-name">${subject}</span>
                                    ${teacher ? `<span class="teacher-name">${teacher}</span>` : ''}
                                </div>
                            </td>
                        `;
                    } else {
                        html += `<td class="empty-cell">━</td>`;
                    }
                });

                html += `</tr>`;
                body.append(html);
            });
        }

        function getdetails() {
            $.ajax({
                type: "POST",
                url: "Classtimetabledetails.aspx/details",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    if (msg && msg.d && msg.d.length > 0) {
                        const d = msg.d[0];
                        $("#Bbatch").html(`<option selected>${d.BatchCode}</option>`);
                        $("#Bclass").html(`<option selected>${d.Classname}</option>`);
                        $("#Bdivision").html(`<option selected>${d.Division}</option>`);
                        $("#Bacadmic").html(`<option selected>${d.Acadmicyear}</option>`);
                    }
                }
            });
        }

        function createfile() {
            const batch = $('#Bbatch option:selected').text();
            const clas = $('#Bclass option:selected').text();
            const division = $('#Bdivision option:selected').text();

            if (!batch) { alert("Session data missing. Refresh and try again."); return; }

            $.ajax({
                type: "POST",
                url: "Classtimetabledetails.aspx/fncreatefile",
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({ batch: batch, clas: clas, division: division }),
                success: function (msg) {
                    if (msg && msg.d === "Success") {
                        window.open('../reports/ReportViewer.aspx?FileName=logintimetable.html', '_blank');
                    } else {
                        alert("No record found to download.");
                    }
                },
                error: function () {
                    alert("Error while creating file for download.");
                }
            });
        }
    </script>
</asp:Content>
