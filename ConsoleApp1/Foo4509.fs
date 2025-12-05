namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4509 =
    | Foo of Foo4508
    | Bar

[<RequireQualifiedAccess>]
module Foo4509 =
    let foo: Foo4509 = Foo4509.Foo Foo4508.foo

    let tryGetFoo (foo: Foo4509) : Foo4508 option =
        match foo with
        | Foo4509.Foo foo -> Some foo
        | Foo4509.Bar -> None
