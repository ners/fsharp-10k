namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4537 =
    | Foo of Foo4536
    | Bar

[<RequireQualifiedAccess>]
module Foo4537 =
    let foo: Foo4537 = Foo4537.Foo Foo4536.foo

    let tryGetFoo (foo: Foo4537) : Foo4536 option =
        match foo with
        | Foo4537.Foo foo -> Some foo
        | Foo4537.Bar -> None
