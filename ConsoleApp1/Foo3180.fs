namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3180 =
    | Foo of Foo3179
    | Bar

[<RequireQualifiedAccess>]
module Foo3180 =
    let foo: Foo3180 = Foo3180.Foo Foo3179.foo

    let tryGetFoo (foo: Foo3180) : Foo3179 option =
        match foo with
        | Foo3180.Foo foo -> Some foo
        | Foo3180.Bar -> None
