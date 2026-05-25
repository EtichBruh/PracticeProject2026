const statusLabels = {
    Available: "В наличии",
    Issued: "Выдана",
    WrittenOff: "Списана"
};

const form = document.querySelector("#bookForm");
const formTitle = document.querySelector("#formTitle");
const booksTable = document.querySelector("#booksTable");
const bookCounter = document.querySelector("#bookCounter");
const toast = document.querySelector("#toast");
const searchInput = document.querySelector("#searchInput");
const statusFilter = document.querySelector("#statusFilter");
const resetFormButton = document.querySelector("#resetFormButton");

let books = [];

async function loadBooks() {
    const params = new URLSearchParams();

    if (searchInput.value.trim()) {
        params.set("search", searchInput.value.trim());
    }

    if (statusFilter.value) {
        params.set("status", statusFilter.value);
    }

    const response = await fetch(`/api/books?${params.toString()}`);

    if (!response.ok) {
        showToast("Не удалось загрузить список книг");
        return;
    }

    books = await response.json();
    renderBooks();
}

function renderBooks() {
    bookCounter.textContent = `${books.length} ${getBooksWord(books.length)}`;

    if (books.length === 0) {
        booksTable.innerHTML = `<tr><td colspan="7">Книги не найдены</td></tr>`;
        return;
    }

    booksTable.innerHTML = books.map(book => `
        <tr>
            <td><strong>${escapeHtml(book.title)}</strong><br><small>${escapeHtml(book.description ?? "")}</small></td>
            <td>${escapeHtml(book.author)}</td>
            <td>${book.year}</td>
            <td>${escapeHtml(book.genre)}</td>
            <td>${book.id}</td>
            <td><span class="status ${book.status}">${statusLabels[book.status]}</span></td>
            <td>
                <div class="actions">
                    <button class="text-button" type="button" onclick="editBook(${book.id})">Изм.</button>
                    <button class="danger-button" type="button" onclick="deleteBook(${book.id})">Удалить</button>
                </div>
            </td>
        </tr>
    `).join("");
}

form.addEventListener("submit", async event => {
    event.preventDefault();

    const id = document.querySelector("#bookId").value;
    const payload = getFormPayload();
    const response = await fetch(id ? `/api/books/${id}` : "/api/books", {
        method: id ? "PUT" : "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload)
    });

    if (!response.ok) {
        showToast("Проверьте заполнение полей");
        return;
    }

    resetForm();
    await loadBooks();
    showToast("Книга сохранена");
});

resetFormButton.addEventListener("click", resetForm);
searchInput.addEventListener("input", debounce(loadBooks, 250));
statusFilter.addEventListener("change", loadBooks);

window.editBook = id => {
    const book = books.find(item => item.id === id);

    if (!book) {
        return;
    }

    document.querySelector("#bookId").value = book.id;
    document.querySelector("#title").value = book.title;
    document.querySelector("#author").value = book.author;
    document.querySelector("#year").value = book.year;
    document.querySelector("#genre").value = book.genre;
    document.querySelector("#status").value = book.status;
    document.querySelector("#description").value = book.description ?? "";
    formTitle.textContent = "Редактировать книгу";
};

window.deleteBook = async id => {
    if (!confirm("Удалить книгу из каталога?")) {
        return;
    }

    const response = await fetch(`/api/books/${id}`, { method: "DELETE" });

    if (!response.ok) {
        showToast("Не удалось удалить книгу");
        return;
    }

    await loadBooks();
    showToast("Книга удалена");
};

function getFormPayload() {
    return {
        title: document.querySelector("#title").value,
        author: document.querySelector("#author").value,
        year: Number(document.querySelector("#year").value),
        genre: document.querySelector("#genre").value,
        status: document.querySelector("#status").value,
        description: document.querySelector("#description").value
    };
}

function resetForm() {
    form.reset();
    document.querySelector("#bookId").value = "";
    formTitle.textContent = "Добавить книгу";
}

function showToast(message) {
    toast.textContent = message;
    toast.classList.add("visible");
    setTimeout(() => toast.classList.remove("visible"), 2400);
}

function getBooksWord(count) {
    const lastDigit = count % 10;
    const lastTwoDigits = count % 100;

    if (lastDigit === 1 && lastTwoDigits !== 11) {
        return "книга";
    }

    if (lastDigit >= 2 && lastDigit <= 4 && (lastTwoDigits < 12 || lastTwoDigits > 14)) {
        return "книги";
    }

    return "книг";
}

function escapeHtml(value) {
    return String(value)
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");
}

function debounce(callback, delay) {
    let timeoutId;

    return (...args) => {
        clearTimeout(timeoutId);
        timeoutId = setTimeout(() => callback(...args), delay);
    };
}

loadBooks();
