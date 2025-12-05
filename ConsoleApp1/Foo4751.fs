namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4751 =
    | Foo of Foo4750
    | Bar

[<RequireQualifiedAccess>]
module Foo4751 =
    let foo: Foo4751 = Foo4751.Foo Foo4750.foo

    let tryGetFoo (foo: Foo4751) : Foo4750 option =
        match foo with
        | Foo4751.Foo foo -> Some foo
        | Foo4751.Bar -> None
