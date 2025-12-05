namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4968 =
    | Foo of Foo4967
    | Bar

[<RequireQualifiedAccess>]
module Foo4968 =
    let foo: Foo4968 = Foo4968.Foo Foo4967.foo

    let tryGetFoo (foo: Foo4968) : Foo4967 option =
        match foo with
        | Foo4968.Foo foo -> Some foo
        | Foo4968.Bar -> None
