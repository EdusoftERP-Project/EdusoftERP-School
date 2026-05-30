<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="detailforstaffidcard.aspx.cs" Inherits="HR_detailforstaffidcard" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            debugger;
            fngetgrop();
            loadDefaultColors();
            $("#wait").hide();

        });
        $('#ddlgroup').change(function () {
            loadDefaultColors();
        });



        // ADD THIS FUNCTION
        function toggleSelectAll(master) {
            $('.chkStaff').prop('checked', master.checked);
        }

        function fngetgrop() {

            $.ajax
                ({
                    type: "POST",
                    url: "detailforstaffidcard.aspx/fngetgrop",
                    data: "{group:'" + $('#ddlgroup option:selected').text() + "'}",

                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#ddlgroup").empty();
                        $("#ddlgroup").append("<option value='0'>YYY</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {

                            $("#ddlgroup").append("<option value='" + obj.Departmentcode + "'>" + obj.Department + "</option>");

                            $('#btnsubmit').focus();
                        });
                    },
                    error: function (msg) {
                        jAlert('Loading Error', 'Error Message', function (r) {
                            $('#ddlgroup').focus();
                        });
                        return;
                    }
                });
        }

        function validateQrColors(fg, bg) {

            // 1️⃣ Foreground & Background Should Not Be Identical
            if (fg.toLowerCase() === bg.toLowerCase()) {
                jAlert("Foreground and background colors cannot be the same!", 'Error Message');
                return false;
            }

            // 2️⃣ Convert Hex → RGB
            function hexToRgb(hex) {
                hex = hex.replace('#', '');
                return {
                    r: parseInt(hex.substring(0, 2), 16),
                    g: parseInt(hex.substring(2, 4), 16),
                    b: parseInt(hex.substring(4, 6), 16)
                };
            }

            var fgRgb = hexToRgb(fg);
            var bgRgb = hexToRgb(bg);

            // 3️⃣ Compute Color Difference (Euclidean distance)
            var diff = Math.sqrt(
                Math.pow(fgRgb.r - bgRgb.r, 2) +
                Math.pow(fgRgb.g - bgRgb.g, 2) +
                Math.pow(fgRgb.b - bgRgb.b, 2)
            );

            // 4️⃣ Threshold — If too close, they look same family
            if (diff < 120) {
                jAlert("Foreground and background are too similar! Choose more contrasting colors.", 'Error Message');
                return false;
            }

            return true;
        }

        function fngetgropdetails() {
            $('#wait').show();

            var fgColor = $('#qrFg').val();
            var bgColor = $('#qrBg').val();

            // 🔥 VALIDATE BEFORE SENDING
            if (!validateQrColors(fgColor, bgColor)) {
                $('#wait').hide();
                return; // STOP function
            }

            var requestData = {
                group: $('#ddlgroup option:selected').text(),
                radio: $('input[name=radiobutton]:checked').val() || "",
                fgColor: fgColor,
                bgColor: bgColor
            };
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "detailforstaffidcard.aspx/fngetgropdetails",
                data: JSON.stringify(requestData),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#autocompleteTable').show();
                                $('#wait').hide();
                                addTableRowDetails('#autocompleteTable', msg);
                                $('#ddlgroup').focus();                               
                                $('#btndownload').prop('disabled', false);
                                $('#btnPdf').prop('disabled', false);
                                $('#btnZip').prop('disabled', false);                                
                            }
                            else {                               
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlgroup').focus();
                                });
                            }
                        } else {                            
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#ddlgroup').focus();
                            });
                        }
                    } else {                        
                        $('#wait').hide();
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#ddlgroup').focus();
                        });
                    }
                },
                error: function () {
                    $('#wait').hide();
                    alert("Loading Error");
                }
            });
        }


        //function fngetgropdetails() {
        //    $('#wait').show();



        //    // Debugging to see what is actually being sent
        //    var requestData = {
        //        group: $('#ddlgroup option:selected').text(),
        //        // FIX: Add '|| ""' so if it is undefined, it sends an empty string instead
        //        radio: $('input[name=radiobutton]:checked').val() || "",
        //        fgColor: $('#qrFg').val(),
        //        bgColor: $('#qrBg').val()
        //    };

        //    //console.log(JSON.stringify(requestData));

        //    // 🔥 VALIDATE BEFORE SENDING
        //    if (!validateQrColors(fgColor, bgColor)) {
        //        $('#wait').hide();
        //        return; // STOP function
        //    }

        //    $.ajax({
        //        type: "POST",
        //        url: "detailforstaffidcard.aspx/fngetgropdetails",
        //        data: JSON.stringify(requestData),
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: function (msg) {
        //            $('#autocompleteTable').show();
        //            $('#wait').hide();
        //            addTableRowDetails('#autocompleteTable', msg);
        //            $('#ddlgroup').focus();
        //            $('#btnsubmit').prop('disabled', true);
        //            $('#btndownload').prop('disabled', false);
        //            $('#btnPdf').prop('disabled', false);
        //        },
        //        error: function (xhr, textStatus, errorThrown) {
        //            // Detailed error logging
        //            console.log("Status: " + xhr.status);
        //            console.log("Response: " + xhr.responseText);

        //            jAlert('Loading Error: ' + xhr.responseText, 'Error Message', function (r) {
        //                $('#btnsubmit').focus();
        //                $('#wait').hide();
        //            });
        //            return;
        //        }
        //    });
        //}

        //function fngetgropdetails() {
        //    $('#wait').show();
        //    debugger;
        //    console.log(JSON.stringify({
        //        group: $('#ddlgroup option:selected').text(),
        //        radio: $('input[name=radiobutton]:checked').val(),
        //        fgColor: $('#qrFg').val(),
        //        bgColor: $('#qrBg').val()
        //    }));
        //    $.ajax
        //        ({
        //            type: "POST",
        //            url: "detailforstaffidcard.aspx/fngetgropdetails",
        //            //data: "{group:'" + $('#ddlgroup option:selected').text() + "',radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
        //            data: JSON.stringify({
        //                group: $('#ddlgroup option:selected').text(),
        //                radio: $('input[name=radiobutton]:checked').val(),
        //                fgColor: $('#qrFg').val(),
        //                bgColor: $('#qrBg').val()
        //            }),
        //            contentType: "application/json; charset=utf-8",
        //            dataType: "json",
        //            success: function (msg) {
        //                $('#autocompleteTable').show();
        //                $('#wait').hide();
        //                addTableRowDetails('#autocompleteTable', msg);
        //                //  AssignvalueTextBoxes(msg.d[0]);
        //                $('#ddlgroup').focus();
        //                $('#btnsubmit').prop('disabled', true);
        //                $('#btndownload').prop('disabled', false);
        //                $('#btnPdf').prop('disabled', false);
        //            },
        //            error: function (msg) {
        //                jAlert('Loading Error', 'Error Message', function (r) {
        //                    $('#btnsubmit').focus();
        //                    $('#wait').hide();
        //                });
        //                return;
        //            }
        //        });
        //}



        function addTableRowDetails(jQtable, msg) {
            debugger;
            $("wait").show();
            deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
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

                    //for (var i = 0; i < n; i++) {
                    //    switch (i) {
                    //        case 0:
                    //            tds += "<td style='width:5%;'align='center'>";
                    //            tds += count;
                    //            tds += "</td>";
                    //            break;
                    //        case 1:
                    //            tds += "<td style='width:5%;'align='center'>";
                    //            tds += msg.d[z].ID;
                    //            tds += "</td>";
                    //            tds += "<td style='width:15%;'align='left'>";
                    //            tds += msg.d[z].Name;
                    //            tds += "</td>";
                    //            break;
                    //        case 2:
                    //            tds += "<td style='width:7%;'align='left' >";
                    //            tds += msg.d[z].Destination;
                    //            tds += "</td>";
                    //            break;
                    //        case 3:
                    //            tds += "<td style='width:5%;'align='left' >";
                    //            tds += msg.d[z].BankName;
                    //            tds += "</td>";
                    //            break;
                    //        case 4:
                    //            tds += "<td style='width:5%;'align='center'>";
                    //            tds += msg.d[z].BirthDate;
                    //            tds += "</td>";
                    //            break;
                    //        case 5:
                    //            tds += "<td style='width:7%;'align='left' >";
                    //            tds += msg.d[z].ContactNo;
                    //            tds += "</td>";
                    //            break;
                    //        case 6:
                    //            tds += "<td style='width:5%;'align='left' >";
                    //            tds += msg.d[z].Address;
                    //            tds += "</td>";
                    //            break;
                    //        case 7:
                    //            tds += "<td style='width:5%;'align='left' >";
                    //            tds += msg.d[z].Email;
                    //            tds += "</td>";
                    //            break;
                    //        case 8:
                    //            tds += "<td style='width:20%;'align='left' >";
                    //            if (msg.d[z].ImagepathF != "") {
                    //                tds += "<img style=' width:100px; height:100px;'  src='" + msg.d[z].ImagepathF + "' />";
                    //            }
                    //            else {
                    //                tds += "<img style=' width:100px; height:100px;'  src='../Images/Staff/NoPhoto.jpg' />";
                    //            }
                    //            tds += "</td>";
                    //            tds += "<td style='width:20%;'align='left' >";
                    //            if (msg.d[z].Imagepath != "") {
                    //                tds += "<img style=' width:100px; height:100px;'  src='" + msg.d[z].Imagepath + "' />"; //  alt ='img_" + msg.d[z].StudentCode + "'  id='img_" + msg.d[z].StudentCode + "' onclick 'javascript:return 0;'
                    //            }
                    //            else {
                    //                tds += "<img style=' width:100px; height:100px;'  src='../Images/Staff/NoPhoto.jpg' />";
                    //            }
                    //            // tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "_leaving' onchange = 'fnImagesave(this, " + msg.d[z].StudentCode + ")' />";
                    //            tds += "</td>";
                    //            break;

                    //    }
                    //}
                    for (var i = 0; i < n; i++) {
                        // REPLACE THE ENTIRE 'switch' BLOCK WITH THIS:
                        switch (i) {
                            case 0: // NEW: Checkbox
                                tds += "<td style='width:5%;'align='center'>";
                                // Use 'chkStaff' class and the Staff ID
                                tds += "<input type='checkbox' class='chkStaff' value='" + msg.d[z].ID + "' />";
                                tds += "</td>";
                                break;
                            case 1: // OLD case 0: SrNo
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 2: // OLD case 1: Staff ID and Name
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].ID;
                                tds += "</td>";
                                tds += "<td style='width:15%;'align='left'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3: // OLD case 2: Designation
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 4: // OLD case 3: BankName (Blood Group)
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;
                            case 5: // OLD case 4: BirthDate
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].BirthDate;
                                tds += "</td>";
                                break;
                            case 6: // OLD case 5: ContactNo
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].ContactNo;
                                tds += "</td>";
                                break;
                            case 7: // OLD case 6: Address
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                            case 8: // OLD case 7: Email
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Email;
                                tds += "</td>";
                                break;
                            case 9: // OLD case 8: Images
                                tds += "<td style='width:20%;'align='left' >";
                                if (msg.d[z].ImagepathF != "") {
                                    //tds += "<img style=' width:100px; height:100px;'  src='" + msg.d[z].ImagepathF + "' />";
                                    tds += "<img style=' width:100px; height:100px;' src='" + msg.d[z].ImagepathF + "?v=" + new Date().getTime() + "' />";
                                }
                                else {
                                    tds += "<img style=' width:100px; height:100px;'  src='../Images/Staff/NoPhoto.jpg' />";
                                }
                                tds += "</td>";
                                tds += "<td style='width:20%;'align='left' >";
                                if (msg.d[z].Imagepath != "") {
                                    tds += "<img style=' width:100px; height:100px;'  src='" + msg.d[z].Imagepath + "' />";
                                }
                                else {
                                    tds += "<img style=' width:100px; height:100px;'  src='../Images/Staff/NoPhoto.jpg' />";
                                }
                                tds += "</td>";
                                break;
                        }
                        // END OF REPLACED BLOCK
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



        function fngetexcel() {
            debugger;
            if ($('#ddlgroup option:selected').text() == "YYY" || $('#ddlgroup option:selected').text() == "Select") {
                window.location = 'detailforstaffidcard.aspx?Heading=Student List Register&Name=DETAIL FOR STAFF ID CARD PRINT';
            }
            else
                window.location = 'detailforstaffidcard.aspx?Heading=Student List Register&Name=Student List';
        }

        function fngetpdf() {
            debugger;
            if ($('#ddlgroup option:selected').text() == "YYY" || $('#ddlgroup option:selected').text() == "Select") {
                window.location = 'detailforstaffidcard.aspx?Heading=Student List Register&Name=STAFF DETAILS PDF';
            }
            else
                window.location = 'detailforstaffidcard.aspx?Heading=Student List Register&Name=Student List';
        }

        function downloadZip() {
            var selectedIds = [];
            $('.chkStaff:checked').each(function () {
                selectedIds.push($(this).val());
            });

            if (selectedIds.length === 0) {
                alert("Please select at least one staff.");
                return;
            }

            $.ajax({
                type: "POST",
                url: "detailforstaffidcard.aspx/GenerateZipForSelected",
                data: JSON.stringify({ ids: selectedIds.join(',') }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    if (res.d) {
                        // Trigger download
                        window.location = res.d; // res.d = URL of generated ZIP
                    }
                },
                error: function (xhr) {
                    alert("Error generating ZIP: " + xhr.statusText);
                }
            });
        }

        function loadDefaultColors() {
            $.ajax({
                type: "POST",
                url: "detailforstaffidcard.aspx/GetDefaultQrColors",
                data: JSON.stringify({
                    group: $('#ddlgroup option:selected').text()
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    if (res.d) {
                        $('#qrFg').val(res.d.fg);
                        $('#qrBg').val(res.d.bg);
                    }
                },
                error: function (xhr) {
                    console.log("Error loading default colors:");
                    console.log(xhr.responseText);
                }
            });
        }

    </script>
    <%--==================================HTML===============================--%>
    <input type="hidden" id="hiddenstaffID" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
        </ul>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <table width="100%" id="table1" class="data-table" style="font-family: Book Antiqua">

        <tr>

            <td class="Label" align="right" style="width: 34%;">FOR GROUP&nbsp;&nbsp;
            </td>

            <td class="Label" align="left">
                <select id="ddlgroup" class="form-control input-sm" style="width: 200px;">
                    <option value="0">YYY</option>
                </select>  </td>
                 <td class="Label" align="left" style="width:50%;">
                 <label>QR Foreground:</label>
                <input type="color" id="qrFg" value="#000000" style="border-radius:7px;"/>
                <label>QR Background:</label>
                <input type="color" id="qrBg" value="#ffffff" style="border-radius:7px;"/>
            </td>

        </tr>
        <tr>
            <td colspan="3" align="center">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetgropdetails();" />               
                <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetexcel();"
                    disabled="disabled" />
                <input class="btn btn-danger" id="btnPdf" value="Pdf" type="button" onclick="fngetpdf();"
                    disabled="disabled" />
                <input class="button btn-info" id="btnZip" value="ZIP DOWNLOAD" type="button" onclick="downloadZip();" disabled="disabled" />
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />                

            </td>
        </tr>
    </table>
    <table id="autocompleteTable" class="data-table" align="center" style="width: 90%; font-family: Book Antiqua">
        <tr>
            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 5%;">
                <input type="checkbox" id="chkSelectAll" onclick="toggleSelectAll(this);" />
            </td>
            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 5%;">
                <b>SrNo</b>
            </td>
            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 5%;">
                <b>Staff ID</b>
            </td>
            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 15%;">Name
            </td>
            <td class="Label" align="left" style="font-weight: bold; color: Blue; width: 5%;">Designation
            </td>
            <td class="Label" align="left" style="font-weight: bold; color: Blue; width: 5%;">Blood Group
            </td>
            <td class="Label" align="left" style="font-weight: bold; color: Blue; width: 10%;">Date of Birth
            </td>

            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 10%;">Contact No
            </td>
            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 20%;">Address
            </td>
            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 15%;">E-mail id
            </td>
            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 15%;">QR Scanner
            </td>
            <td class="Label" align="center" style="font-weight: bold; color: Blue; width: 15%;">Photo
            </td>
        </tr>
    </table>
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; width: 2px; vertical-align: middle; height: 5px; font-family: Verdana; color: #000000; position: absolute; top: 45%; left: 40%; right: 40%; margin-left: -88px; font-size: small; background-color: #3C8DBC"
            id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif" width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

