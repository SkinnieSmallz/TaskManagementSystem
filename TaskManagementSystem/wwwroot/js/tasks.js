// Task-specific JavaScript functionality

// Filter tasks by status
function filterTasks(status) {
    const tasks = document.querySelectorAll('.task-card');
    
    tasks.forEach(task => {
        const taskStatus = task.getAttribute('data-status');
        
        if (status === 'all') {
            task.style.display = 'block';
        } else if (status === taskStatus) {
            task.style.display = 'block';
        } else {
            task.style.display = 'none';
        }
    });
    
    // Update active button
    document.querySelectorAll('.btn-group button').forEach(btn => {
        btn.classList.remove('active');
    });
    event.target.classList.add('active');
}

// Toggle task completion using API
async function toggleTask(taskId) {
    try {
        showLoading();
        
        const response = await fetch(`/api/TasksApi/${taskId}/toggle`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            }
        });
        
        if (response.ok) {
            // Reload the page to show updated status
            window.location.reload();
        } else {
            alert('Failed to update task status');
        }
    } catch (error) {
        console.error('Error toggling task:', error);
        alert('An error occurred while updating the task');
    } finally {
        hideLoading();
    }
}

// Load tasks using API (for SPA-style usage)
async function loadTasks() {
    try {
        showLoading();
        
        const response = await fetch('/api/TasksApi');
        
        if (!response.ok) {
            throw new Error('Failed to fetch tasks');
        }
        
        const tasks = await response.json();
        displayTasks(tasks);
    } catch (error) {
        console.error('Error loading tasks:', error);
        alert('Failed to load tasks');
    } finally {
        hideLoading();
    }
}

// Display tasks in the DOM (helper function)
function displayTasks(tasks) {
    const container = document.getElementById('taskContainer');
    if (!container) return;
    
    container.innerHTML = '';
    
    tasks.forEach(task => {
        const taskCard = createTaskCard(task);
        container.appendChild(taskCard);
    });
}

// Create a task card element
function createTaskCard(task) {
    const col = document.createElement('div');
    col.className = 'col-md-6 col-lg-4 mb-3 task-card';
    col.setAttribute('data-status', task.isCompleted ? 'completed' : 'pending');
    
    const cardClass = task.isCompleted ? 'border-success' : 'border-primary';
    const headerClass = task.isCompleted ? 'bg-success text-white' : 'bg-primary text-white';
    const icon = task.isCompleted ? 'bi-check-circle-fill' : 'bi-circle';
    
    col.innerHTML = `
        <div class="card h-100 ${cardClass}">
            <div class="card-header ${headerClass}">
                <div class="d-flex justify-content-between align-items-center">
                    <h5 class="card-title mb-0">
                        <i class="bi ${icon}"></i>
                        ${task.title}
                    </h5>
                    <span class="badge bg-light text-dark">${task.priority}</span>
                </div>
            </div>
            <div class="card-body">
                <p class="card-text">${task.description || 'No description'}</p>
                <p class="mb-1"><strong>Category:</strong> ${task.category}</p>
                <p class="mb-1"><strong>Created:</strong> ${formatDate(task.createdDate)}</p>
                ${task.dueDate ? `<p class="mb-0"><strong>Due:</strong> ${formatDate(task.dueDate)}</p>` : ''}
            </div>
            <div class="card-footer">
                <div class="btn-group w-100" role="group">
                    <a href="/Task/Details/${task.id}" class="btn btn-sm btn-info">
                        <i class="bi bi-eye"></i>
                    </a>
                    <a href="/Task/Edit/${task.id}" class="btn btn-sm btn-warning">
                        <i class="bi bi-pencil"></i>
                    </a>
                    <button type="button" class="btn btn-sm btn-success" onclick="toggleTask(${task.id})">
                        <i class="bi bi-check2"></i>
                    </button>
                    <a href="/Task/Delete/${task.id}" class="btn btn-sm btn-danger">
                        <i class="bi bi-trash"></i>
                    </a>
                </div>
            </div>
        </div>
    `;
    
    return col;
}

// Search tasks
function searchTasks(searchTerm) {
    const tasks = document.querySelectorAll('.task-card');
    const term = searchTerm.toLowerCase();
    
    tasks.forEach(task => {
        const title = task.querySelector('.card-title').textContent.toLowerCase();
        const description = task.querySelector('.card-text').textContent.toLowerCase();
        
        if (title.includes(term) || description.includes(term)) {
            task.style.display = 'block';
        } else {
            task.style.display = 'none';
        }
    });
}

// Sort tasks
function sortTasks(sortBy) {
    console.log('Sorting tasks by:', sortBy);
    // Implementation for sorting would go here
    // This would typically involve re-fetching from API with sort parameter
}

console.log('Tasks JavaScript loaded');
