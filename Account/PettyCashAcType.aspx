<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PettyCashAcType.aspx.cs" Inherits="Account_PettyCashAcType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(function () {


            $('#txtAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });


            $("#txtPettyCash").focus();


            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


        });


//        var Access = '<%= Session["Access"] %>';
        //        if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")





        function radioClick(control) {
            if (control.value == "1") {
                $("#table1").show();
                $("#table2").hide();
                $('#btnSubmit').html("Submit");
                $("#txtPettyCash")[0].value = "";
                $("#txtPettyCash").focus();
                $('#btnSubmit').prop('disabled', false);
                //$('#imgLogo, #imgQr, #imgBar').hide();

            }
            else {
                $("#table1").hide();
                DisplayAccountInformation("0");
                $("#table2").show();
            }
        }


        //function fnImagesave(image, Id, st) {
        //    debugger;
        //    var fileUpload = $(image).get(0);

        //    var imgpath = fileUpload;
        //    var img = imgpath.files[0].size;
        //    var imgsize = img / 1024;
        //    debugger;


        //    var files = fileUpload.files;
        //    var imags = files[0].name;
        //    var data = new FormData();
        //    for (var i = 0; i < files.length; i++) {
        //        //data.append(files[i].name, files[i]);
        //        data.append(files[i].name, files[i]);
        //    }

        //    $.ajax({

        //        url: "FileHandler.ashx",
        //        type: "POST",
        //        data: data,
        //        contentType: false,
        //        processData: false,
        //        success: function (file, response) {
        //            debugger;
        //            //                    alert(image.files[0].name);
        //            //if (file != "Error") {
        //            //    $(image)[0].src = "../Images/Student/" + files[0].name;
        //            //    //  $(image).css('display', 'none', 'background-color', 'yellow');
        //            //    if (Id == "1") {
        //            //        $('#HiddenPhoto')[0].value = "../Images/Student/" + files[0].name;
        //            //    }
        //            //    else if (Id == "2") {
        //            //        $('#HiddenPhoto1')[0].value = "../Images/Student/" + files[0].name;
        //            //    }
        //            //    else if (Id == "3") {
        //            //        $('#HiddenPhoto2')[0].value = "../Images/Student/" + files[0].name;
        //            //    }


        //            //    //  fnInsertImage(Id);
        //            //}
        //            if (file != "Error") {
        //                var newPath = "../Images/Student/" + files[0].name;

        //                if (Id == "1") {
        //                    $('#HiddenPhoto')[0].value = newPath;
        //                    $('#imgLogo').attr('src', newPath);
        //                }
        //                else if (Id == "2") {
        //                    $('#HiddenPhoto1')[0].value = newPath;
        //                    $('#imgQr').attr('src', newPath);
        //                }
        //                else if (Id == "3") {
        //                    $('#HiddenPhoto2')[0].value = newPath;
        //                    $('#imgBar').attr('src', newPath);
        //                }
        //            }

        //            if (file == "Error") {
        //                alert("Photo is already inserted");
        //            }
        //        },
        //        error: function (err) {
        //            alert(err.statusText)
        //        }
        //    });
        //}

        function fnImagesave(image, Id, st) {
            debugger;
            var fileUpload = $(image).get(0);
            var files = fileUpload.files;
            if (files.length == 0) return;

            // 🔹 Instant preview using FileReader
            var reader = new FileReader();
            reader.onload = function (e) {
                var previewPath = e.target.result; // base64 for preview
                if (Id == "1") $('#imgLogo').attr('src', previewPath).show();
                else if (Id == "2") $('#imgQr').attr('src', previewPath).show();
                else if (Id == "3") $('#imgBar').attr('src', previewPath).show();
            };
            reader.readAsDataURL(files[0]);

            // 🔹 Original upload logic remains unchanged
            var imgpath = fileUpload;
            var img = imgpath.files[0].size;
            var imgsize = img / 1024;
            debugger;

            var imags = files[0].name;
            var data = new FormData();
            for (var i = 0; i < files.length; i++) {
                data.append(files[i].name, files[i]);
            }

            $.ajax({
                url: "FileHandler.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                success: function (file, response) {
                    debugger;
                    if (file != "Error") {
                        var newPath = "../Images/Student/" + files[0].name;

                        if (Id == "1") {
                            $('#HiddenPhoto')[0].value = newPath;
                            $('#imgLogo').attr('src', newPath);
                        } else if (Id == "2") {
                            $('#HiddenPhoto1')[0].value = newPath;
                            $('#imgQr').attr('src', newPath);
                        } else if (Id == "3") {
                            $('#HiddenPhoto2')[0].value = newPath;
                            $('#imgBar').attr('src', newPath);
                        }
                    }

                    if (file == "Error") {
                        alert("Photo is already inserted");
                    }
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
        }












        function fnInsert() {
            debugger;

            // ✅ Check required fields
            if (!$("#txtPettyCash").val().trim()) {
                jAlert("Please enter Account Holder Name", "Information Message", function () {
                    $("#txtPettyCash").focus();
                });
                return; // stop execution
            }

            if (!$("#txtAmount").val().trim()) {
                jAlert("Please enter Cash In Hand amount", "Information Message", function () {
                    $("#txtAmount").focus();
                });
                return; // stop execution
            }

            if (!$("#txtUpiId").val().trim()) {
                jAlert("Please enter UPI ID", "Information Message", function () {
                    $("#txtUpiId").focus();
                });
                return;
            }

            if (!$("#txtPanCard").val().trim()) {
                jAlert("Please enter PAN Card Number", "Information Message", function () {
                    $("#txtPanCard").focus();
                });
                return; // stop execution
            }

            if (!$("#txtaddress").val().trim()) {
                jAlert("Please enter Address", "Information Message", function () {
                    $("#txtaddress").focus();
                });
                return; // stop execution
            }                                          
            if ($('#imgLogo').attr('src') == "../Images/Student/NoPhoto.jpg" || $('#imgLogo').attr('src') == "" || $('#imgLogo').attr('src') == null) {
                jAlert("Please Upload Company Logo", "Information Message", function () {
                    $("#Logo").focus();
                });
                return; // stop execution
            }
            
            // ✅ Disable button only after validation
            $('#btnSubmit').prop('disabled', true);

            var ListItem = [
                $("#txtPettyCash").val(),            //0
                $('input[name=radio]:checked').val(),//1
                $("#txtAmount").val(),                //2
                $("#hiddenhandicapid").val(),         //3
                $("#txtdate").val(),                  //4
                $("#txtaddress").val(),               //5
                $('#HiddenPhoto').val(),              //6
                $('#HiddenPhoto1').val(),             //7
                $('#HiddenPhoto2').val(),             //8
                $("#txtPanCard").val(),               //9
                $("#txtUpiId").val()                  //10 
            ];


            debugger;
            var jsonText = JSON.stringify({ ilist: ListItem });

            $.ajax({
                type: "POST",
                url: "PettyCashAcType.aspx/NewPettyCashEntry",
                data: jsonText,
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    debugger;
                    if (data.d == "100") {
                        jAlert("Record Inserted Successfully", "Information Message", function (r) {
                            window.location.reload();
                        });
                    }
                    else if (data.d == "-10") {
                        jAlert("Record Already Exists", "Information Message");
                    }
                    else if (data.d == "110") {
                        jAlert("Record Updated  Successfully", "Information Message", function (r) {

                            $('#btnSubmit').prop('disabled', 'disabled');
                            $("#txtPettyCash")[0].value = "";
                            $("#txtAmount")[0].value = "";
                            $("#txtdate")[0].value = "";
                            window.location.reload();
                        });

                    }
                    else if (data.d == "-20") {
                        jAlert("Record Not Updated ", "Information Message");
                        $("#rbtaddition").attr("checked", "checked");
                        $("#txtPettyCash")[0].value = "";
                        $("#txtAmount")[0].value = "";
                        $("#txtPettyCash").focus();
                    }
                },
                error: function (r) {
                    jAlert("Error Description", "Information Message", r);
                }
            });

        }




        function DisplayAccountInformation1(Id) {
            debugger;
            jConfirm('Edit Type?', 'Confirm Action', function (r) {
                if (r) {
                    DisplayAccountInformation(Id);
                }
                else if (dtadmission == "2") {
                    jConfirm('you can not Edit Type?', 'Confirm Action', function (r) {

                    });
                }
            });
        }

        //function DisplayAccountInformation(ID) {
        //    debugger;
        //    $.ajax({
        //        type: "POST",
        //        data: "{ID:'" + ID + "'}",
        //        dataType: "json",
        //        contentType: "application/json; charset=utf-8",
        //        url: "PettyCashAcType.aspx/DisplayAccountInformation",
        //        success: function (msg) {
        //            if (msg.d.length > 0) {
        //                debugger;


        //                if (ID == "0") {
        //                    $("#table2 tr:not(:first)").remove();
        //                    $.each(msg.d, function (index, item) {
        //                        $('#table2').append("<tr><td style='font-weight:bold;'>" + parseInt(index + 1) + "</td><td style='font-weight:bold; text-transform: capitalize;'>" + item.Name + "</td><td style='font-weight:bold; text-transform: capitalize; text-align:right;'>" + item.FatherName + "</td><td><button class='btn btn-info text-capitalize'  type='button' id='#btn" + item.ID + "' onclick=DisplayAccountInformation1(" + item.ID + ")>update</button></td><td><button class='btn btn-danger text-capitalize' type='button' id='#btn" + item.ID + "' onclick=fndeletebatch1(" + item.ID + ")>Delete</button></td></tr>");
        //                    });
        //                }
        //                else if (msg.d[0].ID == "566") {
        //                    jAlert("you can not Edit", "Information Message");
        //                }

        //                else {
        //                    $('#table1').show();
        //                    $('#table2').hide();
        //                    $('#btnSubmit').html("Update");
        //                    $('#txtPettyCash')[0].value = msg.d[0].Name;
        //                    $('#txtAmount')[0].value = msg.d[0].FatherName;
        //                    $('#txtdate')[0].value = msg.d[0].BirthDate;
        //                    $('#hiddenhandicapid')[0].value = msg.d[0].ID;





        //                    $('#txtaddress')[0].value = msg.d[0].Address;
        //                    $('#HiddenPhoto')[0].value = msg.d[0].Imagepath;
        //                    $('#HiddenPhoto1')[0].value = msg.d[0].ImagepathF;
        //                    $('#HiddenPhoto2')[0].value = msg.d[0].ImagepathM;
        //                    // Show images (with fallback to NoPhoto.jpg)
        //                    var logoPath = msg.d[0].Imagepath && msg.d[0].Imagepath.trim() !== "" ? msg.d[0].Imagepath : "../Images/Student/NoPhoto.jpg";
        //                    var qrPath = msg.d[0].ImagepathF && msg.d[0].ImagepathF.trim() !== "" ? msg.d[0].ImagepathF : "../Images/Student/NoPhoto.jpg";
        //                    var barPath = msg.d[0].ImagepathM && msg.d[0].ImagepathM.trim() !== "" ? msg.d[0].ImagepathM : "../Images/Student/NoPhoto.jpg";

        //                    $('#imgLogo').attr('src', logoPath);
        //                    $('#imgQr').attr('src', qrPath);
        //                    $('#imgBar').attr('src', barPath);
        //                    $('#imgLogo, #imgQr, #imgBar').show();

        //                }
        //            }
        //        },
        //        error: function (r) {

        //        }

        //    });
        //}

        function DisplayAccountInformation(ID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID:'" + ID + "'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                url: "PettyCashAcType.aspx/DisplayAccountInformation",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;

                        if (ID == "0") {
                            $("#table2 tr:not(:first)").remove();
                            $.each(msg.d, function (index, item) {
                                $('#table2').append("<tr><td style='font-weight:bold;'>" + parseInt(index + 1) + "</td><td style='font-weight:bold; text-transform: capitalize;'>" + item.Name + "</td><td style='font-weight:bold; text-transform: capitalize; text-align:right;'>" + item.FatherName + "</td><td><button class='btn btn-info text-capitalize' type='button' id='#btn" + item.ID + "' onclick=DisplayAccountInformation1(" + item.ID + ")>update</button></td><td><button class='btn btn-danger text-capitalize' type='button' id='#btn" + item.ID + "' onclick=fndeletebatch1(" + item.ID + ")>Delete</button></td></tr>");
                            });
                        }
                        else if (msg.d[0].ID == "566") {
                            jAlert("you can not Edit", "Information Message");
                        }
                        else {
                            $('#table1').show();
                            $('#table2').hide();
                            $('#btnSubmit').html("Update");
                            $('#txtPettyCash')[0].value = msg.d[0].Name;
                            $('#txtAmount')[0].value = msg.d[0].FatherName;
                            $('#txtdate')[0].value = msg.d[0].BirthDate;
                            $('#hiddenhandicapid')[0].value = msg.d[0].ID;
                            $('#txtaddress')[0].value = msg.d[0].Address;

                            $('#HiddenPhoto')[0].value = msg.d[0].Imagepath;
                            $('#HiddenPhoto1')[0].value = msg.d[0].ImagepathF;
                            $('#HiddenPhoto2')[0].value = msg.d[0].ImagepathM;
                            $('#txtPanCard')[0].value = msg.d[0].AadharNo;
                            $('#txtUpiId')[0].value = msg.d[0].Uid;

                            //// ✅ Helper to validate if path looks like a real image
                            function isValidImagePath(path) {
                                if (!path || path.trim() === "") return false;
                                return /\.(jpg|jpeg|png|gif|bmp|webp)$/i.test(path.trim());
                            }

                            // ✅ Choose proper or default image
                            var logoPath = isValidImagePath(msg.d[0].Imagepath)
                                ? msg.d[0].Imagepath
                                : "../Images/Student/NoPhoto.jpg";

                            var qrPath = isValidImagePath(msg.d[0].ImagepathF)
                                ? msg.d[0].ImagepathF
                                : "../Images/Student/NoPhoto.jpg";

                            var barPath = isValidImagePath(msg.d[0].ImagepathM)
                                ? msg.d[0].ImagepathM
                                : "../Images/Student/NoPhoto.jpg";

                            // ✅ Display the images
                            $('#imgLogo').attr('src', logoPath);
                            $('#imgQr').attr('src', qrPath);
                            $('#imgBar').attr('src', barPath);
                            $('#imgLogo, #imgQr, #imgBar').show();



                        }
                    }
                },
                error: function (r) {
                    console.log("Error fetching account info:", r);
                }
            });
        }


        function fndeletebatch1(Id) {
            debugger;
            jConfirm('You Want To Delete This Type?', 'Confirm Action', function (r) {
                if (r) {
                    fndeletebatch(Id);
                }
            });
        }
        function fndeletebatch(Id) {
            debugger;
            $.ajax(
                {
                    type: "POST",
                    url: "PettyCashAcType.aspx/Deletebatch",
                    data: "{Id:'" + Id + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        jAlert('Type deleted successfully', 'Record deleted', function (r) {
                            window.location.reload();
                        });
                        if (msg.d[0].ID == "66") {
                            jAlert("you can't deleted", "Information Message");
                        }
                    },
                    error: function (msg) {
                        jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                    }
                });
        }

    </script>
    <input type="hidden" value="Account" class="pageHead" />

    <input type="hidden" value="photo" id="HiddenPhoto" />
    <input type="hidden" value="photo" id="HiddenPhoto1" />
    <input type="hidden" value="photo" id="HiddenPhoto2" />

    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">Account >> Account Holder Name</span>
    <center>
    <div class="header" style="text-align:center;width:100% !important;padding-left:0px;">
        
        <label for="rbtaddition">
            <input type="radio" value="1" name="radio" id="rbtaddition" checked="checked" onclick="radioClick(this)" />&nbsp;ADD</label>
        <label for="rbtupdation">
            <input type="radio" value="2" name="radio" id="rbtupdation" onclick="radioClick(this)" />&nbsp;UPDATE</label>
    </div></center>




    <div>
        <input type="hidden" id="hiddenhandicapid" value="0" />
        <table class="data-table" id="table1" align="center" style="width: 100%;text-align:end;">

            <tr>
                <td class="col-lg-2" style="height: 53px; width: 0%">&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;
                    <label for="txtdate" align="center">
                        Opening Date</label>
                </td>
                <td class="col-lg-2" style="height: 53px" colspan='2'>
                    <input type="text" placeholder="DD/MM/YYYY" class="form-control nalinee dateInput" style="width: 150px;" id="txtdate" />
                </td>
            </tr>
            <tr>
                <td class="col-lg-2" style="height: 53px; width: 0%">&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;
                    <label for="txtPettyCash" align="center">
                        Account Holder Name</label>
                </td>
                <td class="col-lg-2" style="height: 53px" colspan='2'>
                    <input type="text" class="form-control" id="txtPettyCash" style="width: 30%;" />
                </td>
            </tr>
            <tr>
                <td class="col-lg-2" style="height: 53px; width: 0%">&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;
        <label for="txtUpiId" align="center">UPI ID</label>
                </td>
                <td class="col-lg-2" style="height: 53px" colspan="2">
                    <input type="text" class="form-control" id="txtUpiId" style="width: 30%;" />
                </td>
            </tr>
            <tr>
                <td class="col-lg-2" style="height: 53px; width: 0%">&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;
                    <label for="txtPanCard" align="center">PAN Card No</label>
                </td>
                <td class="col-lg-2" style="height: 53px" colspan="2">
                    <input type="text" class="form-control" id="txtPanCard" style="width: 30%;" maxlength="10"/>
                </td>
            </tr>

            <tr>
                <td class="col-lg-2" style="height: 53px; width: 0%">&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;
                    <label for="txtAmount" align="center">
                        Cash In Hand</label>
                </td>
                <td class="col-lg-2" style="height: 53px" colspan='2'>
                    <input type="text" class="form-control" id="txtAmount" style="width: 30%;"  onkeydown="fnNumericvalidation1(this);" />
                </td>
            </tr>

            <tr>
                <td class="col-lg-2" style="height: 53px; width: 0%">&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;
                    <label for="txtaddress" align="center">
                        Address</label>
                </td>
                <td class="col-lg-2" style="height: 53px;text-align:left" colspan='2'>
                    <textarea id="txtaddress" name="w3review" rows="3" style="width: 30%;">
                    </textarea>
                </td>
            </tr>


            <%--  <tr>
                <td class="col-lg-2" style="height: 53px; width:0%">
                  <label for="Logo"  >Company Logo</label>
               <input type="file" id="Logo" name="filename" onchange = 'fnImagesave(this,1,1)' >
                </td> 

                 <td class="col-lg-2" style="height: 53px; width:0%">
                    <label for="QRCode" >QRCode Scanner</label>
               <input type="file" id="QrCode" name="filename" onchange = 'fnImagesave(this,2,2)'>
               </td>

              <td class="col-lg-2" style="height: 53px; width:0%">
                    <label for="BarCode" >BarCode Scanner</label>
               <input type="file" id="BarCode" name="filename" onchange = 'fnImagesave(this,3,3)'>
               </td>
            </tr>--%>
            <tr>
               <td class="col-lg-2" style="height: 53px; width: 0%; text-align: left;">
    <label for="Logo">Company Logo</label>
    <input type="file" id="Logo" name="filename" accept="image/*" onchange='fnImagesave(this,1,1)'>
    <br />
    <img id="imgLogo" src="../Images/Student/NoPhoto.jpg" width="80" height="80"
         style="border: 1px solid #ccc; margin-top: 5px; display: none;">
</td>


                <td class="col-lg-2" style="height: 53px; width: 0%;text-align:left;">
                    <label for="QRCode">QRCode Scanner</label>
                    <input type="file" id="QrCode" name="filename" onchange='fnImagesave(this,2,2)'>
                    <br />
                    <img id="imgQr" src="../Images/Student/NoPhoto.jpg" width="80" height="80"
                        style="border: 1px solid #ccc; margin-top: 5px; display: none;">
                </td>

                <td class="col-lg-2" style="height: 53px; width: 0%;text-align:left;">
                    <label for="BarCode">BarCode Scanner</label>
                    <input type="file" id="BarCode" name="filename" onchange='fnImagesave(this,3,3)'>
                    <br />
                    <img id="imgBar" src="../Images/Student/NoPhoto.jpg" width="80" height="80"
                        style="border: 1px solid #ccc; margin-top: 5px; display: none;">
                </td>
            </tr>

            <tr>
                &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;<td colspan="2" align="center">&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;
                    <button type="button" id="btnSubmit" class="btn btn-primary text-capitalize" onclick="fnInsert();">
                        submit</button>
                    <button type="button" id="btnclear" class="btn btn-danger text-capitalize" onclick="window.location.reload();">
                        clear</button>
                    <button type="button" id="btnexit" class="btn btn-primary text-capitalize" onclick="window.href=../Home/HomeDashboard">
                        exit</button>

                </td>
            </tr>
        </table>
        <table class="data-table" id="table2" align="center" style="width: 70%; display: none;">
            <tr>
                <td class="col-lg-1" style="color: blue; font-weight: bold; width: 1%;">SR.
                </td>
                <td class="col-lg-2" style="color: blue; font-weight: bold;">TYPE
                </td>

                <td class="col-lg-2" style="color: blue; font-weight: bold; text-align: center; width: 4%; text-align: center;">AMOUNT
                </td>
                <td class="col-lg-1" style="color: blue; font-weight: bold; width: 3%;">UPDATE
                </td>
                <td class="col-lg-1" style="color: blue; font-weight: bold; width: 3%;">DELETE
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
