function editTopic(topicId) {
    const topicSpan = document.getElementById(topicId);
    const currentText = topicSpan.textContent;
    
    // Create input field
    const input = document.createElement('input');
    input.type = 'text';
    input.value = currentText;
    input.className = 'form-control d-inline-block';
    input.style.width = 'auto';
    input.style.minWidth = '200px';
    
    // Create save and cancel buttons
    const saveBtn = document.createElement('button');
    saveBtn.innerHTML = '<i class="bi bi-check-lg"></i>';
    saveBtn.className = 'btn btn-success btn-sm ms-2';
    saveBtn.title = 'Save';
    
    const cancelBtn = document.createElement('button');
    cancelBtn.innerHTML = '<i class="bi bi-x-lg"></i>';
    cancelBtn.className = 'btn btn-secondary btn-sm ms-1';
    cancelBtn.title = 'Cancel';
    
    // Replace span with input and buttons
    const parent = topicSpan.parentNode;
    const editIcon = parent.querySelector('.edit-icon');
    
    parent.replaceChild(input, topicSpan);
    editIcon.style.display = 'none';
    parent.appendChild(saveBtn);
    parent.appendChild(cancelBtn);
    
    input.focus();
    input.select();
    
    // Save function
    function saveTopic() {
        const newText = input.value.trim();
        if (newText) {
            topicSpan.textContent = newText;
            parent.replaceChild(topicSpan, input);
            parent.removeChild(saveBtn);
            parent.removeChild(cancelBtn);
            editIcon.style.display = 'inline';
            
            // Here you could add AJAX call to save to server
            console.log('Topic updated:', newText);
        }
    }
    
    // Cancel function
    function cancelEdit() {
        parent.replaceChild(topicSpan, input);
        parent.removeChild(saveBtn);
        parent.removeChild(cancelBtn);
        editIcon.style.display = 'inline';
    }
    
    // Event listeners
    saveBtn.onclick = saveTopic;
    cancelBtn.onclick = cancelEdit;
    
    // Save on Enter, cancel on Escape
    input.onkeydown = function(e) {
        if (e.key === 'Enter') {
            saveTopic();
        } else if (e.key === 'Escape') {
            cancelEdit();
        }
    };
    
    // Cancel if clicking outside
    input.onblur = function() {
        setTimeout(cancelEdit, 100); // Small delay to allow button clicks
    };
    
    // Prevent blur when clicking save/cancel buttons
    saveBtn.onmousedown = function(e) { e.preventDefault(); };
    cancelBtn.onmousedown = function(e) { e.preventDefault(); };
}

// Attendance Functions
function markAllPresent() {
    // Get all "present" radio buttons for students
    const presentButtons = document.querySelectorAll('input[type="radio"][value="present"]');
    
    // Check all "present" radio buttons for students (those with names starting with "attendance_")
    presentButtons.forEach(radio => {
        if (radio.name.startsWith('attendance_')) {
            radio.checked = true;
        }
    });
}

function toggleAllOnline() {
    // Get the header checkbox
    const headerCheckbox = document.querySelector('input[name="select_all_online"]');
    
    // Get all online checkboxes for students
    const onlineCheckboxes = document.querySelectorAll('input[type="checkbox"]');
    
    // Set all student online checkboxes to match the header checkbox
    onlineCheckboxes.forEach(checkbox => {
        if (checkbox.name.startsWith('online_')) {
            checkbox.checked = headerCheckbox.checked;
        }
    });
}

// Session Tab Active State Management
function setActiveSession(clickedButton) {
    // Remove active classes from all session buttons
    const allSessionButtons = document.querySelectorAll('#myTab button');
    allSessionButtons.forEach(button => {
        button.classList.remove('active', 'text-light', 'bg-primary');
        button.classList.add('bg-light', 'text-primary');
        button.setAttribute('aria-selected', 'false');
    });
    
    // Add active classes to clicked button
    clickedButton.classList.remove('bg-light', 'text-primary');
    clickedButton.classList.add('active', 'text-light', 'bg-primary');
    clickedButton.setAttribute('aria-selected', 'true');
}

// Initialize session button click handlers when page loads
document.addEventListener('DOMContentLoaded', function() {
    const sessionButtons = document.querySelectorAll('#myTab button');
    sessionButtons.forEach(button => {
        button.addEventListener('shown.bs.tab', function(e) {
            setActiveSession(e.target);
        });
    });
});

// Comment Modal Functions
function openCommentModal(studentId, studentName) {
    document.getElementById('studentId').value = studentId;
    document.getElementById('studentName').textContent = studentName;
    document.getElementById('commentDate').value = new Date().toISOString().split('T')[0];
    
    // Clear previous form data
    document.getElementById('commentForm').reset();
    document.getElementById('studentId').value = studentId; // Reset this after form reset
    document.getElementById('commentDate').value = new Date().toISOString().split('T')[0]; // Reset date
}

function saveComment() {
    const studentId = document.getElementById('studentId').value;
    const commentType = document.getElementById('commentType').value;
    const commentText = document.getElementById('commentText').value;
    const commentDate = document.getElementById('commentDate').value;
    const privateComment = document.getElementById('privateComment').checked;

    if (!commentText.trim()) {
        alert('Please enter a comment before saving.');
        return;
    }

    // Here you would typically send this data to your server
    const commentData = {
        studentId: studentId,
        type: commentType,
        text: commentText,
        date: commentDate,
        isPrivate: privateComment,
        teacherId: window.currentTeacher || 'Unknown', // Will be set from server
        timestamp: new Date().toISOString()
    };

    console.log('Saving comment:', commentData);
    
    // Show success message
    alert(`Comment saved for student ID: ${studentId}`);
    
    // Close modal
    const modal = bootstrap.Modal.getInstance(document.getElementById('commentModal'));
    modal.hide();
    
    // Optionally update the quick comment field
    const quickCommentField = document.querySelector(`input[name="comment_${studentId}"]`);
    if (quickCommentField && commentText.length <= 50) {
        quickCommentField.value = commentText.substring(0, 50) + (commentText.length > 50 ? '...' : '');
    }
}



function changeGroup() {
    // This function is called from the header group selector
    const headerSelector = document.getElementById('groupSelector');
    if (headerSelector) {
        changeGroupInSession(headerSelector.value);
    }
}



// Initialize modal date picker when modal opens
document.addEventListener('DOMContentLoaded', function() {
    const datePickerModal = document.getElementById('datePickerModal');
    if (datePickerModal) {
        datePickerModal.addEventListener('shown.bs.modal', function() {
            const modalDatePicker = document.getElementById('modalDatePicker');
            if (modalDatePicker) {
                // Set to current date if not already set
                if (!modalDatePicker.value) {
                    const today = new Date();
                    const todayString = today.getFullYear() + '-' + 
                                       String(today.getMonth() + 1).padStart(2, '0') + '-' + 
                                       String(today.getDate()).padStart(2, '0');
                    modalDatePicker.value = todayString;
                }
                modalDatePicker.focus();
            }
        });
    }
});







// Date Functions - Fixed and Complete
console.log('Dashboard.js loaded successfully');

function applySelectedDate() {
    const modalDatePicker = document.getElementById('modalDatePicker');
    if (modalDatePicker && modalDatePicker.value) {
        console.log('Applying date:', modalDatePicker.value);
        updateSelectedDate(modalDatePicker.value);
        
        // Close the modal
        const modalElement = document.getElementById('datePickerModal');
        if (modalElement) {
            const modal = bootstrap.Modal.getInstance(modalElement) || new bootstrap.Modal(modalElement);
            modal.hide();
        }
    } else {
        alert('Please select a date first.');
    }
}

function setToday() {
    const today = new Date();
    const todayString = today.getFullYear() + '-' + 
                       String(today.getMonth() + 1).padStart(2, '0') + '-' + 
                       String(today.getDate()).padStart(2, '0');
    
    // Update the modal date picker
    const modalDatePicker = document.getElementById('modalDatePicker');
    if (modalDatePicker) {
        modalDatePicker.value = todayString;
    }
    
    // Update the display
    updateSelectedDate(todayString);
}

function updateSelectedDate(dateString) {
    if (!dateString) return;
    
    try {
        // Convert date string (yyyy-mm-dd) to display format
        const date = new Date(dateString + 'T00:00:00');
        const options = { year: 'numeric', month: 'long', day: 'numeric' };
        const displayDate = date.toLocaleDateString('en-US', options);
        
        // Update the display
        const currentDateElement = document.getElementById('currentDate');
        if (currentDateElement) {
            currentDateElement.textContent = displayDate;
        }
        
        console.log('Attendance date changed to:', displayDate);
    } catch (error) {
        console.error('Error updating date:', error);
    }
}

// Group Selection Functions - Complete Implementation
function changeGroupInSession(selectedGroup) {
    console.log('Changing group to:', selectedGroup);
    
    // Update all group selectors to show the same selection
    const allGroupSelectors = document.querySelectorAll('.group-selector');
    allGroupSelectors.forEach(selector => {
        selector.value = selectedGroup;
    });
    
    // Load students for the selected group
    loadStudentsForGroup(selectedGroup);
}

function loadStudentsForGroup(groupName) {
    // Define student groups data - matches server-side data
    const studentGroups = {
        'FT SD M 16': [
            { Id: 1, Name: "Chhiv Serhout", Avatar: "/images/students/Chhiv Serhout.webp" },
            { Id: 2, Name: "Chhon Sophea", Avatar: "/images/students/Chhon Sophea.webp" },
            { Id: 3, Name: "Long Tithvisal", Avatar: "/images/students/Long Tithvisal.webp" },
            { Id: 4, Name: "Maky Ratharo", Avatar: "/images/students/Maky Ratharo.webp" },
            { Id: 5, Name: "Oum Sokchanmony", Avatar: "/images/students/Oum Sokchanmony.webp" },
            { Id: 6, Name: "Pan Seavmey", Avatar: "/images/students/Pan Seavmey.webp" },
            { Id: 7, Name: "Phon Seyhaksetha", Avatar: "/images/students/Phon Seyhaksetha.webp" },
            { Id: 8, Name: "Ren Ly Longheng", Avatar: "/images/students/Ren Ly Longheng.webp" },
            { Id: 9, Name: "Sann Sothearith", Avatar: "/images/students/Sann Sothearith.webp" },
            { Id: 10, Name: "Than Reaksmey", Avatar: "/images/students/Than Reaksmey.webp" },
            { Id: 11, Name: "Thay Vichet", Avatar: "/images/students/Thay Vichet.webp" },
            { Id: 12, Name: "Top Leangmenglong", Avatar: "/images/students/Top Leangmenglong.webp" }
        ],
        'FT SD M 17': [],
        'FT SD M 18': [],
        'PT SD E 16': []
    };
    
    const students = studentGroups[groupName] || [];
    console.log('Loading students for group:', groupName, 'Students found:', students.length);
    updateStudentTable(students);
}

function updateStudentTable(students) {
    const tbody = document.querySelector('.table tbody');
    if (!tbody) {
        console.log('Table tbody not found');
        return;
    }
    
    console.log('Updating table with', students.length, 'students');
    
    // Clear existing rows
    tbody.innerHTML = '';
    
    // If no students, leave tbody empty (shows only thead)
    if (students.length === 0) {
        console.log('No students in selected group - showing empty table');
        return;
    }
    
    // Add rows for each student
    students.forEach((student) => {
        const nameParts = student.Name.split(' ');
        let initials = '';
        if (nameParts.length >= 2) {
            initials = nameParts[0][0] + nameParts[1][0];
        } else if (nameParts.length === 1) {
            initials = nameParts[0][0];
        }
        
        const row = document.createElement('tr');
        row.style.borderColor = 'rgba(128, 128, 128, 0.397)';
        row.innerHTML = `
            <td class="text-center">${student.Id}</td>
            <td>
                <div class="d-flex align-items-center">
                    ${student.Avatar ? `
                        <img src="${student.Avatar}" alt="${student.Name}" class="rounded-circle me-3" 
                             style="width: 40px; height: 40px; min-width: 40px; object-fit: cover; border: 2px solid #dee2e6;"
                             onerror="this.style.display='none'; this.nextElementSibling.style.display='flex';">
                        <div class="rounded-circle d-none align-items-center justify-content-center me-3 fw-bold text-white" 
                             style="width: 40px; height: 40px; min-width: 40px; background-color: #6c757d; font-size: 14px;">
                            ${initials.toUpperCase()}
                        </div>
                    ` : `
                        <div class="rounded-circle d-flex align-items-center justify-content-center me-3 fw-bold text-white" 
                             style="width: 40px; height: 40px; min-width: 40px; background-color: #6c757d; font-size: 14px;">
                            ${initials.toUpperCase()}
                        </div>
                    `}
                    <span class="fw-bold">${student.Name}</span>
                </div>
            </td>
            <td class="text-center attendance-controls">
                <div class="d-flex justify-content-center gap-2">
                    <label title="Present" class="text-success">
                        <input type="radio" name="attendance_${student.Id}" value="present" class="radio-present" />
                    </label>
                    <label title="Late" class="text-warning">
                        <input type="radio" name="attendance_${student.Id}" value="late" class="radio-late" />
                    </label>
                    <label title="Absent" class="text-danger">
                        <input type="radio" name="attendance_${student.Id}" value="absent" class="radio-absent" />     
                    </label>
                </div>
            </td>
            <td style="text-align: center;"><input type="checkbox" name="online_${student.Id}" style="border: none;" /></td>
            <td><input type="text" class="form-control form-control-sm" name="class_${student.Id}" style="border: none;" /></td>
            <td><input type="text" class="form-control form-control-sm" name="control_${student.Id}" style="border: none;" /></td>
            <td><input type="text" class="form-control form-control-sm" name="thematic_${student.Id}" style="border: none;" /></td>
            <td><input type="text" class="form-control form-control-sm" name="comment_${student.Id}" style="border: none;" /></td>
            <td>
                <button class="btn btn-sm" 
                        data-bs-toggle="modal" 
                        data-bs-target="#commentModal" 
                        onclick="openCommentModal(${student.Id}, '${student.Name}')"
                        title="Add detailed comment">
                    <i class="bi bi-chat-text"></i>
                </button>
            </td>
        `;
        tbody.appendChild(row);
    });
    
    console.log('Table updated successfully');
}

// Make functions globally available for inline onclick handlers
window.applySelectedDate = applySelectedDate;
window.setToday = setToday;
window.updateSelectedDate = updateSelectedDate;
window.changeGroupInSession = changeGroupInSession;
window.loadStudentsForGroup = loadStudentsForGroup;
window.updateStudentTable = updateStudentTable;

// Initialize default group when page loads
document.addEventListener('DOMContentLoaded', function() {
    console.log('Dashboard.js: Initializing default group');
    
    // No default group auto-selection - user must select a group manually
});