<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffUploadPhoto.aspx.cs" Inherits="HR_StaffUploadPhoto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
      .style1
      {
          font-size: small;
          color: #000000;
          font-weight: 500;
          font-family: Verdana;
          font-style: normal;
          line-height: normal;
          font-variant: normal;
          text-transform: none;
          height: 30px;
          width: 25%;
      }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {
            fngetbatchcode("1");
            $('#g44').hide();
            $('#g43').hide();
            $('#rbtnew').hide();
            $('#rbtdelelation').hide();
            getpostdetials();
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

            function getpostdetials() {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{}",
                    url: "StaffUploadPhoto.aspx/Postdetailsdrop",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#drppost").empty().append('<option selected value="0">YYY</option>');
                        $.each(msg.d, function (index, obj) {
                            $("#drppost").append("<option value='" + obj.ID + "'>" + obj.Destination + "</option>")
                        });
                    },
                    error: function (msg) {

                    }
                });
            }
      
         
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
//            $("#img_" + Id).attr("src", "../Images/boy_100x100.jpg");
//                        $('#img' + Id).on('click', function () {
//                            debugger;
//                            $("#image" + Id).trigger("click");
//                        });
            $("#img_" + Id).on('click', function () {

                $("#image_" + Id).trigger("click");
            });
        }
        function fnImagesave(image, Id, st) {
            debugger;
            var fileUpload = $("#image_" + Id).get(0);

            var imgpath = fileUpload;
            var img = imgpath.files[0].size;
//            var imgsize = img / 1024;
//            debugger;
//            if (imgsize > 100) {
//                jAlert("Image size is too large please, select image size less than <b>100 kb</b>", "Warning Message", function () {
//                    $('#image_' + Id)[0].value = "";
//                });
//                return false;

//            }


            var files = fileUpload.files;
            var imags = files[0].name;
            var data = new FormData();
            for (var i = 0; i < files.length; i++) {
                //data.append(files[i].name, files[i]);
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
                        $("#img_" + Id)[0].src = "../Images/Student/" + imags;
                        $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                        $('#HiddenPhoto')[0].value = "../Images/Student/" + imags;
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
        function fnInsertImage(Id) {
            if ($('#HiddenPhoto')[0].value == "") {
                jAlert('Please select Image', 'Information Message', function (r) {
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
                url: "StaffUploadPhoto.aspx/InsertupdateDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "Error" && msg.d != "") {
                        switch (msg.d) {
                            case "100":
                                jAlert('Image inserted.', 'Information Message', function (r) {
                                   $('#HiddenPhoto')[0].value = "";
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
       
        function fngetdata() {
//            if ($('#txtapplicant')[0].value.toLowerCase() == "yyy") {
//                if ($('#ddlclass option:selected').val() == "0") {
//                    jAlert('Please select standard', 'Information Message', function (r) {
//                        $('#ddlclass').focus();
//                    });
//                    return;
//                }
//                if ($('#txtapplicant')[0].value == "") {
//                    jAlert('Please enter student Code', 'Information Message', function (r) {
//                        $('#txtapplicant')[0].value = "YYY";
//                    });
//                    return;
//                }
//            }
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{type:'" + $('#drppost option:selected').text() + "',Radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
                url: "staffuploadphoto.aspx/GetStudentdetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                $('#btndownload').attr('disabled', null);
                                $('#btnsubmit').attr('disabled', true);
                                $('#btnview').attr('disabled', null);
                            }
                            else {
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
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].DanceType; //$("#ddlclass")[0].value;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Email;
                                tds += "</td>";
                                break;
                            //                            case 5:              
                            //                                tds += "<td style='width:15%;'align='center' >";              
                            //                                var Access = '<%= Session["Access"] %>';              
                            //                                var username = '<%= Session["UserName"] %>'              

                            //                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")              
                            //                                    tds += "<a href='#' id='img1' onclick='fnImagesave(" + msg.d[z].StudentCode + ")' class='btn btn-info btn-xs'><b>Upload</b>&emsp;<span class='glyphicon glyphicon-upload'></span></a>"              
                            //                                tds += "</td>";              
                            //                                break;              
                            case 5:
                                tds += "<td style='width:10%;' >";
                               
                                //tds += "<img style='width: 120px; height: 100px; border: 1px dotted #1593c7;' onclick='fnImagesave(" + msg.d[z].StudentCode + ")' alt='' id='img1' src='../Images/boy_100x100.jpg' />"; 
                                tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ", 1)' />";
                                tds += "<img src = '" + msg.d[z].Imagepath + "' style='width: 100px; height: 100px; border: 1px solid black;' alt = 'img_" + msg.d[z].StudentCode + "' id='img_" + msg.d[z].StudentCode + "' onclick = 'javascript:return 0;'  />";
                                                                tds += "</td>";
//                                tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ", 1)' />";
//                                tds += "<img src = '" + msg.d[z].ImagepathF + "' style='width: 200px; height: 200px; border: 1px solid black;' alt = 'img_" + msg.d[z].StudentCode + "' id='img_" + msg.d[z].StudentCode + "' onclick = 'javascript:return 0;'  />";
//                                tds += "</td>";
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
                $('#rbtnew').prop('checked', null);
                $('#rbtdelelation').prop('checked', true);
            }
        }
    </script>
    <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Masters >> Employee Photo Upload </span>
    <div class="header" style="padding-left: 40%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="PhotouploadMaster.aspx">
                        <input type="radio" checked="checked" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('PhotouploadMaster.aspx','_self');" />&nbsp;&nbsp;STUDENT 
                        </a>&nbsp;&nbsp;
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="PhotoUplaodParentMaster.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('PhotoUplaodParentMaster.aspx','_self');" />&nbsp;&nbsp;PARENTS
                        </a>
                </td>
            </tr>
        </table>
    </div>
     <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtdelelation" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="style1" align="right">
                    Designation&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <select class="inputText" id="drppost" style="width: 142px;" name="D1">
                      
                    </select>
                </td>
                <td class="Label" align="center" style="width: 18%; height: 30px;">
                    &nbsp;</td>
            </tr>
           <%-- <tr>
                <td align="right" class="Label" style="width: 43%">
                   Name
                </td>
                <td style="width: 236px">
                    <input id="Text1" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 150px" />
                </td>
                <td id="Td1" align="left" colspan="2">
                </td>
            </tr>--%>
            <%--<tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
            </tr>--%>
            <%--<tr>
                <td align="right" class="Label" style="width: 43%">
                    Student Code
                </td>
                <td style="width: 236px">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 150px" />
                </td>
                <td id="txtname" align="left" colspan="2">
                </td>
            </tr>--%>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <%--<input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="fndownload();"
                        disabled="disabled" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location='../master/StaffUploadPhoto.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <div id="name">
            <table id="autocompleteTable" align="center" style="width: 70%;" class="data-table">
                <tr>
                    <td style="width: 5%;" align="center">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 8%;" align="center">
                        <b>Teacher Code</b>
                    </td>
                    <td align="center" style="width: 25%;">
                        <b>Name</b>
                    </td>
                    <td style="width: 5%;" align="center">
                        <b>Post</b>
                    </td>
                    <td align="center" style="width: 5%;">
                        <b>EmailID</b>
                    </td>
                    <td align="center" style="width: 15%;">
                       <%-- <b>Photo Upload
                          Photo Size should be less than 100 KB </b>--%>
                          <b>Photo Upload</b>
                    </td>
                </tr>
            </table>
        </div>
    </div>

</asp:Content>

