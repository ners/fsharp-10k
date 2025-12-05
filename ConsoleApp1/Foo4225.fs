namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4225 =
    | Foo of Foo4224
    | Bar

[<RequireQualifiedAccess>]
module Foo4225 =
    let foo: Foo4225 = Foo4225.Foo Foo4224.foo

    let tryGetFoo (foo: Foo4225) : Foo4224 option =
        match foo with
        | Foo4225.Foo foo -> Some foo
        | Foo4225.Bar -> None
