namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9097 =
    | Foo of Foo9096
    | Bar

[<RequireQualifiedAccess>]
module Foo9097 =
    let foo: Foo9097 = Foo9097.Foo Foo9096.foo

    let tryGetFoo (foo: Foo9097) : Foo9096 option =
        match foo with
        | Foo9097.Foo foo -> Some foo
        | Foo9097.Bar -> None
