namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3310 =
    | Foo of Foo3309
    | Bar

[<RequireQualifiedAccess>]
module Foo3310 =
    let foo: Foo3310 = Foo3310.Foo Foo3309.foo

    let tryGetFoo (foo: Foo3310) : Foo3309 option =
        match foo with
        | Foo3310.Foo foo -> Some foo
        | Foo3310.Bar -> None
