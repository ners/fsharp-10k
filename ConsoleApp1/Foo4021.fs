namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4021 =
    | Foo of Foo4020
    | Bar

[<RequireQualifiedAccess>]
module Foo4021 =
    let foo: Foo4021 = Foo4021.Foo Foo4020.foo

    let tryGetFoo (foo: Foo4021) : Foo4020 option =
        match foo with
        | Foo4021.Foo foo -> Some foo
        | Foo4021.Bar -> None
