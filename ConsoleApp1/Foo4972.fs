namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4972 =
    | Foo of Foo4971
    | Bar

[<RequireQualifiedAccess>]
module Foo4972 =
    let foo: Foo4972 = Foo4972.Foo Foo4971.foo

    let tryGetFoo (foo: Foo4972) : Foo4971 option =
        match foo with
        | Foo4972.Foo foo -> Some foo
        | Foo4972.Bar -> None
