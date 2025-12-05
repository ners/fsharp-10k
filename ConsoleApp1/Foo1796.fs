namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1796 =
    | Foo of Foo1795
    | Bar

[<RequireQualifiedAccess>]
module Foo1796 =
    let foo: Foo1796 = Foo1796.Foo Foo1795.foo

    let tryGetFoo (foo: Foo1796) : Foo1795 option =
        match foo with
        | Foo1796.Foo foo -> Some foo
        | Foo1796.Bar -> None
