namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9089 =
    | Foo of Foo9088
    | Bar

[<RequireQualifiedAccess>]
module Foo9089 =
    let foo: Foo9089 = Foo9089.Foo Foo9088.foo

    let tryGetFoo (foo: Foo9089) : Foo9088 option =
        match foo with
        | Foo9089.Foo foo -> Some foo
        | Foo9089.Bar -> None
