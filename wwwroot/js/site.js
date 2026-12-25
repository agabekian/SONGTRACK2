console.log("SITE.JS LOADED");

function confirmDelete(id, isDeleteClicked) {
    let deleteSpan = "deleteSpan_" + id;
    let confirmDeleteSpan = "confirmDeleteSpan_" + id;

    if (isDeleteClicked) {
        $("#" + deleteSpan).hide();
        $("#" + confirmDeleteSpan).show();
    } else {
        $("#" + deleteSpan).show();
        $("#" + confirmDeleteSpan).hide();
    }
}

$('.head').click(function () {
    $(this).toggleClass('active');
    $(this).parent().find('.arrow').toggleClass('arrow-animate');
    $(this).parent().find('.content').slideToggle(280);
});

$('.head2').click(function () {
    $(this).toggleClass('active2');
    $(this).parent().find('.arrow2').toggleClass('arrow-animate');
    $(this).parent().find('.content2').slideToggle(280);
});
//close by escape key comment form

document.addEventListener("keydown", function (e) {
    if (e.key === "Escape") {
        document
            .querySelectorAll('[id^="commentModal-"], #imageModal')
            .forEach(m => m.classList.add("hidden"));
    }
});
// icon from Font Awesome was used in accordion-1


$(document).ready(function () {
    //   function populatePage(data){
    //     $("#xxx").html("XXX")
    // }
    // $.get("/track/comments/1",data=> {
    //     console.log(data)
    //     populatePage(data)
    // })

    // Get saved data from sessionStorage
    let selectedCollapse = sessionStorage.getItem('selectedCollapse');
    if (selectedCollapse != null) {
        $('.accordion .collapse').removeClass('show');
        $(selectedCollapse).addClass('show');
    }

    $('.accordion .reveal').on('click', function () {
        let target = $(this).data('target');
        //Save data to sessionStorage
        sessionStorage.setItem('selectedCollapse', target);
    });
});

// post comments in track details
$(function () {

    console.log("comment handler initialized");

    $(document).on("submit", "#commentForm", function (e) {
        e.preventDefault();

        console.log("submit intercepted");
        console.log("FORM COUNT:", $("#commentForm").length);
        const form = this;
        const payload = $(form).serialize();

        console.log("payload:", payload);

        $.ajax({
            url: "/Home/PostComment",
            type: "POST",
            data: payload,

            beforeSend: function () {
                console.log("AJAX sending...");
            },

            success: function (res) {
                console.log("SUCCESS:", res);

                $("#Commentlist").append(`
                    <div class="comment">

                        <button class="delete-comment"
                                data-id="${res.commentId}">
                            ❌
                        </button>

                        <em>${new Date(res.createdAt).toLocaleString()}</em>
                        <strong>${res.title}</strong>
                        <p>${res.content}</p>

                    </div>
                `);

                form.reset();
            },

            error: function (xhr) {
                console.log("ERROR STATUS:", xhr.status);
                console.log("ERROR RESPONSE:", xhr.responseText);
            }
        });
    });

});

document.addEventListener("submit", function (e) {
    console.log("GLOBAL SUBMIT FIRED:", e.target);
});
// delete comments in TrackDetails.cshtml
$(document).on("click", ".delete-comment", function (e) {
    e.preventDefault();

    const id = $(this).data("id");
    const commentBox = $(this).closest(".comment");

    $.ajax({
        url: "/Home/DeleteComment",
        type: "POST",
        data: { comId: id },

        success: function (res) {
            if (res.success) {

                // remove UI
                commentBox.remove();

                // update counter instantly
                let countEl = $("#commentCount");
                let current = parseInt(countEl.text().match(/\d+/)[0]);
                countEl.text(`comments (${current - 1})`);
            }
            
        }
    });
});
$('#myform').submit(function () {
    $(this).find('input[type="text"]').each(function () {
        if ($.trim($(this).val()) === '') $(this).val($(this).attr('placeholder'));
    });
});