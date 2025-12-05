namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4434 =
    | Foo of Foo4433
    | Bar

[<RequireQualifiedAccess>]
module Foo4434 =
    let foo: Foo4434 = Foo4434.Foo Foo4433.foo

    let tryGetFoo (foo: Foo4434) : Foo4433 option =
        match foo with
        | Foo4434.Foo foo -> Some foo
        | Foo4434.Bar -> None
