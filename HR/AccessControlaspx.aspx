<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AccessControlaspx.aspx.cs" Inherits="Templates_AccessControlaspx" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <style>
/* Main Table */
#dataTable {
    width: 100%;
    border-collapse: separate;
    border-spacing: 0 8px;
    font-family: 'Segoe UI', sans-serif;
}

/* All rows */
#dataTable tr {
    transition: all 0.25s ease;
}

/* Parent Row */
#dataTable > tr.even td {
       background: linear-gradient(135deg, #7f93eb, #d9d2df);
    color: #fff;
    font-weight: 600;
    border-radius: 10px;
    padding: 10px;
}

/* Child Rows */
#dataTable table tr td {
    background: #f8f9ff;
    border-radius: 8px;
    padding: 8px 10px;
    color: #2c3e50;
}

/* Checkbox Styling */
#dataTable input[type="checkbox"] {
    width: 18px;
    height: 18px;
    accent-color: #5a67d8;
    cursor: pointer;
    transition: 0.2s;
}

#dataTable input[type="checkbox"]:hover {
    transform: scale(1.2);
}

/* Indentation Line */
#dataTable table {
    margin-left: 25px;
    border-left: 3px solid #dcdcdc;
    padding-left: 15px;
}


    </style>
        <script type="text/javascript" language="javascript">
            $(document).ready(function () {
                BindGroupName();
                GetMenuDetails();
            })
            //Bind Group Name
            function BindGroupName() {
                $.ajax(
                    {
                        type: "POST",
                        url: "AccessControlaspx.aspx/GetGroups",
                        data: "{}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $('#ddlGroupName').get(0).options.length = 0;
                            $('#ddlGroupName').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlGroupName').get(0).options[$('#ddlGroupName').get(0).options.length] = new Option(item.GroupName, item.GroupId);
                            });
                            $('#ddlGroupName').bind("change", function () {
                                $('#tduserName')[0].innerText = "Access for [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group"
                                $('#tduserName')[0].textContent = "Access for [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group"
                                BindUserName($(this).val());
                            })
                        },
                        error: function () {
                            alert("Failed to load group name.");
                        }
                    });
            }
            //Bind User Name
            function BindUserName(GroupID) {
                $.ajax(
                    {
                        type: "POST",
                        url: "AccessControlaspx.aspx/GetuserName",
                        data: "{strGroupId:'" + GroupID + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $('#ddlUserName').get(0).options.length = 0;
                            $('#ddlUserName').get(0).options[0] = new Option("ALL", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlUserName').get(0).options[$('#ddlUserName').get(0).options.length] = new Option(item.UserName + '-' + item._Stdand, item.UserId);
                            });
                            $('#ddlUserName').bind("change", function () {
                                if ($(this).val() == "0") {
                                    $('#tduserName')[0].innerText = "Access for [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group.";
                                }
                                else {
                                    fnDisabledAdministratortool();
                                    fnCheckAssignmenu($(this).val());

                                    $('#tduserName')[0].innerText = "Access for " + $('#ddlUserName option:selected')[0].innerHTML + " of [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group.";
                                    $('#tduserName')[0].textContent = "Access for " + $('#ddlUserName option:selected')[0].innerHTML + " of [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group.";
                                }
                            })
                        },
                        error: function () {
                            alert("Failed to load group name.");
                        }
                    });
            }




            let menuTree = [];
            function GetMenuDetails() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "AccessControlaspx.aspx/GetMenuAccessDetails11",
                    data: "{GroupID:" + $('#ddlGroupName option:selected').val() + ",UserID:" + $('#ddlUserName option:selected').val() +"}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg && msg.d && msg.d.menuTree) {

                            var container = $("#dataTable");
                            container.empty();
                            menuTree = msg.d.menuTree;

                            BuildMenu(menuTree, container);
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error("Error loading menu:", error);
                        alert("Menu load failed.");
                    }
                });
            }

            function BuildMenu(data, parentEl, level = 0) {

                if (!data || !Array.isArray(data)) return;

                let html = "";

                if (level !== 0) {
                    html += "<table cellspacing='0' cellpadding='2'  width='100%'>";
                }

                html += data
                    .map(item => {
                        let row = `  <tr ${level == 0 ? "class='even'" : "''"}> <td style='width:5%;' align='right'>  <input   ${item.Ischeck ? "checked" : ""} id='Checkbox${item.Menu_ID}' type='checkbox' onclick='CheckBoxFunction(this)' /> </td>
                    <td style='width:95%;' align='left'>  ${item.Menu_Name} </td> </tr> `;

                        if (item.Children && item.Children.length > 0) {
                            const childContainer = $("<div></div>");
                            BuildMenu(item.Children, childContainer, level + 1);
                            row += ` <tr> <td></td><td>${childContainer.html()}</td> </tr>`;
                        } return row;

                    }).join("");

                if (level !== 0) {
                    html += "</table>";
                }

                parentEl.append(html);
            }

            function CheckBoxFunction(chk) {
                var isChecked = $(chk).is(':checked');
                var $row = $(chk).closest('tr');
                var $nextRow = $row.next('tr');

                if ($nextRow.length > 0 && $nextRow.find('td:first').is(':empty')) {
                    $nextRow.find('input[type="checkbox"]').prop('checked', isChecked);
                }

                updateParentCheckboxes($row);

                // Update the menuTree model
                var menuId = chk.id.replace('Checkbox', '');
                updateTreeModel(menuId, isChecked);
            }

            function updateTreeModel(menuId, checked) {
                function updateRecursive(items) {
                    let found = false;
                    for (let item of items) {
                        if (item.Menu_ID == menuId) {
                            item.Ischeck = checked;
                            if (item.Children) markAll(item.Children, checked);
                            found = true;
                        } else if (item.Children && item.Children.length > 0) {
                            if (updateRecursive(item.Children)) {
                                // If a child was updated, recalculate this parent's status
                                item.Ischeck = item.Children.some(c => c.Ischeck);
                                found = true;
                            }
                        }
                    }
                    return found;
                }

                function markAll(items, status) {
                    items.forEach(item => {
                        item.Ischeck = status;
                        if (item.Children) markAll(item.Children, status);
                    });
                }

                updateRecursive(menuTree);
            }

            function updateParentCheckboxes($row) {
                var $currentTable = $row.closest('table');
             
                if ($currentTable.attr('id') === 'dataTable') return;

                var $containerTr = $currentTable.closest('tr');
                var $parentTr = $containerTr.prev('tr'); 
                var $parentCheckbox = $parentTr.find('td:first input[type="checkbox"]');

                if ($parentCheckbox.length > 0) {
                    var checkedCount = $currentTable.find('input[type="checkbox"]:checked').length;

                 
                    if (checkedCount > 0) {
                        $parentCheckbox.prop('checked', true);
                    } else {
                        $parentCheckbox.prop('checked', false);
                    }

                 
                    updateParentCheckboxes($parentTr);
                }
            }


            function fnInsert() {
                debugger;
                var jsonText = JSON.stringify({ menuTree: menuTree, GroupID: $('#ddlGroupName option:selected').val(), UserID: $('#ddlUserName option:selected').val() });
                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "AccessControlaspx.aspx/InsertDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        debugger;
                       
                        jAlert(response.d.Message, 'Information Message', function (r) {
                            });
                       
                    },
                    error: function (msg) {
                        return;
                    }
                });

            }

            function BindUserName(GroupID) {
                $.ajax(
                    {
                        type: "POST",
                        url: "AccessControlaspx.aspx/GetuserName",
                        data: "{strGroupId:'" + GroupID + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $('#ddlUserName').get(0).options.length = 0;
                            $('#ddlUserName').get(0).options[0] = new Option("ALL", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlUserName').get(0).options[$('#ddlUserName').get(0).options.length] = new Option(item.UserName + '-' + item._Stdand, item.UserId);
                            });
                            $('#ddlUserName').bind("change", function () {
                                debugger;
                                if ($(this).val() == "0") {
                                    $('#tduserName')[0].innerText = "Access for [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group.";
                                }
                                else {
                                    GetMenuDetails();
                                    fnCheckAssignmenu($(this).val());

                                    $('#tduserName')[0].innerText = "Access for " + $('#ddlUserName option:selected')[0].innerHTML + " of [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group.";
                                    $('#tduserName')[0].textContent = "Access for " + $('#ddlUserName option:selected')[0].innerHTML + " of [" + $('#ddlGroupName option:selected')[0].innerHTML + "] Group.";
                                }
                            })
                        },
                        error: function () {
                            alert("Failed to load group name.");
                        }
                    });
            }

            function fnCheckAssignmenu(UserID) {

                $.ajax({
                    type: "POST",
                    url: "AccessControlaspx.aspx/GetMenuAssign",
                    data: "{UserID:" + UserID + "}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            alert('Menu Access Already Given.')
                        }
                    },
                    error: function (msg) {
                        alert('Check Box Error occured.')
                    }
                });
            }
        </script>

        <style type="text/css">
            .fixed-footer {
    position: fixed;
    bottom: 5px;
    left: 0;
    width: 100%;
    display: flex;
    justify-content: center;
    gap: 20px;
    z-index: 9999;
}
            .form-container {
                padding-bottom: 80px; /* Space for fixed footer */
            }
            .button {
                padding: 10px 30px;
                font-size: 14px;
                font-weight: 600;
                border-radius: 5px;
                cursor: pointer;
                transition: all 0.3s ease;
                border: none;
                text-transform: uppercase;
                letter-spacing: 1px;
            }
            #btnsubmit {
                background: #008080;
                color: white;
            }
            #btnsubmit:hover {
                background: #006666;
                box-shadow: 0 4px 8px rgba(0,0,0,0.2);
            }
            #btnexit {
                background: #f44336;
                color: white;
            }
            #btnexit:hover {
                background: #d32f2f;
                box-shadow: 0 4px 8px rgba(0,0,0,0.2);
            }
        </style>

        <input type="hidden" id="HiddenCheckedCheckbox" enableviewstate="true" />
        <%--<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
            HR >> Menu Access Management</span>--%>

            <div class="form form-container">
                <table cellpadding="4" class="data-table" cellspacing="4" width="100%" id="table1">

                    <tr>
                        <td class="Label" align="right" style="width:40%;">
                            Group Name&nbsp;&nbsp;
                        </td>
                        <td>
                            <select id="ddlGroupName" style="width: 50%;"> <option value="0">Select</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td class="Label" align="right">
                            User&nbsp;&nbsp;
                        </td>
                        <td>
                            <select id="ddlUserName" style="width: 50%;">
                                <option value="0">Select</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="height: 10px;text-align:center;" id="tduserName" class="header">
                            Access for
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div style="overflow: auto; height: auto; width:100%;">
                                <table id="dataTable" border="1" cellpadding="0" cellspacing="1" width='100%'
                                    class="data-table">

                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="height: 20px;"></td>
                    </tr>
                </table>
            </div>

            <div class="fixed-footer">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnInsert();" />
                <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </div>
    </asp:Content>