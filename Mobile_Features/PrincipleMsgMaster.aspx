
<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PrincipleMsgMaster.aspx.cs" Inherits="Master_BoardMaster"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script src="../Javascript/jquery-1.7.1.min.js"></script>
<link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <!-- Include this in <head> -->
<link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css" rel="stylesheet">

<script type="text/javascript">
    $(document).ready(function () {
        $('#table1').hide();
        $('#existingMessages').show();
        $('#rbtnew1').show();
        $('#rbtexisting1').hide();


        loadMessages();

    });

    function loadMessages() {
        $.ajax({
            type: "POST",
            url: "PrincipleMsgMaster.aspx/GetExistingBoardDetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (res) {

                var msgs = res.d;
                var html = "";
                for (var i = 0; i < msgs.length; i++) {
                    var m = msgs[i];
                    html +=
                        '<div class="row align-items-center border rounded shadow-sm p-3 mb-5" style="background-color: #fdfdfd;padding:2% 2% 2% 2%;">' +


                        '<div class="col-md-3 text-center">' +
                    '<img src="' + (m.Imagepath || "../Images/boy_100x100.jpg") + '" alt="Principal Photo" ' +
                        'style="width: 100%; max-width: 180px; height: auto; border-radius: 12px; border: 2px solid #0d6efd; object-fit: cover;" />' +
                        '</div>' +

                        '<div class="col-md-7">' +
                        '<p style="font-size: 16px; font-weight: 500; color: #333; text-align: justify; margin: 0; line-height: 1.6;">' +
                        '<span style="display: inline-block; border-left: 4px solid #0d6efd; padding-left: 10px;">' + m.Code + '</span>' +
                        '</p>' +
                        '</div>' +


                        '<div class="col-md-2 d-flex flex-column align-items-center gap-2">' +
                        '<div class="row align-items-center">' +
                        '<button type="button" class="btn btn-sm btn-outline-primary me-2" style="margin-left: 18px;" onclick="editMessage(' + m.Id + ')">' +
                        '<i class="bi bi-pencil-square"></i> Edit' +
                        '</button>' +
                        '<button type="button" class="btn btn-sm btn-outline-danger btndelete" style="display:none;margin-left: 21px;" onclick="deleteMessage(' + m.Id + ')">' +
                        '<i class="bi bi-trash"></i> Delete' +
                        '</button>' +
                        '</div>' +

                        '</div>' +

                        '</div>';




                }
                $("#messageList").html(html);
                var userName = document.getElementById("hdnUserName").value;
                console.log("Logged in user:", userName);
                if (userName.toLowerCase() === 'admin') {
                    $('.btndelete').show();
                } else {
                    $('.btndelete').hide();
                }
            },
            error: function () {
                alert("Failed to load messages");
            }
        });
    }

    function editMessage(id) {
        $.ajax({
            type: "POST",
            url: "PrincipleMsgMaster.aspx/GetMessageById",
            data: JSON.stringify({ id: id }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (res) {
                var m = res.d;
                if (!m) {
                    alert("No message found for this ID.");
                    return;
                }


                $("#txtaddress").val(m.Code || '');
                $("#img1").attr("src", m.Imagepath || "../Images/boy_100x100.jpg");
                $("#HiddenPhoto").val(m.Imagepath || '');
                $("#hiddenCode").val(m.Id);
                $("#btnsubmit").val("Update");

                $('#table1').show();
                $('#existingMessages').hide();


                $('html, body').animate({
                    scrollTop: $('#table1').offset().top
                }, 400);
            },
            error: function () {
                alert("Error fetching data for editing.");
            }
        });
    }



    function deleteMessage(id) {
        if (!confirm("Are you sure you want to delete this message?")) return;

        $.ajax({
            type: "POST",
            url: "PrincipleMsgMaster.aspx/DeleteBoardDetails",
            data: JSON.stringify({ id: id }),
            contentType: "application/json; charset=utf-8",
            success: function () {
                alert("Deleted successfully.");
                window.location.reload();
            },
            error: function () {
                alert("Failed to delete message");
            }
        });
    }




    function OnRadioClick(radio) {
        if (radio.value === "1") { // Create
            $('#table1').show();
            $('#rbtnew1').hide();
            $('#rbtexisting1').show();
            $('#existingMessages').hide();
            $("#txtaddress").val('');
            $("#img1").attr("src", "../Images/boy_100x100.jpg");
            $("#HiddenPhoto").val('');
            $("#hiddenCode").val('0');
            $("#btnsubmit").val("Submit");
        }
        else {
            $('#rbtnew1').show();
            $('#rbtexisting1').hide();
            $('#table1').hide();
            $('#existingMessages').show();
        }
    }

    function uploadImage(input) {
        debugger;
        var file = input.files[0];
        var formData = new FormData();
        formData.append("myfile", file);
        $.ajax({
            url: 'FileHandler.ashx',
            type: 'POST',
            data: formData,
            contentType: false,
            processData: false,
            success: function (fileName) {
                debugger;
                if (fileName != 'success') {
                    alert("Invalid file or upload failed.");
                    return;
                }           
                var imgPath = "../Images/Student/" + file.name;
                $("#img1").attr("src", imgPath + "?t=" + new Date().getTime());
                $("#HiddenPhoto").val(imgPath);
               <%-- var imgPath = "../Images/Student/" + '<%=Session["FileName"] %>';               
                $("#img1").attr("src", imgPath);
                $("#HiddenPhoto").val(imgPath);--%>
            },
            error: function () {
                alert("Image upload failed.");
            }
        });
    }

    
    function fninsertBoard() {
        var message = $("#txtaddress").val();
        var photo = $("#HiddenPhoto").val();
        var id = parseInt($("#hiddenCode").val(), 10);

        if (!message.trim()) {
            alert("Please enter the message");
            return;
        }

        $.ajax({
            type: "POST",
            url: "PrincipleMsgMaster.aspx/InsertupdateBoardDetails",
            data: JSON.stringify({ id: id, message: message, photoPath: photo }),
            contentType: "application/json; charset=utf-8",
            success: function (res) {
                if (res.d === "LimitReached") {
                    alert("Cannot create more than 4 messages.");
                    return;
                }
                alert("Operation successful.");
                window.location.reload(); // Clear form after save
            },
            error: function () {
                alert("Failed to save message");
            }
        });
    }
</script>
    <input type="hidden" id="hdnUserName" value='<%=Session["Name"] != null ? Session["Name"].ToString().Trim():""%>' />

<div class="card shadow-sm my-4">
  <h5 class="card-header text-end">
    <input type="radio" value="1" id="rbtnew" class="inputRadio btn-check" name="radiobutton" onclick="OnRadioClick(this);" style="margin-right: 5px; display:none" />
    <label for="rbtnew" id="rbtnew1" class="btn btn-primary btn-sm" style="font-size: 14px; border-radius: 5px !important; cursor: pointer;margin-left: 92%;">CREATE</label>
    <input type="radio" value="2" id="rbtexisting" class="inputRadio btn-check" name="radiobutton" checked="checked" onclick="OnRadioClick(this);" style="margin-right: 5px; display:none" />
    <label for="rbtexisting" id="rbtexisting1" class="btn btn-primary btn-sm" style="font-size: 14px; border-radius: 5px !important; cursor: pointer;margin-left: 92%;">UPDATE</label>
  </h5>
  <div class="card-body" id="table1">
   <div class="container mt-5">
  <div class="card shadow rounded-4 p-4" style="background-color: #fdfdfd;">
    <div class="row g-4 align-items-start">

  <!-- 📷 Image Upload Section -->
  <div class="col-md-4">
    <div class="d-flex align-items-center gap-3 p-3 border border-2 rounded-3" style="border-color: #1593c7;margin-left: 38%;">

      <!-- 👤 Image -->
      <div>
        <img id="img1" src="../Images/boy_100x100.jpg" alt="Principal Photo"
          style="width: 200px; height: 200px; border-radius: 10%; object-fit: cover; border: 3px solid #1593c7;margin: 33px 0px 21px 21px;" />
      </div>

      <!-- 📤 Symbol-based Upload Button -->
     <div class="d-flex flex-column align-items-start gap-2 w-100" style="margin-left: 26px;">

  <!-- Hidden File Input -->
  <!-- Hidden File Input -->
<input type="file" id="fileInput" onchange="uploadImage(this)" style="display:none" />

<!-- Icon-only Button as Trigger -->



  <!-- Upload Button with Icon and Hover Animation -->
  <label for="fileInput" class="btn btn-light border border-1 shadow-sm px-3 py-2 d-flex align-items-center gap-2 rounded-3 upload-btn">
    <i class="bi bi-cloud-arrow-up-fill fs-5 text-primary" ></i>
    <span class="fw-semibold text-dark" style="font-size:large;">Upload Photo Here</span>
  </label>

  <!-- Hidden Inputs -->
  <input type="hidden" id="HiddenPhoto" />
  <input type="hidden" id="hiddenCode" value="0" />

  <!-- Helper Text with Tooltip -->

</div>

    </div>
  </div>

  <!-- 📝 Message Input Section -->
  <div class="col-md-8">
  <div class="card shadow-sm border-0 rounded-4 p-4 h-100">
    
    <!-- 📝 Heading -->
    <h5 class="card-title mb-3 text-primary fw-bold d-flex align-items-center gap-2">
      <i class="bi bi-chat-text-fill"></i> Principal's Message
    </h5>

    <!-- 🖊️ Message Label -->
    <label for="txtaddress" class="form-label fw-semibold text-secondary">
      Enter your message <span class="text-danger">*</span>
    </label>

    <!-- 📄 Textarea -->
    <textarea id="txtaddress" class="form-control shadow-sm rounded-3 px-3 py-2" 
              placeholder="Write your message here..." 
              rows="8" style="resize: none;"></textarea>

    <!-- 🛈 Helper Text -->
    <small class="text-muted mt-2 d-block">Please write a message that will appear on the Principal’s message board.</small>
    
  </div>
</div>


</div>


    <!-- 🔘 Action Buttons -->
    <div class="text-center mt-4">
      <button class="btn btn-success px-4 me-2" id="btnsubmit" onclick="fninsertBoard();">
        <i class="bi bi-check-circle"></i> Submit
      </button>
      <button class="btn btn-danger px-4 me-2" id="btnclear" onclick="OnRadioClick($('#rbtnew')[0]);">
        <i class="bi bi-x-circle"></i> Clear
      </button>
      <button class="btn btn-secondary px-4" id="btnexit" onclick="location.href='../Home/HomPg.aspx'">
        <i class="bi bi-box-arrow-left"></i> Exit
      </button>
    </div>
  </div>
</div>

</div>


<div id="existingMessages" class="container my-5">
    <div class="card border-0 shadow-lg rounded-4">
        <div class="card-header bg-gradient text-white rounded-top-4 d-flex " 
     style="background: linear-gradient(90deg, #0d6efd, #0b5ed7); height: 40px;">
    <h3 class="mb-0 fw-semibold fs-4" style="text-align:center;color:white;">
        <i class="bi bi-person-lines-fill me-2 fs-3" style="color:white"></i>&nbsp;&nbsp;&nbsp;&nbsp;
        Principal’s Messages
    </h3>
</div>
        <div class="card-body py-4 px-5" id="messageList" style="background-color: #f8f9fa; border-radius: 0 0 1.5rem 1.5rem;">
            <!-- Messages will be dynamically loaded here -->
        </div>
    </div>
</div>

    <style>
            .message-card:hover {
        transform: scale(1.02);
        transition: 0.3s ease;
        box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
    }
    #existingMessages .card {
        border-radius: 10px;
    }
    #messageList .btn {
        font-size: 14px;
        padding: 6px 12px;
    }
      .upload-icon {
    width: 56px;
    height: 56px;
    transition: all 0.3s ease;
  }

  .upload-icon:hover {
    background-color: #f0f8ff;
    border-color: #1593c7;
    box-shadow: 0 0 8px rgba(21, 147, 199, 0.3);
    color: #1593c7;
  }

  .upload-icon i {
    transition: transform 0.2s ease;
  }

  .upload-icon:hover i {
    transform: scale(1.15);
  }
</style>

</asp:Content>