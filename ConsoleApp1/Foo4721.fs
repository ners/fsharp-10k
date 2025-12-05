namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4721 =
    | Foo of Foo4720
    | Bar

[<RequireQualifiedAccess>]
module Foo4721 =
    let foo: Foo4721 = Foo4721.Foo Foo4720.foo

    let tryGetFoo (foo: Foo4721) : Foo4720 option =
        match foo with
        | Foo4721.Foo foo -> Some foo
        | Foo4721.Bar -> None
