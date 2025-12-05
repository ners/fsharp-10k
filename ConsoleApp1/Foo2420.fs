namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2420 =
    | Foo of Foo2419
    | Bar

[<RequireQualifiedAccess>]
module Foo2420 =
    let foo: Foo2420 = Foo2420.Foo Foo2419.foo

    let tryGetFoo (foo: Foo2420) : Foo2419 option =
        match foo with
        | Foo2420.Foo foo -> Some foo
        | Foo2420.Bar -> None
