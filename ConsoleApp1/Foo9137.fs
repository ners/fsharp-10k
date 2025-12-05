namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9137 =
    | Foo of Foo9136
    | Bar

[<RequireQualifiedAccess>]
module Foo9137 =
    let foo: Foo9137 = Foo9137.Foo Foo9136.foo

    let tryGetFoo (foo: Foo9137) : Foo9136 option =
        match foo with
        | Foo9137.Foo foo -> Some foo
        | Foo9137.Bar -> None
