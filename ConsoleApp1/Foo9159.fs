namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9159 =
    | Foo of Foo9158
    | Bar

[<RequireQualifiedAccess>]
module Foo9159 =
    let foo: Foo9159 = Foo9159.Foo Foo9158.foo

    let tryGetFoo (foo: Foo9159) : Foo9158 option =
        match foo with
        | Foo9159.Foo foo -> Some foo
        | Foo9159.Bar -> None
