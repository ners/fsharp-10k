namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4448 =
    | Foo of Foo4447
    | Bar

[<RequireQualifiedAccess>]
module Foo4448 =
    let foo: Foo4448 = Foo4448.Foo Foo4447.foo

    let tryGetFoo (foo: Foo4448) : Foo4447 option =
        match foo with
        | Foo4448.Foo foo -> Some foo
        | Foo4448.Bar -> None
