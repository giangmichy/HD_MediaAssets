define(['module/make-grid'], function (makeGrid) {

	var annexContract = {
		configs: {
		},
		init: function (configs) {
			makeGrid.init(configs);
		},
	}
	return {
		init: annexContract.init,
	}
});
