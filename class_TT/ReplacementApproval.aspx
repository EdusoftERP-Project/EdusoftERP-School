<%@ Page Title="Substitute Logs" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ReplacementApproval.aspx.cs" Inherits="class_TT_ReplacementApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Plus Jakarta Font & FontAwesome Integration for Beautiful Visuals -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    
    <style>
        .approval-container {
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
        }
        .page-header h2 i {
            color: #4f46e5;
        }
        .page-header p {
            color: #64748b;
            font-size: 14px;
            margin-top: 4px;
        }
        
        /* Status Badge Styling */
        .badge {
            padding: 6px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            text-transform: uppercase;
            display: inline-block;
        }
        .badge-pending { background: #fef3c7; color: #d97706; border: 1px solid #fcd34d; }
        .badge-accepted { background: #dcfce7; color: #15803d; border: 1px solid #86efac; }
        .badge-approved { background: #dbeafe; color: #1d4ed8; border: 1px solid #93c5fd; }
        .badge-rejected { background: #fee2e2; color: #b91c1c; border: 1px solid #fca5a5; }

        /* Table Styling */
        .table-wrapper {
            background: white;
            border-radius: 16px;
            box-shadow: 0 4px 20px rgba(0,0,0,0.03);
            overflow: hidden;
            border: 1px solid #e2e8f0;
        }
        .request-table {
            width: 100%;
            border-collapse: collapse;
            text-align: left;
        }
        .request-table th {
            background: #f8fafc;
            padding: 16px 20px;
            font-size: 13px;
            font-weight: 700;
            color: #475569;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            border-bottom: 1px solid #e2e8f0;
        }
        .request-table td {
            padding: 18px 20px;
            font-size: 14px;
            color: #334155;
            border-bottom: 1px solid #f1f5f9;
        }
        .request-table tr:hover td {
            background-color: #f8fafc;
        }

        /* Action Buttons */
        .btn-action {
            padding: 8px 16px;
            border-radius: 10px;
            font-weight: 600;
            font-size: 13px;
            cursor: pointer;
            border: none;
            transition: all 0.2s;
            display: inline-flex;
            align-items: center;
            gap: 6px;
            color: white;
        }
        .btn-approve { background: #10b981; }
        .btn-approve:hover { background: #059669; transform: translateY(-1px); }
        .btn-reject { background: #ef4444; }
        .btn-reject:hover { background: #dc2626; transform: translateY(-1px); }
        .btn-disabled { background: #cbd5e1 !important; color: #94a3b8 !important; cursor: not-allowed; pointer-events: none; }

        .empty-state {
            padding: 60px;
            text-align: center;
            color: #94a3b8;
        }
        .empty-state i {
            font-size: 48px;
            margin-bottom: 16px;
            opacity: 0.5;
        }

        /* Professional Custom Modal Styles */
        .rej-modal-overlay {
            position: fixed !important;
            top: 0 !important;
            left: 0 !important;
            right: 0 !important;
            bottom: 0 !important;
            width: 100vw !important;
            height: 100vh !important;
            background: rgba(15, 23, 42, 0.6) !important; /* Modern slate backdrop */
            backdrop-filter: blur(8px) !important; /* Smooth premium blur */
            display: flex !important;
            align-items: center !important;
            justify-content: center !important;
            opacity: 0;
            pointer-events: none;
            transition: all 0.3s ease;
            z-index: 99999 !important;
        }
        .rej-modal-overlay.show {
            opacity: 1 !important;
            pointer-events: auto !important;
        }
        .rej-modal-container {
            background: white !important;
            border-radius: 20px !important;
            box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1), 0 10px 10px -5px rgba(0, 0, 0, 0.04) !important;
            width: 90% !important;
            max-width: 480px !important;
            transform: scale(0.9) !important;
            transition: all 0.3s cubic-bezier(0.34, 1.56, 0.64, 1) !important;
            overflow: hidden !important;
            position: relative !important;
            margin: auto !important; /* Perfect auto-centering in flexbox */
        }
        .rej-modal-overlay.show .rej-modal-container {
            transform: scale(1) !important;
        }
        .rej-modal-header {
            padding: 20px 24px !important;
            background: #fff !important;
            border-bottom: 1px solid #f1f5f9 !important;
            display: flex !important;
            justify-content: space-between !important;
            align-items: center !important;
        }
        .rej-modal-header h3 {
            font-size: 18px !important;
            font-weight: 700 !important;
            color: #0f172a !important;
            margin: 0 !important;
            display: flex !important;
            align-items: center !important;
            gap: 10px !important;
        }
        .rej-modal-header h3 i {
            color: #ef4444 !important;
        }
        .rej-modal-close {
            background: none !important;
            border: none !important;
            font-size: 24px !important;
            color: #94a3b8 !important;
            cursor: pointer !important;
            transition: color 0.2s !important;
        }
        .rej-modal-close:hover {
            color: #475569 !important;
        }
        .rej-modal-body {
            padding: 24px !important;
        }
        .rej-modal-body label {
            display: block !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            color: #475569 !important;
            margin-bottom: 8px !important;
            text-transform: uppercase !important;
            letter-spacing: 0.5px !important;
        }
        .rej-modal-body textarea {
            width: 100% !important;
            height: 120px !important;
            padding: 12px !important;
            border-radius: 12px !important;
            border: 1.5px solid #cbd5e1 !important;
            font-family: inherit !important;
            font-size: 14px !important;
            color: #1e293b !important;
            resize: none !important;
            outline: none !important;
            transition: border-color 0.2s, box-shadow 0.2s !important;
            box-sizing: border-box !important;
        }
        .rej-modal-body textarea:focus {
            border-color: #ef4444 !important;
            box-shadow: 0 0 0 4px rgba(239, 68, 68, 0.1) !important;
        }
        .rej-modal-footer {
            padding: 16px 24px !important;
            background: #f8fafc !important;
            border-top: 1px solid #f1f5f9 !important;
            display: flex !important;
            justify-content: flex-end !important;
            gap: 12px !important;
        }
        .rej-btn-modal {
            padding: 10px 18px !important;
            border-radius: 10px !important;
            font-weight: 600 !important;
            font-size: 13px !important;
            cursor: pointer !important;
            border: none !important;
            transition: all 0.2s !important;
        }
        .rej-btn-modal-cancel {
            background: #e2e8f0 !important;
            color: #475569 !important;
        }
        .rej-btn-modal-cancel:hover {
            background: #cbd5e1 !important;
        }
        .rej-btn-modal-submit {
            background: #ef4444 !important;
            color: white !important;
        }
        .rej-btn-modal-submit:hover {
            background: #dc2626 !important;
        }
    </style>

    <div class="approval-container">
        
        <!-- Top Header Box -->
        <div class="page-header">
            <div>
                <h2><i class="fa-solid fa-clock-rotate-left"></i> Emergency Replacement Log</h2>
                <p>Oversee auto-generated replacement requests and manage timetable substitutions.</p>
            </div>
            <div>
                <button type="button" class="btn-action" style="background:#4f46e5;" onclick="window.location.reload();">
                    <i class="fa-solid fa-rotate"></i> Refresh Logs
                </button>
            </div>
        </div>

        <!-- Main Request Ledger -->
        <div class="table-wrapper">
            <table class="request-table">
                <thead>
                    <tr>
                        <th>Absent Info</th>
                        <th>Class & Subject</th>
                        <th>Period / Slot</th>
                        <th>Replacement Setup</th>
                        <th>Current Status</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptAdminRequests" runat="server">
                        <ItemTemplate>
                            <tr id="row_<%# Eval("Id") %>">
                                <td>
                                    <div style="font-weight:700; color:#1e293b;"><%# Eval("AbsentTeacherName") %></div>
                                    <div style="font-size:12px; color:#64748b; margin-top:3px;"><i class="fa-solid fa-calendar-day"></i> <%# Eval("AbsentDate") %></div>
                                </td>
                                <td>
                                    <div style="font-weight:600;"><%# Eval("OriginalSubjectName") %></div>
                                    <div style="font-size:13px; color:#64748b;"><%# Eval("OriginalClass") %> - <%# Eval("OriginalDivision") %></div>
                                </td>
                                <td>
                                    <span style="background:#e0e7ff; color:#4338ca; padding:4px 10px; border-radius:8px; font-weight:700; font-size:12px; display:inline-block;">
                                        Period <%# Eval("PeriodNo") %>
                                    </span>
                                    <div style="font-size:12px; color:#64748b; margin-top:6px; font-weight: 500;">
                                        <i class="fa-regular fa-clock"></i> <%# Eval("PeriodTime") %>
                                    </div>
                                </td>
                                <td>
                                    <div style="font-size:13px; color:#10b981;"><strong>Assigned:</strong> <%# Eval("SuggestedTeacherName") %></div>
                                    <asp:PlaceHolder runat="server" Visible='<%# Eval("Status").ToString() == "Rejected" && !string.IsNullOrEmpty(Eval("Comments").ToString()) %>'>
                                        <div style="font-size:11px; color:#ef4444; margin-top:5px; font-weight: 500;">
                                            <i class="fa-solid fa-circle-info"></i> Reason: <%# Eval("Comments") %>
                                        </div>
                                    </asp:PlaceHolder>
                                </td>
                                <td>
                                    <span class="badge <%# GetStatusClass(Eval("Status").ToString()) %>">
                                        <%# Eval("Status") %>
                                    </span>
                                </td>
                                <td>
                                    <div style="display:flex; gap:8px;">
                                        <button type="button" 
                                                class='btn-action btn-reject <%# (Eval("Status").ToString() == "Approved" || Eval("Status").ToString() == "Canceled" || Eval("Status").ToString() == "Rejected" || (bool)Eval("IsLectureOver")) ? "btn-disabled" : "" %>' 
                                                title='<%# (bool)Eval("IsLectureOver") ? "Lecture time has ended" : "" %>'
                                                onclick="executeAdminAction(<%# Eval("Id") %>, 'Rejected')">
                                            <i class="fa-solid fa-ban"></i> <%# (bool)Eval("IsLectureOver") ? "Expired" : "Reject" %>
                                        </button>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            <tr runat="server" visible='<%# rptAdminRequests.Items.Count == 0 %>'>
                                <td colspan="6">
                                    <div class="empty-state">
                                        <i class="fa-regular fa-folder-open"></i>
                                        <h3>No active requests found</h3>
                                        <p>All replacement invitations are clean and handled.</p>
                                    </div>
                                </td>
                            </tr>
                        </FooterTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

    <!-- Professional Reject Reason Modal -->
    <div id="rejectModal" class="rej-modal-overlay">
        <div class="rej-modal-container">
            <div class="rej-modal-header">
                <h3><i class="fa-solid fa-triangle-exclamation"></i> Reject Replacement</h3>
                <button type="button" class="rej-modal-close" onclick="closeRejectModal()">&times;</button>
            </div>
            <div class="rej-modal-body">
                <label for="txtRejectReason">Specify Reason for Rejection</label>
                <textarea id="txtRejectReason" placeholder="Please type a detailed reason here explaining why this assignment is being rejected..."></textarea>
            </div>
            <div class="rej-modal-footer">
                <button type="button" class="rej-btn-modal rej-btn-modal-cancel" onclick="closeRejectModal()">Cancel</button>
                <button type="button" class="rej-btn-modal rej-btn-modal-submit" id="btnConfirmReject">Confirm Reject</button>
            </div>
        </div>
    </div>

    <script>
        let activeRequestId = null;

        function executeAdminAction(requestId, action) {
            if (action === 'Rejected') {
                activeRequestId = requestId;
                document.getElementById('txtRejectReason').value = '';
                document.getElementById('rejectModal').classList.add('show');
            } else {
                if (!confirm("Confirm: Mark replacement request " + requestId + " as " + action + "?")) return;
                submitAdminAction(requestId, action, "");
            }
        }

        function closeRejectModal() {
            document.getElementById('rejectModal').classList.remove('show');
            activeRequestId = null;
        }

        document.getElementById('btnConfirmReject').addEventListener('click', function() {
            const reason = document.getElementById('txtRejectReason').value.trim();
            if (reason === '') {
                alert("Please provide a reason to complete the rejection.");
                return;
            }
            if (activeRequestId) {
                submitAdminAction(activeRequestId, 'Rejected', reason);
            }
            closeRejectModal();
        });

        function submitAdminAction(requestId, action, reason) {
            fetch('ReplacementApproval.aspx/AuthorizeRequest', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ requestId: requestId, status: action, reason: reason })
            })
            .then(res => res.json())
            .then(resObj => {
                if (resObj.d.Success) {
                    alert("Action applied successfully. Timetable sync initiated.");
                    window.location.reload();
                } else {
                    alert("Execution error: " + resObj.d.Message);
                }
            })
            .catch(e => alert("Connection error to ERP servers."));
        }
    </script>
</asp:Content>
