namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4988 =
    | Foo of Foo4987
    | Bar

[<RequireQualifiedAccess>]
module Foo4988 =
    let foo: Foo4988 = Foo4988.Foo Foo4987.foo

    let tryGetFoo (foo: Foo4988) : Foo4987 option =
        match foo with
        | Foo4988.Foo foo -> Some foo
        | Foo4988.Bar -> None
