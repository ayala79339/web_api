const left = document.getElementById("left")
const update = document.getElementById("update")
const text = document.getElementById("text")
const passStrengh = document.getElementById("pass_strengh")

const currUser = JSON.parse(localStorage.getItem('current user'))
if (text)
    text.textContent = `hello and wellcome ${currUser.firstName} ${currUser.lastName}`

const showLogup = () => {
    left.style.display = 'block'
}

const showUpdate = () => {
    update.style.display = 'block'
}

const sendJson = (url, method, data) =>
    fetch(url, { method, headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) })

const logUp = async () => {
    try {
        const newUser = {
            email: document.getElementById("email").value,
            password: document.getElementById("password").value,
            firstName: document.getElementById("first_name").value,
            lastName: document.getElementById("last_name").value
        }
        const response = await sendJson('/users/loguppost', 'POST', newUser)
        if (!response.ok)
            throw new Error(await response.text())
        alert("המשתמש נרשם בהצלחה!")
    }
    catch (e) {
        alert(`יש בעיה- : ${e.message}`)
    }
}

const logIn = async () => {
    const loginData = {
        email: document.getElementById("logemail").value,
        password: document.getElementById("logpassword").value
    }
    const response = await sendJson('/users/loginpost', 'POST', loginData)

    // A wrong password returns 204, which response.ok would accept.
    if (response.status !== 200) {
        alert(response.status)
        return
    }
    localStorage.setItem('current user', JSON.stringify(await response.json()))
    window.location.href = "update.html"
}

const updateUser = async () => {
    const updatedUser = {
        email: document.getElementById("updateEmail").value,
        password: document.getElementById("updatePassword").value,
        firstName: document.getElementById("updateFirstName").value,
        lastName: document.getElementById("updateLastName").value
    }
    const response = await sendJson(`/users/${currUser.id}`, 'PUT', updatedUser)
    if (response.ok)
        alert("הפרטים עודכנו בהצלחה!")
    else
        alert("משהו השתבש בדרך-נסה שנית!")
}

const checkPass = async () => {
    const password = document.getElementById("updatePassword").value
    const response = await sendJson('/password/check_strengh', 'POST', password)
    if (response.ok)
        passStrengh.textContent = `password strengh: ${await response.json()}`
    else
        passStrengh.textContent = `can not check password strengh! try again`
}
