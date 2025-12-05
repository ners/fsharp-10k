namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1735 =
    | Foo of Foo1734
    | Bar

[<RequireQualifiedAccess>]
module Foo1735 =
    let foo: Foo1735 = Foo1735.Foo Foo1734.foo

    let tryGetFoo (foo: Foo1735) : Foo1734 option =
        match foo with
        | Foo1735.Foo foo -> Some foo
        | Foo1735.Bar -> None
