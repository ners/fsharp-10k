namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4970 =
    | Foo of Foo4969
    | Bar

[<RequireQualifiedAccess>]
module Foo4970 =
    let foo: Foo4970 = Foo4970.Foo Foo4969.foo

    let tryGetFoo (foo: Foo4970) : Foo4969 option =
        match foo with
        | Foo4970.Foo foo -> Some foo
        | Foo4970.Bar -> None
