namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1833 =
    | Foo of Foo1832
    | Bar

[<RequireQualifiedAccess>]
module Foo1833 =
    let foo: Foo1833 = Foo1833.Foo Foo1832.foo

    let tryGetFoo (foo: Foo1833) : Foo1832 option =
        match foo with
        | Foo1833.Foo foo -> Some foo
        | Foo1833.Bar -> None
