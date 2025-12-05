namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3494 =
    | Foo of Foo3493
    | Bar

[<RequireQualifiedAccess>]
module Foo3494 =
    let foo: Foo3494 = Foo3494.Foo Foo3493.foo

    let tryGetFoo (foo: Foo3494) : Foo3493 option =
        match foo with
        | Foo3494.Foo foo -> Some foo
        | Foo3494.Bar -> None
