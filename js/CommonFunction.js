function SaveStudentData(options, TableName, InputName, ColumnName) {
    var DataList = [];
    $("#" + TableName + " tr:gt(0)").each(function () {
        var row = $(this);
        var txt = row.find("input[name='" + InputName + "']");
        var value = $.trim(txt.val());
        if (value == "") {
            return true;
        }
        var splitValue = txt.attr("id").split('_');
        DataList.push({StudentCode: splitValue[2],Value: value,ColumnName: ColumnName,AcademicYear: $('#ddlYear').val(),Division: $('#ddldivision').val(),ClassName: $('#ddlclass').val(),Batch: $('#ddlbatch').val()});
    });
    if (DataList.length == 0) {
        jAlert(options.validationMessage);
        return;
    }
    $('#wait').show();
    $.ajax({
        type: "POST",
        url: options.url,
        data: JSON.stringify({DataList: DataList}),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            $('#wait').hide();
            if (msg.d == "1") {
                jAlert(options.successMessage,'Information Message',
                    function () {
                        if (options.callback) {
                            options.callback();
                        }
                    });

            } else {
                jAlert(msg.d);
            }
        },
        error: function () {
            $('#wait').hide();
            jAlert('Technical Error');
        }
    });
}