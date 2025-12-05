namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1817 =
    | Foo of Foo1816
    | Bar

[<RequireQualifiedAccess>]
module Foo1817 =
    let foo: Foo1817 = Foo1817.Foo Foo1816.foo

    let tryGetFoo (foo: Foo1817) : Foo1816 option =
        match foo with
        | Foo1817.Foo foo -> Some foo
        | Foo1817.Bar -> None
