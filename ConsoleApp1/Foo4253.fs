namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4253 =
    | Foo of Foo4252
    | Bar

[<RequireQualifiedAccess>]
module Foo4253 =
    let foo: Foo4253 = Foo4253.Foo Foo4252.foo

    let tryGetFoo (foo: Foo4253) : Foo4252 option =
        match foo with
        | Foo4253.Foo foo -> Some foo
        | Foo4253.Bar -> None
