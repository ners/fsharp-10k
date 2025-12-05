namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3505 =
    | Foo of Foo3504
    | Bar

[<RequireQualifiedAccess>]
module Foo3505 =
    let foo: Foo3505 = Foo3505.Foo Foo3504.foo

    let tryGetFoo (foo: Foo3505) : Foo3504 option =
        match foo with
        | Foo3505.Foo foo -> Some foo
        | Foo3505.Bar -> None
