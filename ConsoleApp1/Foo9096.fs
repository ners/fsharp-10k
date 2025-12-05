namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9096 =
    | Foo of Foo9095
    | Bar

[<RequireQualifiedAccess>]
module Foo9096 =
    let foo: Foo9096 = Foo9096.Foo Foo9095.foo

    let tryGetFoo (foo: Foo9096) : Foo9095 option =
        match foo with
        | Foo9096.Foo foo -> Some foo
        | Foo9096.Bar -> None
