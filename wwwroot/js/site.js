// Job Tracker — small jQuery touches shared by every page.
$(function () {
    // Fade the green success banner away after a few seconds.
    var $alert = $('#successAlert');
    if ($alert.length) {
        setTimeout(function () {
            $alert.fadeOut(600, function () { $(this).remove(); });
        }, 4500);
    }

    // Highlight the nav link for the page we are on.
    var path = window.location.pathname.toLowerCase();
    $('.navbar-nav .nav-link').each(function () {
        var href = ($(this).attr('href') || '').toLowerCase();
        if (href && href !== '/' && path.indexOf(href) === 0) {
            $(this).addClass('active fw-bold');
        }
    });
});
