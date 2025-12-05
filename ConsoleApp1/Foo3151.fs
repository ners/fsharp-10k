namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3151 =
    | Foo of Foo3150
    | Bar

[<RequireQualifiedAccess>]
module Foo3151 =
    let foo: Foo3151 = Foo3151.Foo Foo3150.foo

    let tryGetFoo (foo: Foo3151) : Foo3150 option =
        match foo with
        | Foo3151.Foo foo -> Some foo
        | Foo3151.Bar -> None
