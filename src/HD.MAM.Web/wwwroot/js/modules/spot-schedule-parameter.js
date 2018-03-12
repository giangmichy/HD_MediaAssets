define(['jquery', 'knockout', 'module/timeband'], function ($, ko, timebandModule) {

    var TimeBand = function (id, name) {
        this.id = id;
        this.name = name;
    };
    var viewModel = {
        channelId: ko.observable(),
        onChannelSelectChange: function (_, e) {
        	var _this = this;
        	var channelId = _this.channelId();
            _this.timeBandSelects([]); // clear
            var data = timebandModule.listByChannelId(channelId);
            $.each(data, function (i, v) {
            	_this.timeBandSelects.push(new TimeBand(v.Id, v.Name));
            })
        },
        timeBandSelects: ko.observableArray(),
    }

    return viewModel;
});