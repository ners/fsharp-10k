namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4128 =
    | Foo of Foo4127
    | Bar

[<RequireQualifiedAccess>]
module Foo4128 =
    let foo: Foo4128 = Foo4128.Foo Foo4127.foo

    let tryGetFoo (foo: Foo4128) : Foo4127 option =
        match foo with
        | Foo4128.Foo foo -> Some foo
        | Foo4128.Bar -> None
