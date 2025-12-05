namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3274 =
    | Foo of Foo3273
    | Bar

[<RequireQualifiedAccess>]
module Foo3274 =
    let foo: Foo3274 = Foo3274.Foo Foo3273.foo

    let tryGetFoo (foo: Foo3274) : Foo3273 option =
        match foo with
        | Foo3274.Foo foo -> Some foo
        | Foo3274.Bar -> None
