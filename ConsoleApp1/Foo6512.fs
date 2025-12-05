namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6512 =
    | Foo of Foo6511
    | Bar

[<RequireQualifiedAccess>]
module Foo6512 =
    let foo: Foo6512 = Foo6512.Foo Foo6511.foo

    let tryGetFoo (foo: Foo6512) : Foo6511 option =
        match foo with
        | Foo6512.Foo foo -> Some foo
        | Foo6512.Bar -> None
