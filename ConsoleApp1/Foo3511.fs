namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3511 =
    | Foo of Foo3510
    | Bar

[<RequireQualifiedAccess>]
module Foo3511 =
    let foo: Foo3511 = Foo3511.Foo Foo3510.foo

    let tryGetFoo (foo: Foo3511) : Foo3510 option =
        match foo with
        | Foo3511.Foo foo -> Some foo
        | Foo3511.Bar -> None
