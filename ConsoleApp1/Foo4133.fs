namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4133 =
    | Foo of Foo4132
    | Bar

[<RequireQualifiedAccess>]
module Foo4133 =
    let foo: Foo4133 = Foo4133.Foo Foo4132.foo

    let tryGetFoo (foo: Foo4133) : Foo4132 option =
        match foo with
        | Foo4133.Foo foo -> Some foo
        | Foo4133.Bar -> None
