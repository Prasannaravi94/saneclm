//(function($){
//	jQuery(document).ready(function(){
//		$('select').niceSelect();
//	});
//})(jQuery);
(function ($) {
    jQuery(document).ready(function () {
        $('select:not(.ignore-nice-select)').niceSelect();
    });
})(jQuery);
