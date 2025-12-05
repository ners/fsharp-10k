namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4193 =
    | Foo of Foo4192
    | Bar

[<RequireQualifiedAccess>]
module Foo4193 =
    let foo: Foo4193 = Foo4193.Foo Foo4192.foo

    let tryGetFoo (foo: Foo4193) : Foo4192 option =
        match foo with
        | Foo4193.Foo foo -> Some foo
        | Foo4193.Bar -> None
