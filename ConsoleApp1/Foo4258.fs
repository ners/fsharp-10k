namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4258 =
    | Foo of Foo4257
    | Bar

[<RequireQualifiedAccess>]
module Foo4258 =
    let foo: Foo4258 = Foo4258.Foo Foo4257.foo

    let tryGetFoo (foo: Foo4258) : Foo4257 option =
        match foo with
        | Foo4258.Foo foo -> Some foo
        | Foo4258.Bar -> None
