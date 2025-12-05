namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3837 =
    | Foo of Foo3836
    | Bar

[<RequireQualifiedAccess>]
module Foo3837 =
    let foo: Foo3837 = Foo3837.Foo Foo3836.foo

    let tryGetFoo (foo: Foo3837) : Foo3836 option =
        match foo with
        | Foo3837.Foo foo -> Some foo
        | Foo3837.Bar -> None
