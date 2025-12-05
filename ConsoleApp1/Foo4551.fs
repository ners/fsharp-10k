namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4551 =
    | Foo of Foo4550
    | Bar

[<RequireQualifiedAccess>]
module Foo4551 =
    let foo: Foo4551 = Foo4551.Foo Foo4550.foo

    let tryGetFoo (foo: Foo4551) : Foo4550 option =
        match foo with
        | Foo4551.Foo foo -> Some foo
        | Foo4551.Bar -> None
