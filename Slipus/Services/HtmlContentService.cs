namespace Slipus.Services
{
    public static class HtmlContentService
    {
        public static string GetMainPageHtml()
        {
            return @"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Payslip Generator</title>
    <style>
        * {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
}

body {
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    background: radial-gradient(circle at top, #2d2a2e 0%, #1e1c1f 100%);
    color: #f8f8f2;
    padding: 40px;
    min-height: 100vh;
    display: flex;
    flex-direction: column;
    align-items: center;
    overflow-x: hidden;
}

body::before {
    content: """";
    position: fixed;
    width: 600px;
    height: 600px;
    background: radial-gradient(circle, rgba(249,38,114,0.15), transparent 70%);
    top: -200px;
    left: -200px;
    animation: floatGlow 10s ease-in-out infinite alternate;
    z-index: 0;
}

@keyframes floatGlow {
    from { transform: translate(0,0); }
    to { transform: translate(100px, 80px); }
}

.container {
    max-width: 1400px;
    width: 100%;
    position: relative;
    z-index: 1;
}

.settings-bar {
    background: rgba(45, 42, 46, 0.9);
    backdrop-filter: blur(12px);
    border-radius: 12px;
    padding: 15px 25px;
    margin-bottom: 30px;
    display: flex;
    justify-content: space-between;
    align-items: center;
    border: 1px solid rgba(255,255,255,0.05);
    box-shadow: 4px 4px 15px rgba(0,0,0,0.5);
}

.version {
    font-size: 0.85em;
    color: #75715e;
    font-weight: 500;
}

.grid-row {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 30px;
    margin-bottom: 30px;
}

.header {
    text-align: center;
    margin-bottom: 60px;
}

.header h1 {
    font-size: 3em;
    background: linear-gradient(135deg, #f92672, #fd971f, #a6e22e);
    -webkit-background-clip: text;
    -webkit-text-fill-color: transparent;
    animation: gradientMove 6s linear infinite;
    background-size: 200% auto;
}

@keyframes gradientMove {
    0% { background-position: 0% }
    100% { background-position: 200% }
}

.header p {
    font-size: 1.2em;
    color: #a59f85;
}

.card {
    background: rgba(45, 42, 46, 0.7);
    backdrop-filter: blur(12px);
    border-radius: 18px;
    padding: 30px;
    border: 1px solid rgba(255,255,255,0.05);
    box-shadow: 8px 8px 20px rgba(0,0,0,0.6), -4px -4px 10px rgba(255,255,255,0.03);
    transition: all 0.4s ease;
    transform-style: preserve-3d;
}

.card:hover {
    transform: translateY(-8px) scale(1.02);
    box-shadow: 12px 12px 30px rgba(0,0,0,0.8), 0 0 20px rgba(249,38,114,0.25);
}

.card-title {
    font-size: 1.5em;
    margin-bottom: 15px;
    color: #66d9ef;
}

.card-description {
    color: #cfcfc2;
    margin-bottom: 20px;
    line-height: 1.6;
}

.button {
    background: linear-gradient(145deg, #3e3b3f, #2b292c);
    color: #f8f8f2;
    border: 1px solid rgba(255,255,255,0.05);
    padding: 14px 28px;
    border-radius: 10px;
    font-size: 1em;
    font-weight: 600;
    cursor: pointer;
    display: inline-block;
    text-decoration: none;
    margin-right: 10px;
    margin-bottom: 10px;
    box-shadow: 4px 4px 10px rgba(0,0,0,0.6), inset -2px -2px 5px rgba(255,255,255,0.05);
    transition: all 0.25s ease;
}

.button:hover {
    transform: translateY(-2px);
    box-shadow: 0 0 12px rgba(102,217,239,0.4), 6px 6px 14px rgba(0,0,0,0.8);
}

.button:active {
    transform: translateY(1px);
    box-shadow: inset 3px 3px 8px rgba(0,0,0,0.7);
}

.button-secondary {
    background: linear-gradient(145deg, #4b3b4f, #2f2533);
    color: #f92672;
}

.button-tertiary {
    background: linear-gradient(145deg, #4a3f2f, #2e281d);
    color: #fd971f;
}

.file-path {
    margin-top: 15px;
    padding: 12px;
    background: #272525;
    border-radius: 8px;
    font-size: 0.9em;
    color: #a6e22e;
    border: 1px solid rgba(255,255,255,0.05);
}

.file-path.no-file {
    color: #75715e;
    font-style: italic;
}

.instructions {
    background: rgba(39, 37, 37, 0.8);
    border-left: 4px solid #66d9ef;
    padding: 20px;
    border-radius: 10px;
    box-shadow: inset 0 0 10px rgba(0,0,0,0.6);
}

.instructions h3 {
    color: #66d9ef;
    margin-bottom: 15px;
}

.instructions ol {
    margin-left: 20px;
    line-height: 2;
}

.instructions li {
    color: #f8f8f2;
}

.overlay {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: rgba(0,0,0,0.7);
    z-index: 9999;
    display: none;
}

.password-dialog {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    background: rgba(45, 42, 46, 0.98);
    border: 2px solid #66d9ef;
    border-radius: 12px;
    padding: 30px;
    z-index: 10001;
    min-width: 450px;
    box-shadow: 0 10px 40px rgba(0,0,0,0.5);
    display: none;
}

.password-dialog h3 {
    color: #66d9ef;
    margin-bottom: 15px;
}

.password-input-box {
    margin-bottom: 10px;
}

.employee-dialog {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    background: rgba(45, 42, 46, 0.98);
    border: 2px solid #66d9ef;
    border-radius: 12px;
    padding: 30px;
    z-index: 10000;
    width: 800px;
    max-width: 90vw;
    max-height: 80vh;
    box-shadow: 0 10px 40px rgba(0,0,0,0.5);
    display: none;
    flex-direction: column;
}

.employee-dialog h3 {
    color: #66d9ef;
    margin-bottom: 20px;
}

.dialog-info {
    color: #a59f85;
    font-size: 13px;
    margin-bottom: 15px;
}

.filter-box {
    margin-bottom: 15px;
}

.filter-box input {
    width: 100%;
    padding: 10px;
    background: #1e1c1f;
    border: 1px solid rgba(255,255,255,0.1);
    border-radius: 6px;
    color: #f8f8f2;
    font-size: 14px;
}

.filter-box input:focus {
    outline: none;
    border-color: #66d9ef;
    box-shadow: 0 0 8px rgba(102, 217, 239, 0.3);
}

.employee-table-container {
    flex: 1;
    overflow-y: auto;
    margin-bottom: 20px;
    border: 1px solid rgba(255,255,255,0.1);
    border-radius: 8px;
}

.employee-table {
    width: 100%;
    border-collapse: collapse;
}

.employee-table thead {
    background: #3e3b3f;
    position: sticky;
    top: 0;
    z-index: 1;
}

.employee-table th {
    padding: 12px;
    text-align: left;
    color: #66d9ef;
    font-weight: 600;
    border-bottom: 2px solid rgba(255,255,255,0.1);
}

.employee-table tbody tr {
    background: rgba(30, 28, 31, 0.6);
    cursor: pointer;
    transition: all 0.2s;
}

.employee-table tbody tr:hover {
    background: rgba(102, 217, 239, 0.1);
}

.employee-table tbody tr.selected {
    background: rgba(102, 217, 239, 0.2);
}

.employee-table td {
    padding: 10px 12px;
    border-bottom: 1px solid rgba(255,255,255,0.05);
    color: #f8f8f2;
}

.employee-table input[type=checkbox] {
    width: 18px;
    height: 18px;
    cursor: pointer;
}

.employee-dialog-buttons {
    display: flex;
    gap: 10px;
    justify-content: space-between;
    align-items: center;
}

.format-options {
    display: flex;
    gap: 15px;
    align-items: center;
}

.format-options label {
    display: flex;
    align-items: center;
    gap: 8px;
    cursor: pointer;
    color: #f8f8f2;
    font-size: 14px;
}

.format-options input[type=checkbox] {
    width: 18px;
    height: 18px;
    cursor: pointer;
}

.action-buttons {
    display: flex;
    gap: 10px;
}

@media (max-width: 1024px) {
    .grid-row {
        grid-template-columns: 1fr;
    }
}
    </style>
</head>
<body>
    <div class='overlay' id='overlay'></div>
    
    <div class='password-dialog' id='passwordDialog'>
        <h3>🔒 Password Required</h3>
        <p id='passwordPromptMessage' style='color: #a59f85; margin-bottom: 20px;'>This Excel file is password protected. Please enter the password to proceed.</p>
        <div class='password-input-box'>
            <input type='password' id='passwordInput' placeholder='Enter password...' onkeypress='if(event.key===""Enter"""") submitPassword()' style='width: 100%; padding: 12px; background: #1e1c1f; border: 1px solid rgba(255,255,255,0.1); border-radius: 6px; color: #f8f8f2; font-size: 14px;'>
        </div>
        <div style='display: flex; gap: 10px; justify-content: flex-end; margin-top: 20px;'>
            <button class='button' onclick='submitPassword()' style='background: #76ab5b; margin: 0;'>Unlock</button>
            <button class='button button-secondary' onclick='cancelPassword()' style='margin: 0;'>Cancel</button>
        </div>
    </div>
    
    <div class='employee-dialog' id='employeeDialog'>
        <h3>Select Employees for Payslip Generation</h3>
        <div class='dialog-info'>
            <span id='selectedCount'>0</span> employee(s) selected
        </div>
        <div class='filter-box'>
            <input type='text' id='employeeFilter' placeholder='Filter by name or ID...' onkeyup='filterEmployees()'>
        </div>
        <div class='employee-table-container'>
            <table class='employee-table'>
                <thead>
                    <tr>
                        <th width='50'>
                            <input type='checkbox' id='selectAllEmployees' onchange='toggleSelectAllEmployees()' checked>
                        </th>
                        <th width='50%'>Name</th>
                        <th width='50%'>Employee ID</th>
                    </tr>
                </thead>
                <tbody id='employeeTableBody'>
                </tbody>
            </table>
        </div>
        <div class='employee-dialog-buttons'>
            <div class='format-options'>
                <label>
                    <input type='checkbox' id='dialogChkPDF' checked>
                    <span>PDF</span>
                </label>
                <label>
                    <input type='checkbox' id='dialogChkXLSX'>
                    <span>XLSX</span>
                </label>
            </div>
            <div class='action-buttons'>
                <button class='button' onclick='generateSelectedPayslips()' style='background: #76ab5b; margin: 0;'>Generate</button>
                <button class='button button-secondary' onclick='closeEmployeeDialog()' style='margin: 0;'>Cancel</button>
            </div>
        </div>
    </div>

    <div class='container'>
        <div class='header'>
            <h1>💸 Slipus</h1>
            <p>Payslip Generator</p>
        </div>

        <div class='grid-row'>
            <div class='card'>
                <div class='card-title'>💰 Load Salary Sheet</div>
                <div class='card-description'>
                    Select an Excel file containing employee salary information.
                </div>
                <button class='button' onclick='loadExcel()'>💰 Select Salary Sheet...</button>
                <div id='excelFilePath' class='file-path no-file'>No file selected</div>
            </div>

            <div class='card'>
                <div class='card-title'>📄 Select Pay Slip Template</div>
                <div class='card-description'>
                    Select the Excel template file used to generate payslips. It should have only one sheet.
                </div>
                <button class='button button-secondary' onclick='selectTemplate()'>📄 Select Payslip Template...</button>
                <div id='templateFilePath' class='file-path no-file'>No file selected</div>
            </div>
        </div>

        <div class='grid-row'>
            <div class='card'>
                <div class='card-title'>🚀 Generate Payslips</div>
                <div class='card-description'>
                    Generate payslips by selecting employees and output format.
                </div>

                <button class='button button-tertiary' onclick='generatePayslips()'>📄 Generate Payslips</button>
            </div>

            <div class='instructions'>
                <h3>📝 How to Use</h3>
                <ol>
                    <li>Make sure you have defined Excel column mappings in settings (⚙️)</li>
                    <li>Load your Excel salary sheet file with employee data</li>
                    <li>Select an Excel pay slip template file</li>
                    <li>Click Generate Payslips to select employees and output format</li>
                    <li>Choose PDF, XLSX, or both formats</li>
                    <li>Select specific employees or keep all selected (default)</li>
                    <li>Click Generate to create the payslips</li>
                </ol>
            </div>
        </div>
        <div class='settings-bar'>
            <span class='version'>Version 1.0</span>
            <button class='button' onclick='openSettings()' style='margin: 0;'>⚙️ Settings</button>
        </div>
    </div>

    <script>
        let allEmployees = [];
        let filteredEmployees = [];
        let currentPasswordContext = null;

        console.log('Main page loaded');

        function updateFilePath(elementId, filePath) {
            const element = document.getElementById(elementId);
            if (filePath) {
                element.textContent = filePath;
                element.className = 'file-path';
            } else {
                element.textContent = 'No file selected';
                element.className = 'file-path no-file';
            }
        }

        function loadExcel() {
            console.log('loadExcel clicked');
            window.chrome.webview.postMessage({ action: 'loadExcel' });
        }

        function selectTemplate() {
            console.log('selectTemplate clicked');
            window.chrome.webview.postMessage({ action: 'selectTemplate' });
        }

        function openSettings() {
            console.log('openSettings clicked');
            window.chrome.webview.postMessage({ action: 'openSettings' });
        }

        function generatePayslips() {
            console.log('generatePayslips clicked');
            window.chrome.webview.postMessage({ 
                action: 'requestEmployeeList'
            });
        }

        function showAlert(message) {
            const overlay = document.getElementById('overlay');
            const dialog = document.createElement('div');
            dialog.style.cssText = 'position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%); background: rgba(45, 42, 46, 0.98); border: 2px solid #66d9ef; border-radius: 12px; padding: 30px; z-index: 10001; box-shadow: 0 10px 40px rgba(0,0,0,0.5);';
            dialog.innerHTML = ""<p style='color: #f8f8f2; margin-bottom: 20px;'>"" + message + ""</p><button class='button' onclick='this.parentElement.remove(); document.getElementById(\""overlay\"").style.display = \""none\"";' style='background: #76ab5b;'>OK</button>"";
            
            overlay.style.display = 'block';
            document.body.appendChild(dialog);
        }

        function showPasswordDialog(fileType, message) {
            currentPasswordContext = fileType;
            document.getElementById('passwordPromptMessage').textContent = message || 'This Excel file is password protected. Please enter the password to proceed.';
            document.getElementById('passwordInput').value = '';
            document.getElementById('overlay').style.display = 'block';
            document.getElementById('passwordDialog').style.display = 'block';
            document.getElementById('passwordInput').focus();
        }

        function submitPassword() {
            const password = document.getElementById('passwordInput').value;
            if (!password) {
                showAlert('Please enter a password');
                return;
            }
    
            window.chrome.webview.postMessage({
                action: 'submitPassword',
                fileType: currentPasswordContext,
                password: password
            });
    
            cancelPassword();
        }

        function cancelPassword() {
            document.getElementById('overlay').style.display = 'none';
            document.getElementById('passwordDialog').style.display = 'none';
            document.getElementById('passwordInput').value = '';
            currentPasswordContext = null;
        }

        function showEmployeeDialog(employees) {
            console.log('Showing employee dialog with', employees.length, 'employees');
            allEmployees = employees;
            filteredEmployees = employees;
            
            // Reset checkboxes to default
            document.getElementById('dialogChkPDF').checked = true;
            document.getElementById('dialogChkXLSX').checked = false;
            document.getElementById('selectAllEmployees').checked = true;
            
            renderEmployeeTable();
            document.getElementById('overlay').style.display = 'block';
            document.getElementById('employeeDialog').style.display = 'flex';
            document.getElementById('employeeFilter').focus();
        }

        function closeEmployeeDialog() {
            document.getElementById('overlay').style.display = 'none';
            document.getElementById('employeeDialog').style.display = 'none';
            document.getElementById('employeeFilter').value = '';
        }

        function renderEmployeeTable() {
            const tbody = document.getElementById('employeeTableBody');
            tbody.innerHTML = '';
            const selectAllChecked = document.getElementById('selectAllEmployees').checked;

            filteredEmployees.forEach((emp) => {
                const row = document.createElement('tr');
                const isChecked = selectAllChecked;
                
                if (isChecked) {
                    row.classList.add('selected');
                }
                
                row.onclick = function(e) {
                    if (e.target.type !== 'checkbox') {
                        const checkbox = row.querySelector('input[type=checkbox]');
                        checkbox.checked = !checkbox.checked;
                        row.classList.toggle('selected', checkbox.checked);
                        updateSelectedCount();
                    }
                };
                
                row.innerHTML = ""<td><input type='checkbox' class='emp-select' data-index='"" + emp.index + ""' onchange='toggleEmployeeSelection(this)' "" + (isChecked ? 'checked' : '') + ""></td>"" +
                    ""<td>"" + escapeHtml(emp.name) + ""</td>"" +
                    ""<td>"" + escapeHtml(emp.id) + ""</td>"";
                
                tbody.appendChild(row);
            });

            updateSelectedCount();
        }

        function escapeHtml(text) {
            if (!text) return '';
            const div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }

        function filterEmployees() {
            const filter = document.getElementById('employeeFilter').value.toLowerCase();
            filteredEmployees = allEmployees.filter(emp => 
                emp.name.toLowerCase().includes(filter) || 
                emp.id.toLowerCase().includes(filter)
            );
            renderEmployeeTable();
        }

        function toggleSelectAllEmployees() {
            const selectAll = document.getElementById('selectAllEmployees');
            const checkboxes = document.querySelectorAll('.emp-select');
            const rows = document.querySelectorAll('#employeeTableBody tr');
            
            checkboxes.forEach((cb, index) => {
                cb.checked = selectAll.checked;
                if (selectAll.checked) {
                    rows[index].classList.add('selected');
                } else {
                    rows[index].classList.remove('selected');
                }
            });
            
            updateSelectedCount();
        }

        function toggleEmployeeSelection(checkbox) {
            const row = checkbox.closest('tr');
            row.classList.toggle('selected', checkbox.checked);
            updateSelectedCount();
            
            // Update select all checkbox
            const allCheckboxes = document.querySelectorAll('.emp-select');
            const checkedCheckboxes = document.querySelectorAll('.emp-select:checked');
            document.getElementById('selectAllEmployees').checked = allCheckboxes.length === checkedCheckboxes.length;
        }

        function updateSelectedCount() {
            const selectedCount = document.querySelectorAll('.emp-select:checked').length;
            document.getElementById('selectedCount').textContent = selectedCount;
        }

        function generateSelectedPayslips() {
            const selected = Array.from(document.querySelectorAll('.emp-select:checked'))
                .map(cb => parseInt(cb.dataset.index));
            
            if (selected.length === 0) {
                showAlert('Please select at least one employee');
                return;
            }

            const generatePDF = document.getElementById('dialogChkPDF').checked;
            const generateXLSX = document.getElementById('dialogChkXLSX').checked;

            if (!generatePDF && !generateXLSX) {
                showAlert('Please select at least one output format (PDF or XLSX)');
                return;
            }

            console.log('Generating for selected employees:', selected);

            window.chrome.webview.postMessage({
                action: 'generateSelectedPayslips',
                selectedIndices: selected,
                generatePDF: generatePDF,
                generateXLSX: generateXLSX
            });

            closeEmployeeDialog();
        }

        window.chrome.webview.addEventListener('message', (event) => {
            console.log('Received message:', event.data);

            if (event.data.action === 'updateExcelPath') {
                updateFilePath('excelFilePath', event.data.path);
            }
            else if (event.data.action === 'updateTemplatePath') {
                updateFilePath('templateFilePath', event.data.path);
            }
            else if (event.data.action === 'showEmployeeList') {
                showEmployeeDialog(event.data.employees);
            }
            else if (event.data.action === 'showPasswordDialog') {
                showPasswordDialog(event.data.fileType, event.data.message);
            }
            else if (event.data.action === 'showLoading') {
                showLoading(event.data.title, event.data.message);
            }
            else if (event.data.action === 'hideLoading') {
                hideLoading();
            }
        });
    </script>
</body>
</html>";
        }

        public static string GetSettingsPageHtml()
        {
            return @"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Settings - Field Mappings</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: radial-gradient(circle at top, #2d2a2e 0%, #1e1c1f 100%);
            color: #f8f8f2;
            padding: 40px;
            min-height: 100vh;
            overflow-x: hidden;
        }

        .container {
            max-width: 1600px;
            width: 100%;
            margin: 0 auto;
        }

        .header {
            background: rgba(45, 42, 46, 0.9);
            backdrop-filter: blur(12px);
            border-radius: 12px;
            padding: 20px 30px;
            margin-bottom: 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            border: 1px solid rgba(255,255,255,0.05);
            box-shadow: 4px 4px 15px rgba(0,0,0,0.5);
        }

        .header h1 {
            font-size: 2em;
            color: #66d9ef;
            margin: 0;
        }

        .instructions {
            background: rgba(39, 37, 37, 0.8);
            border-left: 4px solid #66d9ef;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            color: #cfcfc2;
            line-height: 1.8;
        }

        .table-container {
            background: rgba(45, 42, 46, 0.7);
            backdrop-filter: blur(12px);
            border-radius: 12px;
            padding: 20px;
            border: 1px solid rgba(255,255,255,0.05);
            margin-bottom: 20px;
            overflow-x: auto;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            min-width: 800px;
        }

        thead {
            background: #3e3b3f;
        }

        th {
            padding: 15px;
            text-align: left;
            color: #66d9ef;
            font-weight: 600;
            border-bottom: 2px solid rgba(255,255,255,0.1);
        }

        tbody tr {
            background: rgba(30, 28, 31, 0.6);
            transition: all 0.2s;
        }

        tbody tr:hover {
            background: rgba(102, 217, 239, 0.1);
        }

        tbody tr:nth-child(even) {
            background: rgba(45, 42, 46, 0.4);
        }

        tbody tr:nth-child(even):hover {
            background: rgba(102, 217, 239, 0.1);
        }

        td {
            padding: 12px 15px;
            border-bottom: 1px solid rgba(255,255,255,0.05);
        }

        input[type='text'], input[type='checkbox'] {
            background: #1e1c1f;
            border: 1px solid rgba(255,255,255,0.1);
            color: #f8f8f2;
        }

        input[type='text'] {
            width: 100%;
            padding: 8px 12px;
            border-radius: 6px;
            font-size: 14px;
            font-family: 'Segoe UI', sans-serif;
            transition: border-color 0.2s, box-shadow 0.2s;
        }

        input[type='text']:focus {
            outline: none;
            border-color: #66d9ef;
            box-shadow: 0 0 8px rgba(102, 217, 239, 0.3);
        }

        /* Warning style for empty or dash values */
        input[type='text'].value-warning {
            border: 2px solid #ff9800 !important;
            box-shadow: 0 0 8px rgba(255, 152, 0, 0.3);
        }

        input[type='text'].value-warning:focus {
            border-color: #ff9800 !important;
            box-shadow: 0 0 12px rgba(255, 152, 0, 0.5);
        }

        input[type='checkbox'] {
            width: 18px;
            height: 18px;
            cursor: pointer;
        }

        .btn {
            padding: 10px 20px;
            border: none;
            border-radius: 8px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.2s;
            font-size: 14px;
            margin-right: 10px;
            font-family: 'Segoe UI', sans-serif;
        }

        .btn-primary {
            background: linear-gradient(145deg, #3e3b3f, #2b292c);
            color: #66d9ef;
        }

        .btn-success {
            background: #76ab5b;
            color: white;
        }

        .btn-danger {
            background: #f4435a;
            color: white;
        }

        .btn-secondary {
            background: #636363;
            color: white;
        }

        .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(0,0,0,0.4);
        }

        .btn:active {
            transform: translateY(0);
        }

        .btn-remove {
            background: #f4435a;
            color: white;
            padding: 6px 12px;
            border-radius: 6px;
            font-size: 12px;
            border: none;
            cursor: pointer;
            font-weight: 600;
        }

        .actions {
            display: flex;
            gap: 10px;
            margin-bottom: 20px;
        }

        .footer-actions {
            display: flex;
            justify-content: flex-end;
            gap: 10px;
            margin-top: 20px;
        }

        .status-message {
            padding: 15px 20px;
            border-radius: 8px;
            margin-bottom: 20px;
            display: none;
            font-weight: 600;
            text-align: center;
        }

        .status-message.error {
            background: rgba(244, 67, 90, 0.2);
            border: 1px solid #f4435a;
            color: #ff6b7a;
        }

        .status-message.success {
            background: rgba(118, 171, 91, 0.2);
            border: 1px solid #76ab5b;
            color: #a6e22e;
        }

        .status-message.warning {
            background: rgba(255, 152, 0, 0.2);
            border: 1px solid #ff9800;
            color: #ffa726;
        }

        .confirm-dialog {
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background: rgba(45, 42, 46, 0.98);
            border: 2px solid #66d9ef;
            border-radius: 12px;
            padding: 30px;
            z-index: 10000;
            min-width: 400px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.5);
            display: none;
        }

        .confirm-dialog h3 {
            color: #66d9ef;
            margin-bottom: 15px;
        }

        .confirm-dialog p {
            color: #f8f8f2;
            margin-bottom: 20px;
        }

        .confirm-dialog-buttons {
            display: flex;
            gap: 10px;
            justify-content: flex-end;
        }

        .overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.7);
            z-index: 9999;
            display: none;
        }

        .loading {
            text-align: center;
            padding: 40px;
            color: #66d9ef;
            font-size: 16px;
        }
    </style>
</head>
<body>
    <div class='overlay' id='overlay'></div>
    <div class='confirm-dialog' id='confirmDialog'>
        <h3>Confirm Action</h3>
        <p id='confirmMessage'></p>
        <div class='confirm-dialog-buttons'>
            <button class='btn btn-danger' onclick='confirmYes()'>Yes</button>
            <button class='btn btn-secondary' onclick='confirmNo()'>No</button>
        </div>
    </div>

    <div class='container'>
        <div class='header'>
            <h1>⚙️ Configure Field Mappings</h1>
            <button class='btn btn-secondary' onclick='goBack()'>← Back</button>
        </div>

        <div class='instructions'>
            <strong>Define how data from your salary sheet maps to cells in the payslip template:</strong><br>
            • <strong>Description:</strong> A name for the field (e.g., 'Name', 'Basic Salary')<br>
            • <strong>Salary Sheet Column(s)/Cell:</strong> Column letter(s) or specific cell in salary sheet (e.g., 'B', 'E,F,G' for sum,  'C12' for specific cell)<br>
            • <strong>Payslip Template Cell:</strong> Cell in payslip template where the value should be placed (e.g., 'E5')<br>
            • <strong>Tag:</strong> Special identifier (NAME = employee name, MONTH = month/year, ID = employee EPF number, leave empty for others)<br>
            <em style='color: #ff9800;'>* Fields with orange borders indicates undefiend columns/cells</em>
        </div>

        <div id='statusMessage' class='status-message'></div>

        <div class='actions'>
            <button class='btn btn-success' onclick='addRow()'>➕ Add Row</button>
            <button class='btn btn-danger' onclick='removeSelectedRows()'>➖ Remove Selected</button>
        </div>

        <div class='table-container'>
            <table id='mappingsTable'>
                <thead>
                    <tr>
                        <th width='50'>
                            <input type='checkbox' id='selectAll' onchange='toggleSelectAll()'>
                        </th>
                        <th width='25%'>Description</th>
                        <th width='25%'>Salary Sheet Column(s)/Cell</th>
                        <th width='20%'>Payslip Template Cell</th>
                        <th width='15%'>Tag</th>
                        <th width='80'>Actions</th>
                    </tr>
                </thead>
                <tbody id='mappingsBody'>
                    <tr>
                        <td colspan='6' class='loading'>
                            Loading mappings...
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class='footer-actions'>
            <button class='btn btn-primary' onclick='saveSettings()'>💾 Save Settings</button>
            <button class='btn btn-secondary' onclick='goBack()'>✖️ Cancel</button>
        </div>
    </div>

    <script>
        let mappings = [];
        let confirmCallback = null;

        console.log('Settings page loaded');

        function showStatus(message, type) {
            const statusEl = document.getElementById('statusMessage');
            statusEl.textContent = message;
            statusEl.className = 'status-message ' + type;
            statusEl.style.display = 'block';
            
            setTimeout(() => {
                statusEl.style.display = 'none';
            }, 5000);
        }

        function showConfirm(message, callback) {
            document.getElementById('confirmMessage').textContent = message;
            document.getElementById('overlay').style.display = 'block';
            document.getElementById('confirmDialog').style.display = 'block';
            confirmCallback = callback;
        }

        function confirmYes() {
            document.getElementById('overlay').style.display = 'none';
            document.getElementById('confirmDialog').style.display = 'none';
            if (confirmCallback) {
                confirmCallback(true);
                confirmCallback = null;
            }
        }

        function confirmNo() {
            document.getElementById('overlay').style.display = 'none';
            document.getElementById('confirmDialog').style.display = 'none';
            if (confirmCallback) {
                confirmCallback(false);
                confirmCallback = null;
            }
        }

        function isEmptyOrDash(value) {
            const trimmed = (value || '').trim();
            return trimmed === '' || trimmed === '-';
        }

        function loadMappings(data) {
            console.log('Loading mappings:', data);
            mappings = data || [];
            renderTable();
        }

        function renderTable() {
            console.log('Rendering table with', mappings.length, 'mappings');
            const tbody = document.getElementById('mappingsBody');
            tbody.innerHTML = '';

            if (mappings.length === 0) {
                tbody.innerHTML = ""<tr><td colspan='6' style='text-align: center; padding: 40px; color: #a59f85;'>No mappings found. Click 'Add Row' to create your first mapping.</td></tr>"";
                return;
            }

            mappings.forEach((mapping, index) => {
                const row = document.createElement('tr');
                
                const sourceWarning = isEmptyOrDash(mapping.SourceColumn) ? 'value-warning' : '';
                const targetWarning = isEmptyOrDash(mapping.TargetCell) ? 'value-warning' : '';
                
                row.innerHTML = ""<td><input type='checkbox' class='row-select' data-index='"" + index + ""'></td>"" +
                    ""<td><input type='text' value='"" + escapeHtml(mapping.Description || '') + ""' onchange='updateMapping("" + index + "", \""Description\"", this.value)'></td>"" +
                    ""<td><input type='text' class='"" + sourceWarning + ""' value='"" + escapeHtml(mapping.SourceColumn || '') + ""' onchange='updateMapping("" + index + "", \""SourceColumn\"", this.value)'></td>"" +
                    ""<td><input type='text' class='"" + targetWarning + ""' value='"" + escapeHtml(mapping.TargetCell || '') + ""' onchange='updateMapping("" + index + "", \""TargetCell\"", this.value)'></td>"" +
                    ""<td><input type='text' value='"" + escapeHtml(mapping.Tag || '') + ""' onchange='updateMapping("" + index + "", \""Tag\"", this.value)' placeholder='Optional'></td>"" +
                    ""<td><button class='btn-remove' onclick='removeRow("" + index + "")'>Remove</button></td>"";
                
                tbody.appendChild(row);
            });
        }

        function escapeHtml(text) {
            if (!text) return '';
            const div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }

        function updateMapping(index, field, value) {
            mappings[index][field] = value;
            console.log('Updated mapping', index, field, value);
            
            // Re-render the table to update warning styles
            if (field === 'SourceColumn' || field === 'TargetCell') {
                renderTable();
            }
        }

        function addRow() {
            console.log('Adding new row');
            mappings.push({
                Description: 'New Field',
                SourceColumn: '',
                TargetCell: '',
                Tag: ''
            });
            renderTable();
            
            setTimeout(() => {
                const inputs = document.querySelectorAll(""#mappingsBody tr:last-child input[type='text']"");
                if (inputs.length > 0) {
                    inputs[0].focus();
                    inputs[0].select();
                }
            }, 100);
        }

        function removeRow(index) {
            showConfirm('Are you sure you want to remove this field mapping?', (confirmed) => {
                if (confirmed) {
                    mappings.splice(index, 1);
                    renderTable();
                    showStatus('Row removed successfully.', 'success');
                }
            });
        }

        function removeSelectedRows() {
            const checkboxes = document.querySelectorAll('.row-select:checked');
            if (checkboxes.length === 0) {
                showStatus('Please select at least one row to remove.', 'warning');
                return;
            }

            showConfirm('Are you sure you want to remove ' + checkboxes.length + ' selected row(s)?', (confirmed) => {
                if (confirmed) {
                    const indices = Array.from(checkboxes).map(cb => parseInt(cb.dataset.index)).sort((a, b) => b - a);
                    indices.forEach(index => mappings.splice(index, 1));
                    renderTable();
                    showStatus(indices.length + ' row(s) removed successfully.', 'success');
                }
            });
        }

        function toggleSelectAll() {
            const selectAll = document.getElementById('selectAll');
            const checkboxes = document.querySelectorAll('.row-select');
            checkboxes.forEach(cb => cb.checked = selectAll.checked);
        }

        function validateMappings() {
            let hasNameTag = false;
            let hasMonthTag = false;
            let hasIdTag = false;

            for (let mapping of mappings) {
                if (!mapping.Description || mapping.Description.trim() === '') {
                    showStatus('All rows must have a description.', 'error');
                    return false;
                }

                const tag = (mapping.Tag || '').trim().toUpperCase();
                
                if (tag === 'NAME') {
                    if (hasNameTag) {
                        showStatus('Only one field can have the NAME tag!', 'error');
                        return false;
                    }
                    hasNameTag = true;
                } else if (tag === 'MONTH') {
                    if (hasMonthTag) {
                        showStatus('Only one field can have the MONTH tag!', 'error');
                        return false;
                    }
                    hasMonthTag = true;
                } else if (tag === 'ID') {
                    if (hasIdTag) {
                        showStatus('Only one field can have the ID tag!', 'error');
                        return false;
                    }
                    hasIdTag = true;
                }
            }

            if (!hasNameTag) {
                showStatus('You must have one field with the NAME tag!', 'error');
                return false;
            }

            if (!hasMonthTag) {
                showStatus('You must have one field with the MONTH tag!', 'error');
                return false;
            }

            if (!hasIdTag) {
                showStatus('You must have one field with the ID tag!', 'error');
                return false;
            }

            return true;
        }

        function saveSettings() {
            console.log('Saving settings...');
            if (!validateMappings()) {
                return;
            }

            const cleanedMappings = mappings.map(m => ({
                Description: (m.Description || '').trim(),
                SourceColumn: (m.SourceColumn || '').trim(),
                TargetCell: (m.TargetCell || '').trim(),
                Tag: (m.Tag || '').trim().toUpperCase()
            }));

            console.log('Sending save request:', cleanedMappings);
            window.chrome.webview.postMessage({
                action: 'saveSettings',
                mappings: cleanedMappings
            });
        }

        function goBack() {
            console.log('Going back to main page');
            window.chrome.webview.postMessage({
                action: 'goBackToMain'
            });
        }

        // Listen for messages from C#
        window.chrome.webview.addEventListener('message', (event) => {
            console.log('Received message:', event.data);
            
            if (event.data.action === 'loadMappings') {
                loadMappings(event.data.mappings || []);
            } else if (event.data.action === 'saveSuccess') {
                showStatus('✓ Settings saved successfully!', 'success');
                setTimeout(() => goBack(), 1500);
            } else if (event.data.action === 'saveError') {
                showStatus('❌ ' + event.data.message, 'error');
            }
        });

        // Request mappings when page loads
        setTimeout(() => {
            console.log('Requesting mappings from C#...');
            window.chrome.webview.postMessage({ action: 'requestMappings' });
        }, 500);
    </script>
</body>
</html>";
        }
    }
}