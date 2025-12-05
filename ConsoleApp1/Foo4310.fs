namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4310 =
    | Foo of Foo4309
    | Bar

[<RequireQualifiedAccess>]
module Foo4310 =
    let foo: Foo4310 = Foo4310.Foo Foo4309.foo

    let tryGetFoo (foo: Foo4310) : Foo4309 option =
        match foo with
        | Foo4310.Foo foo -> Some foo
        | Foo4310.Bar -> None
