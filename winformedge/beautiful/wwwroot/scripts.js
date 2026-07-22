var toastIcons = {
    success: '✓',
    error: '✕',
    warning: '⚠',
    info: 'ℹ'
};

function showToast(message, type, duration) {
    type = type || 'info';
    duration = duration || 3000;
    
    var container = document.getElementById('toastContainer');
    var toast = document.createElement('div');
    toast.className = 'toast ' + type;
    toast.innerHTML = '<span class="toast-icon">' + toastIcons[type] + '</span>' +
        '<span class="toast-message">' + message + '</span>' +
        '<span class="toast-close" onclick="closeToast(this)">✕</span>';
    container.appendChild(toast);
    
    setTimeout(function() {
        toast.style.animation = 'slideOut 0.3s ease forwards';
        setTimeout(function() {
            if (toast.parentNode) {
                toast.parentNode.removeChild(toast);
            }
        }, 300);
    }, duration);
}

function closeToast(element) {
    var toast = element.parentNode;
    toast.style.animation = 'slideOut 0.3s ease forwards';
    setTimeout(function() {
        if (toast.parentNode) {
            toast.parentNode.removeChild(toast);
        }
    }, 300);
}

function showSuccessMessage(message) {
    showToast(message, 'success', 3000);
}

function showErrorMessage(message, options) {
    var duration = (options && options.duration) || 8000;
    showToast(message, 'error', duration);
}

function showWarningMessage(message) {
    showToast(message, 'warning', 4000);
}

function showInfoMessage(message) {
    showToast(message, 'info', 3000);
}

async function callSum() {
    var a = parseInt(document.getElementById('num1').value) || 0;
    var b = parseInt(document.getElementById('num2').value) || 0;
    
    try {
        var result = await chrome.webview.hostObjects.bridge.sum(a, b);
        document.getElementById('result').style.display = 'block';
        document.getElementById('result').textContent = a + ' + ' + b + ' = ' + result;
        showInfoMessage('計算結果：' + a + ' + ' + b + ' = ' + result);
    } catch (e) {
        showErrorMessage('調用失敗：' + e.message);
    }
}

function minimizeWindow() {
    chrome.webview.hostObjects.bridge.minimize();
}

function maximizeWindow() {
    chrome.webview.hostObjects.bridge.maximize();
}

function closeWindow() {
    chrome.webview.hostObjects.bridge.close();
}

function handleKeyPress(event) {
    if (event.key === 'Enter') {
        var input = document.getElementById('messageInput');
        var message = input.value.trim();
        if (message) {
            showInfoMessage('你輸入了：' + message);
            input.value = '';
        } else {
            showWarningMessage('請輸入內容');
        }
    }
}
