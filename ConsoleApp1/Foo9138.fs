namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9138 =
    | Foo of Foo9137
    | Bar

[<RequireQualifiedAccess>]
module Foo9138 =
    let foo: Foo9138 = Foo9138.Foo Foo9137.foo

    let tryGetFoo (foo: Foo9138) : Foo9137 option =
        match foo with
        | Foo9138.Foo foo -> Some foo
        | Foo9138.Bar -> None
