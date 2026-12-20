// Sidebar toggle (small screens)
document.getElementById('sidebarToggle')?.addEventListener('click', function () {
    document.getElementById('sidebar')?.classList.toggle('open');
});

// Delete confirmation: fills the shared modal and shows it
document.addEventListener('click', function (e) {
    var btn = e.target.closest('.btn-delete');
    if (!btn) return;
    document.getElementById('deleteId').value = btn.dataset.id;
    document.getElementById('deleteName').textContent = btn.dataset.name;
    bootstrap.Modal.getOrCreateInstance(document.getElementById('deleteModal')).show();
});
