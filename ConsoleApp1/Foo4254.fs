namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4254 =
    | Foo of Foo4253
    | Bar

[<RequireQualifiedAccess>]
module Foo4254 =
    let foo: Foo4254 = Foo4254.Foo Foo4253.foo

    let tryGetFoo (foo: Foo4254) : Foo4253 option =
        match foo with
        | Foo4254.Foo foo -> Some foo
        | Foo4254.Bar -> None
