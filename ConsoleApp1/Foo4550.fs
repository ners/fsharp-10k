namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4550 =
    | Foo of Foo4549
    | Bar

[<RequireQualifiedAccess>]
module Foo4550 =
    let foo: Foo4550 = Foo4550.Foo Foo4549.foo

    let tryGetFoo (foo: Foo4550) : Foo4549 option =
        match foo with
        | Foo4550.Foo foo -> Some foo
        | Foo4550.Bar -> None
