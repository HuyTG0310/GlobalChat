window.scrollChatToBottom = function (id) {
    var box = document.getElementById(id);
    if (box) {
        box.scrollTop = box.scrollHeight;
    }
};