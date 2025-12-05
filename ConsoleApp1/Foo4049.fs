namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4049 =
    | Foo of Foo4048
    | Bar

[<RequireQualifiedAccess>]
module Foo4049 =
    let foo: Foo4049 = Foo4049.Foo Foo4048.foo

    let tryGetFoo (foo: Foo4049) : Foo4048 option =
        match foo with
        | Foo4049.Foo foo -> Some foo
        | Foo4049.Bar -> None
