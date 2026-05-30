<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="GalleryPhotoUpload.aspx.cs" Inherits="Master_GalleryPhotoUpload" %>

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
    </style>


     <script type="text/javascript">
         $(document).ready(function () {
             fngetdropdown();
             $("#autocompleteTable").hide();
             $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
             $('#txtdate')[0].value = fngetDate();
             $('#ddlPhoto').focus();
             var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
             fnAccessApply(Controlarr);
             $('#ddlPhoto').bind('change', function () {
                 deleteRow('autocompleteTable');
               
             });

         });

         function fngetdropdown() {
             debugger;
             $.ajax({
                 type: "POST",
                 url: "GalleryPhotoUpload.aspx/GetDrop",
                 data: "{}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d.length > 0 || msg.d[0] != "") {
                         $('#ddlPhoto').children('option').remove();
                         $("#ddlPhoto").append('<option value="0">Select</option>');
                         for (var i = 0; i < msg.d.length; i++) {
                             $("#ddlPhoto").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                         }
                     }
                 },
                 error: function (msg) {
                     jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                     });
                     return;
                 }
             });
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

                };
                reader.readAsDataURL(image.files[0]);
                $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                fnSetImageid(Id, Imagepath);
            }
        }
    }

    function fnSetImage(Id) {
        debugger;
       $("#img_" + Id).on('click', function () {

            $("#image_" + Id).trigger("click");
        });
    }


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
            url: "UPLOADPHOTOGALLERY.ashx",
            type: "POST",
            data: data,
            contentType: false,
            processData: false,
            success: function (file, response) {
                debugger;
                if (file != "Error") {
                    $("#img_" + Id)[0].src = "../Images/Gallery/" + file;
                    $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                    $('#HiddenPhoto')[0].value = "../Images/Gallery/" + file;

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
                        //   tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ", 1)'  />";
                            tds += "<img src = '" + msg.d[z].Imagepath + "' style='width: 100px; height: 100px; border: 1px solid black;' alt = 'img_" + msg.d[z].StudentCode + "' id='img_" + msg.d[z].StudentCode + "' onclick = 'javascript:return 0;'  />";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;' >";
                            tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ", 1)'  />";
                          //  tds += "<img src = '" + msg.d[z].Imagepath + "' style='width: 100px; height: 100px; border: 1px solid black;' alt = 'img_" + msg.d[z].StudentCode + "' id='img_" + msg.d[z].StudentCode + "' onclick = 'javascript:return 0;'  />";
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



    function fnInsertImage(Id) {
        debugger;
        if ($('#HiddenPhoto')[0].value == "") {
            jAlert('Please select Image', 'Information Message', function (r) {
                $('#txtbatchno').focus();
            });
            return;
        }
        var ListDetails =
             [
             Id,
             $('#HiddenPhoto')[0].value,
              $('#ddlPhoto option:selected').text()
             ];
        $('#btnsubmit').prop('disabled', 'disabled');
        var jsonText = JSON.stringify({ ilist: ListDetails });

        $.ajax
            ({
                type: "POST",
                data: jsonText,
                url: "GalleryPhotoUpload.aspx/InsertupdateDetails",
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
            debugger;
         //   alert("I am an alert box!");

            $("#autocompleteTable").show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{ImgType:'" + $('#ddlPhoto option:selected').text() + "',Radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
                url: "GalleryPhotoUpload.aspx/Getdetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $("#autocompleteTable").show();
                                addTableRow('#autocompleteTable', msg);
                                $('#btndownload').attr('disabled', null);
                                $('#btnsubmit').attr('disabled', true);
                                $('#btnview').attr('disabled', null);
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#GalleryPhotoUpload').focus();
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


         </script>



     <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
     <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Mobile App >> Upload Images</span>
    <div class="header" style="padding-left:0px;color:White; font-family:Book Antiqua">
        <center><input type="radio" value="1" id="rbtnew" checked="checked"  class="inputRadio" onclick="window.open('GalleryPhotoUpload.aspx','_self');"
            name="Chknewupdate" />&nbsp;&nbsp;UPLOAD &nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting"  class="inputRadio" onclick="window.open('deletealbum.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp;DISPLAY </center>
    </div>

       <div class="form">
        <table class="data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
        <tr>
        <td align="right">
Date
</td>
<td style="width: 377px">
<input id="txtdate" class="inputText" type="text" />
</td>
        
        </tr>
            <tr>
                <td class="Label" align="right">
                    Image Folder Name&nbsp;&nbsp;
                </td>
                <td style="width: 54%;" colspan="3">
                    <select id="ddlPhoto" style="width: 150px;" class="form-control input-sm">
                       <option value="0">SELECT</option>
                    
                    </select>
                </td>
            </tr>
         
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                   
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <div id="name">
            <table id="autocompleteTable" align="center" style="width: 75%; font-family:Book Antiqua" class="data-table">
                <tr style="color:Blue;">
                    <td style="width: 10%;" align="center">
                        <b>Sr No</b>
                    </td>
                   
                    <td align="center" style="width: 15%;">
                        <b>Image
                          <%--Photo Size should be less than 100 KB--%> </b>
                    </td>
                      <td style="width: 20%;" align="center">
                        <b>Upload Photo</b>
                    </td>
                </tr>
            </table>
        </div>
    </div>







</asp:Content>

