namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4421 =
    | Foo of Foo4420
    | Bar

[<RequireQualifiedAccess>]
module Foo4421 =
    let foo: Foo4421 = Foo4421.Foo Foo4420.foo

    let tryGetFoo (foo: Foo4421) : Foo4420 option =
        match foo with
        | Foo4421.Foo foo -> Some foo
        | Foo4421.Bar -> None
