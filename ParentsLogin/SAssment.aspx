<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="SAssment.aspx.cs" Inherits="ParentsLogin_SAssment" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <style>
        /* Modern Assessment Styles */
        .assessment-wrapper {
            padding: 24px;
            max-width: 1400px;
            margin: 0 auto;
        }

        .assessment-card {
            background: #fff;
            border-radius: 20px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.05);
            padding: 30px;
            border: 1px solid #f0f0f0;
        }

        .assessment-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
            flex-wrap: wrap;
            gap: 20px;
        }

        .header-title {
            margin: 0;
        }

        .header-title h1 {
            font-size: 1.6rem;
            color: #1a1a1a;
            font-weight: 700;
            margin: 0;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .header-title h1 i {
            color: #2979FF;
        }

        .header-title p {
            color: #666;
            margin: 4px 0 0 0;
            font-size: 0.95rem;
        }

        .filter-section {
            display: flex;
            align-items: center;
            gap: 12px;
            background: #f8f9fa;
            padding: 10px 20px;
            border-radius: 12px;
            border: 1px solid #e9ecef;
        }

        .filter-label {
            font-weight: 600;
            color: #495057;
            font-size: 0.9rem;
        }

        .modern-select {
            padding: 8px 12px;
            border-radius: 8px;
            border: 1.5px solid #dde2e6;
            background-color: white;
            color: #333;
            font-size: 0.9rem;
            outline: none;
            transition: all 0.2s;
            min-width: 150px;
            cursor: pointer;
        }

        .modern-select:focus {
            border-color: #2979FF;
            box-shadow: 0 0 0 3px rgba(41, 121, 255, 0.1);
        }

        /* Table Styling */
        .table-resp-container {
            overflow-x: auto;
            border-radius: 15px;
            border: 1px solid #edf2f7;
            background: #fff;
            position: relative;
        }

        .assessment-table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            font-size: 0.9rem;
        }

        .assessment-table th, 
        .assessment-table td {
            padding: 14px 12px;
            text-align: center;
            border-bottom: 1px solid #f1f3f5;
            border-right: 1px solid #f1f3f5;
        }

        .assessment-table th {
            background: #f8faff;
            color: #475467;
            font-weight: 600;
            text-transform: uppercase;
            font-size: 0.75rem;
            letter-spacing: 0.05em;
            position: sticky;
            top: 0;
            z-index: 10;
        }

        /* Sticky First Column (Title) */
        .assessment-table td:first-child,
        .assessment-table th:first-child {
            position: sticky;
            left: 0;
            z-index: 20;
            background: #fff;
            text-align: left;
            min-width: 280px;
            max-width: 350px;
            font-weight: 500;
            color: #1a1a1a;
            border-right: 2px solid #edf2f7;
            padding-left: 20px;
        }

        .title-cell-content {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .title-index {
            color: #2979FF;
            font-weight: 700;
            font-size: 0.85rem;
            min-width: 25px;
        }

        .title-text {
            color: #344054;
            font-size: 0.95rem;
            font-weight: 500;
        }

        .assessment-table th:first-child {
            background: #f8faff;
            z-index: 30;
        }

        .assessment-table tr:hover td {
            background-color: #fcfdff;
        }

        .assessment-table tr:last-child td {
            border-bottom: none;
        }

        /* Custom Checkbox Styles */
        .assessment-table input[type="checkbox"] {
            appearance: none;
            -webkit-appearance: none;
            width: 20px;
            height: 20px;
            border: 2px solid #ccd1d8;
            border-radius: 6px;
            background-color: #fff;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            transition: all 0.2s cubic-bezier(0.4, 0, 0.2, 1);
            position: relative;
            outline: none;
        }

        .assessment-table input[type="checkbox"]:checked {
            background-color: #2979FF;
            border-color: #2979FF;
            box-shadow: 0 2px 6px rgba(41, 121, 255, 0.4);
        }

        .assessment-table input[type="checkbox"]:checked::after {
            content: "\f00c";
            font-family: "Font Awesome 6 Free";
            font-weight: 900;
            color: white;
            font-size: 11px;
        }

        .assessment-table input[type="checkbox"]:disabled {
            background-color: #f1f3f5;
            border-color: #e9ecef;
            cursor: not-allowed;
            opacity: 0.6;
        }

        .assessment-table input[type="checkbox"]:disabled::after {
            content: "\f023"; /* Lock icon */
            font-family: "Font Awesome 6 Free";
            font-weight: 900;
            color: #adb5bd;
            font-size: 10px;
        }

        .assessment-table input[type="checkbox"]:hover:not(:disabled) {
            border-color: #2979FF;
            transform: scale(1.1);
        }

        /* Status Badges or Indicators */
        .day-num {
            display: block;
            width: 28px;
            height: 28px;
            line-height: 28px;
            margin: 0 auto;
            border-radius: 50%;
            background: #f1f3f5;
            font-weight: 700;
            font-size: 0.8rem;
            color: #495057;
        }

        @media (max-width: 768px) {
            .assessment-header {
                flex-direction: column;
                align-items: flex-start;
            }
            .filter-section {
                width: 100%;
                justify-content: space-between;
            }
        }
    </style>

    <script>
        $(document).ready(function() {
            // Show loading state when month is changed
            $("#<%= ddlMonth.ClientID %>").on("change", function() {
                $(".assessment-card").css("opacity", "0.6");
                $(".assessment-card").css("pointer-events", "none");
                // The page will postback automatically due to AutoPostBack="true"
            });
        });

        function saveAssessment(titleId, day) {
            var selectedMonth = $("#<%= ddlMonth.ClientID %>").val(); 
            var checkboxId = "#checkbox_" + titleId + "_" + day;
            var assessment = $(checkboxId).prop("checked") ? 1 : 0;

            // Optional: Add a subtle loading state to the checkbox
            var $cb = $(checkboxId);
            $cb.css('opacity', '0.5');

            $.ajax({
                type: "POST",
                url: "SAssment.aspx/SaveAssessment",
                data: JSON.stringify({ titleId: titleId, day: day, month: selectedMonth, assessment: assessment }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    $cb.css('opacity', '1');
                    // Notification could be added here for better UX
                },
                error: function (xhr, status, error) {
                    $cb.css('opacity', '1');
                    $cb.prop("checked", !assessment); // revert on error
                    console.error(error);
                    alert("Error saving assessment.");
                }
            });
        }
    </script>

    <div class="assessment-wrapper">
        <div class="assessment-card">
            <form id="form1" runat="server">
                <div class="assessment-header">
                    <div class="header-title">
                        <h1><i class="fa-solid fa-clipboard-check"></i> Child Activity Assessment</h1>
                        <p>Track and monitor your child's daily habits at home for <asp:Label ID="lblMonthYear" runat="server" Text="" style="font-weight: 700; color: #2979FF;"></asp:Label></p>
                    </div>

                    <div class="filter-section">
                        <span class="filter-label">Select Month:</span>
                        <asp:DropDownList ID="ddlMonth" runat="server" AutoPostBack="true" 
                            OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged" CssClass="modern-select">
                        </asp:DropDownList>
                    </div>
                </div>
            </form>

            <div class="table-resp-container">
                <table id="tblTitlesAndDays" runat="server" class="assessment-table">
                    <thead>
                        <!-- Headers populated dynamically -->
                    </thead>
                    <tbody>
                        <!-- Rows added dynamically -->
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</asp:Content>
