namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4449 =
    | Foo of Foo4448
    | Bar

[<RequireQualifiedAccess>]
module Foo4449 =
    let foo: Foo4449 = Foo4449.Foo Foo4448.foo

    let tryGetFoo (foo: Foo4449) : Foo4448 option =
        match foo with
        | Foo4449.Foo foo -> Some foo
        | Foo4449.Bar -> None
