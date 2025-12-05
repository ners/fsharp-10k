namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3527 =
    | Foo of Foo3526
    | Bar

[<RequireQualifiedAccess>]
module Foo3527 =
    let foo: Foo3527 = Foo3527.Foo Foo3526.foo

    let tryGetFoo (foo: Foo3527) : Foo3526 option =
        match foo with
        | Foo3527.Foo foo -> Some foo
        | Foo3527.Bar -> None
