namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9172 =
    | Foo of Foo9171
    | Bar

[<RequireQualifiedAccess>]
module Foo9172 =
    let foo: Foo9172 = Foo9172.Foo Foo9171.foo

    let tryGetFoo (foo: Foo9172) : Foo9171 option =
        match foo with
        | Foo9172.Foo foo -> Some foo
        | Foo9172.Bar -> None
