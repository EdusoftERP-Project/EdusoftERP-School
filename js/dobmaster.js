import { postData } from './dobmaster.api.js';

document.addEventListener("DOMContentLoaded", init);

function init() {

    bindEvents();

    initializeDatePicker();

    loadSections();

    loadGrid();
}

function bindEvents() {

    btnsubmit.addEventListener("click", saveDOB);

    btnclear.addEventListener("click", clearForm);

    btnexit.addEventListener("click", () => {
        window.location = "../Home/HomPg.aspx";
    });

    display.addEventListener("click", showdownload);

    ddlbatch.addEventListener("change", loadStandards);

    tblDOBGrid.addEventListener("click", gridEvents);
}

function initializeDatePicker() {

    $("#txtDateFrom").datepicker({
        dateFormat: "dd/mm/yy",
        changeMonth: true,
        changeYear: true
    });

    $("#txtDATETO").datepicker({
        dateFormat: "dd/mm/yy",
        changeMonth: true,
        changeYear: true
    });
}

async function loadSections() {

    const response = await postData(
        "../MasterPage/Default.aspx/GetBatchcodemaster",
        {}
    );

    let html = `<option value="0">Select</option>`;

    response.d.forEach(x => {

        html += `
            <option>
                ${x.BatchCode}
            </option>
        `;
    });

    ddlbatch.innerHTML = html;
}

async function loadStandards() {

    const batchCode =
        ddlbatch.options[
            ddlbatch.selectedIndex
        ].text;

    const response = await postData(
        "DOBMaster.aspx/GetStandard",
        {
            BatchCode: batchCode
        }
    );

    let html = `<option value="0">Select</option>`;

    response.d.forEach(x => {

        html += `
            <option value="${x.Class}">
                ${x.ClassFor}
            </option>
        `;
    });

    ddlclass.innerHTML = html;
}

async function saveDOB() {

    const data = {
        startDate: txtDateFrom.value,
        endDate: txtDATETO.value,
        mode: hiddenID.value === "" ? "1" : "2",
        id: hiddenID.value,
        standard: ddlclass.options[
            ddlclass.selectedIndex
        ].text,
        batch: ddlbatch.value,
        standardid: ddlclass.value
    };

    if (!validation(data))
        return;

    btnsubmit.disabled = true;

    const response = await postData(
        "DOBMaster.aspx/SaveDOBDetails",
        data
    );

    btnsubmit.disabled = false;

    if (response.d === "100") {

        jAlert("Data Saved Successfully");

        clearForm();

        loadGrid();
    }
    else if (response.d === "50") {

        jAlert("Data Updated Successfully");

        clearForm();

        loadGrid();
    }
    else if (response.d === "333") {

        jAlert("Record Already Exists");
    }
    else {

        jAlert("Operation Failed");
    }
}

function validation(data) {

    if (data.batch === "0") {

        jAlert("Please Select Section");

        ddlbatch.focus();

        return false;
    }

    if (data.standardid === "0") {

        jAlert("Please Select Standard");

        ddlclass.focus();

        return false;
    }

    if (data.startDate === "") {

        jAlert("Please Select From Date");

        txtDateFrom.focus();

        return false;
    }

    if (data.endDate === "") {

        jAlert("Please Select To Date");

        txtDATETO.focus();

        return false;
    }

    return true;
}

async function loadGrid() {

    const response = await postData(
        "DOBMaster.aspx/GetExistingBatchDetails",
        {
            ID: "0"
        }
    );

    renderGrid(response.d);
}

function renderGrid(data) {

    let html = `
        <thead>
            <tr>
                <th>Sr No</th>
                <th>Section</th>
                <th>Class</th>
                <th>From Date</th>
                <th>To Date</th>
                <th>Edit</th>
                <th>Delete</th>
            </tr>
        </thead>
        <tbody>
    `;

    if (data.length > 0) {

        data.forEach((x, i) => {

            html += `
                <tr>

                    <td>${i + 1}</td>

                    <td>${x.BatchCode}</td>

                    <td>${x.BatchFor}</td>

                    <td>${x.UniformType}</td>

                    <td>${x.AadharNo}</td>

                    <td>
                        <button
                            class="edit-btn"
                            data-id="${x.ID}">
                            Edit
                        </button>
                    </td>

                    <td>
                        <button
                            class="delete-btn"
                            data-id="${x.ID}">
                            Delete
                        </button>
                    </td>

                </tr>
            `;
        });
    }
    else {

        html += `
            <tr>
                <td colspan="7">
                    No Records Found
                </td>
            </tr>
        `;
    }

    html += "</tbody>";

    tblDOBGrid.innerHTML = html;
}

async function gridEvents(e) {

    const id = e.target.dataset.id;

    if (!id)
        return;

    if (e.target.classList.contains("edit-btn")) {

        editDOB(id);
    }

    if (e.target.classList.contains("delete-btn")) {

        deleteDOB(id);
    }
}

async function editDOB(id) {
    debugger;
    const response = await postData(
        "DOBMaster.aspx/GetExistingBatchDetails",
        {
            ID: id
        }
    );
  
    const item = response.d[0];
    debugger;
    hiddenID.value = item.ID;

    txtDateFrom.value = item.UniformType;

    txtDATETO.value = item.AadharNo;

    setDropdownText(ddlbatch, item.BatchCode);

    await loadStandards();

    setDropdownText(ddlclass, item.BatchFor);

    btnsubmit.innerText = "Update";

    window.scrollTo({
        top: 0,
        behavior: 'smooth'
    });
}

async function deleteDOB(id) {

    jConfirm(
        "Do you want to delete?",
        "Confirm",
        async function (r) {

            if (!r)
                return;

            const response = await postData(
                "DOBMaster.aspx/DeleteDOBDetails",
                {
                    ID: id
                }
            );

            if (response.d === "1") {

                jAlert("Deleted Successfully");

                loadGrid();
            }
            else {

                jAlert("Delete Failed");
            }
        });
}

function setDropdownText(dropdown, text) {

    [...dropdown.options].forEach(option => {

        if (
            option.text.trim().toUpperCase()
            ===
            text.trim().toUpperCase()
        ) {
            dropdown.value = option.value;
        }
    });
}

function clearForm() {

    hiddenID.value = "";

    ddlbatch.value = "0";

    ddlclass.innerHTML =
        `<option value="0">Select</option>`;

    txtDateFrom.value = "";

    txtDATETO.value = "";

    btnsubmit.innerText = "Submit";
}

async function showdownload() {

    await postData(
        "DOBMaster.aspx/ViewFile",
        {}
    );

    window.open(
        '../reports/ReportViewer.aspx?FileName=DOBReport.html',
        '_blank'
    );
}