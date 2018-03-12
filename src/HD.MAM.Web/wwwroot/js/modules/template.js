define(['module/make-grid-v2'], function (makeGrid) {

       var module = {
            configs: {
            },
            init: function (configs) {
            	var _makeGrid = new makeGrid.make(); // get new instance
            	_makeGrid.init(configs);
            },
        }
    return {
    	init: module.init,
    }
});
