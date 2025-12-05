namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4501 =
    | Foo of Foo4500
    | Bar

[<RequireQualifiedAccess>]
module Foo4501 =
    let foo: Foo4501 = Foo4501.Foo Foo4500.foo

    let tryGetFoo (foo: Foo4501) : Foo4500 option =
        match foo with
        | Foo4501.Foo foo -> Some foo
        | Foo4501.Bar -> None
