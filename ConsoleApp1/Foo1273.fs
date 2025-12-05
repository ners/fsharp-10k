namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1273 =
    | Foo of Foo1272
    | Bar

[<RequireQualifiedAccess>]
module Foo1273 =
    let foo: Foo1273 = Foo1273.Foo Foo1272.foo

    let tryGetFoo (foo: Foo1273) : Foo1272 option =
        match foo with
        | Foo1273.Foo foo -> Some foo
        | Foo1273.Bar -> None
