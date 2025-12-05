namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6511 =
    | Foo of Foo6510
    | Bar

[<RequireQualifiedAccess>]
module Foo6511 =
    let foo: Foo6511 = Foo6511.Foo Foo6510.foo

    let tryGetFoo (foo: Foo6511) : Foo6510 option =
        match foo with
        | Foo6511.Foo foo -> Some foo
        | Foo6511.Bar -> None
