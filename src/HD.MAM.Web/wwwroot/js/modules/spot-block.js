define(['module/make-grid-v2', 'module/search-component-module'], function (makeGrid, search) {
	$('#modal').on('shown.bs.modal', function () {
		$('#Length').focus();
	});
	var spotBlock = {
		configs: {
			filter: function (filterText) {
			},
		},
		init: function (configs) {
			var _this = spotBlock;
			$.extend(_this.configs, configs);
			makeGrid.init(_this.configs);
			search.init(_this.configs);
		},

	};
    return {
        init: spotBlock.init,
    }
});
