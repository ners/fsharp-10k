namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1816 =
    | Foo of Foo1815
    | Bar

[<RequireQualifiedAccess>]
module Foo1816 =
    let foo: Foo1816 = Foo1816.Foo Foo1815.foo

    let tryGetFoo (foo: Foo1816) : Foo1815 option =
        match foo with
        | Foo1816.Foo foo -> Some foo
        | Foo1816.Bar -> None
