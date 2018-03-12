define(['module/make-grid-v2'], function (makeGrid) {

       var module = {
            configs: {
            },
            init: function (configs) {
            	var _makeGrid = new makeGrid.make(); // get new instance
            	_makeGrid.init(configs);
            },
            listByTimeBandId: function (timeBandId) {
            	var url = "Manager/TimeBand/GetAllTimeBandSliceByTimeBandId";
            	var result = [];
            	$.ajax({
            		url: url,
            		async: false,
            		data: { timeBandId: timeBandId },
            		success: function (response) {
            			console.log(response);
            			if (typeof response == 'object') {
            				result = response.Data;
            			}
            		},
            		error: function () {
            			alert('error');
            		}
            	});
            	return result;
            }
        }
    return {
    	init: module.init,
    	listByTimeBandId: module.listByTimeBandId
    }
});
