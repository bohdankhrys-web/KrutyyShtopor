function setButtons(disabled) {
    var els = document.querySelectorAll('input[type=submit], input[type=button], button');
    for (var i = 0; i < els.length; i++) els[i].disabled = disabled;
}
function lockButtons()   { setButtons(true); }
function unlockButtons() { setButtons(false); }

function lockAndGo(url) {
    lockButtons();
    setTimeout(function () { window.location.href = url; }, 2000);
}
function lockAndUnlock() {
    lockButtons();
    setTimeout(unlockButtons, 2000);
}