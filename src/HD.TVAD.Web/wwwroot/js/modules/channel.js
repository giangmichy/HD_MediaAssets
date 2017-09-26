define(['module/manager'], function (manager) {

	var channel = {
		configs: {
		},
		init: function (configs) {
			var make = manager.common.makeTreeList;
			make.init(configs);
			console.log("This in channel.init: ", this);
		},
	}
	return {
		init: channel.init,
	}
});
