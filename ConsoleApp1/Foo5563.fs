namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5563 =
    | Foo of Foo5562
    | Bar

[<RequireQualifiedAccess>]
module Foo5563 =
    let foo: Foo5563 = Foo5563.Foo Foo5562.foo

    let tryGetFoo (foo: Foo5563) : Foo5562 option =
        match foo with
        | Foo5563.Foo foo -> Some foo
        | Foo5563.Bar -> None
