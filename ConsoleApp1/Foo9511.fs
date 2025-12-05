namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9511 =
    | Foo of Foo9510
    | Bar

[<RequireQualifiedAccess>]
module Foo9511 =
    let foo: Foo9511 = Foo9511.Foo Foo9510.foo

    let tryGetFoo (foo: Foo9511) : Foo9510 option =
        match foo with
        | Foo9511.Foo foo -> Some foo
        | Foo9511.Bar -> None
