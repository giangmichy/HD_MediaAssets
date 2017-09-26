define(['module/manager'], function (manager) {

	var sponsorProgram = {
		configs: {
		},
		init: function (configs) {
			var make = manager.common.makeTreeList;
			make.init(configs);
		},
	}
	return {
		init: sponsorProgram.init,
	}
});
