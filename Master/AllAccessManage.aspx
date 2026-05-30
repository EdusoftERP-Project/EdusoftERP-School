<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AllAccessManage.aspx.cs" Inherits="Master_AllAccessManage" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

        <!-- jQuery CDN (IMPORTANT) -->
        <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

        <style>
            /* Google Fonts */
            @import url('https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600&display=swap');

            :root {
                --primary-gradient: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                --secondary-gradient: linear-gradient(135deg, #1fa2ff 0%, #12d8fa 100%);
                --success-gradient: linear-gradient(135deg, #42e695 0%, #3bb2b8 100%);
                --glass-bg: rgba(255, 255, 255, 0.85);
                --glass-border: rgba(255, 255, 255, 0.4);
                --text-dark: #2d3748;
                --text-muted: #718096;
                --shadow-soft: 0 10px 15px -3px rgba(0, 0, 0, 0.05), 0 4px 6px -2px rgba(0, 0, 0, 0.025);
                --shadow-card: 0 20px 25px -5px rgba(0, 0, 0, 0.05), 0 10px 10px -5px rgba(0, 0, 0, 0.02);
            }

            body {
                margin: 0;
                background: #f0f2f5 !important;
                /* Ensure override */
            }

            /* Reset & Scoped Styles for this page */
            .page-wrapper * {
                box-sizing: border-box;
            }

            .srno-input {
                height: 22px;
                font-size: 12px;
                border: 1px solid #ccc;
                border-radius: 4px;
            }

            .page-wrapper {
                font-family: 'Poppins', sans-serif;
                width: 100%;
                max-width: 100vw;
                min-height: 100vh;
                overflow-x: hidden;
                padding: 40px 20px;
                position: relative;
                z-index: 5;
                background: linear-gradient(120deg, #fdfbfb 0%, #ebedee 100%);
            }

            /* Main Card Container */
            .tree-container {
                background: var(--glass-bg);
                backdrop-filter: blur(10px);
                padding: 40px;
                border-radius: 24px;
                box-shadow: var(--shadow-card);
                width: 100%;
                max-width: 1084px;
                margin: 0 auto;
                border: 1px solid var(--glass-border);
                overflow-x: hidden;
                /* Hide scroll unless necessary */
            }

            /* Header Section inside Card */
            .section-header {
                text-align: center;
                margin-bottom: 30px;
            }

            .section-header h2 {
                font-weight: 600;
                color: var(--text-dark);
                margin: 0 0 10px 0;
                letter-spacing: -0.5px;
            }

            .section-header p {
                color: var(--text-muted);
                font-size: 0.95rem;
                margin: 0;
            }

            /* Search Bar */
            .search-wrapper {
                display: flex;
                justify-content: center;
                margin-bottom: 40px;
            }

            .search-card {
                display: flex;
                align-items: center;
                background: #fff;
                border-radius: 16px;
                padding: 12px 24px;
                width: 100%;
                max-width: 550px;
                box-shadow: 0 4px 6px rgba(50, 50, 93, 0.11), 0 1px 3px rgba(0, 0, 0, 0.08);
                /* Premium Shadow */
                border: 1px solid rgba(0, 0, 0, 0.02);
                transition: all 0.3s cubic-bezier(0.25, 0.8, 0.25, 1);
            }

            .search-card:hover,
            .search-card:focus-within {
                transform: translateY(-2px);
                box-shadow: 0 7px 14px rgba(50, 50, 93, 0.1), 0 3px 6px rgba(0, 0, 0, 0.08);
            }

            .search-icon {
                background: var(--primary-gradient);
                -webkit-background-clip: text;
                -webkit-text-fill-color: transparent;
                font-size: 1.2rem;
                margin-right: 15px;
            }

            .search-input {
                border: none;
                outline: none;
                width: 100%;
                font-size: 1rem;
                color: var(--text-dark);
                font-family: 'Poppins', sans-serif;
                font-weight: 500;
                background: transparent;
            }

            .search-input::placeholder {
                color: #a0aec0;
                font-weight: 400;
            }

            /* Tree Styling */
            .tree ul {
                padding-left: 100px;
                position: relative;
            }

            .tree ul.collapsed {
                display: none;
            }

            /* Connecting Lines */
            .tree li {
                list-style: none;
                position: relative;
                padding-top: 10px;
                padding-bottom: 10px;
            }

            .tree li::before {
                content: '';
                position: absolute;
                top: 28px;
                left: -14px;
                width: 14px;
                height: 1px;
                background: #cbd5e0;
            }

            .tree ul::before {
                content: '';
                position: absolute;
                top: 0;
                left: 10px;
                width: 1px;
                height: 100%;
                background: #cbd5e0;
            }


            .tree>ul>li::before,
            .tree>ul::before {
                display: none;
            }

            /* Node Item */
            .node {
                display: flex;
                align-items: center;
                gap: 15px;
                padding: 12px 18px;
                background: #fff;
                border-radius: 12px;
                border: 1px solid transparent;
                box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
                transition: all 0.2s cubic-bezier(0.4, 0, 0.2, 1);
                cursor: pointer;
                position: relative;
                overflow: hidden;
            }

            .node:hover {
                background: #fcfdff;
                border-color: #e2e8f0;
                transform: translateX(4px);
                box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
            }

            .node::after {
                /* Left accent bar on hover */
                content: '';
                position: absolute;
                left: 0;
                top: 0;
                bottom: 0;
                width: 4px;
                background: var(--primary-gradient);
                opacity: 0;
                transition: opacity 0.2s;
            }

            .node:hover::after {
                opacity: 1;
            }

            /* Icon & Arrow */
            .toggle-arrow {
                color: #a0aec0;
                font-size: 12px;
                transition: transform 0.3s;
                width: 20px;
                text-align: center;
                display: inline-block;
            }

            .toggle-arrow.open {
                transform: rotate(90deg);
                color: #764ba2;
            }

            .node-icon {
                font-size: 18px;
                background: var(--secondary-gradient);
                -webkit-background-clip: text;
                -webkit-text-fill-color: transparent;
                width: 24px;
                text-align: center;
            }

            /* Text */
            .menu-text {
                flex: 1;
                font-weight: 500;
                font-size: 1.5rem;
                color: var(--text-dark);
                letter-spacing: 0.2px;
            }

            /* Edit Button */
            .edit-icon {
                opacity: 0;
                background: #edf2f7;
                color: #718096;
                width: 28px;
                height: 28px;
                border-radius: 50%;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 12px;
                transition: all 0.2s;
            }

            .node:hover .edit-icon {
                opacity: 1;
            }

            .edit-icon:hover {
                background: #764ba2;
                color: white;
                transform: scale(1.1) rotate(15deg);
            }

            /* Add Child Button */
            .add-child-icon {
                opacity: 0;
                background: #ebf8ff;
                color: #3182ce;
                width: 28px;
                height: 28px;
                border-radius: 50%;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 12px;
                transition: all 0.2s;
                margin-left: 8px;
            }

            .node:hover .add-child-icon {
                opacity: 1;
            }

            .add-child-icon:hover {
                background: #3182ce;
                color: white;
                transform: scale(1.1);
            }

            /* Add Sibling Button */
            .add-icon {
                opacity: 0;
                background: #e6fffa;
                color: #38b2ac;
                width: 28px;
                height: 28px;
                border-radius: 50%;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 12px;
                transition: all 0.2s;
                margin-left: 8px;
            }

            .node:hover .add-icon {
                opacity: 1;
            }

            .add-icon:hover {
                background: #38b2ac;
                color: white;
                transform: scale(1.1);
            }

            /* iOS Toggle Switch */
            .switch {
                position: relative;
                display: inline-block;
                width: 46px;
                height: 26px;
                flex-shrink: 0;
            }

            .switch input {
                opacity: 0;
                width: 0;
                height: 0;
            }

            .slider {
                position: absolute;
                cursor: pointer;
                top: 0;
                left: 0;
                right: 0;
                bottom: 0;
                background-color: #cbd5e0;
                transition: .4s;
                border-radius: 34px;
            }

            .slider:before {
                position: absolute;
                content: "";
                height: 20px;
                width: 20px;
                left: 3px;
                bottom: 3px;
                background-color: white;
                transition: .4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
                /* Bouncy effect */
                border-radius: 50%;
                box-shadow: 0 2px 4px rgba(0, 0, 0, 0.2);
            }

            /* Delete Icon */
            .delete-icon {
                opacity: 0;
                background: #fff5f5;
                color: #e53e3e;
                width: 28px;
                height: 28px;
                border-radius: 50%;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 12px;
                transition: all 0.2s;
                margin-left: 8px;
            }

            .node:hover .delete-icon {
                opacity: 1;
            }

            .delete-icon:hover {
                background: #e53e3e;
                color: white;
                transform: scale(1.1) rotate(10deg);
            }

            input:checked+.slider {
                background: var(--success-gradient);
            }

            input:checked+.slider:before {
                transform: translateX(20px);
            }

            /* Top/Bottom Badge */
            .topbot-badge {
                font-size: 10px;
                padding: 2px 6px;
                border-radius: 4px;
                margin-left: 8px;
                cursor: pointer;
                color: white;
                font-weight: bold;
                text-transform: uppercase;
                transition: transform 0.2s;
            }

            .topbot-badge:hover {
                transform: scale(1.1);
            }

            .topbot-top {
                background-color: #2c4ce9;
            }

            /* Green for Top */
            .topbot-bottom {
                background-color: #0a9528;
            }

            /* Orange/Red for Bottom */

            /* Modal Styling */
            .modal-bg {
                display: none;
                position: fixed;
                z-index: 99999;
                left: 0;
                top: 0;
                width: 100%;
                height: 100%;
                background-color: rgba(0, 0, 0, 0.5);
                backdrop-filter: blur(5px);
                align-items: center;
                justify-content: center;
            }

            .modal-bg[style*="display: block"] {
                display: flex !important;
            }

            .modal-content {
                background: #fff;
                padding: 30px;
                border-radius: 20px;
                width: 100%;
                max-width: 400px;
                position: relative;
                box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.25);
                animation: slideUp 0.3s ease-out;
            }

            @keyframes slideUp {
                from {
                    transform: translateY(20px);
                    opacity: 0;
                }

                to {
                    transform: translateY(0);
                    opacity: 1;
                }
            }

            .modal-title {
                font-size: 1.5rem;
                font-weight: 700;
                margin-bottom: 25px;
                background: var(--primary-gradient);
                -webkit-background-clip: text;
                -webkit-text-fill-color: transparent;
                text-align: center;
            }

            .modal-close {
                position: absolute;
                right: 20px;
                top: 15px;
                font-size: 24px;
                cursor: pointer;
                color: #cbd5e0;
                transition: color 0.2s;
            }

            .modal-close:hover {
                color: #e53e3e;
            }

            .form-group label {
                font-weight: 600;
                font-size: 0.85rem;
                color: var(--text-muted);
                text-transform: uppercase;
                letter-spacing: 0.5px;
                margin-bottom: 8px;
            }

            .form-control {
                background: #f7fafc;
                border: 2px solid #edf2f7;
                padding: 12px;
                border-radius: 10px;
                transition: all 0.3s;
                text-transform: none !important;
            }

            .form-control:focus {
                background: #fff;
                border-color: #764ba2;
                box-shadow: 0 0 0 3px rgba(118, 75, 162, 0.1);
            }

            .save-btn {
                width: 100%;
                padding: 12px;
                background: var(--primary-gradient);
                color: white;
                font-weight: 600;
                border-radius: 12px;
                margin-top: 20px;
                box-shadow: 0 4px 6px rgba(118, 75, 162, 0.3);
            }

            .save-btn:hover {
                transform: translateY(-2px);
                box-shadow: 0 7px 10px rgba(118, 75, 162, 0.4);
            }

            /* Responsive */
            @media (max-width: 768px) {
                .page-wrapper {
                    padding: 15px;
                }

                .tree-container {
                    padding: 20px;
                    border-radius: 16px;
                }

                .node {
                    padding: 10px 15px;
                }
            }
        </style>

        <script type="text/javascript">

            $(document).ready(function () {
                GetMenuDetails();

                $('#menuSearch').on('input', function () {
                    debugger
                    const query = $(this).val().toLowerCase();
                    filterTree(menuTree, query);
                });
            });


            // Search input event


            // Recursive function to filter tree nodes
            function filterTree(nodes, query) {
                let anyMatch = false;

                nodes.forEach(item => {
                    const li = document.querySelector(`.node input[data-menu-id='${item.Menu_ID}']`)?.closest('li');
                    if (!li) return;

                    // Check if this node matches
                    let match = item.Menu_Name.toLowerCase().includes(query);

                    // Recursively filter children
                    if (item.Children && item.Children.length > 0) {
                        const childMatch = filterTree(item.Children, query);
                        match = match || childMatch; // show parent if any child matches
                    }

                    // Show or hide
                    li.style.display = match ? '' : 'none';

                    if (match) anyMatch = true;
                });

                return anyMatch; // return true if any node in this branch matched
            }

            /* ===== AJAX CALL ===== */
            let menuTree = [];
            function GetMenuDetails() {

                $.ajax({
                    type: "POST",
                    url: "AllAccessManage.aspx/GetMenuAccessDetails11",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg && msg.d && msg.d.menuTree) {

                            var container = document.getElementById("menuTree");
                            container.innerHTML = "";
                            menuTree = msg.d.menuTree;

                            // Sort Data by Srno
                            sortMenuBySrno(menuTree);

                            buildTree(menuTree, container);
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error("Error loading menu:", error);
                        alert("Menu load failed.");
                    }
                });
            }

            function sortMenuBySrno(nodes) {
                if (!nodes || !Array.isArray(nodes)) return;

                // Sort first
                nodes.sort((a, b) => (a.Srno || 0) - (b.Srno || 0));

                // Then Re-assign Sequence if needed (or just ensure they are clean 1..N)
                // The user requested "srno main value daal do sequence wise". 
                // This implies he wants the textboxes to be pre-filled with 1, 2, 3...
                // regardless of DB value if it's messy? 
                // Or just display sorting?
                // Let's ensure the MODEL has sequential numbers if they are missing/zero.
                // But changing model means we should save it? 
                // Maybe just display index+1 if 0?

                nodes.forEach((node, index) => {
                    // If Srno is 0, give it a sequence number based on current sorted order
                    if (!node.Srno || node.Srno === 0) {
                        node.Srno = index + 1;
                    }

                    if (node.Children && node.Children.length > 0) {
                        sortMenuBySrno(node.Children);
                    }
                });
            }
            let currentEditingItem = null;

            function buildTree(data, parentEl, level = 0) {
                debugger
                if (!data || !Array.isArray(data)) return;

                const ul = document.createElement("ul");

                data.forEach((item, index) => {
                    // Filter out soft-deleted items (status === 0)
                    if (item.status === 0) return;

                    debugger
                    const li = document.createElement("li");

                    const nodeDiv = document.createElement("div");
                    nodeDiv.className = "node";

                    // ✅ Sr No Textbox (Before Toggle Arrow)
                    const srInput = document.createElement("input");
                    srInput.type = "text";
                    srInput.className = "srno-input";

                    // User wants sequence wise value
                    // If model has value, use it. If 0/null, use valid sequence.
                    // We updated sortMenuBySrno to backfill, so item.Srno is reliable now.
                    srInput.value = item.Srno;

                    srInput.style.width = "40px";
                    srInput.style.marginRight = "5px";
                    srInput.style.textAlign = "center";

                    // Only allow numbers
                    srInput.addEventListener("input", function () {
                        this.value = this.value.replace(/[^0-9]/g, '');
                    });

                    // Update Model on Change
                    srInput.addEventListener("change", function () {
                        const newSrno = parseInt(this.value) || 0;
                        item.Srno = newSrno;
                        submitData(); // Save to database
                    });

                    nodeDiv.appendChild(srInput);

                    // Chevron Arrow for children
                    let arrow = null;
                    if (item.Children && item.Children.length > 0) {
                        arrow = document.createElement("i");
                        arrow.className = "fa fa-chevron-right toggle-arrow";
                        nodeDiv.appendChild(arrow);
                    } else {
                        const spacer = document.createElement("span");
                        spacer.style.width = "20px";
                        spacer.style.display = "inline-block";
                        nodeDiv.appendChild(spacer);
                    }

                    // Folder/File Icon
                    const icon = document.createElement("i");
                    if (item.Children && item.Children.length > 0) {
                        icon.className = "fa fa-folder node-icon";
                    } else {
                        icon.className = "fa fa-file-text-o node-icon";
                    }
                    nodeDiv.appendChild(icon);

                    // Checkbox
                    const label = document.createElement("label");
                    label.className = "switch";

                    const checkbox = document.createElement("input");
                    checkbox.type = "checkbox";
                    checkbox.dataset.menuId = item.Menu_ID;
                    if (item.Ischeck === true || item.Ischeck === "true") {
                        checkbox.checked = true;
                    }

                    const slider = document.createElement("span");
                    slider.className = "slider";

                    label.appendChild(checkbox);
                    label.appendChild(slider);

                    // Menu text
                    const text = document.createElement("span");
                    text.className = "menu-text";
                    text.textContent = item.Menu_Name;

                    if (item.Color && isValidColor(item.Color) && item.Color.toLowerCase() !== 'white') {
                        text.style.color = item.Color;
                    }

                    // Edit icon
                    const editIcon = document.createElement("div");
                    editIcon.className = "edit-icon";
                    editIcon.innerHTML = "<i class='fa fa-pencil'></i>";
                    editIcon.title = "Edit menu name";

                    editIcon.addEventListener("click", e => {
                        e.stopPropagation();
                        currentEditingItem = item;

                        const modal = document.getElementById("editModal");
                        document.getElementById("modalMenuName").value = item.Menu_Name;

                        if (item.Url == null || item.Url === '' || item.Url === '#') {
                            $('#urlGroup').hide();
                        } else {
                            $('#urlGroup').show();
                        }

                        document.getElementById("MenuUrl").value = item.Url;
                        document.getElementById("MenuColore").value = item.Color;

                        currentEditingItem.domTextNode = text;
                        $('#editModal').show();
                    });

                    nodeDiv.appendChild(label);
                    nodeDiv.appendChild(text);




                    /* topBotBadge.addEventListener("click", e => {
                        e.stopPropagation();
                        // 1 = Bottom, 0 = Top. Toggle logic.
                        const newVal = item.TopBot === 1 ? 0 : 1;
                        updateTopBotRecursive(item, newVal);

                        // Save and Refresh
                        submitData();
                        refreshTree();
                    }); */
                    /* nodeDiv.appendChild(topBotBadge); */

                    nodeDiv.appendChild(editIcon);

                    // Delete Icon
                    const deleteIcon = document.createElement("div");
                    deleteIcon.className = "delete-icon";
                    deleteIcon.innerHTML = "<i class='fa fa-trash'></i>";
                    deleteIcon.title = "Delete Menu";

                    deleteIcon.addEventListener("click", e => {
                        e.stopPropagation();
                        if (confirm("Are you sure you want to delete this menu and all its sub-menus?")) {
                            deleteMenu(item);
                        }
                    });
                    nodeDiv.appendChild(deleteIcon);

                    // Add Child Icon (ONLY if URL is empty/Folder AND hash no children yet)
                    // If it has children, add new ones via the Sibling icon of the last child
                    if ((!item.Url || item.Url === '#' || item.Url.trim() === '') && (!item.Children || item.Children.length === 0)) {
                        const addChildIcon = document.createElement("div");
                        addChildIcon.className = "add-child-icon";
                        addChildIcon.innerHTML = "<i class='fa fa-level-down'></i>";
                        addChildIcon.title = "Add Sub Menu";

                        addChildIcon.addEventListener("click", e => {
                            e.stopPropagation();
                            openAddModal(item, 'child');
                        });
                        nodeDiv.appendChild(addChildIcon);
                    }

                    // Add Sibling Icon for the last record
                    if (index === data.length - 1) {
                        const addIcon = document.createElement("div");
                        addIcon.className = "add-icon";
                        addIcon.innerHTML = "<i class='fa fa-plus'></i>";
                        addIcon.title = "Add New Sibling";

                        addIcon.addEventListener("click", e => {
                            e.stopPropagation();
                            openAddModal(item, 'sibling');
                        });
                        nodeDiv.appendChild(addIcon);
                    }

                    // Top/Bottom Toggle Badge (Only for root parents)
                    if (level === 0 && item.Children && item.Children.length > 0) {
                        const topBotBadge = document.createElement("span");
                        topBotBadge.className = "topbot-badge " + (item.TopBot === 1 ? "topbot-bottom" : "topbot-top");
                        topBotBadge.textContent = item.TopBot === 1 ? "Bottom" : "Top";
                        topBotBadge.title = "Click to toggle Top/Bottom for all children";
                        topBotBadge.addEventListener("click", e => {
                            e.stopPropagation();
                            // 1 = Bottom, 0 = Top. Toggle logic.
                            const newVal = item.TopBot === 1 ? 0 : 1;
                            updateTopBotRecursive(item, newVal);

                            // Save and Refresh
                            submitData();
                            refreshTree();
                        });
                        nodeDiv.appendChild(topBotBadge);
                    }

                    li.appendChild(nodeDiv);

                    // CHILDREN
                    if (item.Children && item.Children.length > 0) {
                        const childContainer = document.createElement("div");
                        buildTree(item.Children, childContainer, level + 1);

                        const childUl = childContainer.querySelector("ul");
                        childUl.classList.add("collapsed");

                        li.appendChild(childUl);

                        nodeDiv.addEventListener("click", e => {
                            if (
                                e.target.tagName === "INPUT" ||
                                e.target.classList.contains("edit-icon") ||
                                e.target.closest(".edit-icon") ||
                                e.target.closest(".switch") ||
                                e.target.closest(".add-icon") || // Ignore clicks on add sibling icon
                                e.target.closest(".add-child-icon") // Ignore clicks on add child icon
                            ) return;

                            childUl.classList.toggle("collapsed");

                            if (arrow) arrow.classList.toggle("open");

                            if (icon.classList.contains("fa-folder")) {
                                icon.classList.remove("fa-folder");
                                icon.classList.add("fa-folder-open");
                            } else if (icon.classList.contains("fa-folder-open")) {
                                icon.classList.remove("fa-folder-open");
                                icon.classList.add("fa-folder");
                            }
                        });
                    }

                    // Checkbox behavior
                    checkbox.addEventListener("change", () => {
                        if (li.querySelector("ul")) {
                            li.querySelectorAll("ul input").forEach(cb => cb.checked = checkbox.checked);
                        }
                        updateParentCheckbox(li);
                    });

                    ul.appendChild(li);
                });

                parentEl.appendChild(ul);
            }


            function isValidColor(strColor) {
                const s = new Option().style;
                s.color = strColor;
                return s.color !== '';
            }

            // Update parent checkbox recursively
            function updateParentCheckbox(li) {
                debugger;
                const parentLi = li.parentElement.closest("li");
                if (!parentLi) return;

             const children = parentLi.querySelectorAll(":scope > ul > li > .node input[type='checkbox']");//add avnish

                const parentCheckbox = parentLi.querySelector(":scope > .node input[type='checkbox']");//add avnish

                // Parent checked if **any child checked**
                parentCheckbox.checked = Array.from(children).some(cb => cb.checked);

                // Recursive update
                updateParentCheckbox(parentLi);
            }

            // Modal cancel






            // Rebuild tree to reflect updated names
            function refreshTree() {
                debugger;
                const container = document.getElementById("menuTree");
                container.innerHTML = "";
                buildTree(menuTree, container);

            }




            setTimeout(function () {
                document.querySelectorAll(".switch input").forEach(cb => {
                    if (cb.checked) {
                        updateParent(cb.closest("li"));
                    }
                });
            }, 200);

            /* ===== CHECKBOX LOGIC ===== */
            // Checkbox Change Event
            document.addEventListener("change", function (e) {

                if (!e.target.matches(".switch input")) return;

                var checkbox = e.target;
                var li = checkbox.closest("li");
                var checked = checkbox.checked;
                var menuId = checkbox.dataset.menuId;

                updateModelById(menuTree, menuId, checked);

                if (li) {
                    li.querySelectorAll("ul input").forEach(cb => {
                        cb.checked = checked;

                        updateModelById(menuTree, cb.dataset.menuId, checked);
                    });
                }

                updateParent(li);
                submitData();
            });


            function updateParent(li) {

                var parentLi = li.parentElement.closest("li");
                if (!parentLi) return;

                var children = parentLi.querySelectorAll(":scope > ul > li");
                var anyChecked = false;

                children.forEach(child => {
                    var cb = child.querySelector(":scope > .node input");
                    if (cb && cb.checked) {
                        anyChecked = true;
                    }
                });

                var parentCheckbox = parentLi.querySelector(":scope > .node input");

                if (parentCheckbox) {
                    parentCheckbox.checked = anyChecked;
                }
                updateParent(parentLi);

            }

            function updateModelById(data, id, value) {

                data.forEach(item => {

                    if (item.Menu_ID == id) {
                        item.Ischeck = value;
                    }

                    if (item.Children && item.Children.length > 0) {
                        updateModelById(item.Children, id, value);
                    }
                });



            }



            function openEditModal(item) {
                currentEditingItem = item;

                const modal = document.getElementById("editModal");
                document.getElementById("modalMenuName").value = item.Menu_Name;
                document.getElementById("MenuUrl").value = item.Url;
                document.getElementById("MenuColore").value = item.Color;

                // Store reference to DOM element for live update
                currentEditingItem.domTextNode = document.querySelector(
                    `.node input[data-menu-id='${item.Menu_ID}']`
                ).closest(".node").querySelector(".menu-text");

                modal.style.display = "flex"; // show modal
            }

            // Save button handler
            function saveMenuEdit() {
                if (!currentEditingItem) return;

                const nameInput = document.getElementById("modalMenuName");
                const urlInput = document.getElementById("MenuUrl");
                const colorInput = document.getElementById("MenuColore");

                currentEditingItem.Menu_Name = nameInput.value.trim();
                currentEditingItem.Url = urlInput.value.trim();
                currentEditingItem.Color = colorInput.value.trim();

                // Update DOM text
                if (currentEditingItem.domTextNode) {
                    currentEditingItem.domTextNode.textContent = currentEditingItem.Menu_Name;

                    // Apply color with validation
                    if (currentEditingItem.Color && isValidColor(currentEditingItem.Color) && currentEditingItem.Color.toLowerCase() !== 'white') {
                        currentEditingItem.domTextNode.style.color = currentEditingItem.Color;
                    } else {
                        currentEditingItem.domTextNode.style.color = "#000000";
                    }
                }
                submitData();
                document.getElementById("editModal").style.display = "none";
                currentEditingItem = null;
            }

            let currentAddingParent = null; // Used as reference node
            let currentAddMode = 'sibling'; // 'sibling' or 'child'

            function openAddModal(referenceItem, mode) {
                currentAddingParent = referenceItem;
                currentAddMode = mode;

                const modal = document.getElementById("addModal");
                const title = document.querySelector("#addModal .modal-title");

                if (mode === 'child') {
                    title.textContent = "Add Sub Menu to: " + referenceItem.Menu_Name;
                } else {
                    title.textContent = "Add Sibling Menu after: " + referenceItem.Menu_Name;
                }

                document.getElementById("addMenuName").value = "";
                document.getElementById("addMenuUrl").value = "";
                document.getElementById("addMenuColor").value = "";

                modal.style.display = "flex";
            }

            function closeAddModal() {
                document.getElementById("addModal").style.display = "none";
                currentAddingParent = null;
                currentAddMode = 'sibling';
            }

            // Save New Menu handler - Client Side Update
            function saveNewMenu() {
                if (!currentAddingParent) return;

                const name = document.getElementById("addMenuName").value.trim();
                const url = document.getElementById("addMenuUrl").value.trim();
                const color = document.getElementById("addMenuColor").value.trim();

                if (!name) {
                    alert("Menu Name is required");
                    return;
                }

                // Determine Parent ID based on mode
                let finalParentId = 0;
                if (currentAddMode === 'child') {
                    finalParentId = currentAddingParent.Menu_ID;
                } else {
                    finalParentId = currentAddingParent.Parent_Menu_Id;
                }

                // Create New Menu Object
                const newMenu = {
                    Menu_ID: 0,
                    Menu_Name: name,
                    Url: url,
                    Color: color,
                    Parent_Menu_Id: finalParentId,
                    Srno: 0,
                    TopBot: currentAddingParent.TopBot,
                    Ischeck: true,
                    status: 1,
                    Menu_Status: 1,
                    Children: []
                };

                // Call Backend to Insert Directly
                $.ajax({
                    type: "POST",
                    url: "AllAccessManage.aspx/AddSingleMenu",
                    data: JSON.stringify({ menu: newMenu }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        debugger;
                        if (response.d && response.d.error == 0) {
                            alert("Menu added successfully!");
                            closeAddModal();
                            GetMenuDetails(); // Fetch fresh data from DB
                        } else {
                            alert("Error adding menu: " + (response.d ? response.d.error : "Unknown"));
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error("Error adding menu:", error);
                        alert("Failed to add menu.");
                    }
                });
            }

            function deleteMenu(menuItem) {
                setDeleteStatusRecursive(menuItem);
                submitData();

                var container = document.getElementById("menuTree");
                container.innerHTML = "";
                buildTree(menuTree, container);

                alert("Menu(s) marked as deleted.");
            }

            function setDeleteStatusRecursive(item) {
                if (!item) return;
                item.status = 0; // Soft Delete

                if (item.Children && item.Children.length > 0) {
                    item.Children.forEach(child => setDeleteStatusRecursive(child));
                }
            }

            // Top/Bottom recursive update
            function updateTopBotRecursive(item, value) {
                if (!item) return;
                item.TopBot = value;
                if (item.Children && item.Children.length > 0) {
                    item.Children.forEach(child => updateTopBotRecursive(child, value));
                }
            }

            // Helper to find parent node in tree
            function findNodeRecursive(nodes, id) {
                if (!nodes || !Array.isArray(nodes)) return null;

                for (let i = 0; i < nodes.length; i++) {
                    if (nodes[i].Menu_ID === id) {
                        return nodes[i];
                    }
                    if (nodes[i].Children && nodes[i].Children.length > 0) {
                        const found = findNodeRecursive(nodes[i].Children, id);
                        if (found) return found;
                    }
                }
                return null;
            }

            // Cancel Add Menu
            function cancelAddMenu() {
                document.getElementById("addModal").style.display = "none";
                currentAddingParent = null;
            }

            // Color validation helper
            function isValidColor(strColor) {
                const s = new Option().style;
                s.color = strColor;
                return s.color !== '';
            }


            // Cancel function called from onclick
            function cancelMenuEdit() {
                $('#editModal').hide();
                var container = document.getElementById("menuTree");
                container.innerHTML = "";
                buildTree(menuTree, container);
            }


            function submitData() {
                debugger;
                var jsonText = JSON.stringify({ menuTree: menuTree });
                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "AllAccessManage.aspx/SaveMenue",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        debugger;
                        console.log(response.d.error);
                    },
                    error: function (msg) {
                        return;
                    }
                });

            }


        </script>
        <div style="
    padding:15px 20px;
    background:#f8f9fa;
    border-left:5px solid #ff4b2b;
    display:inline-block;
    border-radius:6px;
">
            <h3 style="
        margin:0;
        font-size:24px;
        font-family:'Poppins', Arial, sans-serif;
        color:#333;
        letter-spacing:1px;
    ">
                All Access Manage
            </h3>
        </div>




        <div class="search-wrapper">
            <div class="search-card">
                <span class="search-icon">🔍</span>
                <input type="text" id="menuSearch" class="search-input" placeholder="Search menu..." />
            </div>
        </div>






        <div class="tree-container">
            <div class="tree" id="menuTree"></div>
        </div>
        </div>


        <!-- Modal -->
        <!-- Modal -->
        <!-- Add Menu Modal -->
        <div class="modal-bg" id="addModal">
            <div class="modal-content">
                <span class="modal-close" onclick="closeAddModal()">×</span>
                <h4 class="modal-title">Add New Menu</h4>

                <div class="form-group">
                    <label>Menu Name</label>
                    <input type="text" id="addMenuName" class="form-control" placeholder="Enter menu name" />
                </div>

                <div class="form-group">
                    <label>Menu URL</label>
                    <input type="text" id="addMenuUrl" class="form-control" placeholder="/path/to/page" />
                </div>

                <div class="form-group">
                    <label>Menu Color</label>
                    <input type="text" id="addMenuColor" class="form-control" placeholder="#RRGGBB or Checksum" />
                </div>

                <div class="modal-buttons">
                    <input type="button" class="save-btn" value="Save Menu" onclick="saveNewMenu()" />
                </div>
            </div>
        </div>

        <div class="modal-bg" id="editModal">
            <div class="modal-content">
                <span class="modal-close" onclick="cancelMenuEdit()">×</span>
                <h4 class="modal-title">Edit Menu Details</h4>

                <div class="form-group">
                    <label>Menu Name</label>
                    <input type="text" id="modalMenuName" class="form-control" placeholder="Enter menu name" />
                </div>

                <div class="form-group">
                    <label>Menu Color</label>
                    <input type="text" id="MenuColore" class="form-control" placeholder="#RRGGBB or Checksum" />
                </div>

                <div class="form-group" id="urlGroup">
                    <label id="Menu_Url">Menu URL</label>
                    <input type="text" id="MenuUrl" class="form-control" placeholder="/path/to/page" />
                </div>

                <div class="modal-buttons">
                    <input type="button" class="save-btn" value="Save Changes" onclick="saveMenuEdit()" />
                </div>
            </div>
        </div>



    </asp:Content>