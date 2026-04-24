let editorCount = 1;
let cnt = 0;
const alp = ["a", "b", "c", "d", "e", "f", "g", "h", "i"];

// Initialize the main question editor
initializeEditor('#texta');

// Add new option editor
$('#n').click(function () {
    const newID = `editor${editorCount}`;
    const label = alp[cnt] || '?';

    $('#gd').append(`
        <div class="editorWrapper mb-3" id="wrapper_${newID}">
            <div class="d-flex align-items-center gap-2">
                <input type="radio" class="best" name="rad" />
                <span class="sp fw-bold">${label}</span>
                <input data-id="${newID}" type="button" value="Delete" class="btn btn-sm btn-outline-danger zx" />
            </div>
            <textarea id="${newID}" class="edtor form-control mt-2">Welcome</textarea>
        </div>
    `);

    initializeEditor(`#${newID}`);
    editorCount++;
    cnt++;
});

// Remove last option editor
$('#nt').click(function () {
    if (editorCount > 1) {
        const lastID = `editor${editorCount - 1}`;
        tinymce.remove(`#${lastID}`);
        $(`#wrapper_${lastID}`).remove();
        editorCount--;
        cnt--;
        updateOptionLabels();
    }
});

// Delete specific option editor
$(document).on('click', '.zx', function () {
    const editorID = $(this).attr('data-id');
    tinymce.remove(`#${editorID}`);
    $(`#wrapper_${editorID}`).remove();
    editorCount--;
    cnt--;
    updateOptionLabels();
});

// Update labels (a, b, c…) after deletion
function updateOptionLabels() {
    $('.sp').each((i, el) => {
        el.textContent = alp[i] || '?';
    });
}

// Collect option contents
function collectOptions() {
    const editors = document.querySelectorAll(".edtor");
    const options = [];

    editors.forEach(ed => {
        const id = ed.id;
        const content = tinymce.get(id)?.getContent({ format: "html" })?.trim();
        if (content) options.push(content);
    });

    return options;
}

// Get selected correct answer
function getCorrectAnswer(options) {
    const radios = document.querySelectorAll("input.best");
    for (let i = 0; i < radios.length; i++) {
        if (radios[i].checked) {
            return options[i];
        }
    }
    return null;
}

// Inject options and answer into hidden fields
function injectToForm(options, answer) {
    $('#op').val(options.join("☀"));
    $('#Anser').val(answer);
}

// Validate before AJAX submission
function validateBeforeSubmit() {
    const options = collectOptions();
    const answer = getCorrectAnswer(options);

    if (options.length < 1) {
        alert("You need at least one option.");
        return false;
    }
    if (!answer) {
        alert("Please select a correct answer.");
        return false;
    }

    injectToForm(options, answer);
    const question = tinymce.get("texta").getContent({ format: "html" })?.trim();
    $('#quo').val(question);

    const formData = {
        Subject: $('#Subject').val(),
        Class: $('#Class').val(),
        Session: $('select[name="Session"]').val(),
        Term: $('select[name="Term"]').val(),
        School: $('#School').val(),
        Teacher: $('#Teacher').val(),
        Examtype: $('#Examtype').val(),
        Question: question,
        optns: $('#op').val(),
        Answer: $('#Anser').val()
    };

    $.ajax({
        url: '/Questns/Alpha',
        type: 'POST',
        data: JSON.stringify(formData),
        contentType: 'application/json',
        success: function () {
            alert("Saved successfully!");
            resetForm();
        },
        error: function (xhr) {
            alert("Error: " + xhr.responseText);
        }
    });
}

// Reset form after submission
function resetForm() {
    $('#questionForm')[0].reset();
    tinymce.get("texta").setContent("");
    $('#gd').empty();
    $('#previewArea').addClass('d-none').html("");
    editorCount = 1;
    cnt = 0;
}

// Preview question and options
$('#previewBtn').click(function () {
    const question = tinymce.get("texta").getContent({ format: "html" })?.trim();
    const options = collectOptions();
    const answer = getCorrectAnswer(options);

    if (!question || options.length === 0) {
        alert("Please enter a question and at least one option.");
        return;
    }

    $('#previewArea').html(`
        <h5>Preview</h5>
        <p><strong>Question:</strong></p>
        <div class="border p-2 mb-2">${question}</div>
        <p><strong>Options:</strong></p>
        <ul>${options.map(o => `<li>${o}</li>`).join('')}</ul>
        <p><strong>Correct Answer:</strong></p>
        <div class="border p-2 text-success">${answer}</div>
    `).removeClass('d-none');
});

// AJAX button trigger
$('#AJ').click(function () {
    validateBeforeSubmit();
});

// TinyMCE initializer
function initializeEditor(selector) {
    tinymce.init({
        selector: selector,
        width: 500,
        height: 200,
        menubar: true,
        resize: true,
        statusbar: true,
        plugins: [
            'quickbars', 'image', 'imagetools', 'table', 'charmap',
            'searchreplace', 'visualblocks', 'code', 'fullscreen',
            'insertdatetime', 'media', 'contextmenu', 'paste',
            'advlist', 'autolink', 'lists', 'preview', 'anchor',
            'pagebreak', 'nonbreaking', 'directionality'
        ],
        menubar: 'table insert',
        toolbar: "undo redo | styleselect | bold italic | bullist numlist | link image | fullscreen | preview code",
        quickbars_image_toolbar: 'alignleft aligncenter alignright | rotateleft rotateright | imageoptions'
    });
}
