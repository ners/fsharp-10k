namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5509 =
    | Foo of Foo5508
    | Bar

[<RequireQualifiedAccess>]
module Foo5509 =
    let foo: Foo5509 = Foo5509.Foo Foo5508.foo

    let tryGetFoo (foo: Foo5509) : Foo5508 option =
        match foo with
        | Foo5509.Foo foo -> Some foo
        | Foo5509.Bar -> None
