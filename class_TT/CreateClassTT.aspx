<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CreateClassTT.aspx.cs" Inherits="class_TT_CreateClassTT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Core Styles & Icons -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="Style/ClassTTCommon.css?v=12" rel="stylesheet" type="text/css" />

    <script>
       
        (function() {
            const originalAdd = window.addEventListener;
            window.addEventListener = function(type, listener, options) {
                if (type === 'unload') return; 
                return originalAdd.apply(this, arguments);
            };
        })();
    </script>

    <div class="tt-wrapper">
    
        <div id="ttListContainer"></div>
    </div>

    <!-- Legacy Dependency Bridges -->
    <script type="text/javascript">
        window.fngetbatchcode = function(val, selector) {
            $.ajax({
                type: "POST", url: "CreateClassTT.aspx/GetBatchCodes", data: '{}',
                contentType: "application/json; charset=utf-8", dataType: "json",
                async: false,
                success: function(res) {
                    const ddl = document.querySelector(selector || '#ddlbatch');
                    if (!ddl) return;
                    ddl.innerHTML = '<option value="">-- Select Batch --</option>';
                    (res.d.Data || []).forEach(function(c) {
                        const o = document.createElement('option'); o.value = c; o.innerText = c; ddl.appendChild(o);
                    });
                }
            });
        };
        window.fngetStd = function(batch, selector) {
            $.ajax({
                type: "POST", url: "CreateClassTT.aspx/GetClassNames", data: JSON.stringify({ batchCode: batch }),
                contentType: "application/json; charset=utf-8", dataType: "json",
                async: false,
                success: function(res) {
                    const ddl = document.querySelector(selector || '#ddlclass');
                    if (!ddl) return;
                    ddl.innerHTML = '<option value="">-- Select Class --</option>';
                    (res.d.Data || []).forEach(function(c) {
                        const o = document.createElement('option'); o.value = c; o.innerText = c; ddl.appendChild(o);
                    });
                }
            });
        };
        window.fngetDivison = function(batch, className, selector) {
            $.ajax({
                type: "POST", url: "CreateClassTT.aspx/GetDivisions", data: JSON.stringify({ batchCode: batch, className: className }),
                contentType: "application/json; charset=utf-8", dataType: "json",
                async: false,
                success: function(res) {
                    const ddl = document.querySelector(selector || '#ddldivision');
                    if (!ddl) return;
                    ddl.innerHTML = '<option value="0">-- Select Div --</option>';
                    (res.d.Data || []).forEach(function(d, idx) {
                        const o = document.createElement('option'); o.value = (idx+1).toString(); o.innerText = d; ddl.appendChild(o);
                    });
                }
            });
        };
    </script>

    <!-- Logical Architecture Scripts -->
    <script src="Javascript/ClassTTBaseV2.js?v=46" type="text/javascript"></script>
    <script src="Javascript/CreateClassTTService.js?v=46" type="text/javascript"></script>
    <script src="Javascript/SubjectMasterNewService.js?v=46" type="text/javascript"></script>
    
    <!-- External Integrated Modals -->
    <script src="Javascript/DivisionSubjectAssignmentModal.js?v=46" type="text/javascript"></script>
    <script src="Javascript/DivisionTeacherAssignmentModal.js?v=46" type="text/javascript"></script>
    <script src="Javascript/PeriodConfigModal.js?v=48" type="text/javascript"></script>
    <script src="Javascript/SubjectWeeklyLimitModal.js?v=46" type="text/javascript"></script>
    
    <!-- Components & Lifecycle -->
    <script src="Javascript/TimeTableList.js?v=46" type="text/javascript"></script>
    <script src="Javascript/TimeTableSelectionModal.js?v=46" type="text/javascript"></script>
    <script src="Javascript/TimeTableBuilder.js?v=46" type="text/javascript"></script>
    
    <!-- Root Application Controller -->
    <script src="Javascript/CreateClassTT.js?v=46" type="text/javascript"></script>
</asp:Content>

