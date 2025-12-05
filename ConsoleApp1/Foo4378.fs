namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4378 =
    | Foo of Foo4377
    | Bar

[<RequireQualifiedAccess>]
module Foo4378 =
    let foo: Foo4378 = Foo4378.Foo Foo4377.foo

    let tryGetFoo (foo: Foo4378) : Foo4377 option =
        match foo with
        | Foo4378.Foo foo -> Some foo
        | Foo4378.Bar -> None
