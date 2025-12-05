namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1819 =
    | Foo of Foo1818
    | Bar

[<RequireQualifiedAccess>]
module Foo1819 =
    let foo: Foo1819 = Foo1819.Foo Foo1818.foo

    let tryGetFoo (foo: Foo1819) : Foo1818 option =
        match foo with
        | Foo1819.Foo foo -> Some foo
        | Foo1819.Bar -> None
