namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6531 =
    | Foo of Foo6530
    | Bar

[<RequireQualifiedAccess>]
module Foo6531 =
    let foo: Foo6531 = Foo6531.Foo Foo6530.foo

    let tryGetFoo (foo: Foo6531) : Foo6530 option =
        match foo with
        | Foo6531.Foo foo -> Some foo
        | Foo6531.Bar -> None
