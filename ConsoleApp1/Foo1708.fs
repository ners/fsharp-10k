namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1708 =
    | Foo of Foo1707
    | Bar

[<RequireQualifiedAccess>]
module Foo1708 =
    let foo: Foo1708 = Foo1708.Foo Foo1707.foo

    let tryGetFoo (foo: Foo1708) : Foo1707 option =
        match foo with
        | Foo1708.Foo foo -> Some foo
        | Foo1708.Bar -> None
