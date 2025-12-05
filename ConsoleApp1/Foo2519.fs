namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2519 =
    | Foo of Foo2518
    | Bar

[<RequireQualifiedAccess>]
module Foo2519 =
    let foo: Foo2519 = Foo2519.Foo Foo2518.foo

    let tryGetFoo (foo: Foo2519) : Foo2518 option =
        match foo with
        | Foo2519.Foo foo -> Some foo
        | Foo2519.Bar -> None
