<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PhotoUplaodParentMaster.aspx.cs" Inherits="Master_PhotoUplaodParentMaster" %>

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
           // $("#autocompleteTable").hide();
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
            debugger;
            if ($('#txtapplicant')[0].value.toLowerCase() == "yyy") {
                if ($('#ddlbatch option:selected').val() == "0" || $('#ddlbatch option:selected').val() == "SELECT") {
                    jAlert('Please select Section', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                    });
                    return;
                }
                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select standard', 'Information Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
                if ($('#txtapplicant')[0].value == "") {
                    jAlert('Please enter student Code', 'Information Message', function (r) {
                        $('#txtapplicant')[0].value = "YYY";
                    });
                    return;
                }
                $("#autocompleteTable").show();
            }
           deleteRow('autocompleteTable');
           $.ajax({
               type: "POST",
               data: "{student:'" + $('#txtapplicant')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',Radio:'" + $('input[name=radiobutton]:checked').val() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
               url: "PhotoUplaodParentMaster.aspx/GetStudentdetails",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg != "null" && msg != null) {
                       if (msg.d != "null" && msg.d != null) {
                           if (msg.d.length > 0) {
                               debugger;
                               addTableRow('#autocompleteTable', msg);
                               $('#btndownload').attr('disabled', null);
                               $('#btnsubmit').attr('disabled', true);
                               $('#btnview').attr('disabled', null);
                           }
                           else {
                               debugger;
                               $('#btndownload').attr('disabled', 'disabled');
                               $('#btnview').attr('disabled', 'disabled');
                               jAlert('Record not found.', 'Information Message', function (r) {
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
           // deleteRow('autocompleteTable');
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].MotherName;
                                tds += "</td>";
                                break;
                           
                           
                            case 7:
                                tds += "<td style='width:10%;' >";
                                if (msg.d[z].FatherName == "")
                                    tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "' style='Color:red;background-color:#ffffff;' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ", 1)' disabled='disabled'/>";
                                else
                                    tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ", 1)' />";
                                tds += "<img src = '" + msg.d[z].ImagepathF + "' style='width: 100px; height: 100px; border: 1px solid black;' alt = 'img_" + msg.d[z].StudentCode + "' id='img_" + msg.d[z].StudentCode + "' onclick = 'javascript:return 0;'  />";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;' >";
                                if (msg.d[z].MotherName == "")
                                    tds += "<input type='file' id='imagem_" + msg.d[z].StudentCode + "' style='Color:red;background-color:#ffffff;' onchange = 'fnImagesaveM(this, " + msg.d[z].StudentCode + ", 1)' disabled='disabled'/>";
                                else
                                    tds += "<input type='file' id='imagem_" + msg.d[z].StudentCode + "' onchange = 'fnImagesaveM(this, " + msg.d[z].StudentCode + ", 1)' />";
                                tds += "<img src = '" + msg.d[z].ImagepathM + "' style='width: px; height: 100px; border: 1px solid black;' alt = 'imgm_" + msg.d[z].StudentCode + "' id='imgm_" + msg.d[z].StudentCode + "' onclick = 'javascript:return 0;'  />";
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
        function changedImage(image, Id, st) {
            debugger;
            var Imagepath = "";
            if (st == 1) {
                Imagepath = image.files[0].name;
                if (image.files && image.files[0]) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        $('#img_' + Id).attr('src', e.target.result);
                        $('#imgm_' + Id).attr('src', e.target.result);
                    };
                    reader.readAsDataURL(image.files[0]);
                    $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                    $('#imagem_' + Id).css('display', 'none', 'background-color', 'yellow');
                    fnSetImageid(Id, Imagepath);
                }
            }
        }
        function fnSetImage(Id) {
            $("#img_" + Id).on('click', function () {

                $("#image_" + Id).trigger("click");
            });
            $("#imgm_" + Id).on('click', function () {

                $("#imagem_" + Id).trigger("click");
            });
        }
//        function fnImagesave(image, Id, st) {
//            var fileUpload = $("#image_" + Id).get(0);

//            var files = fileUpload.files;
//            var imags = files[0].name;
//            var data = new FormData();
//            for (var i = 0; i < files.length; i++) {
//                data.append(files[i].name, files[i]);
//            }
//            $.ajax({
//                url: "FileUploadHandler.ashx",
//                type: "POST",
//                data: data,
//                contentType: false,
//                processData: false,
//                success: function (file, response) {
//                    //                    alert(image.files[0].name);
//                    if (response != "Error") {
//                        $("#img_" + Id)[0].src = "../Images/Student/" + imags;
//                        $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
//                        $('#HiddenPhotoF')[0].value = "../Images/Student/" + imags;
//                        fnInsertImage(Id);
//                    }
//                },
//                error: function (err) {
//                    alert(err.statusText)
//                }
//            });
        //        }
        function fnImagesave(image, Id, st) {
            debugger;
            var fileUpload = $("#image_" + Id).get(0);

            var imgpath = fileUpload;
            var img = imgpath.files[0].size;
            var imgsize = img / 1024;
            debugger;

            var files = fileUpload.files;
            var imags = files[0].name;
            var data = new FormData();
            for (var i = 0; i < files.length; i++) {
                data.append(files[i].name, files[i]);
            }

            $.ajax({
                url: "FileUploadHandler.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                success: function (file, response) {
                    debugger;
                    //                    alert(image.files[0].name);
                    if (file != "Error") {
                        $("#img_" + Id)[0].src = "../Images/Student/" + file;
                        $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                        $('#HiddenPhotoF')[0].value = "../Images/Student/" + file;

                        fnInsertImage(Id);
                    }
                    if (file == "Error") {
                        alert("Photo is already inserted");
                    }
                },
                error: function (err) {
                    alert(err.statusText)
                }
            });
        }

        function fnImagesaveM(image, Id, st) {
            debugger;
            var fileUpload = $("#imagem_" + Id).get(0);

            var imgpath = fileUpload;
            var img = imgpath.files[0].size;
            var imgsize = img / 1024;
            debugger;

            var files = fileUpload.files;
            var imags = files[0].name;
            var data = new FormData();
            for (var i = 0; i < files.length; i++) {
                data.append(files[i].name, files[i]);
            }

            $.ajax({
                url: "FileUploadHandler.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                success: function (file, response) {
                    debugger;
                    //                    alert(image.files[0].name);
                    if (file != "Error") {
                        $("#imgm_" + Id)[0].src = "../Images/Student/" + file;
                        $('#imagem_' + Id).css('display', 'none', 'background-color', 'yellow');
                        $('#HiddenPhotoM')[0].value = "../Images/Student/" + file;

                        fnInsertImage(Id);
                    }
                    if (file == "Error") {
                        alert("Photo is already inserted");
                    }
                },
                error: function (err) {
                    alert(err.statusText)
                }
            });
        }
//        function fnImagesaveM(image, Id, st) {
//            var fileUpload = $("#imagem_" + Id).get(0);

//            var files = fileUpload.files;
//            var imags = files[0].name;
//            var data = new FormData();
//            for (var i = 0; i < files.length; i++) {
//                data.append(files[i].name, files[i]);
//            }

//            $.ajax({
//                url: "FileUploadHandler.ashx",
//                type: "POST",
//                data: data,
//                contentType: false,
//                processData: false,
//                success: function (file, response) {
//                    if (response != "Error") {
//                        $("#imgm_" + Id)[0].src = "../Images/Student/" + imags;
//                        $('#imagem_' + Id).css('display', 'none', 'background-color', 'yellow');
//                        $('#HiddenPhotoM')[0].value = "../Images/Student/" + imags;
//                        fnInsertImage(Id);
//                    }
//                },
//                error: function (err) {
//                    alert(err.statusText)
//                }
//            });
//        }
        function fnInsertImage(Id) {
            debugger;
            var ListDetails =
             [
             Id,
             $('#HiddenPhotoF')[0].value,
             $('#HiddenPhotoM')[0].value
             ];
           // $('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax
            ({
                type: "POST",
                data: jsonText,
                url: "PhotoUplaodParentMaster.aspx/InsertupdateDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "Error" && msg.d != "") {
                        switch (msg.d) {
                            case "100":
                                jAlert('Image inserted.', 'Information Message', function (r) {
                                });
                                break;
                            case "50":
                                jAlert('Error occured while inserting Image.', 'Information Message', function (r) {
                                });
                                break;
                        }
                    }
                    else {
                        jAlert('Error occured', 'Information Message', function (r) {
                        });
                        return;
                    }

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Information Message', function (r) {
                    });
                    return;
                }
            });
        }
        function OnRadioClick(ratio) {
            $('#ddlbatch').val("0");
            deleteRow('autocompleteTable');
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtapplicant')[0].value = "YYY";
            $('#btnsubmit').prop('disabled', null);
            $('#rbtnew').prop('checked', true);
            $('#rbtdelelation').prop('checked', null);
            if (ratio.value == 2) {
                $('#rbtnew').prop('checked', false);
                $('#rbtdelelation').prop('checked', true);
            }
        }
    </script>
    <input type="hidden" id="HiddenPhotoF" enableviewstate="true" />
    <input type="hidden" id="HiddenPhotoM" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Entry >>Upload Student's /Parent's Photo </span>
    <div class="header" style="padding-left: 0%; ">
    <center>
        <table style="font-size: 16px; font-family:Book Antiqua">
            <tr>
                <td id="g43" style="">
                    <a href="PhotouploadMaster.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('PhotouploadMaster.aspx','_self');" />&nbsp;&nbsp;STUDENT
                    </a>&nbsp;&nbsp;
                </td>
                <td id="g44" style="">
                    <a href="PhotoUplaodParentMaster.aspx">
                        <input type="radio" checked="checked" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('PhotoUplaodParentMaster.aspx','_self');" />&nbsp;&nbsp;PARENT
                    </a>
                </td>
            </tr>
        </table>
        </center>
    </div>
     <div class="header" style="background-color: #D6E5F5; color: #050D14; padding-left: 0%; font-family:Book Antiqua">
     <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtdelelation" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
   </center>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
            <tr>
                <td class="Label" align="right" style="width: 35%">
                    Section&nbsp;&nbsp;
                </td>
                <td colspan="1" style="width: 15%">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            <%--</tr>
            <tr>--%>
                <td class="Label" align="right" style="width: 15%">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1" style="width: 35%">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 35%">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 15%">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
           <%-- </tr>
            <tr>--%>
                <td align="right" class="Label" style="width: 15%">
                    Student Code
                </td>
                <td  style="width: 35%">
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
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>

        <table id="autocompleteTable" align="center" style="width: 90%; font-family:Book Antiqua" class="data-table">
                <tr>
                    <td style="width: 12%; color:Blue; font-weight:bold;" align="center">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 22%; color:Blue; font-weight:bold;" align="left">
                        <b>Student Code</b>
                    </td>
                    <td align="left" style="width: 5%; color:Blue; font-weight:bold;">
                     <b>Standard/Division</b>
                    </td>
                    <td align="left"  style="width: 20%; color:Blue; font-weight:bold;">
                     <b>Roll No</b>
                    </td>
                    <td align="left" style="width: 29%; color:Blue; font-weight:bold;">
                      <b> Student Name</b>
                    </td>
                    <td align="left" style="width: 13%; color:Blue; font-weight:bold;">
                        <b>Father Name</b>
                    </td>
                    <td align="left" style="width: 12%; color:Blue; font-weight:bold;">
                        <b>Mother Name</b>
                    </td>
                    <td align="center" style="width: 16%; color:Blue; font-weight:bold;">
                        <b>Father Photo Upload</b>
                    </td>
                    <td align="center" style="width: 15%; color:Blue; font-weight:bold;">
                        <b>Mother Photo Upload</b>
                    </td>
                </tr>
            </table>
    </div>
</asp:Content>
