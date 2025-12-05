namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3803 =
    | Foo of Foo3802
    | Bar

[<RequireQualifiedAccess>]
module Foo3803 =
    let foo: Foo3803 = Foo3803.Foo Foo3802.foo

    let tryGetFoo (foo: Foo3803) : Foo3802 option =
        match foo with
        | Foo3803.Foo foo -> Some foo
        | Foo3803.Bar -> None
