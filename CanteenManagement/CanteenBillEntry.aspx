<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CanteenBillEntry.aspx.cs" Inherits="CanteenManagement_CanteenBillEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="main-content">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>ADD BILL</b>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='CanteenBillEntryGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <asp:HiddenField ID="actid" runat="server" />
                                                <div class="form-group">
                                                    <label class="control-label">Date</label>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="Group1" ControlToValidate="TextDate" ErrorMessage="*" ToolTip="Please Enter Date" ForeColor="Red" Font-Bold="true" />
                                                    <asp:TextBox ID="TextDate" runat="server" CssClass="form-control Datim" AutoPostBack="true" placeholder="dd/mm/yyyy" ReadOnly="true"></asp:TextBox>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <asp:HiddenField ID="HiddenEnrollmentNo" runat="server" />
                                                <label class="control-label">Student Enrollment No</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" ControlToValidate="TextEnrollmentNo" ErrorMessage="*" ToolTip="Please Enter Enrollment No" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextEnrollmentNo" runat="server" CssClass="form-control" Placeholder="Enrollment No" autocomplete="off" onkeydown="return KeypressAru(event);"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Food</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlFood" ErrorMessage="*" ToolTip="Please Select Food" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlFood" runat="server" class="form-control" OnSelectedIndexChanged="Food_TextChanged" AutoPostBack="true">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Rate</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Group1" ControlToValidate="TextRate" ErrorMessage="*" ToolTip="Please Enter Rate" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextRate" runat="server" CssClass="form-control" Placeholder="Rate No" autocomplete="off" ReadOnly="true" Text="0" oninput="calculateTotal()"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Bill No.</label>
                                                <asp:TextBox ID="TextBillNo" runat="server" CssClass="form-control" Placeholder="Bill No" autocomplete="off" ReadOnly="true"></asp:TextBox>

                                            </div>

                                        </div>
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <asp:HiddenField ID="HiddenStudentName" runat="server" />
                                                <label class="control-label">Student Name</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="Group1" ControlToValidate="TextStudentName" ErrorMessage="*" ToolTip="Please Enter Student Name" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextStudentName" runat="server" CssClass="form-control" AutoPostBack="False" ReadOnly="true"></asp:TextBox>

                                            </div>
                                        </div>
                                        <%-- <div class="col-md-12">
                                            <div class="form-group">
                                                

                                            </div>
                                        </div>  --%>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label class="control-label">Quantity</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Group1" ControlToValidate="TextQuantity" ErrorMessage="*" ToolTip="Please Enter Quantity" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextQuantity" runat="server" CssClass="form-control" Placeholder="Quantity" autocomplete="off" oninput="calculateTotal()"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Total</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" ControlToValidate="TextTotal" ErrorMessage="*" ToolTip="Please Enter Total" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextTotal" runat="server" CssClass="form-control" Placeholder="Total" autocomplete="off" ReadOnly="true" Text="0"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-1">
                                            <div class="form-group">
                                                <label class="control-label">Add</label>
                                                <input type="button" id="tablea" value="&nbsp;+&nbsp;" onclick="addTableRow('#CodeTable',1)" class="btn btn-success" />
                                            </div>
                                        </div>
                                        <div class="col-md-1">
                                            <div class="form-group">
                                                <label class="control-label">Delete</label>
                                                <input type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)" class="btn btn-danger" />
                                            </div>
                                        </div>

                                    </div>
                                    <table class="table table-condensed" style="display: none;" id="CodeTable">
                                        <tr>

                                            <td style="width: 5%;" align="center">
                                                <input id="chkselectall" type="checkbox" />
                                            </td>
                                            <td class="" style="width: 10%; font-weight: bold;" align="center">Food
                                            </td>
                                            <td class="" style="width: 20%; font-weight: bold;" align="center">Rate
                                            </td>
                                            <td class="" style="width: 20%; font-weight: bold;" align="center">Quantity
                                            </td>
                                            <td class="" style="width: 20%; font-weight: bold;" align="center">Total
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <asp:HiddenField ID="HiddenSubTotalInput" runat="server" />
                                                <label class="control-label">Sub Total</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Group1" ControlToValidate="TextSubTotal" ErrorMessage="*" ToolTip="Please Enter SubTotal" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextSubTotal" runat="server" CssClass="form-control" Placeholder="SubTotal" autocomplete="off" ReadOnly="true" Text="0" oninput="calculateTotal()"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label class="control-label">Payment Type</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlMOP" ErrorMessage="*" ToolTip="Please Select Payment Type" ForeColor="Red" Font-Bold="true" />
                                                <asp:DropDownList ID="ddlMOP" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" ValidationGroup="Group1"  runat="server" Text="Submit"  OnClientClick="sendTableDataToServer()" />

                                    <asp:Button ID="edit" class="btn btn-primary" ValidationGroup="Group1" runat="server" Text="Update"  OnClientClick="updateTableDataToServer()" />
                                  <%--  <button type="button" onclick="sendTableDataToServer()" class="btn btn-primary">Submit</button>--%>



                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>
    </div>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/2.1.2/sweetalert.min.js"> </script>

    <%--<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>--%>
   <%-- <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/timepicker/1.3.5/jquery.timepicker.min.css">
    <script src="//cdnjs.cloudflare.com/ajax/libs/timepicker/1.3.5/jquery.timepicker.min.js"></script>--%>
    <script type="text/javascript"> 

      function updateTableDataToServer() {
    var table = document.getElementById('CodeTable');
    if (!table) {
        console.error('Table not found');
        return;
    }

    var rows = table.rows;
    var tableData = [];
    var accumulatedSubtotal = 0;

    // Loop through each row (skipping the header row)
    for (var i = 1; i < rows.length; i++) {
        var rowData = {};
        var cells = rows[i].getElementsByTagName('td');

        // Extract data from each row's cells
        var checkbox = cells[0].querySelector("input[type='checkbox']");
        var category = cells[1].querySelector("select");
        var rateInput = cells[2].querySelector("input[type='number']");
        var quantityInput = cells[3].querySelector("input[type='number']");
        var totalInput = cells[4].querySelector("input[type='number']");

        // Ensure inputs exist before reading values
        if (!checkbox || !category || !rateInput || !quantityInput || !totalInput) {
            console.error('Missing elements in row ' + i);
            continue; // Skip this row if any element is missing
        }

        rowData["IsChecked"] = checkbox.checked;
        rowData["Category"] = category.value;
        rowData["Rate"] = parseFloat(rateInput.value) || 0; // Ensure rate is a valid number
        rowData["Quantity"] = parseFloat(quantityInput.value) || 0; // Ensure quantity is a valid number
        rowData["Total"] = parseFloat(totalInput.value) || 0;  // Ensure Total is a valid number

        // Accumulate the total for this row into the subtotal
        accumulatedSubtotal += rowData["Total"];

        // Add this row's data to the tableData array
        tableData.push(rowData);
    }

    // Retrieve static fields from the form (make sure these elements exist too)
    var date = document.getElementById('<%= TextDate.ClientID %>');
    var enrollmentNo = document.getElementById('<%= TextEnrollmentNo.ClientID %>');
    var studentName = document.getElementById('<%= TextStudentName.ClientID %>');
    var billNo = document.getElementById('<%= TextBillNo.ClientID %>');

    if (!date || !enrollmentNo || !studentName || !billNo) {
        console.error('One or more form fields are missing');
        return;
    }

    var rate = parseFloat(document.getElementById('<%= TextRate.ClientID %>').value) || 0;
    var quantity = parseFloat(document.getElementById('<%= TextQuantity.ClientID %>').value) || 0;

    // Calculate the total for the last row based on rate and quantity
    var total = (rate * quantity).toFixed(2);

    // Update the main total field
    document.getElementById('<%= TextTotal.ClientID %>').value = total;

    // Add the total for this row to the accumulated subtotal
    accumulatedSubtotal += parseFloat(total);

    // Update the subtotal fields (both hidden and visible)
    document.getElementById('<%= HiddenSubTotalInput.ClientID %>').value = accumulatedSubtotal.toFixed(2);
    document.getElementById('<%= TextSubTotal.ClientID %>').value = accumulatedSubtotal.toFixed(2);

    var foodSelected = document.getElementById('<%= ddlFood.ClientID %>');
    var mop = document.getElementById('<%= ddlMOP.ClientID %>');
    if (!foodSelected || !mop) {
        console.error('Food or MOP dropdowns are missing');
        return;
    }

    // AJAX call to send the data to the server
    $.ajax({
        type: "POST",
        url: "CanteenBillEntry.aspx/UpdateTableData",
        data: JSON.stringify({
            tableData: tableData,
            date: date.value,
            enrollmentNo: enrollmentNo.value,
            studentName: studentName.value,
            billNo: billNo.value,
            rate: rate,
            quantity: quantity,
            total: total,
            foodSelected: foodSelected.value,
            mop: mop.value,
            subtotal: accumulatedSubtotal.toFixed(2)  // Send the accumulated subtotal
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            Swal.fire({
                icon: 'success',
                title: 'Success',
                text: 'Data saved successfully!',
                confirmButtonText: 'OK'
            });
        },
        error: function (xhr, status, error) {
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'Failed to save data: ' + error,
                confirmButtonText: 'Try Again'
            });
        }
    });
}




 
     function sendTableDataToServer() {
    var table = document.getElementById('CodeTable');
    var rows = table.rows;
    var tableData = [];
    var accumulatedSubtotal = 0;  // Variable to store accumulated subtotal

    // Loop through the rows in the table, starting from row 1 to skip the header
    for (var i = 1; i < rows.length; i++) {
        var rowData = {};
        var cells = rows[i].getElementsByTagName('td');

        // Extract data from each row's cells
        rowData["IsChecked"] = cells[0].querySelector("input[type='checkbox']").checked;
        rowData["Category"] = cells[1].querySelector("select").value;
        rowData["Rate"] = cells[2].querySelector("input[type='text']").value;
        rowData["Quantity"] = cells[3].querySelector("input[type='text']").value;
        rowData["Total"] = parseFloat(cells[4].querySelector("input[type='text']").value) || 0;  // Ensure Total is a valid number

        // Accumulate the total for this row into the subtotal
        accumulatedSubtotal += rowData["Total"];

        // Add this row's data to the tableData array
        tableData.push(rowData);
    }

    // Retrieve static fields from the form
    var date = document.getElementById('<%= TextDate.ClientID %>').value;
    var enrollmentNo = document.getElementById('<%= TextEnrollmentNo.ClientID %>').value;
    var studentName = document.getElementById('<%= TextStudentName.ClientID %>').value;
    var billNo = document.getElementById('<%= TextBillNo.ClientID %>').value;
    
    // Retrieve values for the rate and quantity fields
    var rate = parseFloat(document.getElementById('<%= TextRate.ClientID %>').value) || 0;
    var quantity = parseFloat(document.getElementById('<%= TextQuantity.ClientID %>').value) || 0;
    
    // Calculate the total for the last row based on rate and quantity
    var total = (rate * quantity).toFixed(2);

    // Update the main total field
    document.getElementById('<%= TextTotal.ClientID %>').value = total;

    // Add the total for this row to the accumulated subtotal
    accumulatedSubtotal += parseFloat(total);

    // Update the subtotal fields (both hidden and visible)
    document.getElementById('<%= HiddenSubTotalInput.ClientID %>').value = accumulatedSubtotal.toFixed(2);
    document.getElementById('<%= TextSubTotal.ClientID %>').value = accumulatedSubtotal.toFixed(2);

    // Retrieve selected food option and method of payment
    var foodSelected = document.getElementById('<%= ddlFood.ClientID %>').value;
    var mop = document.getElementById('<%= ddlMOP.ClientID %>').value;

    // AJAX call to send the data to the server
    $.ajax({
        type: "POST",
        url: "CanteenBillEntry.aspx/SaveTableData",
        data: JSON.stringify({
            tableData: tableData,
            date: date,
            enrollmentNo: enrollmentNo,
            studentName: studentName,
            billNo: billNo,
            rate: rate,
            quantity: quantity,
            total: total,
            foodSelected: foodSelected,
            mop: mop,
            subtotal: accumulatedSubtotal.toFixed(2)  // Send the accumulated subtotal
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
         success: function (response) {
            Swal.fire({
                icon: 'success',
                title: 'Success',
                text: 'Data saved successfully!',
                confirmButtonText: 'OK'
            });
        },
        error: function (xhr, status, error) {
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'Failed to save data: ' + error,
                confirmButtonText: 'Try Again'
            });
        }
    });
}



    <%-- function sendTableDataToServer() {
    var table = document.getElementById('CodeTable'); // Replace 'CodeTable' with your table ID
    var rows = table.rows;
    var tableData = [];

    for (var i = 1; i < rows.length; i++) { // Start from 1 to skip the header row
        var rowData = {};
        var cells = rows[i].getElementsByTagName('td');

        rowData["IsChecked"] = cells[0].querySelector("input[type='checkbox']").checked;
        rowData["Category"] = cells[1].querySelector("select").value;
        rowData["Rate"] = cells[2].querySelector("input[type='text']").value;
        rowData["Quantity"] = cells[3].querySelector("input[type='text']").value;
        rowData["Total"] = cells[4].querySelector("input[type='text']").value;

        tableData.push(rowData);
    }

    // Send data to server via AJAX or form submission
    var jsonData = JSON.stringify(tableData);

    // Sending data via AJAX
    $.ajax({

        type: "POST",
        url: "CanteenBillEntry.aspx/SaveTableData",
        data: JSON.stringify({ tableData: tableData }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            alert('Data saved successfully!');
        },
        error: function (xhr, status, error) {
            console.error(error);
        }
    });
}
        --%>


        function KeypressAru(AruVal) {
            var charCode = (AruVal.which) ? AruVal.which : event.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57) && charCode !== 46) {
                return false;
            }
            if (charCode === 13) {
                var enrollmentNo = document.getElementById('<%= TextEnrollmentNo.ClientID %>').value;
                if (enrollmentNo != "") {
                    $.ajax({
                        type: "POST",
                        url: "CanteenBillEntry.aspx/Getstudentcode",
                        data: "{EnrollmentNo:'" + enrollmentNo + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d.length > 0) {
                                AssignvalueTextBoxes(msg.d[0]);
                            }
                            else {
                                jAlert('Enter Valid Enrollment No.', 'Alert!', function (r) {
                                    document.getElementById('<%= TextEnrollmentNo.ClientID %>').focus();
                                });
                            }
                        },
                        error: function (msg) {
                            jAlter('Loading Error' + msg.d, 'Error Message', function (r) {
                            });
                            return;
                        }
                    });
                }
                return false;
            }
            return true;
        }
        function AssignvalueTextBoxes(item) {
            debugger;
            var textBox = document.getElementById('<%= TextEnrollmentNo.ClientID %>');
            document.getElementById('<%= TextEnrollmentNo.ClientID %>').value = item.ID;
            textBox.disabled = true;

            document.getElementById('<%= TextStudentName.ClientID %>').value = item.Name;
            //Testing mode
            document.getElementById('<%= HiddenEnrollmentNo.ClientID %>').value = item.ID;
            document.getElementById('<%= HiddenStudentName.ClientID %>').value = item.Name;
        }
        function calculateTotal() {
            debugger;

            var rate = parseFloat(document.getElementById('<%= TextRate.ClientID %>').value) || 0;
            var quantity = parseFloat(document.getElementById('<%= TextQuantity.ClientID %>').value) || 0;
            var total = rate * quantity;
            document.getElementById('<%= TextTotal.ClientID %>').value = total.toFixed(2);


            ///TextSubTotal
            document.getElementById('<%= HiddenSubTotalInput.ClientID %>').value = total.toFixed(2);
            document.getElementById('<%= TextSubTotal.ClientID %>').value = total.toFixed(2);



            <%--var stotal = parseFloat(document.getElementById('<%= HiddenSubTotalInput.ClientID %>').value) || 0;
            var ttotal = stotal + total;
            document.getElementById('<%= TextSubTotal.ClientID %>').value = ttotal.toFixed(2);--%>
  
        }



        //add /del col in table

        function addTableRow(jQtable, count) {
            debugger;
            var TextTotal = document.getElementById('<%= TextTotal.ClientID %>').value;
            if (TextTotal != "" && TextTotal != "0") {
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);
                var count = table.rows.length - 1;
                jQtable.each(function () {
                    $('#CodeTable').show();
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i <= n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:10%;'align='center'>";
                                tds += createcheckBoxWithcheckAru(count, "IsChecked", false);
                                tds += "</td>";
                                GetCategory(count);
                                //tds += "<td style='width:10%;'align='center'>";
                                //tds += createcheckBox(count, "_" + count);
                                //GetCategory(count);
                                //tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:40%;'align='center' >";
                                tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlCategory_" + count + "' style='width:80%;' onchange='GetRate(this, " + count + ")'>";
                                tds += "</select>";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += createNumericTextboxAru1(count, "TextRate", "50%", 99999);
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += createNumericTextboxAru(count, "TextQuantity", "50%", 99999);
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += createNumericTextboxAru1(count, "TextTotal", "100%", 99999);
                                tds += "</td>";
                                break;
                        }
                    }

                    tds += '</tr>';

                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }

                });
                //add keydownenven to textbox
                $('#CodeTable tr:last input:text').each(function (index) {
                    var textbox = $(this)[0];
                    keypress(textbox);
                });
            }
            else {
                jAlert("Please select First Food then add more..", "Alert!", function (r) {
                    document.getElementById('<%= ddlFood.ClientID %>').focus();
                });
            }
        } 



       
        function loadTableData(data) {
            $('#CodeTable').show();


            $('#<%= submit.ClientID%>').hide();


        var jQtable = '#CodeTable'; // Table selector
        var table = document.getElementById(jQtable.replace('#', ''));

            if (!Array.isArray(data) || data.length === 0) {
                $('#CodeTable').hide();
            console.error('No data available to load into the table.');
            return;
        }

        data.forEach(function (item, index) {
            var count = table.rows.length - 1; // Adjust for header row
            var tds = "<tr class='" + (index % 2 === 0 ? "odd" : "even") + "'>";

            // Checkbox
            tds += "<td align='center'><input type='checkbox' name='IsChecked_" + count + "' /></td>";

            // Dropdown for category
            tds += "<td align='center'>";
            tds += "<select class='form-control input-sm ddlCategory' name='category' id='ddlCategory_" + count + "' style='width:80%;' onchange='GetRate(this, " + count + ")'>";
            tds += "</select>";
            tds += "</td>";

            // Populate dropdown dynamically with data from the backend
            setTimeout(() => {
                GetCategory(count, item.SubFood_ID); // Pass item.SubFood_ID to set the default selection
            }, 0); // Ensure dropdowns are populated after the table row is added

            // Rate
            tds += "<td align='center' style='width:5%;'><input type='number' class='form-control input-sm' style='width:50%;height: 30px;padding: 5px 10px;font-size: 12px;line-height: 1.5;border-radius: 3px;' data-row='" + count + "' name='TextRate_" + count + "' value='" + item.SubRate + "' /></td>";

            // Quantity
            tds += "<td align='center' style='width:5%;'><input type='number' class='form-control input-sm' style='width:50%;height: 30px;padding: 5px 10px;font-size: 12px;line-height: 1.5;border-radius: 3px;' data-row='" + count + "' name='TextQuantity_" + count + "' value='" + item.SubQuantity_No + "' /></td>";

            // Total
            tds += "<td align='center' style='width:5%;'><input type='number' style='background-color: #eee;opacity: 1;cursor: not-allowed;' class='form-control input-sm' data-row='" + count + "' name='TextTotal_" + count + "' value='" + item.Sub_TotalAmount + "' readonly /></td>";

            tds += '</tr>';

            // Append row to the table
            if ($('tbody', jQtable).length > 0) {
                $('tbody', jQtable).append(tds);
            } else {
                $(jQtable).append(tds);
            }

            // Add event listeners for live calculation
            var rateInput = $("input[name='TextRate_" + count + "']");
            var quantityInput = $("input[name='TextQuantity_" + count + "']");

            rateInput.on('input', function () {
                updateTotal(count);
            });

            quantityInput.on('input', function () {
                updateTotal(count);
            });
        });

        // Initial subtotal calculation
        updateSubTotal();
    }


        // Function to calculate and update the total
   function updateTotal(row) {
    var rate = parseFloat($("input[name='TextRate_" + row + "']").val()) || 0;
    var quantity = parseFloat($("input[name='TextQuantity_" + row + "']").val()) || 0;
    var total = rate * quantity;

    $("input[name='TextTotal_" + row + "']").val(total.toFixed(2)); // Update the row total
    updateSubTotal(); // Recalculate the subtotal
}


function updateSubTotal() {
    var subtotal = 0;
    $("input[name^='TextTotal_']").each(function () {
        var value = parseFloat($(this).val()) || 0;
        subtotal += value;
    });
    $("#<%= TextSubTotal.ClientID %>").val(subtotal.toFixed(2)); // Update the TextSubTotal field
   
}



        // Optional: Call this function when the page loads or after dynamically adding rows
        function calculateTotals() {
            $('#CodeTable tbody tr').each(function (index, row) {
                updateTotal(index); // Ensure all totals are calculated initially
            });
        }


        // Create dropdown
        function createDynamicSelect(count, name, value) {
            var selectHtml = "<select style='width:80%;' class='form-control input-sm' name='" + name + "_" + count + "'>";
            selectHtml += "<option value='" + value + "'>" + value + "</option>";
            selectHtml += "</select>";
            return selectHtml;
        }

        // Calculate total dynamically
        function calculateTotals() {
            $('#CodeTable').on('input', '.rate, .quantity', function () {
                var row = $(this).data('row');
                var rate = parseFloat($("input[name='TextRate_" + row + "']").val()) || 0;
                var quantity = parseFloat($("input[name='TextQuantity_" + row + "']").val()) || 0;
                var total = rate * quantity;
                $("input[name='TextTotal_" + row + "']").val(total.toFixed(2));
            });
        }


        function deleteRow(tableID, isCheck) {
            debugger;
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {                      table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }
                if (rowCount == 1) {
                    $('#CodeTable').hide();
                }

            } catch (e) {
                alert(e);
            }
        }
  function GetCategory(count, subFoodID) {
    $.ajax({
        type: "POST",
        url: "CanteenBillEntry.aspx/GetCategory",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg.d != "[]") {
                var data = JSON.parse(msg.d);
                var $dropdown = $("#ddlCategory_" + count);
                $dropdown.empty(); // Clear existing options
                $dropdown.append("<option value='0'>--Select Food--</option>"); // Placeholder

                // Populate the dropdown with options from the backend
                $.each(data, function (index, obj) {
                    var option = $("<option>").val(obj.ID).text(obj.name);
                    $dropdown.append(option);

                    // Set the selected option if it matches item.SubFood_ID
                    if (obj.ID == subFoodID) {
                        option.prop("selected", true);
                    }
                });
            } else {
                jAlert("Please Create Food", "Alert!", function (r) {});
            }
        },
        error: function () {
            jAlert("Error Occurred. Please Try Again", "Error Message", function (r) {});
        }
    });
}


        $('#chkselectall').bind('change', function (e) {
            debugger;
            var a;
            var cnt = $('input[class="checkbox"]:checked').length;
            if ($("#chkselectall").is(':checked')) {
                $('input[class="checkbox"]').attr("checked", "checked");

            }
            else {
                $('input[class="checkbox"]').attr("checked", false);
            }
        });
        function createcheckBoxWithcheckAru(count, fieldName, checked) {
            var checkbox;
            if (checked)
                checkbox = "<input type='checkbox'  class='checkbox' name=checkbox" + count + " id='chk_" + count + "' value='1' checked='checked' /> ";
            else
                checkbox = "<input type='checkbox'  class='checkbox' name=checkbox" + count + " id='chk_" + count + "' value='0' /> ";

            return checkbox;
        }
        function createNumericTextboxAru(count, fieldName, width, maxlength) {
            var DatePickertextBox = "<input type='text' class='form-control input-sm'  onkeydown='return fnNumericvalidation(event);' onchange='DoColulationBlur(this, " + count + ")' name='" + fieldName + "' id='txtNumeric" + fieldName + "_" + count + "' style='width:" + width + "' maxlength='" + maxlength + "'  value='0' />";
            return DatePickertextBox;
        }
        function createNumericTextboxAru1(count, fieldName, width, maxlength) {
            var DatePickertextBox = "<input type='text' class='form-control input-sm' onkeydown='return fnNumericvalidation(event);' name='" + fieldName + "' id='txtNumeric" + fieldName + "_" + count + "' style='width:" + width + "' maxlength='" + maxlength + "'  value='0' disabled='disabled' />";
            return DatePickertextBox;
        }
        function fnNumericvalidation(control) {
            if ((event.keyCode >= 48 && event.keyCode <= 57) || (event.keyCode >= 96 && event.keyCode <= 105) ||
                (event.keyCode == 8) || (event.keyCode == 9) || (event.keyCode == 12) || (event.keyCode == 27) ||
                (event.keyCode == 37) || (event.keyCode == 39) || (event.keyCode == 46)) {
                return true;
            }
            else {
                return false;
            }
        }
        function GetRate(selectElement, count) {
            debugger;
            var selectedValue = selectElement.value;
            console.log("Selected category: " + selectedValue);
            console.log("Count: " + count);
            // Additional logic can go here
            if (selectedValue != "") {
                $.ajax({
                    type: "POST",
                    url: "CanteenBillEntry.aspx/GetFoodRate",
                    data: "{ddlFood:'" + selectedValue + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            $('#txtNumericTextRate_' + count)[0].value = msg.d[0].Rate;
                        }
                        else {
                            jAlert('Please select Food', 'Alert!', function (r) {
                                $("#ddlCategory_" + count + "").focus();
                                $('#txtNumericTextRate_' + count)[0].value = "0";
                            });
                        }
                    },
                    error: function (msg) {
                        jAlter('Loading Error' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
        }
        function DoColulationBlur(inputElement, count) {
            debugger;
            // Get rate and quantity values
            var rate = parseFloat($('#txtNumericTextRate_' + count)[0].value) || 0;
            var quantity = parseFloat($('#txtNumericTextQuantity_' + count)[0].value) || 0;

            // Calculate total for this row and update the respective input field
            var total = rate * quantity;
            $('#txtNumericTextTotal_' + count)[0].value = total.toFixed(2);  // Show total rounded to 2 decimals

            // Update the hidden subtotal input
            var subtotal = parseFloat(document.getElementById('<%= HiddenSubTotalInput.ClientID %>').value) || 0;
            var newTotal = parseFloat($('#txtNumericTextTotal_' + count)[0].value) || 0;
            document.getElementById('<%= HiddenSubTotalInput.ClientID %>').value = (subtotal + newTotal).toFixed(2);

           // Update the visible subtotal display
            document.getElementById('<%= TextSubTotal.ClientID %>').value = parseFloat(document.getElementById('<%= HiddenSubTotalInput.ClientID %>').value);

            // You can add more logic here if needed for other elements or calculations
        }


    </script>

</asp:Content>
