namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3731 =
    | Foo of Foo3730
    | Bar

[<RequireQualifiedAccess>]
module Foo3731 =
    let foo: Foo3731 = Foo3731.Foo Foo3730.foo

    let tryGetFoo (foo: Foo3731) : Foo3730 option =
        match foo with
        | Foo3731.Foo foo -> Some foo
        | Foo3731.Bar -> None
