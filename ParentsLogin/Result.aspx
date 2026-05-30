<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Result.aspx.cs" Inherits="Document_PrePrimaryResultNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800;900&display=swap" rel="stylesheet" />

    <style type="text/css">
        :root {
            --primary: #4361ee;
            --primary-glow: rgba(67, 97, 238, 0.4);
            --secondary: #4cc9f0;
            --glass-bg: rgba(255, 255, 255, 0.85);
            --glass-border: rgba(255, 255, 255, 0.5);
            --text-main: #0f172a;
            --text-muted: #475569;
        }

        .result-wrapper {
            padding: 40px 20px;
            min-height: calc(100vh - 80px);
            font-family: 'Inter', sans-serif;
            position: relative;
            background: #f1f5f9;
            overflow: hidden;
        }

        /* Animated Background Atmosphere */
        .bg-orb {
            position: absolute;
            width: 700px;
            height: 700px;
            background: radial-gradient(circle, var(--primary-glow), transparent 70%);
            z-index: 0;
            opacity: 0.15;
            pointer-events: none;
            animation: atmosfera 30s infinite alternate ease-in-out;
        }
        .orb-1 { top: -200px; right: -100px; background: radial-gradient(circle, rgba(168, 85, 247, 0.3), transparent 70%); }
        .orb-2 { bottom: -200px; left: -100px; background: radial-gradient(circle, rgba(34, 211, 238, 0.2), transparent 70%); animation-delay: -10s; }

        @keyframes atmosfera {
            0% { transform: translate(0, 0) rotate(0deg) scale(1); }
            100% { transform: translate(100px, 100px) rotate(180deg) scale(1.3); }
        }

        .content-container {
            position: relative;
            z-index: 1;
            max-width: 1300px;
            margin: 0 auto;
        }

        .hub-header {
            text-align: left;
            margin-bottom: 50px;
            display: flex;
            align-items: center;
            gap: 20px;
            padding-left: 10px;
        }

        .header-icon-box {
            width: 65px;
            height: 65px;
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            border-radius: 18px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #fff;
            font-size: 28px;
            box-shadow: 0 10px 25px var(--primary-glow);
        }

        .header-text-group h1 {
            font-size: 38px;
            font-weight: 900;
            color: var(--text-main);
            margin: 0;
            letter-spacing: -1.5px;
            line-height: 1;
        }

        .header-text-group p {
            font-size: 15px;
            color: var(--text-muted);
            font-weight: 600;
            margin: 8px 0 0 0;
        }

        .glass-card {
            background: var(--glass-bg);
            backdrop-filter: blur(25px);
            -webkit-backdrop-filter: blur(25px);
            border: 1px solid var(--glass-border);
            border-radius: 30px;
            box-shadow: 0 15px 45px rgba(0,0,0,0.05);
            padding: 40px;
            margin-bottom: 30px;
            animation: bounceIn 0.8s ease-out forwards;
        }

        @keyframes bounceIn {
            from { opacity: 0; transform: translateY(40px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .controls-row {
            display: flex;
            align-items: flex-end;
            gap: 20px;
            
        }

        .control-group {
            display: flex;
            flex-direction: column;
            gap: 10px;
        }

        .control-label {
            font-size: 13px;
            font-weight: 800;
            color: var(--text-muted);
            text-transform: uppercase;
            letter-spacing: 1px;
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .modern-select {
            padding: 12px 20px;
            border-radius: 15px;
            border: 1px solid rgba(0,0,0,0.1);
            background: #fff;
            color: var(--text-main);
            font-size: 15px;
            font-weight: 600;
            min-width: 250px;
            outline: none;
            transition: all 0.3s ease;
            box-shadow: 0 5px 15px rgba(0,0,0,0.02);
            font-family: 'Inter', sans-serif;
            appearance: none;
            background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='12' height='12' viewBox='0 0 24 24' fill='none' stroke='%23475569' stroke-width='3' stroke-linecap='round' stroke-linejoin='round'%3E%3Cpolyline points='6 9 12 15 18 9'%3E%3C/polyline%3E%3C/svg%3E");
            background-repeat: no-repeat;
            background-position: right 20px center;
            cursor: pointer;
        }

        .modern-select:focus {
            border-color: var(--primary);
            box-shadow: 0 0 0 3px var(--primary-glow);
        }

        .btn-modern {
            padding: 13px 30px;
            border-radius: 15px;
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            color: white;
            border: none;
            font-size: 15px;
            font-weight: 800;
            cursor: pointer;
            transition: all 0.3s ease;
            box-shadow: 0 10px 20px var(--primary-glow);
            font-family: 'Inter', sans-serif;
            display: flex;
            align-items: center;
            gap: 10px;
            height: 48px; /* Match height of select */
        }

        .btn-modern:hover {
            transform: translateY(-3px);
            box-shadow: 0 15px 25px var(--primary-glow);
        }

        .btn-modern:disabled {
            background: #cbd5e1;
            box-shadow: none;
            cursor: not-allowed;
            transform: none;
        }

        /* Styling for the appended Result Table from AJAX */
        #GradeCardTable {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            margin-top: 20px;
            border-radius: 20px;
            overflow: hidden;
            box-shadow: 0 10px 30px rgba(0,0,0,0.03);
            background: #fff;
        }

        #GradeCardTable th, .data-table th {
            background: #f8fafc;
            color: var(--text-muted);
            font-weight: 800;
            padding: 18px 20px;
            text-transform: uppercase;
            font-size: 12px;
            letter-spacing: 1px;
            border-bottom: 2px solid rgba(0,0,0,0.05);
            text-align: left;
        }

        #GradeCardTable td, .data-table td {
            padding: 16px 20px;
            border-bottom: 1px solid rgba(0,0,0,0.03);
            color: var(--text-main);
            font-weight: 600;
            font-size: 14px;
        }

        #GradeCardTable tr:last-child td {
            border-bottom: none;
        }

        #GradeCardTable tr:hover td {
            background: #f1f5f9;
        }
        
        @media (max-width: 768px) {
            .hub-header { flex-direction: column; text-align: center; }
            .controls-row { flex-direction: column; align-items: stretch; }
            .modern-select { width: 100%; }
            .btn-modern { justify-content: center; }
        }
    </style>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            fngetsem_($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
        });

        function fngetsem_(code, year) {
            $.ajax({
                type: "POST",
                url: "Result.aspx/fngetsem_",
                data: "{StudentCode:'" + code + "',Year:'" + year + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlsemester').children('option').remove();
                        $("#ddlsemester").append("<option >SELECT</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function (msg) {
                    if(typeof jAlert === 'function') {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) { });
                    } else {
                        alert('Error Description:' + msg.d);
                    }
                    return;
                }
            });
        }

        function fnGreesheet(studentCode, AcadmicCode, semester) {
            $('#GradeCardTable').empty();
            var currentYear = $('#hdyear')[0].value;
            $('#hdyear')[0].value = currentYear;
            
            // Add loading state
            $('#btnsubmit').html('<i class="fa-solid fa-spinner fa-spin"></i> Processing...').prop('disabled', true);
            
            $.ajax({
                type: "POST",
                url: "Result.aspx/GetResultDetailsJunior",
                data: "{studentCode:'" + studentCode + "',AcadmicCode:'" + currentYear + "',semester:'" + $('#ddlsemester option:selected').val() + "',semesterName:'" + $('#ddlsemester option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null && msg.d != null) {
                        $('#GradeCardTable').append(msg.d);
                    }
                    $('#btnsubmit').html('<i class="fa-solid fa-magnifying-glass-chart"></i> View Result').prop('disabled', false);
                },
                error: function (msg) {                  
                    $('#btnsubmit').html('<i class="fa-solid fa-magnifying-glass-chart"></i> View Result').prop('disabled', false);
                    return;
                }
            });
        }
    </script>

    <input type="hidden" id="Hiddenbatch" enableviewstate="true" />
    <input type="hidden" id="Hiddenclasss" enableviewstate="true" />
    <input type="hidden" id="Hidden1batchses" enableviewstate="true" />
    <input type="hidden" id="Hiddendivision" enableviewstate="true" />
    <input id="hdyear" type="hidden" value="<%= Session["year"] %>" />
    <input id="hdstudentcode" type="hidden" value="<%= Session["studentcode"] %>" />

    <div class="result-wrapper">
        <div class="bg-orb orb-1"></div>
        <div class="bg-orb orb-2"></div>

        <div class="content-container">
            <div class="hub-header">
                <div class="header-icon-box">
                    <i class="fa-solid fa-graduation-cap"></i>
                </div>
                <div class="header-text-group">
                    <h1>Academic Results</h1>
                    <p>Select a semester to explore your performance and review grade details</p>
                </div>
            </div>

            <div id="GradeCard" class="glass-card">
                <div class="controls-row">
                    <div class="control-group">
                        <label class="control-label"><i class="fa-solid fa-calendar-check" style="color: var(--primary);"></i> Select Semester</label>
                        <select class="modern-select" id="ddlsemester">
                            <option>SELECT</option>
                        </select>
                    </div>
                    
                    <button class="btn-modern" id="btnsubmit" type="button" onclick="fnGreesheet($('#hdstudentcode')[0].value, $('#hdyear')[0].value, $('#ddlsemester option:selected').val());">
                        <i class="fa-solid fa-magnifying-glass-chart"></i> View Result
                    </button>
                </div>

                <div style="width: 100%; overflow-x: auto;">
                    <table id="GradeCardTable" class="data-table">                            
                    </table>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

