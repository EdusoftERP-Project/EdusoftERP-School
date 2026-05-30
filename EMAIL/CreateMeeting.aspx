<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="CreateMeeting.aspx.cs" Inherits="CreateMeeting" ValidateRequest="false" %>
    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" RunAt="Server">
        <style>
            /* =========================
               MAIN WRAPPER
            ========================= */
            .cm-wrap {
                font-family: 'Segoe UI', sans-serif;
               /* padding: 10px;*/
                background: #f8f9fa;
               /* min-height: 100vh;*/
            }

            .cm-side {
                background: #fff;
                border-radius: 14px;
                padding: 24px 28px;
                box-shadow: 0 2px 16px rgba(0, 0, 0, 0.09);
                flex: 1;
                min-width: 0;
                box-sizing: border-box;
            }

            .cm-side h3 {
                font-size: 19px;
                font-weight: 700;
                color: #1a1a2e;
                margin: 0 0 20px;
                display: flex;
                justify-content: space-between;
                align-items: center;
                gap: 10px;
            }

            .btn-settings {
                background: #f0f2f5;
                border: none;
                width: 40px;
                height: 40px;
                border-radius: 50%;
                cursor: pointer;
                color: #555;
                display: flex;
                align-items: center;
                justify-content: center;
                transition: .2s;
            }

            .btn-settings:hover {
                background: #e4e6e9;
                color: #1a73e8;
            }

            /* =========================
               GRID
            ========================= */
            .cm-grid {
                display: grid;
                grid-template-columns: 1fr 1fr;
                gap: 6px;
            }

            .cm-group {
                display: flex;
                flex-direction: column;
                /*margin-bottom: 15px;*/
            }

            .cm-group.full {
                grid-column: 1/-1;
            }

            .cm-group label {
                font-size: 13px;
                font-weight: 600;
                color: #444;
                /*margin-bottom: 8px;*/
            }

            .cm-group input,
            .cm-group select,
            .cm-group textarea {
                padding: 7px 10px;
                border: 1.5px solid #d1d1d1;
                border-radius: 9px;
                font-size: 14px;
                color: #333 !important;
                background: #fff !important;
                width: 100%;
                box-sizing: border-box;
                /*height: 46px;*/
                height: 35px;
                outline: none;
            }

            .cm-group select option {
                color: #333 !important;
                background: #fff !important;
            }

            .cm-btns {
                display: flex;
                gap: 14px;
                /*margin-top: 22px;*/
            }

            .cm-btns button {
                flex: 1;
                padding: 14px;
                border: none;
                border-radius: 10px;
                font-size: 15px;
                font-weight: 700;
                cursor: pointer;
                transition: all .3s;
                color: #fff;
            }

            .btn-zoom-c {
                background: linear-gradient(135deg, #2D8CFF, #1255b5);
            }

            .btn-meet-c {
                background: linear-gradient(135deg, #34A853, #1a7a38);
            }

            .cm-btns button:hover {
                transform: translateY(-2px);
                box-shadow: 0 6px 18px rgba(0, 0, 0, .18);
            }

            .btn-cancel-c {
                background: #6c757d !important;
                flex: 0.5 !important;
            }

            .live-badge {
                background: #ea4335;
                color: #fff;
                padding: 3px 8px;
                border-radius: 4px;
                font-size: 10px;
                font-weight: bold;
                text-transform: uppercase;
                margin-left: 8px;
                display: inline-flex;
                align-items: center;
                gap: 4px;
                animation: pulse-live 1.5s infinite;
                vertical-align: middle;
            }

            @keyframes pulse-live {
                0% { transform: scale(1); opacity: 1; }
                50% { transform: scale(0.95); opacity: 0.7; }
                100% { transform: scale(1); opacity: 1; }
            }

            /* =========================
               HISTORY
            ========================= */
            .mh-module {
                display: flex;
                flex-direction: column;
            }

            #mhList {
                flex: 1;
                max-height: 475px;
                /* Aligns with the Create Meeting form bottom */
                overflow-y: auto;
                min-height: 0;
                padding-right: 8px;
            }

            #mhList::-webkit-scrollbar {
                width: 5px;
            }

            #mhList::-webkit-scrollbar-track {
                background: #f1f1f1;
            }

            #mhList::-webkit-scrollbar-thumb {
                background: #ccc;
                border-radius: 10px;
            }

            #mhList::-webkit-scrollbar-thumb:hover {
                background: #bbb;
            }

            .cm-main-container {
                display: flex;
                gap: 25px;
                max-width: 1400px;
                margin: 0 auto;
                align-items: start;
                box-sizing: border-box;
                width: 100%;
            }

            .cm-main-container > .cm-side {
                flex: 1;
                min-width: 0;
            }

            @media (max-width: 1100px) {
                .cm-main-container {
                    flex-direction: column;
                }
            }

            .mh-module h3 {
                font-size: 19px;
                font-weight: 700;
                margin-bottom: 20px;
                display: flex;
                align-items: center;
                gap: 10px;
            }

            .mh-item {
                display: flex;
                align-items: center;
                justify-content: space-between;
                padding: 10px 12px;
                border: 1.5px solid #f0f0f0;
                border-radius: 12px;
                margin-bottom: 8px;
                transition: .2s;
            }
            .mh-item:hover {
                border-color: #1a73e8;
                background: #f8fbff;
            }

            .mh-item.expired {
                opacity: 0.7;
                background: #fafafa;
                border-style: dashed;
            }

            .mh-type {
                padding: 3px 8px;
                border-radius: 4px;
                font-size: 11px;
                font-weight: 700;
                text-transform: uppercase;
            }

            .mh-type.zoom {
                background: #E3F2FD;
                color: #1565C0;
            }

            .mh-type.meet {
                background: #E8F5E9;
                color: #2E7D32;
            }

            .btn-join-mh {
                background: #1a73e8;
                color: #fff;
                padding: 8px 16px;
                border-radius: 6px;
                text-decoration: none;
                font-weight: 600;
                font-size: 13px;
            }

            /* =========================
               MODAL
            ========================= */
            .res-overlay {
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: rgba(0, 0, 0, 0.7);
                display: none;
                z-index: 99999;
                backdrop-filter: blur(4px);
            }

            .res-overlay.show {
                display: block;
            }

            .res-box {
                background: #fff;
                width: 95%;
                max-width: 550px;
                border-radius: 24px;
                padding: 40px;
                position: absolute;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
                animation: modalIn 0.3s ease-out;
            }

            @keyframes modalIn {
                from {
                    opacity: 0;
                    transform: translate(-50%, -40%);
                }

                to {
                    opacity: 1;
                    transform: translate(-50%, -50%);
                }
            }

            .res-close {
                position: absolute;
                right: 25px;
                top: 25px;
                border: none;
                background: #f0f0f0;
                width: 32px;
                height: 32px;
                border-radius: 50%;
                font-size: 16px;
                cursor: pointer;
                display: flex;
                align-items: center;
                justify-content: center;
                transition: .2s;
            }

            .res-close:hover {
                background: #e0e0e0;
            }

            .res-top {
                text-align: center;
                /*margin-bottom: 25px;*/
            }

            .tick {
                font-size: 50px;
                /*margin-bottom: 15px;*/
            }

            .res-link-row {
                display: flex;
                gap: 10px;
                margin-bottom: 25px;
            }

            .res-link-row input {
                flex: 1;
                padding: 12px 15px;
                border: 1.5px solid #eee;
                border-radius: 10px;
                font-size: 14px;
                background: #f9f9f9;
                color: #555;
            }

            .res-copy {
                background: #1a73e8;
                color: #fff;
                border: none;
                padding: 0 20px;
                border-radius: 10px;
                cursor: pointer;
                font-weight: 600;
                transition: .2s;
            }

            .res-copy:hover {
                background: #1557b0;
            }

            .res-grid {
                display: grid;
                grid-template-columns: 1fr 1fr;
                gap: 15px;
                font-size: 14px;
                padding: 20px;
                background: #f8f9fa;
                border-radius: 15px;
                margin-bottom: 25px;
            }

            .res-item label {
                color: #888;
                font-size: 11px;
                font-weight: 700;
                text-transform: uppercase;
                display: block;
                margin-bottom: 2px;
            }

            .res-item span {
                font-weight: 700;
                color: #333;
            }

            .res-actions {
                display: flex;
                gap: 15px;
            }

            .res-act {
                flex: 1;
                padding: 8px;
                border: none;
                border-radius: 12px;
                color: #fff;
                cursor: pointer;
                font-weight: 700;
                display: flex;
                align-items: center;
                justify-content: center;
                gap: 8px;
                transition: .2s;
            }

            .ra-email {
                background: #ea4335;
            }

            .ra-email:hover {
                background: #d33828;
            }

            .ra-print {
                background: #34a853;
            }

            .ra-print:hover {
                background: #2d8e47;
            }

            /* =========================
               MEETING VIEWER MODAL
            ========================= */
            .meet-view-overlay {
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: #000;
                display: none;
                z-index: 100000;
            }

            .meet-view-overlay.show {
                display: block;
            }

            .meet-view-header {
                height: 50px;
                background: #1a1a2e;
                color: #fff;
                display: flex;
                align-items: center;
                justify-content: space-between;
                padding: 0 20px;
            }

            .meet-view-close {
                background: #ff4d4d;
                border: none;
                color: #fff;
                padding: 5px 15px;
                border-radius: 4px;
                cursor: pointer;
                font-weight: bold;
            }

            .meet-iframe-container {
                height: calc(100% - 50px);
                width: 100%;
            }

            .meet-iframe-container iframe {
                width: 100%;
                height: 100%;
                border: none;
            }

            .pagebody {
                padding: 0px !important;
            }

            /* =========================
               PROFESSIONAL TOAST
            ========================= */
            .toast-container {
                position: fixed;
                top: 25px;
                right: 25px;
                z-index: 1000000;
                display: flex;
                flex-direction: column;
                gap: 12px;
                pointer-events: none;
            }

            /* Local alerts inside Create Meeting div */
            .cm-alerts-area {
                margin-bottom: 20px;
                display: flex;
                flex-direction: column;
                gap: 10px;
            }

            .cm-alerts-area .toast-pro {
                position: relative;
                top: auto;
                right: auto;
                width: 100%;
                max-width: none;
                box-shadow: 0 4px 15px rgba(0,0,0,0.08);
                animation: alertIn 0.4s ease-out forwards;
                min-width: 0;
            }

            @keyframes alertIn {
                from { opacity: 0; transform: translateY(-10px); }
                to { opacity: 1; transform: translateY(0); }
            }

            .toast-pro {
                background: #fff;
                color: #333;
                padding: 16px 24px;
                border-radius: 12px;
                box-shadow: 0 15px 35px rgba(0,0,0,0.12);
                display: flex;
                align-items: center;
                gap: 12px;
                min-width: 280px;
                max-width: 420px;
                pointer-events: auto;
                animation: toastIn 0.5s cubic-bezier(0.175, 0.885, 0.32, 1.275) forwards;
                border-left: 6px solid #1a73e8;
                font-weight: 500;
                font-size: 14px;
            }

            @keyframes toastIn {
                from { transform: translateX(120%); opacity: 0; }
                to { transform: translateX(0); opacity: 1; }
            }

            .toast-pro.hide {
                animation: toastOut 0.4s ease-in forwards;
            }

            @keyframes toastOut {
                from { transform: translateX(0); opacity: 1; }
                to { transform: translateX(120%); opacity: 0; }
            }

            .toast-pro.error { border-left-color: #ea4335; }
            .toast-pro.success { border-left-color: #34a853; }
            .toast-pro.warning { border-left-color: #fbbc05; }

            .toast-icon { font-size: 20px; }
            .toast-pro.error .toast-icon { color: #ea4335; }
            .toast-pro.success .toast-icon { color: #34a853; }
            .toast-pro.warning .toast-icon { color: #fbbc05; }
            .toast-pro.info .toast-icon { color: #1a73e8; }

            .err-txt {
                color: #ea4335;
                font-size: 11px;
                font-weight: 600;
                margin-top: 4px;
                display: none;
                animation: fadeIn 0.3s ease;
            }

            .is-invalid {
                border-color: #ea4335 !important;
                background: #fffcfc !important;
                box-shadow: 0 0 0 3px rgba(234, 67, 53, 0.1) !important;
            }

            .field-hint {
                font-size: 11px;
                color: #1a73e8;
                margin-top: 4px;
                display: none;
                font-weight: 500;
                animation: fadeIn 0.2s ease;
            }

            input:focus + .field-hint, select:focus + .field-hint {
                display: block;
            }

            /* RECIPIENT MODAL */
            .rec-list {
                max-height: 350px;
                overflow-y: auto;
                border: 1px solid #eee;
                border-radius: 8px;
                margin: 15px 0;
            }
            .rec-item {
                display: flex;
                align-items: center;
                padding: 10px 15px;
                border-bottom: 1px solid #f5f5f5;
                transition: background 0.2s;
            }
            .rec-item:hover { background: #f9f9f9; }
            .rec-item input { margin-right: 15px; width: 18px; height: 18px; cursor: pointer; }
            .rec-info { flex: 1; }
            .rec-name { font-weight: 600; color: #333; font-size: 14px; }
            .rec-email { font-size: 12px; color: #777; }
            
            .rec-search {
                width: 100%;
                padding: 10px 15px;
                border: 1px solid #ddd;
                border-radius: 8px;
                margin-bottom: 10px;
                outline: none;
            }
            .rec-search:focus { border-color: #1a73e8; box-shadow: 0 0 0 3px rgba(26,115,232,0.1); }
        </style>

        <div class="cm-wrap">
            <!-- GOOGLE AUTH ALERT -->
            <div id="googleAuthAlert"
                style="display:none; background: #e8f0fe; border-left: 5px solid #4285f4; padding: 15px 20px; border-radius: 8px; margin-bottom: 20px; display: flex; align-items: center; justify-content: space-between;">
                <div>
                    <h4 style="margin:0; color:#1967d2;"><i class="fab fa-google"></i> Google Meet not linked</h4>
                    <p style="margin:5px 0 0; font-size:13px; color:#5f6368;">Real links ke liye ek baar apna account
                        link karein. Uske baad ye hamesha ke liye save ho jayega.</p>
                </div>
                <button type="button" onclick="authGoogle()"
                    style="background:#4285f4; color:#fff; border:none; padding:8px 16px; border-radius:6px; cursor:pointer; font-weight:bold;">Link
                    Account Now</button>
            </div>

            <div class="cm-main-container">
                <div class="cm-side">
                    <h3>
                        Create New Meeting
                       <%  if (Session["Name"] != null && Session["Name"].ToString().Trim().ToLower() == "superadmin") { %>
                        <button type="button" class="btn-settings" onclick="openSettings()" title="Meeting Settings">
                            <i class="fa fa-cog"></i>
                            </button><% } %>
                    </h3>
                    
                    <!-- LOCAL ALERT AREA -->
                    <div id="cmAlerts" class="cm-alerts-area"></div>

                    <div class="cm-grid">
                        <div class="cm-group">
                            <label>Meeting Title</label>
                            <input type="text" id="cmTitle" placeholder="Enter meeting title" autocomplete="off" />
                            <span class="err-txt" id="errTitle">Title is required</span>
                        </div>
                        <div class="cm-group">
                            <label>Meeting Date</label>
                            <input type="date" id="cmDate" />
                            <div class="field-hint">Format: DD-MM-YYYY (Select from calendar)</div>
                            <span class="err-txt" id="errDate">Select a valid date</span>
                        </div>
                        <div class="cm-group">
                            <label>Start Time</label>
                            <input type="time" id="cmStart" />
                            <div class="field-hint">Use 24h format or AM/PM (e.g., 14:30 or 02:30 PM)</div>
                            <span class="err-txt" id="errStart">Start time is required</span>
                        </div>
                        <div class="cm-group">
                            <label>End Time</label>
                            <input type="time" id="cmEnd" />
                            <div class="field-hint">Select when the meeting will finish</div>
                            <span class="err-txt" id="errEnd">End time is required</span>
                        </div>
                        <div class="cm-group">
                            <label>Target Audience</label>
                            <select id="ddlTargetAudience" onchange="toggleAudience()">
                                <option value="staff">Staff / Management</option>
                                <option value="student">Student</option>
                            </select>
                        </div>
                        <div class="cm-group" id="staffSelection">
                            <label>Group</label>
                            <select id="ddlPost">
                                <option value="0">Select Group</option>
                            </select>
                            <span class="err-txt" id="errPost">Please select a group</span>
                        </div>
                        
                        <!-- STUDENT SELECTION (HIDDEN BY DEFAULT) -->
                        <div id="studentSelection" class="cm-grid" style="display:none; grid-column: 1 / -1; grid-template-columns: 1fr 1fr 1fr; gap: 6px; margin-bottom: 10px;">
                            <div class="cm-group">
                                <label>Section</label>
                                <select id="ddlSection">
                                    <option value="0">Select Section</option>
                                </select>
                            </div>
                            <div class="cm-group">
                                <label>Standard</label>
                                <select id="ddlStandard">
                                    <option value="0">Select Standard</option>
                                </select>
                            </div>
                            <div class="cm-group">
                                <label>Division</label>
                                <select id="ddlDivision">
                                    <option value="0">Select Division</option>
                                </select>
                            </div>
                        </div>
                        <div class="cm-group">
                            <label>Meeting Password</label>
                            <input type="text" id="cmPass" placeholder="Password" autocomplete="off"/>
                        </div>
                        <div class="cm-group full">
                            <label>Manual Meeting Link (Optional)</label>
                            <input type="text" id="cmManualLink"
                                placeholder="Paste your existing meeting link here if you have one" />
                        </div>
                        <div class="cm-group full">
                            <label>Description</label>
                            <textarea id="cmDesc" placeholder="Enter meeting description..." style="height: 80px;" autocomplete="off"></textarea>
                        </div>
                    </div>
                    <div class="cm-btns" style="margin-top:45px;">
                        <button type="button" id="btnZoom" class="btn-zoom-c" onclick="submitMeeting('zoom')">+ Create
                            Zoom Meeting</button>
                        <button type="button" id="btnGoogle" class="btn-meet-c" onclick="submitMeeting('meet')">+
                            Generate Google Meet</button>
                        <button type="button" id="btnCancel" class="btn-cancel-c" style="display:none; border:none; border-radius:10px; font-weight:700; color:#fff; cursor:pointer;" onclick="clearForm()">Cancel Edit</button>
                    </div>
                </div>

                <div class="cm-side mh-module">
                    <h3><i class="fa fa-history"></i> Created Meetings History</h3>
                    <div id="mhList">
                        <div style="text-align:center; padding:20px; color:#999;">Loading history...</div>
                    </div>
                </div>
            </div>
        </div>

        <div class="res-overlay" id="resOverlay">
            <div class="res-box">
                <button type="button" class="res-close" onclick="closeRes()"><i class="fa fa-times"></i></button>
                <div class="res-top">
                    <div class="tick" id="resTick" style="color: #34a853;"><i class="fa fa-check-circle"></i></div>
                    <h4 id="resHead">Meeting Created!</h4>
                    <p style="color:#666; font-size:14px;">Participants ko link share karein</p>
                </div>
                <div class="res-link-row">
                    <input type="text" id="resLink" readonly />
                    <button type="button" class="res-copy" onclick="copyRes()">Copy Link</button>
                </div>
                <div class="res-grid">
                    <div class="res-item"><label>Title</label><span id="riTitle">-</span></div>
                    <div class="res-item"><label>Group/Faculty</label><span id="riFaculty">-</span></div>
                    <div class="res-item"><label>Date</label><span id="riDate">-</span></div>
                    <div class="res-item"><label>Time</label><span id="riTime">-</span></div>
                    <div class="res-item"><label>Type</label><span id="riType">-</span></div>
                    <div class="res-item"><label>Password</label><span id="riPass">-</span></div>
                </div>
                <div class="res-actions">
                    <button type="button" class="res-act ra-email" onclick="openRecipientSelector()">Share via Email</button>
                    <button type="button" class="res-act ra-print" onclick="printMeetingDetails()">Print Details</button>
                </div>
                <div style="margin-top:25px; text-align:center;">
                    <button type="button" onclick="openMeetingViewer()"
                        style="background:none; border:none; color:#1a73e8; font-weight:bold; cursor:pointer; font-size:16px;">Join
                        Meeting Now <i class="fa fa-arrow-right"></i></button>
                </div>
            </div>
        </div>

        <!-- RECIPIENT SELECTOR MODAL -->
        <div class="res-overlay" id="recipientOverlay">
            <div class="res-box" style="max-width: 500px;">
                <button type="button" class="res-close" onclick="$('#recipientOverlay').removeClass('show')"><i class="fa fa-times"></i></button>
                <div class="res-top">
                    <div class="tick" style="color: #ea4335;"><i class="fa fa-users"></i></div>
                    <h4>Select Recipients</h4>
                    <p style="color:#666; font-size:14px;">Choose who should receive meeting details</p>
                </div>

                <div style="padding:0 20px;">
                    <input type="text" id="recSearch" class="rec-search" placeholder="Search name..." onkeyup="filterRecipients()" 
                        style="width:100%; padding:12px; border:1px solid #ddd; border-radius:8px; margin-bottom:15px; outline:none;" autocomplete="off"/>
                    
                    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:10px;">
                        <label style="font-size:13px; cursor:pointer; display:flex; align-items:center; gap:8px;">
                            <input type="checkbox" id="selAllRec" checked onclick="toggleAllRecipients(this.checked)" style="width:18px; height:18px;" /> Select All
                        </label>
                        <span id="recCount" style="font-size:13px; color:#1a73e8; font-weight:bold;">0 selected</span>
                    </div>

                    <div id="recList" class="rec-list" style="max-height:300px; overflow-y:auto; border:1px solid #eee; border-radius:8px; margin-bottom:20px;">
                        <!-- Staff list loaded here -->
                    </div>

                    <button type="button" onclick="finalSendEmail()" id="btnSendFinal" class="btn-zoom-c" style="width:100%; padding:15px; border:none; border-radius:12px; color:#fff; font-weight:bold; cursor:pointer; margin-bottom:10px;">
                        <i class="fa fa-paper-plane"></i> Send Email Now
                    </button>
                </div>
            </div>
        </div>

        <!-- SETTINGS MODAL -->
        <div class="res-overlay" id="settingsOverlay">
            <div class="res-box" style="max-width: 450px;">
                <button type="button" class="res-close" onclick="closeSettings()"><i class="fa fa-times"></i></button>
                <div class="res-top">
                    <div class="tick" style="color: #1a73e8;"><i class="fa fa-shield-alt"></i></div>
                    <h4>Meeting API Settings</h4>
                    <p style="color:#666; font-size:14px;">Zoom/Meet real IDs ke liye API keys dalein</p>
                </div>
                <div class="cm-group">
                    <label>Zoom Client ID</label>
                    <input type="text" id="setZoomId" placeholder="Enter Client ID" />
                </div>
                <div class="cm-group">
                    <label>Zoom Client Secret</label>
                    <input type="password" id="setZoomSecret" placeholder="Enter Client Secret" />
                </div>
                <div class="cm-group">
                    <label>Zoom Account ID</label>
                    <input type="text" id="setZoomAcc" placeholder="Enter Account ID" />
                </div>

                <div class="res-top" style="margin-bottom:15px;">
                    <h4>Google Meet API Settings</h4>
                </div>
                <div class="cm-group">
                    <label>Google Client ID</label>
                    <input type="text" id="setGoogleId" placeholder="Enter Google Client ID" />
                </div>
                <div class="cm-group">
                    <label>Google Client Secret</label>
                    <input type="password" id="setGoogleSecret" placeholder="Enter Client Secret" />
                </div>

                <div style="margin-top:20px; display:flex; gap:10px;">
                    <button type="button" class="res-act ra-print" style="flex:1; background:#1a73e8;"
                        onclick="saveSettings()">Save API Settings</button>
                    <button type="button" id="btnGoogleAuth" class="res-act"
                        style="flex:1; background:#4285f4; color:#fff; border:none; display:none;"
                        onclick="authGoogle()">Authorize Google</button>
                </div>
            </div>
        </div>

        <!-- MEETING VIEWER MODAL (IFRAME) -->
        <div class="meet-view-overlay" id="meetViewOverlay">
            <div id="meetTopBar" class="meet-view-header">
                <span id="meetViewTitle">Meeting Viewer</span>
                <div>
                    <button type="button" class="btn-join-mh" style="background:#1a73e8; margin-right:10px;"
                        onclick="window.open($('#meetIframe').attr('src'), '_blank')">Open in New Tab</button>
                    <button type="button" class="meet-view-close" onclick="closeMeetingViewer()">Close Meeting</button>
                </div>
            </div>
            <div class="meet-iframe-container">
                <iframe id="meetIframe" allow="camera; microphone; fullscreen; display-capture; autoplay"
                    sandbox="allow-forms allow-scripts allow-same-origin allow-popups allow-popups-to-escape-sandbox"></iframe>
            </div>
        </div>

        <script>
            var _rl = '', _rt = '', _rd = '', _rtm = '', _rp = '', _rid = '', _rtype = '', _raudience = '', _raudienceId = '';
            var currentEditId = 0;

            function showToast(msg, type, forceGlobal) {
                var container = $('#cmAlerts');
                var isLocal = container.length > 0 && !forceGlobal;

                if (!isLocal) {
                    if (!$('.toast-container').length) {
                        $('body').append('<div class="toast-container"></div>');
                    }
                    container = $('.toast-container');
                }

                var icon = 'fa-info-circle';
                if (type === 'error') icon = 'fa-exclamation-circle';
                else if (type === 'success') icon = 'fa-check-circle';
                else if (type === 'warning') icon = 'fa-exclamation-triangle';

                var id = 'toast-' + Date.now();
                var html = '<div id="' + id + '" class="toast-pro ' + (type || 'info') + '">' +
                    '<i class="fa ' + icon + ' toast-icon"></i>' +
                    '<span style="flex:1;">' + msg + '</span>' +
                    '<i class="fa fa-times" style="cursor:pointer; opacity:0.5; font-size:12px;" onclick="$(this).parent().remove()"></i>' +
                    '</div>';

                container.append(html);

                // Auto hide after 6 seconds for local, 4 for fixed
                var delay = isLocal ? 6000 : 4000;
                setTimeout(function () {
                    $('#' + id).addClass('hide');
                    setTimeout(function () { $('#' + id).remove(); }, 500);
                }, delay);
            }
            $(document).ready(function () {
                GetPostList();
                GetSectionList();
                LoadMeetingHistory();
                loadSettings();

                // Clear error on input
                $('input, select, textarea').on('input change', function() {
                    $(this).removeClass('is-invalid');
                    $(this).siblings('.err-txt').hide();
                });

                // Student Cascading Dropdowns
                $('#ddlSection').on('change', function() { GetStandardList($(this).val()); });
                $('#ddlStandard').on('change', function() { GetDivisionList($('#ddlSection').val(), $(this).val()); });
            });

            function toggleAudience() {
                var type = $('#ddlTargetAudience').val();
                if (type === 'staff') {
                    $('#staffSelection').show();
                    $('#studentSelection').hide().css('display', 'none');
                    // Reset Student values
                    $('#ddlSection').val('0');
                    $('#ddlStandard').empty().append('<option value="0">Select Standard</option>');
                    $('#ddlDivision').empty().append('<option value="0">Select Division</option>');
                } else {
                    $('#staffSelection').hide();
                    $('#studentSelection').show().css('display', 'grid');
                    // Reset Staff values
                    $('#ddlPost').val('0');
                }
            }

            function clearForm() {
                currentEditId = 0;
                $('.err-txt').hide();
                $('input, select, textarea').removeClass('is-invalid');
                $('#cmTitle').val('');
                $('#cmPass').val('');
                $('#cmManualLink').val('');
                $('#cmDesc').val('');
                $('#ddlPost').val('0');

                $('#btnZoom').show().text('+ Create Zoom Meeting');
                $('#btnGoogle').show().text('+ Generate Google Meet');
                $('#btnCancel').hide();

                $('#cmDate').val('');
                $('#cmStart').val('');
                $('#cmEnd').val('');
                
                $('#ddlTargetAudience').val('staff');
                $('#ddlSection').val('0');
                $('#ddlStandard').val('0');
                $('#ddlDivision').val('0');
                toggleAudience();
            }

            function loadSettings() {
                $.ajax({
                    type: "POST",
                    url: "CreateMeeting.aspx/GetSettings",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        var d = r.d;
                        if (d) {
                            $('#setZoomId').val(d.zoomClientId);
                            $('#setZoomSecret').val(d.zoomSecret);
                            $('#setZoomAcc').val(d.zoomAccountId);
                            $('#setGoogleId').val(d.googleClientId);
                            $('#setGoogleSecret').val(d.googleSecret);
                            if (d.googleClientId) $('#btnGoogleAuth').show();
                            // If Google ID is set but no Refresh Token, show alert
                            if (d.googleClientId && !d.googleRefreshToken) {
                                $('#googleAuthAlert').show();
                            } else {
                                $('#googleAuthAlert').hide();
                            }
                        }
                    }
                });
            }

            function authGoogle() {
                var clientId = $('#setGoogleId').val().trim();
                if (!clientId) { showToast('Please Enter Client ID', 'error'); return; }
                var redirect = window.location.href.split('?')[0];
                var scope = "https://www.googleapis.com/auth/calendar.events";
                var url = "https://accounts.google.com/o/oauth2/v2/auth?response_type=code" +
                    "&client_id=" + clientId +
                    "&redirect_uri=" + encodeURIComponent(redirect) +
                    "&scope=" + encodeURIComponent(scope) +
                    "&access_type=offline" +
                    "&prompt=consent";

                window.location.href = url;
            }

            function saveSettings() {
                var zId = $('#setZoomId').val().trim();
                var zSec = $('#setZoomSecret').val().trim();
                var zAcc = $('#setZoomAcc').val().trim();
                var gId = $('#setGoogleId').val().trim();
                var gSec = $('#setGoogleSecret').val().trim();

                $.ajax({
                    type: "POST",
                    url: "CreateMeeting.aspx/SaveSettings",
                    data: JSON.stringify({
                        zoomClientId: zId, zoomSecret: zSec, zoomAccountId: zAcc,
                        googleClientId: gId, googleSecret: gSec
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        if (r.d == "1") {
                            showToast('Settings saved successfully!', 'success');
                            closeSettings();
                        } else {
                            showToast('Error: ' + r.d, 'error');
                        }
                    }
                });
            }

            function editMeeting(id, title, date, start, end, groupId, pass, link, type) {
                // Final safety check: ensure meeting hasn't started yet
                var now = new Date();
                var dParts = date.split('/');
                var sParts = start.split(':');
                var startDt = new Date(dParts[2], dParts[1] - 1, dParts[0], sParts[0], sParts[1]);
                
                if (now > startDt) {
                    showToast("Meeting start ho chuki hai, ab aap ise change nahi kar sakte.", "warning");
                    LoadMeetingHistory();
                    return;
                }

                currentEditId = id;
                $('#cmTitle').val(title);
                
                // dd/mm/yyyy to yyyy-mm-dd
                var dp = date.split('/');
                $('#cmDate').val(dp[2] + '-' + dp[1] + '-' + dp[0]);
                
                $('#cmStart').val(start);
                $('#cmEnd').val(end);
                $('#ddlPost').val(groupId);
                $('#cmPass').val(pass);
                $('#cmManualLink').val(link);

                // Handle Audience Type
                _raudienceId = groupId;
                if (groupId && groupId.indexOf('STU:') === 0) {
                    _raudience = 'student';
                    $('#ddlTargetAudience').val('student');
                    toggleAudience();
                    var parts = groupId.replace('STU:', '').split('|');
                    if (parts.length === 3) {
                        $('#ddlSection').val(parts[0]);
                        // Cascading loads are async, so we might need a small delay or manual trigger
                        GetStandardList(parts[0], function() {
                            $('#ddlStandard').val(parts[1]);
                            GetDivisionList(parts[0], parts[1], function() {
                                $('#ddlDivision').val(parts[2]);
                            });
                        });
                    }
                } else {
                    _raudience = 'staff';
                    $('#ddlTargetAudience').val('staff');
                    toggleAudience();
                    $('#ddlPost').val(groupId);
                }

                if (type.toLowerCase().indexOf('zoom') > -1) {
                    $('#btnZoom').show().text('Update Zoom Meeting');
                    $('#btnGoogle').hide();
                } else {
                    $('#btnGoogle').show().text('Update Google Meet');
                    $('#btnZoom').hide();
                }
                $('#btnCancel').show();

                $('.cm-side').first()[0].scrollIntoView({ behavior: 'smooth' });
            }

            function openSettings() { $('#settingsOverlay').addClass('show'); }
            function closeSettings() { $('#settingsOverlay').removeClass('show'); }

            function LoadMeetingHistory() {
                $.ajax({
                    type: "POST",
                    url: "CreateMeeting.aspx/GetMeetings",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        var list = msg.d;
                        var activeHtml = '', endedHtml = '';
                        if (list && list.length > 0) {
                            $.each(list, function (i, item) {
                                var typeCls = item.School.toLowerCase().includes('zoom') ? 'zoom' : 'meet';
                                
                                var isExpired = false, canEdit = false, isLive = false;
                                try {
                                    var now = new Date();
                                    var dParts = item.Date.split('/');
                                    var tParts = item.Time.split(' - ');
                                    
                                    if (tParts.length > 1) {
                                        var eParts = tParts[1].split(':');
                                        var sParts = item.AM.split(':');
                                        var endDt = new Date(dParts[2], dParts[1] - 1, dParts[0], eParts[0], eParts[1]);
                                        var startDt = new Date(dParts[2], dParts[1] - 1, dParts[0], sParts[0], sParts[1]);
                                        
                                        if (now > endDt) isExpired = true;
                                        if (now <= startDt) canEdit = true;
                                        if (now >= startDt && now <= endDt) isLive = true;
                                    }
                                } catch (e) { console.error("Time parsing error:", e); }

                                var editBtn = canEdit 
                                    ? '<button type="button" onclick="editMeeting(' + item.ID + ', \'' + item.Subject.replace(/'/g, "\\'") + '\', \'' + item.Date + '\', \'' + item.AM + '\', \'' + item.PM + '\', \'' + item.P + '\', \'' + item.Q + '\', \'' + item.Imagepath + '\', \'' + item.School + '\')" class="btn-settings" style="width:30px; height:30px; margin-right:5px; color:#1a73e8; background:#f0f7ff;" title="Edit Meeting"><i class="fa fa-edit"></i></button>'
                                    : '';

                                var btnHtml = isExpired 
                                    ? '<button type="button" class="btn-join-mh" style="background:#ccc; cursor:not-allowed; border:none;" disabled>Ended</button>'
                                    : '<button type="button" onclick="openMeetingViewer(\'' + item.Imagepath + '\', \'' + item.Subject.replace(/'/g, "\\'") + '\')" class="btn-join-mh">Join</button>';

                                var statusHtml = isLive ? '<span class="live-badge"><i class="fa fa-circle" style="font-size:8px;"></i> LIVE</span>' : '';
                                
                                var shareBtn = isExpired ? '' : '<button type="button" onclick="openRecipientSelector(\'' + item.Imagepath + '\', \'' + item.Subject.replace(/'/g, "\\'") + '\', \'' + item.P + '\', \'' + item.Date + '\', \'' + item.Time + '\', \'' + item.School + '\', \'' + item.Q.replace(/'/g, "\\'") + '\')" class="btn-settings" style="width:30px; height:30px; margin-right:5px; color:#ea4335; background:#fff1f0;" title="Share Email"><i class="fa fa-envelope"></i></button>';
                                
                                var itemHtml = '';
                                itemHtml += '<div class="mh-item ' + (isExpired ? 'expired' : '') + '">';
                                itemHtml += '  <div style="flex:1;">';
                                itemHtml += '    <div style="font-weight:bold; color:#333;">' + item.Subject + statusHtml + '</div>';
                                itemHtml += '    <div style="font-size:12px; color:#666; margin-top:4px;"><span class="mh-type ' + typeCls + '">' + item.School + '</span> ' + item.Date + ' | ' + item.Time + '</div>';
                                itemHtml += '  </div>';
                                itemHtml += '  <div style="display:flex; align-items:center;">' + editBtn + shareBtn + btnHtml + '</div>';
                                itemHtml += '</div>';

                                if (isExpired) endedHtml += itemHtml;
                                else activeHtml += itemHtml;
                            });
                            $('#mhList').html(activeHtml + endedHtml);
                        } else {
                            $('#mhList').html('<div style="text-align:center; padding:20px; color:#999;">No meetings found.</div>');
                        }
                    }
                });
            }

            function GetPostList() {
                $.ajax({
                    type: "POST",
                    url: "../EMAIL/WebEmailStaff.aspx/GetGroups",
                    data: "{}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg && msg.d) {
                            $('#ddlPost').empty().append('<option value="0">Select Group</option>');
                            $('#ddlPost').append('<option value="all groups">-- All Groups --</option>');
                            $.each(msg.d, function (index, item) {
                                $('#ddlPost').append(new Option(item.GroupName, item.GroupName));
                            });
                        }
                    }
                });
            }

            function GetSectionList() {
                $.ajax({
                    type: "POST",
                    url: "CreateMeeting.aspx/GetBatchcodemaster",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        $('#ddlSection').empty().append('<option value="0">Select Section</option>');
                        $.each(r.d, function (i, item) {
                            $('#ddlSection').append(new Option(item.BatchCode, item.BatchCode));
                        });
                    }
                });
            }

            function GetStandardList(section, callback) {
                // Clear dependent dropdowns
                $('#ddlStandard').empty().append('<option value="0">Select Standard</option>');
                $('#ddlDivision').empty().append('<option value="0">Select Division</option>');
                
                if (section == "0") return;
                $.ajax({
                    type: "POST",
                    url: "CreateMeeting.aspx/GetStandard",
                    data: JSON.stringify({ BatchCode: section }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        $.each(r.d, function (i, item) {
                            $('#ddlStandard').append(new Option(item.ClassFor, item.ClassFor));
                        });
                        if (callback) callback();
                    }
                });
            }

            function GetDivisionList(section, standard, callback) {
                // Clear dependent dropdown
                $('#ddlDivision').empty().append('<option value="0">Select Division</option>');
                
                if (standard == "0") return;
                $.ajax({
                    type: "POST",
                    url: "CreateMeeting.aspx/GetDivision",
                    data: JSON.stringify({ batchcode: section, classname: standard }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        $.each(r.d, function (i, item) {
                            $('#ddlDivision').append(new Option(item.Division, item.Division));
                        });
                        if (callback) callback();
                    }
                });
            }

            function pad(n) { return n.toString().padStart(2, '0'); }
            function rndId() { return Math.floor(100000000 + Math.random() * 900000000).toString(); }
            function rndCode() {
                var c = 'abcdefghijklmnopqrstuvwxyz', p = function (l) { var s = ''; for (var i = 0; i < l; i++)s += c[Math.floor(Math.random() * 26)]; return s; };
                return p(3) + '-' + p(4) + '-' + p(3);
            }

            function submitMeeting(type) {
                var title = $('#cmTitle').val().trim();
                var date = $('#cmDate').val();
                var start = $('#cmStart').val();
                var end = $('#cmEnd').val();
                var gId = $('#ddlPost').val();
                var groupName = $('#ddlPost option:selected').text();
                var pass = $('#cmPass').val();
                var manualLink = $('#cmManualLink').val().trim();

                $('.err-txt').hide();
                $('input, select, textarea').removeClass('is-invalid');

                if (!title) { $('#cmTitle').addClass('is-invalid'); $('#errTitle').show(); $('#cmTitle').focus(); return; }
                if (!date) { $('#cmDate').addClass('is-invalid'); $('#errDate').show(); $('#cmDate').focus(); return; }
                if (!start) { $('#cmStart').addClass('is-invalid'); $('#errStart').show(); $('#cmStart').focus(); return; }
                if (!end) { $('#cmEnd').addClass('is-invalid'); $('#errEnd').show(); $('#cmEnd').focus(); return; }

                // Date & Time Logic Check
                var now = new Date();
                var today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
                var selDate = new Date(date);
                var selDateOnly = new Date(selDate.getFullYear(), selDate.getMonth(), selDate.getDate());

                if (selDateOnly < today) {
                    $('#cmDate').addClass('is-invalid');
                    $('#errDate').text('Past date not allowed!').show();
                    $('#cmDate').focus();
                    return;
                }

                if (selDateOnly.getTime() === today.getTime()) {
                    var curH = now.getHours();
                    var curM = now.getMinutes();
                    var stParts = start.split(':');
                    var selH = parseInt(stParts[0]);
                    var selM = parseInt(stParts[1]);

                    if (selH < curH || (selH === curH && selM <= curM)) {
                        $('#cmStart').addClass('is-invalid');
                        $('#errStart').text('Start time must be in future!').show();
                        $('#cmStart').focus();
                        return;
                    }
                }

                // End time > Start time check
                var stP = start.split(':');
                var enP = end.split(':');
                var stMins = parseInt(stP[0]) * 60 + parseInt(stP[1]);
                var enMins = parseInt(enP[0]) * 60 + parseInt(enP[1]);

                if (enMins <= stMins) {
                    $('#cmEnd').addClass('is-invalid');
                    $('#errEnd').text('End time must be after Start time!').show();
                    $('#cmEnd').focus();
                    return;
                }

                var audience = $('#ddlTargetAudience').val();
                var selectedAudienceId = "";
                var selectedAudienceName = "";

                if (audience === 'staff') {
                    selectedAudienceId = gId; // This is now groupName because we changed ddlPost values
                    selectedAudienceName = gId;
                    if (gId == "0") { $('#ddlPost').addClass('is-invalid'); $('#errPost').show(); $('#ddlPost').focus(); return; }
                } else {
                    var sec = $('#ddlSection').val();
                    var std = $('#ddlStandard').val();
                    var div = $('#ddlDivision').val();
                    if (sec == "0") { showToast("Please select Section", "error"); return; }
                    if (std == "0") { showToast("Please select Standard", "error"); return; }
                    if (div == "0") { showToast("Please select Division", "error"); return; }
                    
                    selectedAudienceId = "STU:" + sec + "|" + std + "|" + div;
                    selectedAudienceName = sec + " - " + std + " (" + div + ")";
                }

                var mid, link, typeLabel;
                if (type === 'zoom') {
                    mid = rndId();                   
                    link = manualLink || ('https://zoom.us/wc/join/' + mid + (pass ? '?pwd=' + pass : ''));
                    typeLabel = 'Zoom Meeting';
                } else {
                    mid = rndCode();
                    link = manualLink || ('https://meet.google.com/' + mid);
                    typeLabel = 'Google Meet';
                }
                if (manualLink) mid = "Manual";
                // Date format: yyyy-mm-dd to dd/mm/yyyy
                var dParts = date.split('-');
                var formattedDate = dParts[2] + '/' + dParts[1] + '/' + dParts[0];
                var formattedTime = start + ' - ' + end;

                _rl = link; _rt = title; _rd = formattedDate; _rtm = formattedTime; _rp = pass || 'None'; _rid = mid; _rtype = typeLabel;
                _raudience = audience; _raudienceId = selectedAudienceId;
                $('#btnZoom, #btnGoogle').attr('disabled', true).text('Processing...');
                $.ajax({
                    type: "POST",
                    url: "CreateMeeting.aspx/SaveMeeting",
                    data: JSON.stringify({
                        title: title, type: typeLabel, date: date, start: start, end: end,
                        groupId: selectedAudienceId, pass: pass, link: manualLink, mid: mid, id: currentEditId
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('#btnZoom').text('+ Create Zoom Meeting').attr('disabled', false);
                        $('#btnGoogle').text('+ Generate Google Meet').attr('disabled', false);
                        var res = JSON.parse(msg.d);
                        if (res.error) {
                            var errMsg = res.error;
                            if (errMsg.indexOf('Conflict:') > -1) {
                                showToast(errMsg.replace('Conflict:', '').trim(), 'warning');
                            } else {
                                showToast('API Error: ' + errMsg, 'error');
                            }
                            return;
                        }

                        // Use the real link and ID returned from the server (Zoom API)
                        var finalLink = res.link;
                        var finalMid = res.mid;

                        LoadMeetingHistory();
                        $('#resHead').text(typeLabel + ' Created!');
                        $('#resLink').val(finalLink);

                        // Set global vars for viewer
                        _rl = finalLink;
                        _rid = finalMid;
                        _rt = title;

                        $('#riTitle').text(title);
                        $('#riFaculty').text(selectedAudienceName);
                        $('#riDate').text(formattedDate);
                        $('#riTime').text(formattedTime);
                        $('#riType').text(typeLabel);
                        $('#riPass').text(pass || 'None');
                        $('#resOverlay').addClass('show');
                        clearForm();
                    }
                });
            }

            function closeRes() { $('#resOverlay').removeClass('show'); }
            function copyRes() { var el = document.getElementById('resLink'); el.select(); document.execCommand('copy'); showToast('Link copied successfully!', 'success'); }

            function openRecipientSelector(histLink, histTitle, histAudienceId, histDate, histTime, histType, histPass) {
                var audienceType = histAudienceId ? (histAudienceId.indexOf('STU:') === 0 ? 'student' : 'staff') : _raudience;
                var audienceId = histAudienceId || _raudienceId;

                // Update global vars if opening from history — including date, time, type, pass
                if (histLink) {
                    _rl = histLink;
                    _rt = histTitle;
                    _raudience = audienceType;
                    _raudienceId = audienceId;
                    if (histDate)  _rd   = histDate;   // e.g. "14/05/2026"
                    if (histTime)  _rtm  = histTime;   // e.g. "10:00 - 11:00"
                    if (histType)  _rtype = histType;  // e.g. "Google Meet"
                    if (histPass)  _rp   = histPass;   // password
                }
                
                $('#recList').html('<div style="text-align:center; padding:30px;"><i class="fa fa-spinner fa-spin fa-2x" style="color:#1a73e8;"></i><p style="margin-top:10px; color:#666;">Loading participants...</p></div>');
                $('#recipientOverlay').addClass('show');

                var ajaxUrl = "CreateMeeting.aspx/GetStaffByGroup";
                var ajaxData = JSON.stringify({ groupId: audienceId });

                if (audienceType === 'student') {
                    ajaxUrl = "CreateMeeting.aspx/GetStudentsByDivision";
                    var parts = audienceId.replace('STU:', '').split('|');
                    ajaxData = JSON.stringify({ 
                        batchcode: parts[0],
                        classname: parts[1],
                        division: parts[2]
                    });
                }

                $.ajax({
                    type: "POST",
                    url: ajaxUrl,
                    data: ajaxData,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        var staff = r.d;
                        var html = '';
                        if (staff && staff.length > 0) {
                            $.each(staff, function (i, s) {
                                html += '<div class="rec-item" data-name="' + s.AM.toLowerCase() + '" style="display:flex; align-items:center; padding:12px 15px; border-bottom:1px solid #f5f5f5;">';
                                html += '  <input type="checkbox" class="rec-chk" value="' + s.PM + '" checked onclick="updateRecCount()" style="width:18px; height:18px; margin-right:15px; cursor:pointer;" />';
                                html += '  <div style="flex:1;">';
                                html += '    <div style="font-weight:600; color:#333; font-size:14px;">' + s.AM + '</div>';
                                html += '    <div style="font-size:12px; color:#777;">' + s.PM + '</div>';
                                html += '  </div>';
                                html += '</div>';
                            });
                            $('#recList').html(html);
                        } else {
                            $('#recList').html('<div style="padding:40px; text-align:center; color:#999;"><i class="fa fa-user-slash" style="font-size:30px; margin-bottom:10px; opacity:0.3;"></i><p>No staff found in this group.</p></div>');
                        }
                        updateRecCount();
                    }
                });
            }

            function filterRecipients() {
                var q = $('#recSearch').val().toLowerCase();
                $('.rec-item').each(function() {
                    var name = $(this).attr('data-name');
                    if (name.indexOf(q) > -1) $(this).show();
                    else $(this).hide();
                });
            }

            function toggleAllRecipients(checked) {
                $('.rec-chk:visible').prop('checked', checked);
                updateRecCount();
            }

            function updateRecCount() {
                var count = $('.rec-chk:checked').length;
                $('#recCount').text(count + ' selected');
                $('#btnSendFinal').prop('disabled', count === 0).css('opacity', count === 0 ? 0.6 : 1);
            }

            function finalSendEmail() {
                var emails = [];
                $('.rec-chk:checked').each(function() {
                    emails.push($(this).val());
                });

                if (emails.length === 0) return;

                $('#btnSendFinal').html('<i class="fa fa-spinner fa-spin"></i> Sending...').prop('disabled', true);

                $.ajax({
                    type: "POST",
                    url: "CreateMeeting.aspx/SendMeetingEmail",
                    data: JSON.stringify({
                        title: _rt,
                        type: _rtype,
                        date: _rd,
                        time: _rtm,
                        link: _rl,
                        pass: _rp,
                        emails: emails.join(',')
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        $('#btnSendFinal').html('<i class="fa fa-paper-plane"></i> Send Email Now').prop('disabled', false);
                        if (r.d == "1") {
                            showToast('Email sent successfully to ' + emails.length + ' recipients!', 'success', true);
                            $('#recipientOverlay').removeClass('show');
                        } else {
                            showToast('Failed to send email. Please check your SMTP settings.', 'error', true);
                        }
                    },
                    error: function(err) {
                        $('#btnSendFinal').html('<i class="fa fa-paper-plane"></i> Send Email Now').prop('disabled', false);
                        showToast('Server error occurred while sending email.', 'error', true);
                    }
                });
            }

            function openMeetingViewer(url, title) {
                var targetUrl = url || _rl;
                var targetTitle = title || _rt;

                $('#meetViewTitle').text(targetTitle);
                $('.gm-custom-ui').remove();
                $('#meetTopBar').show();
                $('#meetIframe').show();
                $('#meetViewOverlay').css('background', 'rgba(0,0,0,0.8)'); // Default background

                if (targetUrl.toLowerCase().indexOf('meet.google.com') > -1) {
                    $('#meetTopBar').hide();
                    $('#meetIframe').hide();
                    $('#meetViewOverlay').css('background', 'rgba(0,0,0,0.7)'); // Dark dim background

                    var html = '<div class="gm-custom-ui" style="position:absolute; top:0; left:0; width:100%; height:100%; display:flex; align-items:center; justify-content:center; backdrop-filter:blur(6px); z-index:1000;">' +
                        '<div style="background:#fff; padding:40px; border-radius:28px; text-align:center; box-shadow:0 25px 70px rgba(0,0,0,0.4); width:90%; max-width:420px; animation: modalIn 0.3s ease-out;">' +
                        '<div style="width:80px; height:80px; background:#e8f0fe; border-radius:50%; display:flex; align-items:center; justify-content:center; margin:0 auto 20px;">' +
                        '<img src="https://upload.wikimedia.org/wikipedia/commons/a/a5/Google_Calendar_icon_%282020%29.svg" style="width:40px;" />' +
                        '</div>' +
                        '<h3 style="margin:0 0 10px; color:#1a1a2e; font-size:24px;">Google Meet</h3>' +
                        '<p style="color:#5f6368; font-size:15px; margin-bottom:30px; line-height:1.5;">Due to Google Meet security restrictions and browser policies, the meeting link must open in an external window/tab for secure authentication and proper functionality.</p>' +
                        '<div style="display:flex; flex-direction:column; gap:12px;">' +
                        '<a href="' + targetUrl + '" target="_blank" onclick="closeMeetingViewer()" class="res-act" style="background:#1a73e8; color:#fff; padding:16px; border-radius:14px; text-decoration:none; font-weight:bold; font-size:16px; display:flex; align-items:center; justify-content:center; gap:10px; transition:0.2s;">Join Meeting <i class="fa fa-external-link-alt"></i></a>' +
                        '<button type="button" onclick="closeMeetingViewer()" style="background:#f1f3f4; color:#3c4043; border:none; padding:16px; border-radius:14px; cursor:pointer; font-weight:bold; font-size:16px; transition:0.2s;">Close Meeting</button>' +
                        '</div></div></div>';
                    $('#meetViewOverlay').append(html);
                } else {
                    $('#meetIframe').attr('src', targetUrl);
                }

                $('#meetViewOverlay').addClass('show');
            }

            function closeMeetingViewer() {
                $('#meetViewOverlay').removeClass('show');
                $('#meetIframe').attr('src', '');
                $('.gm-custom-ui').remove();
            }

            function shareEmail() {
                var body = 'Meeting: ' + _rt + '\nLink: ' + _rl;
                window.location.href = 'mailto:?subject=Meeting Invitation&body=' + encodeURIComponent(body);
            }

            function printMeetingDetails() {
                var schoolName = $('#riTitle').closest('.res-box').length > 0 ? '' : '';
                // Get values from global vars (same as email)
                var title    = _rt   || $('#riTitle').text();
                var date     = _rd   || $('#riDate').text();
                var time     = _rtm  || $('#riTime').text();
                var platform = _rtype|| $('#riType').text();
                var link     = _rl   || $('#resLink').val();
                var pass     = _rp   || $('#riPass').text();
                var group    = $('#riFaculty').text();

                var html = '<!DOCTYPE html><html><head><meta charset="utf-8"><title>Meeting Invitation</title>' +
                    '<style>' +
                    'body{font-family:Arial,sans-serif;background:#f4f6fb;margin:0;padding:30px;}' +
                    '.card{background:#fff;max-width:620px;margin:0 auto;border-radius:14px;padding:40px 44px;box-shadow:0 4px 24px rgba(0,0,0,0.10);}' +
                    '.header{text-align:center;border-bottom:2px solid #1a73e8;padding-bottom:18px;margin-bottom:24px;}' +
                    '.header h2{color:#1a73e8;margin:0 0 4px;font-size:22px;}' +
                    '.header p{color:#555;margin:0;font-size:14px;}' +
                    '.section-title{font-weight:700;font-size:15px;color:#333;margin:20px 0 10px;border-left:4px solid #1a73e8;padding-left:10px;}' +
                    '.row{display:flex;gap:10px;margin-bottom:8px;}' +
                    '.cell{flex:1;background:#f8f9fa;border-radius:8px;padding:10px 14px;}' +
                    '.cell label{display:block;font-size:11px;font-weight:700;color:#888;text-transform:uppercase;margin-bottom:3px;}' +
                    '.cell span{font-size:14px;font-weight:700;color:#222;}' +
                    '.link-box{background:#e8f0fe;border-radius:8px;padding:12px 16px;margin:12px 0;word-break:break-all;}' +
                    '.link-box a{color:#1a73e8;font-weight:600;font-size:14px;text-decoration:underline;}' +
                    '.footer{margin-top:28px;padding-top:16px;border-top:1px solid #eee;color:#666;font-size:13px;line-height:1.6;}' +
                    '.footer strong{color:#333;}' +
                    '@media print{body{background:#fff;padding:0;}.card{box-shadow:none;border-radius:0;}}' +
                    '</style></head><body>' +
                    '<div class="card">' +
                    '  <div class="header">' +
                    '    <h2>&#128197; Meeting Invitation</h2>' +
                    '    <p>You are cordially invited to attend the online meeting</p>' +
                    '  </div>' +
                    '  <div class="section-title">Meeting Details</div>' +
                    '  <div class="row">' +
                    '    <div class="cell"><label>Meeting Title</label><span>' + title + '</span></div>' +
                    '    <div class="cell"><label>Group / Faculty</label><span>' + group + '</span></div>' +
                    '  </div>' +
                    '  <div class="row">' +
                    '    <div class="cell"><label>Date</label><span>' + date + '</span></div>' +
                    '    <div class="cell"><label>Time</label><span>' + time + '</span></div>' +
                    '  </div>' +
                    '  <div class="row">' +
                    '    <div class="cell"><label>Platform</label><span>' + platform + '</span></div>' +
                    '    <div class="cell"><label>Passcode</label><span>' + pass + '</span></div>' +
                    '  </div>' +
                    '  <div class="section-title">Join Meeting Link</div>' +
                    '  <div class="link-box"><a href="' + link + '">' + link + '</a></div>' +
                    '  <p style="font-size:13px;color:#666;margin-top:8px;">Kindly join the meeting a few minutes before the scheduled time. Please ensure a stable internet connection for a smooth discussion.</p>' +
                    '  <div class="footer">' +
                    '    For any assistance or queries, feel free to contact us.<br><br>' +
                    '    <strong>Regards,<br>Team | School Management | EdusoftERP</strong>' +
                    '  </div>' +
                    '</div>' +
                    '<script>window.onload=function(){window.print();}<\/script>' +
                    '</body></html>';

                var w = window.open('', '_blank', 'width=700,height=700');
                w.document.write(html);
                w.document.close();
            }
        </script>
    </asp:Content>