namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2731 =
    | Foo of Foo2730
    | Bar

[<RequireQualifiedAccess>]
module Foo2731 =
    let foo: Foo2731 = Foo2731.Foo Foo2730.foo

    let tryGetFoo (foo: Foo2731) : Foo2730 option =
        match foo with
        | Foo2731.Foo foo -> Some foo
        | Foo2731.Bar -> None
