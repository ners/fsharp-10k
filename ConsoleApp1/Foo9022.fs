namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9022 =
    | Foo of Foo9021
    | Bar

[<RequireQualifiedAccess>]
module Foo9022 =
    let foo: Foo9022 = Foo9022.Foo Foo9021.foo

    let tryGetFoo (foo: Foo9022) : Foo9021 option =
        match foo with
        | Foo9022.Foo foo -> Some foo
        | Foo9022.Bar -> None
