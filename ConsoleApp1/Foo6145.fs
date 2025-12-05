namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6145 =
    | Foo of Foo6144
    | Bar

[<RequireQualifiedAccess>]
module Foo6145 =
    let foo: Foo6145 = Foo6145.Foo Foo6144.foo

    let tryGetFoo (foo: Foo6145) : Foo6144 option =
        match foo with
        | Foo6145.Foo foo -> Some foo
        | Foo6145.Bar -> None
