namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1812 =
    | Foo of Foo1811
    | Bar

[<RequireQualifiedAccess>]
module Foo1812 =
    let foo: Foo1812 = Foo1812.Foo Foo1811.foo

    let tryGetFoo (foo: Foo1812) : Foo1811 option =
        match foo with
        | Foo1812.Foo foo -> Some foo
        | Foo1812.Bar -> None
