namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4662 =
    | Foo of Foo4661
    | Bar

[<RequireQualifiedAccess>]
module Foo4662 =
    let foo: Foo4662 = Foo4662.Foo Foo4661.foo

    let tryGetFoo (foo: Foo4662) : Foo4661 option =
        match foo with
        | Foo4662.Foo foo -> Some foo
        | Foo4662.Bar -> None
