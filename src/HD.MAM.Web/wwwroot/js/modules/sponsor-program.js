define(['module/make-grid', 'module/search'], function (makeGrid, search) {

	var sponsorProgram = {
		configs: {
			filter: function (filterText) {
			}
		},
		init: function (configs) {
			var _this = sponsorProgram;
			$.extend(_this.configs, configs);
			makeGrid.init(_this.configs);
			search.init(_this.configs);
		},
	}
	return {
		init: sponsorProgram.init,
	}
});
