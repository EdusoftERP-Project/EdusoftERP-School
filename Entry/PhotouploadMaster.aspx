<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PhotouploadMaster.aspx.cs" Inherits="Master_PhotouploadMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {
            $("#autocompleteTable").hide();
            fngetbatchcode("1");
            $('#ddlbatch').focus();
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
            fnAccessApply(Controlarr);
            $('#ddlbatch').bind('change', function () {
                $('#ddlclass').val("0");
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtapplicant').bind('keydown', function (e) {
                if ($('#txtapplicant')[0].value > "0" && $('#txtapplicant')[0].value != "")
                    fngetStudentCode($('#txtapplicant')[0].value);
            });
        });

        function changedImage(image, Id, st) {
            var Imagepath = "";
            if (st == 1) {
                Imagepath = image.files[0].name;
                if (image.files && image.files[0]) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        $('#img_' + Id).attr('src', e.target.result);

                    };
                    reader.readAsDataURL(image.files[0]);
                    $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                    fnSetImageid(Id, Imagepath);
                }
            }
        }
        function fnSetImage(Id) {
            //$("#img_" + Id).attr("src", "../Images/boy_100x100.jpg");
            //            $('#img' + Id).on('click', function () {
            //                debugger;
            //                $("#image" + Id).trigger("click");
            //            });
            $("#img_" + Id).on('click', function () {

                $("#image_" + Id).trigger("click");
            });
        }
        //function fnImagesave(image, Id, st) {
        //    debugger;
        //    var fileUpload = $("#image_" + Id).get(0);

        //    var imgpath = fileUpload;
        //    var img = imgpath.files[0].size;
        //    var imgsize = img / 1024;
        //    debugger;
        //    var files = fileUpload.files;
        //    var imags = files[0].name;
        //    var data = new FormData();
        //    for (var i = 0; i < files.length; i++) {
        //        data.append(files[i].name, files[i]);
        //    }

        //    $.ajax({
        //        url: "FileUploadHandler.ashx",
        //        type: "POST",
        //        data: data,
        //        contentType: false,
        //        processData: false,
        //        success: function (file, response) {
        //            debugger;
        //            //                    alert(image.files[0].name);
        //            if (file != "Error") {
        //                $("#img_" + Id)[0].src = "../Images/Student/" + file;
        //                $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
        //                $('#HiddenPhoto')[0].value = "../Images/Student/" + file;

        //                fnInsertImage(Id);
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
            var fileUpload = $("#image_" + Id).get(0);
            var file = fileUpload.files[0];

            if (!file.type.startsWith("image/")) {
                alert("Please upload a valid image.");
                return;
            }

            var reader = new FileReader();
            reader.onload = function (e) {
                var img = new Image();
                img.onload = function () {
                    var canvas = document.createElement("canvas");
                    var ctx = canvas.getContext("2d");

                    var MAX_WIDTH = 800;
                    var MAX_HEIGHT = 800;
                    var width = img.width;
                    var height = img.height;

                    // Resize image proportionally if needed
                    if (width > height) {
                        if (width > MAX_WIDTH) {
                            height *= MAX_WIDTH / width;
                            width = MAX_WIDTH;
                        }
                    } else {
                        if (height > MAX_HEIGHT) {
                            width *= MAX_HEIGHT / height;
                            height = MAX_HEIGHT;
                        }
                    }

                    canvas.width = width;
                    canvas.height = height;
                    ctx.drawImage(img, 0, 0, width, height);

                    // Compress to under 100 KB
                    let quality = 0.9;
                    function tryCompress() {
                        let base64 = canvas.toDataURL("image/jpeg", quality);
                        let estimatedSizeKB = Math.round((base64.length * (3 / 4)) / 1024);

                        if (estimatedSizeKB > 100 && quality > 0.1) {
                            quality -= 0.1;
                            tryCompress();
                        } else {
                            uploadCompressedImage(base64, Id);
                        }
                    }
                    tryCompress();
                };
                img.src = e.target.result;
            };
            reader.readAsDataURL(file);
        }

        function uploadCompressedImage(base64Image, Id) {
            // Convert base64 to Blob
            function dataURLtoBlob(dataurl) {
                var arr = dataurl.split(',');
                var mime = arr[0].match(/:(.*?);/)[1];
                var bstr = atob(arr[1]);
                var n = bstr.length;
                var u8arr = new Uint8Array(n);
                while (n--) {
                    u8arr[n] = bstr.charCodeAt(n);
                }
                return new Blob([u8arr], { type: mime });
            }

            var blob = dataURLtoBlob(base64Image);

            // ✅ Use only numeric ID as filename (e.g., 9922164.jpg)
            var onlyId = Id.toString().replace(/\D/g, '');
            var filename = onlyId ;

            var data = new FormData();
            data.append("file", blob, filename);

            $.ajax({
                url: "FileUploadHandler.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                success: function (file, response) {
                    if (file !== "Error") {
                        //$("#img_" + Id)[0].src = "../Images/Student/" + file;
                        $("#img_" + Id)[0].src = "../Images/Student/" + file + "?t=" + new Date().getTime();
                        $('#image_' + Id).css({ 'display': 'none', 'background-color': 'yellow' });
                        $('#HiddenPhoto')[0].value = "../Images/Student/" + file;
                        fnInsertImage(Id);
                    } else {
                        alert("Photo is already inserted");
                    }
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
        }




        function fnInsertImage(Id) {
            if ($('#HiddenPhoto')[0].value == "") {
                jAlert('Please select Image', 'Alert!', function (r) {
                    $('#txtbatchno').focus();
                });
                return;
            }
            var ListDetails =
             [
             Id,
             $('#HiddenPhoto')[0].value
             ];
            $('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax
            ({
                type: "POST",
                data: jsonText,
                url: "PhotouploadMaster.aspx/InsertupdateDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d !== "Error" && msg.d !== "") {
                        switch (msg.d) {
                            case "100":                             
                                jAlert('Image inserted.', 'Alert!', function () {                                   
                                    $("#img_" + Id).attr("src", $('#HiddenPhoto').val() + '?t=' + new Date().getTime());
                                    $('#image_' + Id).hide().css('background-color', 'yellow');
                                    $('#HiddenPhoto').val("");
                                });
                                break;

                            case "50":
                                jAlert('Error occurred while inserting Image.', 'Alert!');
                                break;
                        }
                    }

                    else {
                        jAlert('Error occured', 'Alert!', function (r) {
                        });
                        return;
                    }

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Alert!', function (r) {
                    });
                    return;
                }
            });
        }
        function fngetStudentCode(control) {
            $.ajax
		({
		    type: "POST",
		    url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
		    data: "{isCondition:16,surname:'" + control + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        $($('#txtapplicant')).autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
				        return false;
				    }
				});
		    },
		    error: function (msg) {
		        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
		        });
		        return;
		    }
		});
        }
        function fngetdata() {
            if ($('#txtapplicant')[0].value.toLowerCase() == "yyy") {
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select section', 'Alert!', function (r) {
                        $('#ddlbatch').focus();

                    });
                    return;
                }
                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select standard', 'Alert!', function (r) {
                        $('#ddlclass').focus();

                    });
                    return;
                }
               if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select standard', 'Alert!', function (r) {
                        $('#ddlclass').focus();

                    });
                    return;
                }
                if ($('#txtapplicant')[0].value == "") {
                    jAlert('Please enter student Code', 'Alert!', function (r) {
                        $('#txtapplicant')[0].value = "YYY";
                    });
                    return;
                }
                $("#autocompleteTable").show();
            }
            $("#autocompleteTable").show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',Radio:'" + $('input[name=radiobutton]:checked').val() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "PhotouploadMaster.aspx/GetStudentdetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                deleteRow('autocompleteTable');
                                $("#autocompleteTable").show();
                                addTableRow('#autocompleteTable', msg);
                                $('#btndownload').attr('disabled', null);
                                //$('#btnsubmit').attr('disabled', true);
                                $('#btnview').attr('disabled', null);
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Alert!', function (r) {
                                    $('#ddlbatch').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function addTableRow(jQtable, msg) {
            deleteRow('autocompleteTable');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:7%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += msg.d[z].RollNumber; //$("#ddlclass")[0].value;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
//                            case 1:
//                                tds += "<td style='width:10%;'align='left' >";
//                                tds += msg.d[z].ReceiptNo;
//                                tds += "</td>";
//                                break;
                      
                         
                        
                            //                            case 5:             
                            //                                tds += "<td style='width:15%;'align='center' >";             
                            //                                var Access = '<%= Session["Access"] %>';             
                            //                                var username = '<%= Session["UserName"] %>'             

                            //                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")             
                            //                                    tds += "<a href='#' id='img1' onclick='fnImagesave(" + msg.d[z].StudentCode + ")' class='btn btn-info btn-xs'><b>Upload</b>&emsp;<span class='glyphicon glyphicon-upload'></span></a>"             
                            //                                tds += "</td>";             
                            //                                break;             
                            case 4:
                                tds += "<td style='width:10%;' >";
                                //tds += "<img style='width: 120px; height: 100px; border: 1px dotted #1593c7;' onclick='fnImagesave(" + msg.d[z].StudentCode + ")' alt='' id='img1' src='../Images/boy_100x100.jpg' />"; 
                                tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ", 1)' />";                                
                                tds += "<img src = '" + msg.d[z].Imagepath + "?t=" + new Date().getTime() + "' style='width: 100px; height: 100px; border: 1px solid black;' alt = 'img_" + msg.d[z].StudentCode + "' id='img_" + msg.d[z].StudentCode + "' onclick = 'javascript:return 0;' onerror=\"this.onerror=null;this.src='../Images/Student/NoPhoto.jpg';\" />";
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
            }
        }
        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }
        function OnRadioClick(ratio) {
            $('#ddlbatch').val("0");
            deleteRow('autocompleteTable');
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtapplicant')[0].value = "YYY";
            $('#btnsubmit').prop('disabled', null);
            $('#rbtnew').prop('checked', true);
            $('#rbtdelelation').prop('checked', false);
            if (ratio.value == 2) {
                debugger;
                $('#rbtnew').prop('checked', null);
                $('#rbtdelelation').prop('checked', true);               
            }            
        }
    </script>
    <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;display:none;" id="SpanTitle">
       Entry >>Upload Student's /Parent's Photo </span>
    <div class="header" style="padding-left: 0%; background-color: #060613;display:none;">
    <center>
        <table style="font-size: 16px; font-family:Book Antiqua;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="PhotouploadMaster.aspx">
                        <input type="radio" checked="checked" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('PhotouploadMaster.aspx','_self');" />&nbsp;&nbsp;STUDENT 
                        </a>&nbsp;&nbsp;
                </td>
                <td id="g44"style="display: none;">
                    <a href="PhotoUplaodParentMaster.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('PhotoUplaodParentMaster.aspx','_self');" />&nbsp;&nbsp;PARENT
                        </a>
                </td>
            </tr>
        </table>
        </center>
    </div>
     <div class="header" style="background-color: #D6E5F5; color: #050D14; padding-left:0px; font-family:Book Antiqua">
     <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtdelelation" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;VIEW
                </center>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
            <tr>
                <td class="Label" align="right" style="width:35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td colspan="1"style="width:15%;">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            <%--</tr>
            <tr>--%>
                <td class="Label" align="right"style="width:15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1"style="width:35%;">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right"style="width:35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left"style="width:15%;">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
            <%--</tr>
            <tr>--%>
                <td align="right" class="Label" style="width: 15%">
                    Student Code
                </td>
                <td style="width:35%;">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 150px" />
                </td>
                <td id="txtname" align="left" colspan="2" style="display:none;">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <%--<input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="fndownload();"
                        disabled="disabled" />--%>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>          
        </table>
        <div id="name">
            <table id="autocompleteTable" align="center" style="width: 90%; font-family:Book Antiqua" class="data-table">
                <tr>
                    <td style="width: 7%; color:Blue; font-weight:bold;" align="center">
                        <b>Sr No</b>
                    </td>
                    <td align="left" style="width: 10%; color:Blue; font-weight:bold;">
                        <b>Standard/Division</b>
                    </td>
                    <td align="left"  style="width: 8%; color:Blue; font-weight:bold;" >
                        <b>Roll No</b>
                    </td>
                    <td align="left" style="width: 25%; color:Blue; font-weight:bold;">
                        <b>Student Name</b>
                    </td>
                   <%--   <td align="center" style="width: 25%;">
                        <b>Student Name</b>
                    </td>--%>
 
                    <td align="center" style="width: 15%; color:Blue; font-weight:bold;">
                        <b>Photo Upload
                          <%--Photo Size should be less than 100 KB--%> </b>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
