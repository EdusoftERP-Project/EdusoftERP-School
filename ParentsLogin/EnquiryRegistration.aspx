<%@ Page Title="Enquiry Registration" Language="C#" MasterPageFile="~/ParentsLogin/Student.master"
    AutoEventWireup="true" CodeFile="EnquiryRegistration.aspx.cs" Inherits="ParentsLogin_EnquiryRegistration" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>
        <script type="text/javascript">
            // Shim $.browser for legacy jquery.alerts.js compatibility
            jQuery.browser = jQuery.browser || {};
            (function () {
                jQuery.browser.msie = jQuery.browser.msie !== undefined ? jQuery.browser.msie : /(msie|trident)/i.test(navigator.userAgent);
                jQuery.browser.version = jQuery.browser.version || (/(?:msie |rv:)(\d+(\.\d+)?)/i.test(navigator.userAgent) ? RegExp.$1 : "0");
            })();
        </script>
        <script type="text/javascript" src="../Javascript/jquery.maskedinput.min.js"></script>
        <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
        <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap"
            rel="stylesheet">
        <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
        <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

        <style type="text/css">
            :root {
                --primary-color: #3b82f6;
                /* Modern Blue */
                --secondary-color: #2563eb;
                --accent-color: #60a5fa;
                --bg-light: #f8f9fa;
                --text-main: #1e293b;
                --text-muted: #64748b;
                --glass-bg: rgba(255, 255, 255, 0.95);
                --shadow-soft: 0 10px 30px rgba(0, 0, 0, 0.05);
                --card-radius: 16px;
            }

            .notices-page-container {
                padding: 30px;
                background: linear-gradient(135deg, #eff6ff 0%, #ffffff 100%);
                background-image: radial-gradient(circle at 2px 2px, rgba(59, 130, 246, 0.05) 1px, transparent 0);
                background-size: 30px 30px;
                min-height: calc(100vh - 100px);
                font-family: 'Inter', sans-serif;
            }

            .page-header {
                display: flex;
                align-items: center;
                justify-content: space-between;
                margin-bottom: 25px;
                padding-bottom: 15px;
                border-bottom: 2px solid #bfdbfe;
            }

            .header-title {
                display: flex;
                align-items: center;
                gap: 15px;
            }

            .header-title i {
                font-size: 28px;
                color: var(--secondary-color);
                background: rgba(59, 130, 246, 0.15);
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

            .content-wrapper {
                max-width: 900px;
                margin: 0 auto;
                width: 100%;
            }

            .modern-tabs {
                display: flex;
                gap: 10px;
                margin: 0 auto 25px auto;
                background: var(--glass-bg);
                padding: 6px;
                border-radius: 12px;
                box-shadow: var(--shadow-soft);
                width: fit-content;
                border: 1px solid rgba(255, 255, 255, 0.5);
            }

            .modern-tabs input[type="radio"] {
                display: none;
            }

            .tab-label {
                padding: 10px 24px;
                border-radius: 8px;
                font-size: 14px;
                font-weight: 600;
                color: var(--text-muted);
                cursor: pointer;
                transition: all 0.3s ease;
                display: flex;
                align-items: center;
                gap: 10px;
                margin: 0;
            }

            .modern-tabs input[type="radio"]:checked+.tab-label {
                background: var(--primary-color);
                color: white;
                box-shadow: 0 4px 12px rgba(59, 130, 246, 0.3);
            }

            .glass-form-card {
                background: var(--glass-bg);
                border: 1px solid rgba(255, 255, 255, 0.5);
                border-radius: var(--card-radius);
                padding: 30px;
                box-shadow: var(--shadow-soft);
                animation: fadeInUp 0.5s ease forwards;
            }

            .form-row {
                display: grid;
                grid-template-columns: 1fr 1fr;
                gap: 20px;
                margin-bottom: 20px;
            }

            .form-group {
                display: flex;
                flex-direction: column;
                gap: 8px;
            }

            .form-group label {
                font-size: 13px;
                font-weight: 600;
                color: var(--text-main);
                text-transform: uppercase;
                letter-spacing: 0.5px;
            }

            .form-group label span {
                color: #dc2626;
            }

            .modern-input,
            .modern-select,
            .modern-textarea {
                width: 100%;
                padding: 12px 15px;
                border: 1px solid #cbd5e1;
                border-radius: 10px;
                font-size: 15px;
                font-family: inherit;
                transition: all 0.3s ease;
                background: #ffffff;
                color: var(--text-main);
                box-shadow: inset 0 1px 3px rgba(0, 0, 0, 0.02);
                box-sizing: border-box;
            }

            .modern-input:focus,
            .modern-select:focus,
            .modern-textarea:focus {
                outline: none;
                border-color: var(--primary-color);
                box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.2);
            }

            .form-actions {
                margin-top: 30px;
                display: flex;
                justify-content: flex-end;
                gap: 15px;
                border-top: 1px dashed #e2e8f0;
                padding-top: 20px;
            }

            .modern-btn {
                background: var(--primary-color);
                color: white;
                border: none;
                padding: 14px 28px;
                border-radius: 10px;
                font-size: 15px;
                font-weight: 600;
                cursor: pointer;
                transition: all 0.3s ease;
                display: inline-flex;
                align-items: center;
                gap: 10px;
            }

            .modern-btn:hover {
                background: var(--secondary-color);
                transform: translateY(-2px);
                box-shadow: 0 10px 20px rgba(59, 130, 246, 0.25);
            }

            .notices-list {
                display: flex;
                flex-direction: column;
                gap: 20px;
            }

            .notice-card-horizontal {
                background: var(--glass-bg);
                border: 1px solid rgba(255, 255, 255, 0.3);
                border-radius: var(--card-radius);
                padding: 24px;
                box-shadow: var(--shadow-soft);
                position: relative;
                overflow: hidden;
                display: flex;
                flex-direction: row;
                align-items: stretch;
                gap: 25px;
                transition: transform 0.3s ease, box-shadow 0.3s ease;
            }

            .notice-card-horizontal::before {
                content: '';
                position: absolute;
                top: 0;
                left: 0;
                width: 6px;
                height: 100%;
                background: var(--primary-color);
                border-radius: 6px 0 0 6px;
            }

            .notice-card-horizontal:hover {
                transform: translateX(5px);
                box-shadow: 0 15px 35px rgba(59, 130, 246, 0.15), 0 5px 15px rgba(0, 0, 0, 0.05);
                border-color: rgba(59, 130, 246, 0.3);
                background: #ffffff;
            }

            .notice-date-box {
                display: flex;
                flex-direction: column;
                align-items: center;
                justify-content: center;
                background: linear-gradient(135deg, rgba(59, 130, 246, 0.1) 0%, rgba(37, 99, 235, 0.15) 100%);
                border-radius: 12px;
                min-width: 90px;
                color: var(--secondary-color);
                flex-shrink: 0;
                border: 1px solid rgba(59, 130, 246, 0.15);
            }

            .notice-date-box .month {
                font-size: 13px;
                font-weight: 700;
                text-transform: uppercase;
                letter-spacing: 1px;
                margin-bottom: 2px;
            }

            .notice-date-box .day {
                font-size: 32px;
                font-weight: 700;
                line-height: 1;
                color: var(--text-main);
            }

            .notice-date-box .year {
                font-size: 12px;
                font-weight: 600;
                color: var(--text-muted);
                margin-top: 2px;
            }

            .notice-details {
                flex-grow: 1;
                display: flex;
                flex-direction: column;
                gap: 12px;
                min-width: 0;
                padding-right: 15px;
            }

            .notice-header-row {
                display: flex;
                align-items: flex-start;
                justify-content: space-between;
                gap: 15px;
            }

            .notice-subject {
                font-size: 18px;
                font-weight: 700;
                color: var(--text-main);
                margin: 0;
                line-height: 1.3;
            }

            .status-badge {
                padding: 5px 14px;
                border-radius: 20px;
                font-size: 11px;
                font-weight: 700;
                text-transform: uppercase;
                white-space: nowrap;
                background: #f1f5f9;
                color: #475569;
                border: 1px solid #cbd5e1;
                display: flex;
                align-items: center;
                gap: 6px;
            }

            .notice-body strong {
                color: var(--text-main);
            }

            .no-data {
                text-align: center;
                padding: 60px 20px;
                background: white;
                border-radius: 20px;
                border: 2px dashed #e2e8f0;
                animation: fadeInUp 0.5s ease;
            }

            .no-data i {
                font-size: 60px;
                color: #cbd5e0;
                margin-bottom: 20px;
            }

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

            @media (max-width: 768px) {
                .notice-card-horizontal {
                    flex-direction: column;
                    padding: 20px;
                }

                .notice-date-box {
                    width: 100%;
                    flex-direction: row;
                    height: auto;
                    padding: 12px;
                    gap: 15px;
                }

                .notice-date-box .month,
                .notice-date-box .year {
                    margin: 0;
                }

                .notice-header-row {
                    flex-direction: column;
                }

                .form-row {
                    grid-template-columns: 1fr;
                }

                .card-actions {
                    border-left: none !important;
                    border-top: 1px dashed #e2e8f0;
                    padding-left: 0 !important;
                    padding-top: 15px;
                    margin-top: 15px;
                    width: 100%;
                    justify-content: flex-end;
                }
            }
        </style>

        <script type="text/javascript" language="javascript">
            $(document).ready(function () {
                $('#tableUpdation').hide();
                fndestination();

                $("#txtdate").val(fngetDate());
                $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
                $("#txtbirthdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

                $('#ddlclass').bind('change', function () {
                    if ($(this).val() != "0") {
                        fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    }
                });

                $('#txtdestination').change(function () {
                    getformnumber();
                });

                $('#txtbirthdate').change(function (e) {
                    e.preventDefault();
                    if ($('#txtbirthdate').val() != "") {
                        var myarray = $('#txtbirthdate').val().split('/');
                        if (myarray.length === 3) {
                            var y = myarray[2];
                            var now = new Date();
                            var nowYear = now.getFullYear();
                            var age = nowYear - parseInt(y);
                            if (!isNaN(age)) {
                                $("#txtage").val(age);
                            }
                        }
                    }
                });

                fngetStandardcode();
            });

            function getformnumber() {
                $.ajax({
                    type: "post",
                    url: "enquiryregistration.aspx/getformfee",
                    data: "{batch:'" + $('#txtdestination option:selected').text() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d && msg.d.length > 0) {
                            $('#txtformfee').val(msg.d[0].AccountId);
                        }
                    },
                    error: function () { }
                });
            }

            function fngetStandardcode() {
                // Placeholder: Preserving logical flow from legacy if backend still calls it.
            }

            function OnRadioClick(radio) {
                $('#HiddenCode').val("");
                if (radio.value == "2") {
                    $('#rbtexisting').prop('checked', true);
                    $('#rbtnew').prop('checked', false);
                    $('#tbladdition').hide();
                    $('#tableUpdation').fadeIn(300);
                    $('#btnsubmit').html('<i class="fa-solid fa-pen-to-square"></i> Update Registration').attr('onclick', 'fnupdate()');
                    fnGetExistingdetails("0");
                } else {
                    $('#rbtnew').prop('checked', true);
                    $('#rbtexisting').prop('checked', false);
                    $('#tableUpdation').hide();
                    $('#tbladdition').fadeIn(300);
                    $('#btnsubmit').html('<i class="fa-solid fa-save"></i> Submit Registration').attr('onclick', 'fninsert()');
                }
            }

            function fninsert() {
                if ($("#txtdate").val() == "") { jAlert('Enter Date', 'Information Message', function () { $("#txtdate").focus(); }); return; }
                if ($("#txtstudentname").val() == "") { jAlert('Enter Name', 'Information Message', function () { $("#txtstudentname").focus(); }); return; }
                if ($('#txtdestination option:selected').val() == "" || $('#txtdestination option:selected').val() == "0") { jAlert('Please select class.', 'Information Message', function () { $('#txtdestination').focus(); }); return; }
                if ($('#txtbirthdate').val() == "") { jAlert('Enter Date of Birth', 'Information Message', function () { $('#txtbirthdate').focus(); }); return; }
                if ($('#txtage').val() == "") { jAlert('Enter Age', 'Information Message', function () { $('#txtage').focus(); }); return; }
                if ($('#txtparent').val() == "") { jAlert('Enter Parent Name', 'Information Message', function () { $('#txtparent').focus(); }); return; }
                if ($('#txtstudentMobileNumber').val() == "") { jAlert('Enter Contact Number', 'Information Message', function () { $('#txtstudentMobileNumber').focus(); }); return; }

                var confirm = $('input[name=confirm]:checked').val() == "on" ? "1" : "0";
                var radNew = $('input[name=rbtnew]:checked').val();

                var ListDetails = [
                    $('#txtdate').val(),  //0
                    $('#txtstudentname').val(), //1
                    $('input[name=Chkcashcheque]:checked').val(), //2 
                    $('#txtdestination option:selected').text(), //3
                    $('#txtbirthdate').val(), //4
                    $('#txtschool').val(), //5
                    $('#txtage').val(), //6
                    $('#txtparent').val(),  //7
                    $('#txtstudentMobileNumber').val(),  //8
                    $('#txtaddress').val(), //9
                    $('#txtcomment').val(), //10
                    confirm, // 11
                    radNew, //12   
                    $('#txtenquiry').val() || "", //13
                    $('#txtformfee').val() || "", // 14
                    $('#txtreference').val() || "", // 15
                    $('#txtformnumber').val() || "" //16
                ];

                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    url: "EnquiryRegistration.aspx/InsertEnquiryData",
                    data: jsonText,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d && msg.d != "error" && msg.d != "null") {
                            if (msg.d.length > 0) {
                                var successStr = (radNew == "2") ? "Enquiry Details Updated" : "Enquiry Details Inserted";
                                jAlert(successStr, 'Success Message', function () {
                                    window.location.reload();
                                });
                            } else {
                                jAlert('Query failed to save.', 'Error Message', function () { window.location.reload(); });
                            }
                        } else {
                            jAlert('Error occurred. Please verify inputs.', 'Error Message');
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description: ' + msg.responseText, 'Error Message');
                    }
                });
            }

            function fnupdate() {
                if ($("#txtdate").val() == "") { jAlert('Enter Date', 'Information Message', function () { $("#txtdate").focus(); }); return; }
                if ($("#txtstudentname").val() == "") { jAlert('Enter Name', 'Information Message', function () { $("#txtstudentname").focus(); }); return; }
                if ($('#txtdestination option:selected').val() == "" || $('#txtdestination option:selected').val() == "0") { jAlert('Please select class.', 'Information Message', function () { $('#txtdestination').focus(); }); return; }
                if ($('#txtbirthdate').val() == "") { jAlert('Enter Date of Birth', 'Information Message', function () { $('#txtbirthdate').focus(); }); return; }
                if ($('#txtage').val() == "") { jAlert('Enter Age', 'Information Message', function () { $('#txtage').focus(); }); return; }
                if ($('#txtparent').val() == "") { jAlert('Enter Parent Name', 'Information Message', function () { $('#txtparent').focus(); }); return; }
                if ($('#txtstudentMobileNumber').val() == "") { jAlert('Enter Contact Number', 'Information Message', function () { $('#txtstudentMobileNumber').focus(); }); return; }

                var confirm = $('input[name=confirm]:checked').val() == "on" ? "1" : "0";
                var radNew = $('input[name=rbtnew]:checked').val();

                var ListDetails = [
                    $('#txtdate').val(),  //0
                    $('#txtstudentname').val(), //1
                    $('input[name=Chkcashcheque]:checked').val(), //2 
                    $('#txtdestination option:selected').text(), //3
                    $('#txtbirthdate').val(), //4
                    $('#txtschool').val(), //5
                    $('#txtage').val(), //6
                    $('#txtparent').val(),  //7
                    $('#txtstudentMobileNumber').val(),  //8
                    $('#txtaddress').val(), //9
                    $('#txtcomment').val(), //10
                    confirm, // 11
                    radNew, // 12   
                    $('#txtenquiry').val() // 13
                ];

                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    url: "EnquiryRegistration.aspx/InsertEnquiryData",
                    data: jsonText,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d && msg.d != "error" && msg.d != "null") {
                            if (msg.d.length > 0) {
                                jAlert('Enquiry Details Updated', 'Information Message', function () { window.location.reload(); });
                            } else {
                                jAlert('Enquiry Details Not Updated', 'Information Message', function () { window.location.reload(); });
                            }
                        } else {
                            jAlert('Error occurred. Please verify inputs.', 'Error Message');
                        }
                    },
                    error: function (msg) { jAlert('Error Description: ' + msg.responseText, 'Error Message'); }
                });
            }

            function fnGetExistingdetails(Enqid) {
                $.ajax({
                    type: "POST",
                    data: "{ID: '" + Enqid + "'}",
                    url: "EnquiryRegistration.aspx/DisplayFeesRegistration",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('#tableUpdation').empty();

                        if (msg.d && msg.d.length > 0) {
                            $.each(msg.d, function (index, item) {
                                renderEnquiryCard(item, index);
                            });
                            $('#tableUpdation').fadeIn(300);
                        } else {
                            $('#tableUpdation').append(`
                            <div class="no-data">
                                <i class="fa-solid fa-list-check"></i>
                                <h3>No Records Found</h3>
                                <p>There are no enquiries historically registered.</p>
                            </div>
                        `).show();
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error', 'Error Message');
                    }
                });
            }

            function renderEnquiryCard(item, index) {
                const dateStr = item.EnqDate || '';
                let dayStr = '--', monthStr = 'MMM', yearStr = 'YYYY';
                if (dateStr && dateStr.includes('/')) {
                    const parts = dateStr.split('/');
                    if (parts.length === 3) {
                        dayStr = parts[0];
                        const monthNum = parseInt(parts[1]) - 1;
                        const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                        monthStr = months[monthNum] || 'MMM';
                        yearStr = parts[2] || 'YYYY';
                        if (yearStr.length === 2) yearStr = '20' + yearStr;
                    }
                }

                const card = `
                <div class="notice-card-horizontal" style="animation-delay: ${index * 0.1}s;">
                    <div class="notice-date-box">
                        <span class="month">${monthStr}</span>
                        <span class="day">${dayStr}</span>
                        <span class="year">${yearStr}</span>
                    </div>

                    <div class="notice-details">
                        <div class="notice-header-row">
                            <h3 class="notice-subject">${(item.EnyStuName || '').toUpperCase()} <span style="font-size: 14px; font-weight: normal; color: #64748b;">(ID: ${item.Enqid})</span></h3>
                            <span class="status-badge"><i class="fa-solid fa-graduation-cap"></i> ${item.Stdand || 'N/A'}</span>
                        </div>
                        <div class="notice-body" style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-top: 10px; font-size: 13px;">
                            <div><strong style="color: var(--text-main);">Parent:</strong> ${item.ParentName || 'N/A'}</div>
                            <div><strong style="color: var(--text-main);">Contact:</strong> ${item.ContactNo || 'N/A'}</div>
                            <div><strong style="color: var(--text-main);">Gender:</strong> ${item.Access || 'N/A'}</div>
                            <div><strong style="color: var(--text-main);">School:</strong> ${item.StuSchool || 'N/A'}</div>
                            <div style="grid-column: span 2;"><strong style="color: var(--text-main);">Address:</strong> ${item.StuAddress || 'N/A'}</div>
                        </div>
                    </div>

                    <div class="card-actions" style="display: flex; align-items: center; padding-left: 20px; border-left: 1px dashed #e2e8f0;">
                        <button type="button" class="modern-btn" onclick="Update('${item.Enqid}')" style="padding: 10px 18px; font-size: 13px;">
                            <i class="fa-solid fa-pen-to-square"></i> Edit
                        </button>
                    </div>
                </div>
            `;
                $('#tableUpdation').append(card);
            }

            function Update(Enqid) {
                $.ajax({
                    type: "POST",
                    url: "EnquiryRegistration.aspx/GetExistingExpencesDetailsUpdate",
                    data: "{Enq_Id:'" + Enqid + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d && msg.d.length > 0) {
                            $('#tableUpdation').hide();
                            $('#tbladdition').fadeIn(300);
                            $('#rbtnew').prop('checked', false);
                            $('#rbtexisting').prop('checked', true);
                            $('#btnsubmit').html('<i class="fa-solid fa-pen-to-square"></i> Update Registration').attr('onclick', 'fnupdate()');
                            AssignvalueTextBoxes(msg.d[0]);
                        } else {
                            jAlert('Record not found', 'Information Message', function () { $('#txtstudentname').focus(); });
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function () { $('#txtstudentname').focus(); });
                    }
                });
            }

            function AssignvalueTextBoxes(item) {
                $('#txtenquiry').val(item.Enqid);
                $('#txtdate').val(item.EnqDate);
                $('#txtstudentname').val(item.EnyStuName);

                if (item.StuGender == "1") {
                    $('#rbtboy').prop('checked', true);
                } else {
                    $('#rbtgirl').prop('checked', true);
                }

                $('#txtdestination').empty();
                $('#txtdestination').append("<option value='" + item.Stdand + "'>" + item.Stdand + "</option>");

                $('#txtbirthdate').val(item.StuDob);
                $('#txtschool').val(item.StuSchool);
                $('#txtage').val(item.StuAge);
                $('#txtparent').val(item.ParentName);
                $('#txtstudentMobileNumber').val(item.ContactNo);
                $('#txtaddress').val(item.StuAddress);
                $('#txtcomment').val(item.StuComment);
                $('#txtreference').val(item.FormNumber);
            }

            function fndestination() {
                $.ajax({
                    type: "post",
                    url: "EnquiryRegistration.aspx/getdestionation",
                    data: "",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('#txtdestination').empty();
                        $('#txtdestination').append("<option value='0'>--Select--</option>");
                        if (msg.d) {
                            $.each(JSON.parse(msg.d), function (index, obj) {
                                $('#txtdestination').append("<option value='" + obj.ID + "'>" + obj.Class_Name + "</option>");
                            });
                        }
                    },
                    error: function () { }
                });
            }
        </script>

        <input type="hidden" id="HiddenCode" enableviewstate="true" />
        <input type="hidden" id="Hiddengender" enableviewstate="true" />

        <div class="notices-page-container">
            <div class="page-header">
                <div class="header-title">
                    <i class="fa-solid fa-graduation-cap"></i>
                    <div class="header-text">
                        <h1>Enquiry Registration</h1>
                        <p>Enter prospective student information and manage historical enquiries</p>
                    </div>
                </div>
            </div>

            <div class="content-wrapper">


                <div id="tbladdition" class="glass-form-card">
                    <!-- Hidden Operational Elements -->
                    <input id="txtenquiry" type="hidden" />
                    <input id="txtformfee" type="hidden" />
                    <input id="txtformnumber" type="hidden" />
                    <input type="checkbox" name="confirm" id="txtadmissionconfirm" style="display: none;" />

                    <div class="form-row">
                        <div class="form-group">
                            <label>Registration Date <span>*</span></label>
                            <input type="text" id="txtdate" class="modern-input" placeholder="DD/MM/YYYY" />
                        </div>
                        <div class="form-group">
                            <label>Student Name <span>*</span></label>
                            <input type="text" id="txtstudentname" class="modern-input" placeholder="Enter full name" />
                        </div>
                    </div>

                    <div class="form-row">
                        <div class="form-group">
                            <label>Gender <span>*</span></label>
                            <div
                                style="display: flex; gap: 20px; padding: 12px 15px; border: 1px solid #cbd5e1; border-radius: 10px; background: #ffffff;">
                                <label
                                    style="display: flex; align-items: center; gap: 8px; font-size: 14px; font-weight: 500; text-transform: none; cursor: pointer; margin: 0;">
                                    <input type="radio" value="1" id="rbtboy" name="Chkcashcheque" checked="checked">
                                    Boy
                                </label>
                                <label
                                    style="display: flex; align-items: center; gap: 8px; font-size: 14px; font-weight: 500; text-transform: none; cursor: pointer; margin: 0;">
                                    <input type="radio" value="2" id="rbtgirl" name="Chkcashcheque"> Girl
                                </label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label>Class/Standard <span>*</span></label>
                            <select id="txtdestination" class="modern-select">
                                <option value="0">--Select--</option>
                            </select>
                        </div>
                    </div>

                    <div class="form-row">
                        <div class="form-group">
                            <label>Date of Birth <span>*</span></label>
                            <input type="text" id="txtbirthdate" class="modern-input" placeholder="DD/MM/YYYY" />
                        </div>
                        <div class="form-group">
                            <label>Calculated Age</label>
                            <input type="text" id="txtage" class="modern-input" disabled="disabled"
                                style="background: #f1f5f9; cursor: not-allowed; color: #94a3b8;"
                                placeholder="Auto-computed" />
                        </div>
                    </div>

                    <div class="form-row">
                        <div class="form-group">
                            <label>Parent Name <span>*</span></label>
                            <input type="text" id="txtparent" class="modern-input" placeholder="Enter parent's name" />
                        </div>
                        <div class="form-group">
                            <label>Contact Number <span>*</span></label>
                            <input type="text" id="txtstudentMobileNumber" class="modern-input" maxlength="10"
                                placeholder="Mobile Number" />
                        </div>
                    </div>

                    <div class="form-row">
                        <div class="form-group">
                            <label>Current School Name</label>
                            <input type="text" id="txtschool" class="modern-input"
                                placeholder="Provide previous school details" />
                        </div>
                        <div class="form-group">
                            <label>Reference</label>
                            <input type="text" id="txtreference" class="modern-input"
                                placeholder="Reference or Form Number" />
                        </div>
                    </div>

                    <div class="form-row" style="grid-template-columns: 1fr;">
                        <div class="form-group">
                            <label>Address</label>
                            <textarea id="txtaddress" class="modern-textarea" rows="2"
                                placeholder="Residential home address"></textarea>
                        </div>
                    </div>

                    <div class="form-row" style="grid-template-columns: 1fr;">
                        <div class="form-group" style="margin-bottom: 0;">
                            <label>Comments</label>
                            <textarea id="txtcomment" class="modern-textarea" rows="2"
                                placeholder="Any additional notes or remarks..."></textarea>
                        </div>
                    </div>

                    <div class="form-actions">
                        <button type="button" id="btnsubmit" class="modern-btn" onclick="fninsert();">
                            <i class="fa-solid fa-save"></i> Submit Registration
                        </button>
                    </div>
                </div>

                <!-- Manage Enquiries List -->
                <div id="tableUpdation" class="notices-list" style="display: none;">
                    <!-- Dynamically populated horizontal cards -->
                </div>
            </div>
        </div>
    </asp:Content>