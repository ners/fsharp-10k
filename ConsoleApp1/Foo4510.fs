namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4510 =
    | Foo of Foo4509
    | Bar

[<RequireQualifiedAccess>]
module Foo4510 =
    let foo: Foo4510 = Foo4510.Foo Foo4509.foo

    let tryGetFoo (foo: Foo4510) : Foo4509 option =
        match foo with
        | Foo4510.Foo foo -> Some foo
        | Foo4510.Bar -> None
