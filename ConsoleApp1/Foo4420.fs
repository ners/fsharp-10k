namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4420 =
    | Foo of Foo4419
    | Bar

[<RequireQualifiedAccess>]
module Foo4420 =
    let foo: Foo4420 = Foo4420.Foo Foo4419.foo

    let tryGetFoo (foo: Foo4420) : Foo4419 option =
        match foo with
        | Foo4420.Foo foo -> Some foo
        | Foo4420.Bar -> None
