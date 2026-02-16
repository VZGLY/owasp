// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function uploadFile(file, cb) {
    var formData = new FormData();
    formData.append("file", file);
    var xhr = new XMLHttpRequest();
    xhr.open("POST", "/File/UploadFile", true);
    xhr.onload = function (data) {
        if (xhr.status === 200) {
            console.log("File uploaded successfully.");
        } else {
            console.log(data);
            alert(data.target.response);
        }
        cb();
    };
    xhr.send(formData);
}

function getAllPictures(picturesContainer) {
    var xhr = new XMLHttpRequest();
    xhr.open("GET", "/File/GetAllPictures", true);
    xhr.onload = function () {
        if (xhr.status === 200) {
            var pictures = JSON.parse(xhr.responseText);
            picturesContainer.innerHTML = "";
            pictures.forEach(function (picture) {
                var pictureElement = document.createElement("img");
                pictureElement.style.width = "200px";
                pictureElement.style.height = "200px";

                pictureElement.src = "/File/ReadFile?filename=" + picture;
                picturesContainer.appendChild(pictureElement);
            });
        } else {
            console.log("An error occurred while getting the pictures.");
        }
    };
    xhr.send();
}

let ctfFlag = "";
const addPost = () => {
    const postForm = document.forms["pictureForm"];
    const title = postForm.elements[0].value;
    const post = postForm.elements[1].value;
    var xhr = new XMLHttpRequest();
    xhr.open("POST", "/Post/AddPost/", true);
    xhr.setRequestHeader("Content-Type", "application/json;charset=UTF-8");
    xhr.onload = function (data) {
        if (xhr.status === 200) {
            // check if data contains the flag
            if (xhr.responseText?.includes("flag")) {
                ctfFlag = xhr.responseText;
            }
        } else {
            console.log("An error occurred while adding the picture.");
        }
        getPosts();
    };
    xhr.send(JSON.stringify({ title: title, content: post }));
};

const getPosts = () => {
    const postsContainer = document.getElementById("posts");
    var xhr = new XMLHttpRequest();
    xhr.open("GET", "/Post/GetPosts/", true);
    xhr.onload = function () {
        if (xhr.status === 200) {
            let posts = JSON.parse(xhr.responseText);
            if(ctfFlag !== "") {
                posts.push({title: "FLAG", author: "admin", content: ctfFlag});
            }
            postsContainer.innerHTML = "";
            posts.forEach(function (post) {
                let element = document.createElement("div");
                element.innerHTML = `<b>${post.title}</b><br/><p>${post.content}</p><small>Author : ${post.author}</small>`;

                postsContainer.appendChild(element);
            });
        } else {
            console.log("An error occurred while getting the pictures.");
        }
    };
    xhr.send();
};