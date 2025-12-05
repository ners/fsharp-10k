namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1728 =
    | Foo of Foo1727
    | Bar

[<RequireQualifiedAccess>]
module Foo1728 =
    let foo: Foo1728 = Foo1728.Foo Foo1727.foo

    let tryGetFoo (foo: Foo1728) : Foo1727 option =
        match foo with
        | Foo1728.Foo foo -> Some foo
        | Foo1728.Bar -> None
