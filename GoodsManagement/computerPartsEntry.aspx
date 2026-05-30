<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"CodeFile="computerPartsEntry.aspx.cs" Inherits="GoodsManagement_computerPartsEntry"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <asp:ScriptManager ID="ScriptManager" runat="server" EnablePageMethods="true"></asp:ScriptManager>
     <style>
       

.custom-text-box {
    position: relative;
    margin: 10px;
    padding: 10px;
    border: 2px solid #007BFF;
    border-radius: 5px;
    background-color: #f9f9f9;
    transition: border-color 0.3s, background-color 0.3s;
    flex: 1 1 calc(50% - 20px); /* Adjust for side-by-side layout */
    box-sizing: border-box; /* Ensure padding and border are included in width calculation */
}

.custom-text-box:hover {
    border-color: #0056b3;
    background-color: #e9ecef;
}

.custom-text-box:focus-within {
    border-color: #0056b3;
    background-color: #e2e6ea;
}

.custom-text-box input {
    border: none;
    outline: none;
    width: 100%;
    padding: 8px;
    box-sizing: border-box;
}

.custom-text-box button {
    position: absolute;
    top: 50%;
    right: 10px;
    transform: translateY(-50%);
    background-color: red;
    color: white;
    border: none;
    border-radius: 5px;
    cursor: pointer;
    padding: 5px 10px;
}

.form-group {
    margin-bottom: 20px;
}

.text-box-container {
    display: flex;
    flex-wrap: wrap;
    gap: 10px; /* Space between text boxes */
}

    </style>
  <asp:HiddenField ID="HiddenField1" runat="server" Value="0" />
   <asp:HiddenField ID="HiddenField2" runat="server" Value="" />
    <div class="main-content">
             <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <i class="fa fa-external-link-square"></i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<B>Computer Parts Entry </B>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" runat="server" onclick="location.href='computerPartsGrid.aspx'" style="font-size: 35px; margin-top: -10px">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <div class="container-fluid">
                            <div class="row">
                                <div class="col-md-12">                                                                                                                    
                                         <div class="col-md-12">
                                                <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Parts Name</label>
                                                 <asp:HiddenField ID="actid" runat="server" />
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlParts" ErrorMessage="*" ToolTip="Please Select Parts " ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlParts" runat="server" class="form-control">                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div>
                                         <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Shop Name</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="ddlShopname" ErrorMessage="*" ToolTip="Please Select ShopName" ForeColor="Red" Font-Bold="true" />                                                
                                                <asp:DropDownList ID="ddlShopname" runat="server" AutoPostBack="True" class="form-control" OnSelectedIndexChanged="shopurchasedate"  style="margin-left: 6px; width: 500px" >                                                                                                         
                                                 </asp:DropDownList>  
                                            </div>
                                        </div>
                                             
                                             <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Model</label>                                               
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Group1" ControlToValidate="Textmodelname" ErrorMessage="*" ToolTip="Please Enter Urgency" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="Textmodelname" runat="server" CssClass="form-control" Placeholder=" Enter Model Name"  autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>
                                              <div class="col-md-6">
                                            <div class="form-group">
    <label class="control-label">BillNO.</label>
    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Group1" InitialValue="0" ControlToValidate="TextBillNO" ErrorMessage="*" ToolTip="Please Select Bill Number " ForeColor="Red" Font-Bold="true" />
    <asp:DropDownList ID="TextBillNO" runat="server" AutoPostBack="False" class="form-control">
    
</asp:DropDownList>
</div>
                                                </div>
          
                                         <%-- <div class="col-md-6">
                                            <div class="form-group">
                                                <label class="control-label">Parts Name</label>                                              
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Group1" ControlToValidate="Textpartsname" ErrorMessage="*" ToolTip="Please Enter Asset No" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="Textpartsname" runat="server" CssClass="form-control" Placeholder="Enter Parts Name"   autocomplete="off" style="margin-left: 6px; width: 500px"></asp:TextBox>

                                            </div>
                                        </div>--%>

                          
                                            
                                       <div class="col-md-6">
                                      <div class="form-group">
                                    <label class="control-label">Purchase Date</label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="Group1" ControlToValidate="TextPurchaseDate" ErrorMessage="*" ToolTip="Please Enter Purchase Date" ForeColor="Red" Font-Bold="true" />
                    <asp:TextBox ID="TextPurchaseDate" runat="server" CssClass="form-control Datim" AutoPostBack="true" placeholder="dd/mm/yyyy" readonly></asp:TextBox>
                </div>
            </div>

            <div class="col-md-6">
                <div class="form-group">
                    <label class="control-label">Last Days Of Warranty Date<i style="color:red; display: ;">(Date Formate: DD/MM/YY)</i></label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="Group1" ControlToValidate="TextWarrantyDate" ErrorMessage="*" ToolTip="Please Enter Warranty Date" ForeColor="Red" Font-Bold="true" />
                    <asp:TextBox ID="TextWarrantyDate" runat="server" CssClass="form-control Datim"  autocomplete="off" style="margin-left: 6px; width: 500px"></asp:TextBox>                  
                </div>
            </div>
        </div>

        <div class="col-md-12">
            <div class="col-md-6">
                <div class="form-group">
                    <label class="control-label">Warranty Period <i style="color:red;">(Months)</i></label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="TextWarrantypriods" ErrorMessage="*" ToolTip="Please Enter Warranty Period" ForeColor="Red" Font-Bold="true" />
                    <asp:TextBox ID="TextWarrantypriods" runat="server" CssClass="form-control" autocomplete="off" Placeholder="Enter Warranty periods." readonly></asp:TextBox>

                                            </div>
                                   
                                         </div>
                                            <div class="col-md-6">
                                                  <div class="form-group">
                                                <label class="control-label">Rate<i style="color:red; display: ;">(After Discount)</i></label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Group1" ControlToValidate="Textrate" ErrorMessage="*" ToolTip="Please Enter Amount" ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="Textrate" runat="server" CssClass="form-control" AutoPostBack="true" oninput="calculateTotal()" onkeydown="return validateNumericInput(event);" Placeholder="Enter Rate"></asp:TextBox>
                                                    </div>
                                                 </div>
                                             </div>      
                                               
                                                   <div class="col-md-6">
                                                    <div class="form-group">
                                                           <label class="control-label">Total Cost</label>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ValidationGroup="Group1" ControlToValidate="Texttotal" ErrorMessage="*" ToolTip="Please Enter Amount" ForeColor="Red" Font-Bold="true" />
                                                        <asp:TextBox ID="Texttotal" runat="server" CssClass="form-control" autocomplete="off" Placeholder="Total Cost" ReadOnly="true" style="margin-left: 6px; width: 500px"></asp:TextBox>
                                                    </div>
                                                    </div>
                                          <div class="col-md-6">
                                            <div class="form-group">
                                                <asp:HiddenField ID="HiddenTextQuantity" runat="server" />
                                           <label for="TextQuantity" class="control-label">Quantity</label>
                                           <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Group1" ControlToValidate="TextQuantity" ErrorMessage="*" ToolTip="Please EnterQuantity" ForeColor="Red"  Font-Bold="true" />
                                           <asp:TextBox ID="TextQuantity" runat="server" CssClass="form-control" Placeholder="Enter No of Quantity"  oninput="calculateTotal()" onkeydown="return validateNumericInput(event);" AutoPostBack="false" style="margin-left: 6px; width: 500px"></asp:TextBox></div>
                                         
                                           <label for="Serial" class="control-label">Serial No.</label>
                                           <div id="text-box-container">
                                             </div>
                                         </div>
                                        
                                              </div>
                                        <%--<div class="col-md-5" style="left: -4px;height: 23px;">
                                            <div class="form-group">
                                                <label class="control-label">Serial No</label>
                                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Group1" ControlToValidate="TextSerial" ErrorMessage="*" ToolTip="Please Enter Serial No " ForeColor="Red" Font-Bold="true" />
                                                <asp:TextBox ID="TextSerial" runat="server" CssClass="form-control" Placeholder="Enter Serial No"  autocomplete="off" Width="464px" ></asp:TextBox> <asp:Button ID="addserial" runat="server" Text="+" CssClass="add-button" OnClientClick="addTextBox(); return false;" style="margin: 30px; position:relative; background-color: blueviolet; left: 444px; top: -65px; width: 50px;"/>
                                        
                                            </div>
                                        </div>
                                    </div>                                   
                                </div>--%>
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="submit" class="btn btn-primary" ValidationGroup="Group1" runat="server" Text="Submit" OnClick="submit_Click" style="margin: 30px; background-color: blueviolet"/>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
</div>

    <%--=========================Date========================--%>
      <link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css'rel='stylesheet'>    
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
  <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <%--=========================Date===End=====================--%>
  <script type="text/javascript">

    function validateNumericInput(event) {
      var keyCode = event.keyCode || event.which;
      console.log("Key pressed: " + keyCode);

      if (keyCode === 8 || keyCode === 9 || keyCode === 13 || keyCode === 27 || (keyCode >= 37 && keyCode <= 40)) {
        return true;
      }


      if (keyCode >= 48 && keyCode <= 57 || keyCode >= 96 && keyCode <= 105) {
        return true;
      }

      if (keyCode === 190 || keyCode === 110) {
        return true;
      }

      return false;
    }

    $(document).ready(function () {
      debugger;
      const params = new URLSearchParams(window.location.search);
      const name = params.get('AruID');
      if (name != null) {
        updateTextBoxes();
        fnGetSerialValue(name);
        calculateTotal();
        calculateWarrantyPeriod();
      }

      $('#<%= TextBillNO.ClientID %>').change(function () {
        debugger;
        var selectedBillNumber = $('#<%= TextBillNO.ClientID %> option:selected').text();  // Get the selected bill number

        $.ajax({
          type: 'POST',
          url: 'computerPartsEntry.aspx/prdate',
          data: "{billno:'" + selectedBillNumber+ "'}",
          contentType: 'application/json; charset=utf-8',
          dataType: 'json',
          success: function (response) {
            if (response.d) {
              var displayText =  response.d.PurchaseDate;
              $('#<%= TextPurchaseDate.ClientID %>').val(displayText);
            } else {
          $('#<%= TextPurchaseDate.ClientID %>').val('No data found');
        }
      },
      error: function () {
        alert('An error occurred while retrieving the purchase date.');
      }
    });
      });


    });
      //  $('.Datim').datepicker({
      //      dateFormat: 'dd/mm/yy',
      //      defaultDate: "getDate"
      //  });
      //  $('.Datim').keypress(function () {
      //      debugger;
      //      if ($(this).val().length == 2) {
      //          $(this).val($(this).val() + "/");
      //      } else if ($(this).val().length == 5) {
      //          $(this).val($(this).val() + "/");
      //      }
      //      else if ($(this).val().length === 10) { return false; }
      //  });
      //calculateWarrantyPeriod();
   

    function updateTextBoxes() {
      debugger;
      const container = document.getElementById('text-box-container');
      container.innerHTML = ''; // Clear existing text boxes
      const TextQuantityInput = document.getElementById('<%= TextQuantity.ClientID %>');
        //HiddenTextQuantity.value = TextQuantityInput;
        const TextQuantity = parseInt(TextQuantityInput.value, 10);

        if (isNaN(TextQuantity) || TextQuantity <= 0) {
          return; // Do nothing if input is not a valid positive number
        }
        var data = $('#<%= HiddenField2.ClientID %>').val();
      var dataArray = data.split(',');
      for (let i = 1; i <= TextQuantity; i++) {
        const textBoxContainer = document.createElement('div');
        textBoxContainer.className = 'custom-text-box';
        textBoxContainer.id = 'customtextbox' + i;

        const input = document.createElement('input');
        input.type = 'text';
        input.id = 'ctl00_ContentPlaceHolder1_TextQuantity' + i;
        input.name = 'ctl00$ContentPlaceHolder1$TextQuantity';
        if (dataArray[0] != '') {
          if (dataArray[i - 1] != undefined) {
            // $('#' + inputId).val(dataArray[i - 1]);
            input.value = dataArray[i - 1];
          }

        }


        input.placeholder = 'Enter serial No. ' + i;
        input.required = true; // Make input required

        const removeButton = document.createElement('button');
        removeButton.innerText = 'X';
        removeButton.onclick = function () {
          debugger;
          let bar = confirm('Are you sure, you want to delete this Serial No?');
          if (bar == false)
            return;
          fndelete(this);
          debugger;

        };

        textBoxContainer.appendChild(input);
        textBoxContainer.appendChild(removeButton);
        container.appendChild(textBoxContainer);
      }

    }

    document.addEventListener('DOMContentLoaded', function () {
      const TextQuantityInput = document.getElementById('<%= TextQuantity.ClientID %>');
        if (TextQuantityInput) {
          TextQuantityInput.addEventListener('input', updateTextBoxes);
        }

        // Optionally, handle form submission to validate all fields
        const form = document.getElementById('<%= Form.ClientID %>');
        form.addEventListener('submit', function (event) {
          const textBoxes = container.querySelectorAll('input[type="text"]');
          let valid = true;

          textBoxes.forEach(textBox => {
            if (textBox.value.trim() === '') {
              textBox.style.borderColor = 'red'; // Highlight invalid inputs
              valid = false;
            } else {
              textBox.style.borderColor = ''; // Reset border color if valid
            }
          });

          if (!valid) {
            event.preventDefault(); // Prevent form submission if any field is invalid
            alert('Please fill out all fields.');
          }
        });
      });
    function calculateTotal() {
      debugger;

      var rate = parseFloat(document.getElementById('<%= Textrate.ClientID %>').value) || 0;
        var quantity = parseFloat(document.getElementById('<%= TextQuantity.ClientID %>').value) || 0;


        var total = rate * quantity;


        document.getElementById('<%= Texttotal.ClientID %>').value = total.toFixed(2);
    }



    function fnGetSerialValue(Id) {
      debugger;
      $.ajax
        ({
          type: "POST",
          data: "{id:'" + Id + "'}",
          url: "computerPartsEntry.aspx/GetSerialValue",
          contentType: "application/json; charset=utf-8",
          dataType: "json",
          success: function (msg) {
            if (msg.d.length > 0) {
              debugger;

              let i = 0;
              debugger;
              var data = ""; var data1 = "";
              msg.d.forEach((element) => {
                debugger;
                const arr = element.split("_");
                if (i == 0) {
                  data = arr[0]; data1 = arr[1];
                }
                else {
                  data += "," + arr[0] + ""; data1 += "," + arr[1] + "";
                }

                $('#ctl00_ContentPlaceHolder1_TextQuantity' + (i + 1)).val(arr[1]);
                i++;
              });
              $('#<%= HiddenField1.ClientID %>').val(data);
                            $('#<%= HiddenField2.ClientID %>').val(data1);
                     
                        }

                   // else {
                    //    jAlert('No menu assigned. Please close the application', 'Warnning Message', function (r) {
                       // });
                   /// }
                },
                error: function () {

                    alert('Error occured in master.')
                }
            });
        }

function fndelete(obj) {
debugger;
           var Id=obj.offsetParent.firstChild.id;
             Id=Id.replace('ctl00_ContentPlaceHolder1_TextQuantity','');
                     const params = new URLSearchParams(window.location.search);
                     const name = params.get('AruID'); 
            $.ajax
            ({
                type: "POST",
                data: "{id:'" + Id + "',hiddvalue:'" +  $('#<%= HiddenField1.ClientID %>').val() + "',name:'" + name + "'}",
                url: "computerPartsEntry.aspx/delete",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                  debugger;
                    if (msg.d.length == 1) {
                   debugger;
                      window.location.reload(true);
                 
                        }
                    else {
                      window.location.reload(true);
                        jAlert('No menu assigned. Please close the application', 'Warnning Message', function (r) {
                        });
                    }
                },
                error: function () {

                    alert('Error occured in master.')
                }
            });
}
    function calculateWarrantyPeriod() {
      var purchaseDateStr = document.getElementById('<%= TextPurchaseDate.ClientID %>').value;
      var warrantyDateStr = document.getElementById('<%= TextWarrantyDate.ClientID %>').value;

      console.log('Purchase Date:', purchaseDateStr);
      console.log('Warranty Date:', warrantyDateStr);

      if (purchaseDateStr && warrantyDateStr) {
        var purchaseDateParts = purchaseDateStr.split('/');
        var warrantyDateParts = warrantyDateStr.split('/');

        console.log('Purchase Date Parts:', purchaseDateParts);
        console.log('Warranty Date Parts:', warrantyDateParts);

        if (purchaseDateParts.length === 3 && warrantyDateParts.length === 3) {
          var purchaseDate = new Date(purchaseDateParts[2], purchaseDateParts[1] - 1, purchaseDateParts[0]);
          var warrantyDate = new Date(warrantyDateParts[2], warrantyDateParts[1] - 1, warrantyDateParts[0]);

          console.log('Parsed Purchase Date:', purchaseDate);
          console.log('Parsed Warranty Date:', warrantyDate);

          // Calculate the number of months between the two dates
          var monthsDifference = (warrantyDate.getFullYear() - purchaseDate.getFullYear()) * 12 + warrantyDate.getMonth() - purchaseDate.getMonth();
          if (warrantyDate.getDate() < purchaseDate.getDate()) {
            monthsDifference--;
          }

          console.log('Months Difference:', monthsDifference);

          // Update the warranty period text box
          document.getElementById('<%= TextWarrantypriods.ClientID %>').value = monthsDifference;
                } else {
                    console.error('Date format is incorrect.');
                }
            }
        }

        function setupEventListeners() {
            var purchaseDateElement = document.getElementById('<%= TextPurchaseDate.ClientID %>');
      var warrantyDateElement = document.getElementById('<%= TextWarrantyDate.ClientID %>');

      // Attach event listeners
      purchaseDateElement.addEventListener('input', calculateWarrantyPeriod);
      warrantyDateElement.addEventListener('input', calculateWarrantyPeriod);
    }

    window.onload = function () {
      setupEventListeners();
      calculateWarrantyPeriod();  // Initial calculation on page load
    };

  </script>
  
</asp:Content>
