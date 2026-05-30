
<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AboutUs.aspx.cs" Inherits="Master_BoardMaster"  %>

   

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>

    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
     <style>
        #img1 {
            width: 100%;
            height: 100%;
            border: 1px dotted #1593c7;
            object-fit: cover;
        }

        #fileInput {
            display: none; /* Hide the default file input */
        }

        .upload-btn {
            padding: 6px 15px;
            background-color: #1593c7;
            color: white;
            border: none;
            cursor: pointer;
        }

        .upload-btn:hover {
            background-color: #1177a1;
        }
    </style>
    <script type="text/javascript" language="javascript">

        $(document).ready(function() {
            fnGetExistingDetails();
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#btnsubmit')[0].value = "Update";
             $('#txtaddress').focus();
//             $('#txtboardcode').focus();
//             $('#txtboardcode').bind('keyup', function(e) {
//                if($('#txtboardcode')[0].value!=""){
//                    if($('#txtboardcode')[0].value.length  >=1 ){
//                        fngetBoardCode($('#txtboardcode'));
//                    }
//                }
//            });
            //fnImagesave();
            $('#fileInput').on('change', function () {
                const file = this.files[0];
                if (!file) return;
                const reader = new FileReader();
                reader.onload = function (e) {
                    $('#img1').attr('src', e.target.result); 
                };
                reader.readAsDataURL(file);
                const formData = new FormData();
                formData.append("myfile", file);

                $.ajax({
                    url: 'FileHandler.ashx',
                    type: 'POST',
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function (response) {
                        debugger;
                        if (response.toLowerCase() == "success") {
                            const file = $('#fileInput')[0].files[0];
                            const filename = file.name;
                            const imagePath = "../Images/Student/" + filename;
                            $('#img1').attr('src', imagePath);
                            $('#HiddenPhoto').val(imagePath);
                            //alert("Upload successful!");
                        } else {
                            alert("Upload failed: " + response);
                        }
                    },
                    error: function () {
                        alert("Upload error.");
                    }
                });
            });
         });


        function fnImagesave() {
            debugger;
            var button = $('#img1'), interval;
            $.ajax_upload(button,
                {
                    action: 'FileHandler.ashx',
                    name: 'myfile',
                    onSubmit: function (file, ext) {
                    },
                    onComplete: function (file, response) {
                        button.removeClass('hover');
                        window.clearInterval(interval);
                        $('#img1').show();
                        $('#img1')[0].src = "../Images/Student/" + file;
                        $('#HiddenPhoto')[0].value = "../Images/Student/" + file;
                    }
                });
        }


        function fninsertBoard() {
            debugger;
            
            //fnImagesave();
                
            if (!$.trim($("#txtaddress").val())) {
                jAlert('Please enter the message', 'Information Message', function (r) {
                    $('#txtaddress').focus();
                });
                return;
            }



                var ListDetails = [
                $('#txtaddress')[0].value,
                $('input[name=radiobutton]:checked').val(),
           $('#HiddenPhoto')[0].value
                ];
                var jsonText = JSON.stringify({ ilist: ListDetails });

                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "AboutUs.aspx/InsertupdateBoardDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d == "-2") {
                                        jAlert('This message is already exists.', 'Information Message', function (r) {
                                            //$('#btnsubmit').prop('disabled', null);
                                            window.location.reload();
                                            $('#txtaddress').focus();
                                        });
                                    }
                                    else {
                                        switch ($('input[name=radiobutton]:checked').val()) {
                                            case "1":
                                                jAlert('Details inserted successfully.', 'Information Message', function (r) {
                                                    window.location.reload();
                                                    $('#txtaddress').focus();
                                                });
                                                break;
                                            case "2":
                                                jAlert('Details updated successfully.', 'Information Message', function (r) {
                                                    window.location.reload();
                                                    $('#txtaddress').focus();
                                                });
                                                break;
                                            default:
                                                jAlert('Details are not updated.', 'Information Message', function (r) {
                                                    $('#txtaddress').focus();
                                                });
                                                break;
                                        }
                                    }
                                }
                                else {
                                    jAlert('Error occured while inserting details', 'Error Message', function (r) {
                                        $('#txtaddress').focus();
                                    });
                                    return;
                                }
                            }
                            else {
                                jAlert('Error occured while inserting details', 'Error Message', function (r) {
                                    $('#txtaddress').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }


            function OnRadioClick(ratio) {
                debugger;
            $('#table1 input:text,textarea').each(function(index) 
            {
                var textbox = $(this)[0];
                textbox.value = "";
                //$('#img1')[0].src = "../Images/boy_100x100.jpg"
                $('#img1')[0].src = "../Images/Upload.png"
            });
                $('#HiddenPhoto')[0].value = "";
            if (ratio.value == "2") 
            {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
            }

        }

        function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "AboutUs.aspx/GetExistingBoardDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else if (msg.d == 0 || msg.d == "0" || msg.d <= 0) {
                        jAlert('Record not found.', 'Information Message', function (r) { $('#txtaddress').focus(); });
                    } 
//                    else {
//                        jAlert('Record not found.', 'Information Message', function (r) { $('#txtaddress').focus(); });
//                    }
                },
                error: function () {
                    jAlert('Loading Error.', 'Error Message', function (r) { $('#txtaddress').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;
            $('#txtaddress')[0].value = item.Code;
            if (item.Imagepath != null && item.Imagepath != "null" && item.Imagepath != "NULL" && item.Imagepath != "")
                $('#img1')[0].src = item.Imagepath;
            $('#HiddenPhoto')[0].value = item.Imagepath;
        }

        function ValidateAlpha(evt)
        {
            var keyCode = (evt.which) ? evt.which : evt.keyCode
            if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)
             
            return false;
                return true;
        }
      
    </script>
    <%--<input type="hidden" id="HiddenPhoto" enableviewstate="true" />--%>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       Mobile App >>About Us</span>
         <div class="header" style="text-align:center !important;padding-left:0px !important;">
    <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
        onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE<input type="radio" value="2"
            id="rbtexisting" class="inputRadio" checked="checked" name="radiobutton" style="display:none;" onclick="OnRadioClick(this);fnGetExistingDetails();" /><%--&nbsp;&nbsp;UPDATE--%>
    </div>
       <div class="form">
    <table class="data-table" id="table1">
 
       <tr>
        <td rowspan="12" style="width: 275px;" align="center">
            <!-- Image Preview --><span style="font-size:18px;"> Upload Building Photo<span style="color:red">*</span></span>
            <img id="img1" src="../Images/Upload.png" alt="Upload Preview" />
            <br/><br/>

            <!-- Hidden File Input -->
            <input type="file" id="fileInput" name="myfile" accept="image/*" />

            <!-- Custom Upload Button -->
            <button type="button" class="upload-btn" onclick="$('#fileInput').click()">Upload</button>

            <!-- Hidden Input to Store Path -->
            <input type="hidden" id="HiddenPhoto" name="HiddenPhoto" />
        </td>
    </tr>

        <tr>
         
            <td> <span style="font-size:18px;">About Us&nbsp;<span style="color:red">*</span></span>
                <textarea  id="txtaddress" placeholder="Write Something...."  cols="70" rows="10" style="width: 100%;height:336px;" ></textarea>
            </td>
        </tr>
             
        <tr>
            
            <td colspan="3" align="center">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertBoard();" />
                <%--<input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />--%>
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                <input class="button" id="btnexit" value="Exit" type="button" onclick="location.href='../Home/HomPg.aspx'"/>
            </td>
        </tr>
    </table>
    </div>
     <script type="text/javascript">
         textarea = document.querySelector("#txtaddress");
         textarea.addEventListener('input', autoResize, false);

         function autoResize() {
             this.style.height = 'auto';
             this.style.height = this.scrollHeight + 'px';
         }
    </script>
</asp:Content>