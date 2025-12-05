namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3560 =
    | Foo of Foo3559
    | Bar

[<RequireQualifiedAccess>]
module Foo3560 =
    let foo: Foo3560 = Foo3560.Foo Foo3559.foo

    let tryGetFoo (foo: Foo3560) : Foo3559 option =
        match foo with
        | Foo3560.Foo foo -> Some foo
        | Foo3560.Bar -> None
