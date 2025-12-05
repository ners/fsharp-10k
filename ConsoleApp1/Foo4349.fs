namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4349 =
    | Foo of Foo4348
    | Bar

[<RequireQualifiedAccess>]
module Foo4349 =
    let foo: Foo4349 = Foo4349.Foo Foo4348.foo

    let tryGetFoo (foo: Foo4349) : Foo4348 option =
        match foo with
        | Foo4349.Foo foo -> Some foo
        | Foo4349.Bar -> None
