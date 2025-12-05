namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4431 =
    | Foo of Foo4430
    | Bar

[<RequireQualifiedAccess>]
module Foo4431 =
    let foo: Foo4431 = Foo4431.Foo Foo4430.foo

    let tryGetFoo (foo: Foo4431) : Foo4430 option =
        match foo with
        | Foo4431.Foo foo -> Some foo
        | Foo4431.Bar -> None
