namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1797 =
    | Foo of Foo1796
    | Bar

[<RequireQualifiedAccess>]
module Foo1797 =
    let foo: Foo1797 = Foo1797.Foo Foo1796.foo

    let tryGetFoo (foo: Foo1797) : Foo1796 option =
        match foo with
        | Foo1797.Foo foo -> Some foo
        | Foo1797.Bar -> None
