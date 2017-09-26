define(['module/manager'], function (manager) {

	var annexContractPartnerPriceAtSignDate = {
		configs: {
		},
		init: function (configs) {
			var makeGrid = manager.common.makeGrid;
			makeGrid.init(configs);
		},
	}
	return {
		init: annexContractPartnerPriceAtSignDate.init,
	}
});
