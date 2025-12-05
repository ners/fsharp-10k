namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3273 =
    | Foo of Foo3272
    | Bar

[<RequireQualifiedAccess>]
module Foo3273 =
    let foo: Foo3273 = Foo3273.Foo Foo3272.foo

    let tryGetFoo (foo: Foo3273) : Foo3272 option =
        match foo with
        | Foo3273.Foo foo -> Some foo
        | Foo3273.Bar -> None
