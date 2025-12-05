namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1811 =
    | Foo of Foo1810
    | Bar

[<RequireQualifiedAccess>]
module Foo1811 =
    let foo: Foo1811 = Foo1811.Foo Foo1810.foo

    let tryGetFoo (foo: Foo1811) : Foo1810 option =
        match foo with
        | Foo1811.Foo foo -> Some foo
        | Foo1811.Bar -> None
