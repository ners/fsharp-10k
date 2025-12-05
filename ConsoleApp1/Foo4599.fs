namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4599 =
    | Foo of Foo4598
    | Bar

[<RequireQualifiedAccess>]
module Foo4599 =
    let foo: Foo4599 = Foo4599.Foo Foo4598.foo

    let tryGetFoo (foo: Foo4599) : Foo4598 option =
        match foo with
        | Foo4599.Foo foo -> Some foo
        | Foo4599.Bar -> None
