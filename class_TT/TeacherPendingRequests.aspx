<%@ Page Title="My Replacement Requests" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="TeacherPendingRequests.aspx.cs" Inherits="class_TT_TeacherPendingRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Plus Jakarta Font & FontAwesome Integration for Beautiful Visuals -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    
    <style>
        .teacher-dashboard {
            font-family: 'Plus Jakarta Sans', sans-serif;
            padding: 24px;
            background-color: #f8fafc;
            min-height: 80vh;
        }
        .page-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 24px;
            background: white;
            padding: 20px 24px;
            border-radius: 16px;
            box-shadow: 0 2px 12px rgba(0,0,0,0.04);
        }
        .page-header h2 {
            font-size: 24px;
            font-weight: 700;
            color: #1e293b;
            display: flex;
            align-items: center;
            gap: 12px;
            margin: 0;
        }
        .page-header h2 i {
            color: #4f46e5;
        }
        .page-header p {
            color: #64748b;
            font-size: 14px;
            margin-top: 4px;
        }

        /* Card Layout for Requests */
        .requests-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(350px, 1fr));
            gap: 20px;
        }

        .request-card {
            background: white;
            border-radius: 16px;
            padding: 20px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.03);
            border: 1px solid #e2e8f0;
            position: relative;
            overflow: hidden;
            transition: transform 0.2s, box-shadow 0.2s;
        }
        .request-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 25px rgba(0,0,0,0.06);
        }

        .request-card::before {
            content: "";
            position: absolute;
            top: 0;
            left: 0;
            width: 4px;
            height: 100%;
            background: #f59e0b; /* Yellow for pending */
        }

        .req-header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            margin-bottom: 16px;
        }

        .req-title {
            font-size: 16px;
            font-weight: 700;
            color: #0f172a;
        }
        .req-subtitle {
            font-size: 13px;
            color: #64748b;
            margin-top: 2px;
        }
        
        .req-badge {
            background: #fef3c7;
            color: #d97706;
            padding: 4px 10px;
            border-radius: 8px;
            font-size: 12px;
            font-weight: 600;
            border: 1px solid #fcd34d;
        }

        .req-details {
            background: #f8fafc;
            border-radius: 12px;
            padding: 12px;
            margin-bottom: 16px;
            border: 1px solid #f1f5f9;
        }

        .req-detail-row {
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 8px;
            font-size: 14px;
            color: #334155;
        }
        .req-detail-row:last-child {
            margin-bottom: 0;
        }
        .req-detail-row i {
            color: #64748b;
            width: 16px;
            text-align: center;
        }

        .req-actions {
            display: flex;
            gap: 12px;
        }

        .btn-action {
            flex: 1;
            padding: 10px;
            border-radius: 10px;
            font-weight: 600;
            font-size: 14px;
            cursor: pointer;
            border: none;
            transition: all 0.2s;
            display: inline-flex;
            justify-content: center;
            align-items: center;
            gap: 6px;
            color: white;
        }
        .btn-accept { background: #10b981; }
        .btn-accept:hover { background: #059669; }
        
        .btn-reject { background: #ef4444; }
        .btn-reject:hover { background: #dc2626; }

        /* Modal Styles */
        .modal-overlay {
            position: fixed;
            top: 0; left: 0; width: 100%; height: 100%;
            background: rgba(15, 23, 42, 0.6);
            backdrop-filter: blur(4px);
            display: none;
            justify-content: center;
            align-items: center;
            z-index: 1000;
        }
        .modal-content {
            background: white;
            border-radius: 20px;
            width: 450px;
            max-width: 90%;
            padding: 24px;
            box-shadow: 0 20px 25px -5px rgba(0,0,0,0.1);
            animation: modalFadeIn 0.3s ease;
        }

        @keyframes modalFadeIn {
            from { opacity: 0; transform: translateY(20px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .modal-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
        }
        .modal-header h3 {
            margin: 0;
            font-size: 20px;
            color: #0f172a;
        }
        .close-btn {
            background: none;
            border: none;
            font-size: 20px;
            color: #64748b;
            cursor: pointer;
        }

        .form-group {
            margin-bottom: 16px;
        }
        .form-group label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            color: #334155;
            margin-bottom: 8px;
        }
        .form-control {
            width: 100%;
            padding: 10px 12px;
            border: 1px solid #cbd5e1;
            border-radius: 10px;
            font-family: inherit;
            font-size: 14px;
            color: #0f172a;
            outline: none;
            transition: border-color 0.2s;
        }
        .form-control:focus {
            border-color: #4f46e5;
        }
        textarea.form-control {
            resize: vertical;
            min-height: 80px;
        }

        .empty-state {
            padding: 60px;
            text-align: center;
            color: #94a3b8;
            background: white;
            border-radius: 16px;
            border: 1px dashed #cbd5e1;
            grid-column: 1 / -1;
        }
        .empty-state i {
            font-size: 48px;
            margin-bottom: 16px;
            color: #cbd5e1;
        }
    </style>

    <div class="teacher-dashboard">
        
        <div class="page-header">
            <div>
                <h2><i class="fa-solid fa-bell"></i> Assigned Substitute Lectures</h2>
                <p>View your auto-assigned substitute lectures. You can reject them only if there is a valid reason.</p>
            </div>
            <div>
                <!-- Mock Teacher Selector for Testing -->
                <select id="ddlTestTeacher" class="form-control" style="width: 250px; display:inline-block;" onchange="loadRequests()">
                    <option value="1030">Teacher 1030</option>
                    <option value="3">Teacher 3</option>
                </select>
                <button type="button" class="btn-action" style="background:#4f46e5; width:auto; padding: 10px 16px;" onclick="loadRequests()">
                    <i class="fa-solid fa-rotate"></i> Refresh
                </button>
            </div>
        </div>

        <div class="requests-grid" id="requestsContainer">
            <!-- Cards will be populated via JS -->
            <div class="empty-state">
                <i class="fa-solid fa-spinner fa-spin"></i>
                <h3>Loading your assignments...</h3>
            </div>
        </div>
    </div>

    <!-- Reject Reason Modal -->
    <div class="modal-overlay" id="rejectModal">
        <div class="modal-content">
            <div class="modal-header">
                <h3>Provide Reject Reason</h3>
                <button type="button" class="close-btn" onclick="closeRejectModal()"><i class="fa-solid fa-xmark"></i></button>
            </div>
            
            <input type="hidden" id="hiddenRequestId" />
            
            <div class="form-group">
                <label>Reason *</label>
                <select id="ddlRejectReason" class="form-control">
                    <option value="">-- Select a reason --</option>
                    <option value="Already busy in other tasks">Already busy in other tasks</option>
                    <option value="Medical/Health issue">Medical / Health issue</option>
                    <option value="High workload / Tired">High workload / Tired</option>
                    <option value="Not available at that time">Not available at that time</option>
                    <option value="Other">Other</option>
                </select>
            </div>
            
            <div class="form-group">
                <label>Additional Remarks (Optional)</label>
                <textarea id="txtRejectRemarks" class="form-control" placeholder="Any additional context..."></textarea>
            </div>

            <button type="button" class="btn-action btn-reject" style="width: 100%; margin-top: 10px;" onclick="submitRejection()">
                <i class="fa-solid fa-paper-plane"></i> Submit Rejection
            </button>
        </div>
    </div>

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script>
        $(document).ready(function() {
            loadRequests();
        });

        function loadRequests() {
            var teacherId = $('#ddlTestTeacher').val();
            if(!teacherId) teacherId = 1030; // default for testing

            $('#requestsContainer').html(`
                <div class="empty-state">
                    <i class="fa-solid fa-spinner fa-spin"></i>
                    <h3>Loading your assignments...</h3>
                </div>
            `);

            $.ajax({
                type: "POST",
                url: "TeacherPendingRequests.aspx/GetPendingRequests",
                data: JSON.stringify({ teacherId: parseInt(teacherId) }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(response) {
                    if(response.d.Success) {
                        renderRequests(response.d.Data);
                    } else {
                        alert("Error loading data: " + response.d.Message);
                        $('#requestsContainer').html(`<div class="empty-state"><i class="fa-solid fa-triangle-exclamation"></i><h3>Failed to load</h3></div>`);
                    }
                },
                error: function(err) {
                    console.error(err);
                    alert("Network error.");
                }
            });
        }

        function renderRequests(data) {
            var html = '';
            
            if(!data || data.length === 0) {
                $('#requestsContainer').html(`
                    <div class="empty-state">
                        <i class="fa-regular fa-calendar-check"></i>
                        <h3>All caught up!</h3>
                        <p>You have no substitute assignments at the moment.</p>
                    </div>
                `);
                return;
            }

            data.forEach(function(req) {
                html += `
                    <div class="request-card" id="card_${req.Id}">
                        <div class="req-header">
                            <div>
                                <div class="req-title">${req.OriginalSubjectName}</div>
                                <div class="req-subtitle">${req.OriginalClass} - ${req.OriginalDivision}</div>
                            </div>
                            <div class="req-badge" style="background:#dcfce7; color:#15803d; border-color:#86efac;">Assigned</div>
                        </div>

                        <div class="req-details">
                            <div class="req-detail-row">
                                <i class="fa-regular fa-user"></i>
                                <span><strong>Absent Teacher:</strong> ${req.AbsentTeacherName}</span>
                            </div>
                            <div class="req-detail-row">
                                <i class="fa-regular fa-calendar"></i>
                                <span><strong>Date:</strong> ${req.AbsentDate}</span>
                            </div>
                            <div class="req-detail-row">
                                <i class="fa-regular fa-clock"></i>
                                <span><strong>Period:</strong> ${req.PeriodNo}</span>
                            </div>
                        </div>

                        <div class="req-actions">
                            <button type="button" class="btn-action btn-reject" onclick="openRejectModal(${req.Id})">
                                <i class="fa-solid fa-xmark"></i> Reject Assignment
                            </button>
                        </div>
                    </div>
                `;
            });

            $('#requestsContainer').html(html);
        }

        function acceptRequest(requestId) {
            if(!confirm("Are you sure you want to ACCEPT this lecture assignment?")) return;
            
            var teacherId = $('#ddlTestTeacher').val();
            processAction(requestId, teacherId, "Accepted", "", "");
        }

        function openRejectModal(requestId) {
            $('#hiddenRequestId').val(requestId);
            $('#ddlRejectReason').val('');
            $('#txtRejectRemarks').val('');
            $('#rejectModal').css('display', 'flex');
        }

        function closeRejectModal() {
            $('#rejectModal').css('display', 'none');
        }

        function submitRejection() {
            var requestId = $('#hiddenRequestId').val();
            var teacherId = $('#ddlTestTeacher').val();
            var reason = $('#ddlRejectReason').val();
            var remarks = $('#txtRejectRemarks').val();

            if(!reason) {
                alert("Please select a reason for rejection.");
                return;
            }

            processAction(requestId, teacherId, "Rejected", reason, remarks);
        }

        function processAction(requestId, teacherId, actionStatus, reason, remarks) {
            $.ajax({
                type: "POST",
                url: "TeacherPendingRequests.aspx/UpdateRequestStatus",
                data: JSON.stringify({ 
                    requestId: parseInt(requestId), 
                    teacherId: parseInt(teacherId), 
                    status: actionStatus,
                    rejectReason: reason,
                    rejectRemarks: remarks
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(response) {
                    if(response.d.Success) {
                        alert(actionStatus === "Accepted" ? "You have successfully accepted the replacement lecture!" : "The request was rejected and the system has initiated next steps.");
                        closeRejectModal();
                        loadRequests(); // refresh grid
                    } else {
                        alert("Error: " + response.d.Message);
                    }
                },
                error: function(err) {
                    console.error(err);
                    alert("Network error processing request.");
                }
            });
        }
    </script>
</asp:Content>
