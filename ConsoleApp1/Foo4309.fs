namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4309 =
    | Foo of Foo4308
    | Bar

[<RequireQualifiedAccess>]
module Foo4309 =
    let foo: Foo4309 = Foo4309.Foo Foo4308.foo

    let tryGetFoo (foo: Foo4309) : Foo4308 option =
        match foo with
        | Foo4309.Foo foo -> Some foo
        | Foo4309.Bar -> None
