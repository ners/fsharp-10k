namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3518 =
    | Foo of Foo3517
    | Bar

[<RequireQualifiedAccess>]
module Foo3518 =
    let foo: Foo3518 = Foo3518.Foo Foo3517.foo

    let tryGetFoo (foo: Foo3518) : Foo3517 option =
        match foo with
        | Foo3518.Foo foo -> Some foo
        | Foo3518.Bar -> None
