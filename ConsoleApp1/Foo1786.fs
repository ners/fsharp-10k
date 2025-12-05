namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1786 =
    | Foo of Foo1785
    | Bar

[<RequireQualifiedAccess>]
module Foo1786 =
    let foo: Foo1786 = Foo1786.Foo Foo1785.foo

    let tryGetFoo (foo: Foo1786) : Foo1785 option =
        match foo with
        | Foo1786.Foo foo -> Some foo
        | Foo1786.Bar -> None
