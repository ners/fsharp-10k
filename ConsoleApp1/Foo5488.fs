namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5488 =
    | Foo of Foo5487
    | Bar

[<RequireQualifiedAccess>]
module Foo5488 =
    let foo: Foo5488 = Foo5488.Foo Foo5487.foo

    let tryGetFoo (foo: Foo5488) : Foo5487 option =
        match foo with
        | Foo5488.Foo foo -> Some foo
        | Foo5488.Bar -> None
