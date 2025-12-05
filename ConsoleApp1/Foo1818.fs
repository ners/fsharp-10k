namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1818 =
    | Foo of Foo1817
    | Bar

[<RequireQualifiedAccess>]
module Foo1818 =
    let foo: Foo1818 = Foo1818.Foo Foo1817.foo

    let tryGetFoo (foo: Foo1818) : Foo1817 option =
        match foo with
        | Foo1818.Foo foo -> Some foo
        | Foo1818.Bar -> None
