namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4720 =
    | Foo of Foo4719
    | Bar

[<RequireQualifiedAccess>]
module Foo4720 =
    let foo: Foo4720 = Foo4720.Foo Foo4719.foo

    let tryGetFoo (foo: Foo4720) : Foo4719 option =
        match foo with
        | Foo4720.Foo foo -> Some foo
        | Foo4720.Bar -> None
