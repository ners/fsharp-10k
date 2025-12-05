namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5510 =
    | Foo of Foo5509
    | Bar

[<RequireQualifiedAccess>]
module Foo5510 =
    let foo: Foo5510 = Foo5510.Foo Foo5509.foo

    let tryGetFoo (foo: Foo5510) : Foo5509 option =
        match foo with
        | Foo5510.Foo foo -> Some foo
        | Foo5510.Bar -> None
