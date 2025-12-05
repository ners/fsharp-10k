namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4598 =
    | Foo of Foo4597
    | Bar

[<RequireQualifiedAccess>]
module Foo4598 =
    let foo: Foo4598 = Foo4598.Foo Foo4597.foo

    let tryGetFoo (foo: Foo4598) : Foo4597 option =
        match foo with
        | Foo4598.Foo foo -> Some foo
        | Foo4598.Bar -> None
