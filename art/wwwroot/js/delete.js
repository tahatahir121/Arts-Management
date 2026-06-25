// Add confirmation dialog to delete button
document.querySelector('form').addEventListener('submit', function (e) {
    const userFullName = "@Model.Firstname @Model.Lastname".trim();
    const confirmation = confirm(`Are you absolutely sure you want to delete the user "${userFullName}"?\n\nThis action cannot be undone.`);

    if (!confirmation) {
        e.preventDefault();
        return false;
    }

    // Show loading state on button
    const deleteBtn = document.querySelector('.btn-delete');
    const originalText = deleteBtn.innerHTML;
    deleteBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Deleting...';
    deleteBtn.disabled = true;

    // Re-enable button after 3 seconds if form submission fails
    setTimeout(() => {
        deleteBtn.innerHTML = originalText;
        deleteBtn.disabled = false;
    }, 3000);
});

// Add visual feedback on hover
document.querySelector('.btn-delete').addEventListener('mouseover', function () {
    this.style.transform = 'scale(1.02)';
});

document.querySelector('.btn-delete').addEventListener('mouseout', function () {
    this.style.transform = 'scale(1)';
});