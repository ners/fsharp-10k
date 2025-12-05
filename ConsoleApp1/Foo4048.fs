namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4048 =
    | Foo of Foo4047
    | Bar

[<RequireQualifiedAccess>]
module Foo4048 =
    let foo: Foo4048 = Foo4048.Foo Foo4047.foo

    let tryGetFoo (foo: Foo4048) : Foo4047 option =
        match foo with
        | Foo4048.Foo foo -> Some foo
        | Foo4048.Bar -> None
