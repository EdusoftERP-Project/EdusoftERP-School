<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="AllPhoto.aspx.cs" Inherits="Document_AllPhoto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript" language="javascript">
    $(document).ready(function () {
        
        fngetbatchcode("3");


        $('#ddlbatch').bind('change', function () {
            $('#ddlclass').val("0");
        
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
            }
        });


        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });


    });

    function Fninsert() {
        $.ajax({
            type: "post",
            url: "allphoto.aspx/datainformation",
            data: "{batch:'" + $('#ddlbatch option:selected').text() + "',standard:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtapplicant')[0].value + "', update:'" + $('input[name=inputRadion]:checked').val() + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow('#autocompleteTable', msg);
                            //                            $('#btndownload').attr('disabled', null);
                            //                            $('#btnsubmit').attr('disabled', true);
                            //                            $('#btnview').attr('disabled', null);
                        }
                    }
                }
            },
            error: function () {
                jAlert('Information', 'Data Not Found', function () {
                });
            }
        });
    }




    function fnImagesave(image, Id, st) {
        debugger;
        var fileUpload = $("#" + image.id).get(0);

        var files = fileUpload.files;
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
                
                //                    alert(image.files[0].name);
                if (response != "Error") {
//                    $("#img_" + Id)[0].src = "../Images/Student/" + file;
                    //                    $('#image_' + Id).css('display', 'none', 'background-color', 'yellow');
                    $('#HiddenPhoto')[0].value = "../AdmissionForm/" + imags;
                    fnInsertImage(Id,st);
                }
            },
            error: function (err) {
                alert(err.statusText)
            }
        });
    }




    function fnInsertImage(Id,st) {
    
        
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
             st
             ];
        $('#btnsubmit').prop('disabled', 'disabled');
        var jsonText = JSON.stringify({ ilist: ListDetails });

        $.ajax
            ({
                type: "POST",
                data: jsonText,
                url: "allphoto.aspx/InsertupdateDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "Error" && msg.d != "") {
                        switch (msg.d) {
                            case "100":
                                jAlert('Document Inserted successfully.', 'Information Message', function (r) {
                                    $('#image_')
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

    //Add table Row
    function addTableRow(jQtable, msg) {
        debugger;      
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
                            tds += msg.d[z].AC;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:50%;'align='left'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:50%;'align='left' >";
                            tds += msg.d[z].strClass;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;' >";
                            if (msg.d[z].Imagepath == "")
                                tds += "<input type='file' id='image_" + msg.d[z].AC + "_admForm' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 1)' />";
                            else
                                if ($('input[name=inputRadion]:checked').val() == "2") {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_admForm' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 1)' />";
                                }
                                else {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_admForm' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 1)'  />";
                                }
                            tds += "</td>";
                            break;

                        case 5:
                            tds += "<td style='width:10%;' >";
                            if (msg.d[z].Access == "")
                                tds += "<input type='file' id='image_" + msg.d[z].AC + "_leaving' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 2)' />";
                            else
                                if ($('input[name=inputRadion]:checked').val() == "2") {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_leaving' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 2)' />";
                                }
                                else {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_leaving' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 2)'  />";
                                }
                            tds += "</td>";
                            break;

                        case 6:

                            tds += "<td style='width:10%;' >";
                            if (msg.d[z].Address == "")
                                tds += "<input type='file' id='image_" + msg.d[z].AC + "_birth' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 3)' />";
                            else
                                if ($('input[name=inputRadion]:checked').val() == "2") {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_birth' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 3)' />";
                                }
                                else {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_birth' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 3)'  />";
                                }
                            tds += "</td>";
                            break;


                        case 7:
                            tds += "<td style='width:10%;' >";
                            if (msg.d[z].Access == "")
                                tds += "<input type='file' id='image_" + msg.d[z].AC + "_aadhar' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 4)' />";
                            else
                                if ($('input[name=inputRadion]:checked').val() == "2") {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_aadhar' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 4)' />";
                                }
                                else {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_aadhar' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 4)'  />";
                                }
                            tds += "</td>";
                            break;



                        case 8:
                            tds += "<td style='width:10%;' >";
                            if (msg.d[z].Access == "")
                                tds += "<input type='file' id='image_" + msg.d[z].AC + "_proof' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 5)' />";
                            else
                                if ($('input[name=inputRadion]:checked').val() == "2") {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_proof' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 5)' />";
                                }
                                else {
                                    tds += "<input type='file' id='image_" + msg.d[z].AC + "_proof' onchange = 'fnImagesave(this, " + msg.d[z].AC + ", 5)'  />";
                                }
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

    function OnRadioClick(ratio) {
        $('#ddlbatch').val("0");
        $('#ddlclass').val("0");
        $('#ddldivision').val("0");
        if (ratio.value == "2") {
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            deleteRow('autocompleteTable');
        }
        if (ratio.value == "1") {
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            deleteRow('autocompleteTable');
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


</script>
 <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
<%--<span style="color:Maroon; font-family: Book Antiqua; font-size:medium;" ></span>--%>
 <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Entry >> Upload Admission Documents</span>
<%--
<div class="header" style="color:#050D14; font-family:Book Antiqua">
<input id="rbtnew" value="1" name="inputRadion" type="radio" onclick="OnRadioClick(this);" checked="checked" class="inputRadio" />&nbsp;&nbsp;ADDITION
<span style="display:none"><input id="rbtexisting" value="2" name="inputRadion" type="radio" onclick="OnRadioClick(this);"  class="inputRadio" />&nbsp;&nbsp;UPDATION</span>
</div>--%>

<div class="form">
 <%--<table class="table table-striped table-condensed" width="100%" id="table1">--%>
  <table class="data-table" style="width: 100%; font-family:Book Antiqua" id="table1">

 <tr>
   <td class="Label" align="right" style="width: 35%;">
        Section: &nbsp;
     </td>
        <td style="width: 15%;">
         <select id="ddlbatch" style="width: 150px;">
           <option value="0">Select</option>
           </select>
          </td>
          
   <td class="Label"  align="right" style="width: 15%;">
        Standard: &nbsp;
     </td>
        <td style="width:35px" align="left" >
         <select id="ddlclass" style="width: 150px;">
           <option value="0">Select</option>
           </select>
          </td>
        </tr>
         
         <tr>
   <td class="Label" align="right" style="width: 35%;">
        Division: &nbsp;
     </td>
        <td style="width: 15%;">
         <select id="ddldivision" style="width: 150px;">
           <option value="0">Select</option>
           </select>
          </td>
      
    <td class="Label" align="right" style="width: 15%;">
        Student Code: &nbsp;
     </td>
        <td style="width: 35%;">
           <input id="txtapplicant"  onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
              class="form-control input-sm"   style="width: 150px" />
          </td>
          </tr>
          <td  class="Label" align="center"  colspan="4">
          <span style="color:Red"> Note : Upload The Img File or Below Document</span>
          </td>

<tr>
<td colspan="6" align="center">
<input id="btnsubmit" type="button" value="Submit" onclick="Fninsert();" />
<input id="btnclear" type="button" value="Clear" onclick=OnRadioClick(rbtnew); />
<input id="btnexit" type="button" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
</td>
</tr>
</table>

 <div id="name">
   <table id="autocompleteTable" align="center" style="width: 100%; font-family:Book Antiqua" class="data-table">
<tr>
<td style="width: 5%; color:Blue; font-weight:bold;">
<b>Sr No.</b>
</td>
<td style="width: 5%; color:Blue; font-weight:bold;">
<b>StudentCode</b>
</td>
<td style="width: 5%; color:Blue; font-weight:bold;" align="left">
<b>Student Name</b>
</td>
<td style="width: 5%; color:Blue; font-weight:bold;" align="left">
<b>Std-Div</b>
</td>
<td style="width: 5%; color:Blue; font-weight:bold;">
<b>AdmissionForm</b>
</td>
<td style="width: 5%; color:Blue; font-weight:bold;">
<b>Leaving Certificate</b>
</td>
<td style="width: 5%; color:Blue; font-weight:bold;">
<b>Birth Certificate</b>
</td>
<td style="width: 5%; color:Blue; font-weight:bold;">
<b>Aadhar Card</b>
</td>
<td style="width: 5%; color:Blue; font-weight:bold;">
<b>
Address proof
</b>
</td>
</tr>
</table>

  </div>  
</div>
</asp:Content>

