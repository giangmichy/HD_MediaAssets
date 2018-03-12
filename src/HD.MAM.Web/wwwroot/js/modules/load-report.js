define(['jquery', 'knockout', "xtrareportsjs/js/web-document-viewer"], function ($, ko) {
    var loadReport = {
        configs: {
            reportViewerContainerId: 'reportViewerContainer',
        },
        init: function (configs) {
            var _this = loadReport;
            $.extend(_this.configs, configs);
            _this.initialize(null);
        },
        initialize: function (modelJson) {
            var _this = loadReport;
            var viewerModel = ko.observable(null);
            console.log(modelJson);
            ko.cleanNode($("#" + _this.configs.reportViewerContainerId)[0]);
            ko.applyBindings($.extend(modelJson, { viewerModel: viewerModel }), $("#" + _this.configs.reportViewerContainerId)[0]);
        },
        load: function (data, reportName) {
            var _this = this;
            $.ajax({
                url: window.reportUrlBase + reportName,
                type: 'get',
                dataType: 'json',
                data: data,
                success: function (response) {
                    console.log(response);
                    if (typeof response == 'string') {

                        var modelJson = JSON.parse(response);
                        _this.initialize(modelJson);
                    }
                    else
                        if (typeof response == 'number')
                            if (response == 0)
                                alert(_localizer["No spot booking"]);
                            else alert(_localizer["Unknow error"]);
                },
                error: function (e) {
                    alert(_localizer["Error loading"]);
                }
            });
        },

    };
    return {
        init: loadReport.init,
        initialize: loadReport.initialize,
        load: loadReport.load,
    }
});