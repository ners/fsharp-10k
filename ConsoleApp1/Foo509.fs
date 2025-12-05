namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo509 =
    | Foo of Foo508
    | Bar

[<RequireQualifiedAccess>]
module Foo509 =
    let foo: Foo509 = Foo509.Foo Foo508.foo

    let tryGetFoo (foo: Foo509) : Foo508 option =
        match foo with
        | Foo509.Foo foo -> Some foo
        | Foo509.Bar -> None
