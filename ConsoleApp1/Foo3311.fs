namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3311 =
    | Foo of Foo3310
    | Bar

[<RequireQualifiedAccess>]
module Foo3311 =
    let foo: Foo3311 = Foo3311.Foo Foo3310.foo

    let tryGetFoo (foo: Foo3311) : Foo3310 option =
        match foo with
        | Foo3311.Foo foo -> Some foo
        | Foo3311.Bar -> None
