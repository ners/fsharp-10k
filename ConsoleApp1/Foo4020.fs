namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4020 =
    | Foo of Foo4019
    | Bar

[<RequireQualifiedAccess>]
module Foo4020 =
    let foo: Foo4020 = Foo4020.Foo Foo4019.foo

    let tryGetFoo (foo: Foo4020) : Foo4019 option =
        match foo with
        | Foo4020.Foo foo -> Some foo
        | Foo4020.Bar -> None
