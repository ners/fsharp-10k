namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4504 =
    | Foo of Foo4503
    | Bar

[<RequireQualifiedAccess>]
module Foo4504 =
    let foo: Foo4504 = Foo4504.Foo Foo4503.foo

    let tryGetFoo (foo: Foo4504) : Foo4503 option =
        match foo with
        | Foo4504.Foo foo -> Some foo
        | Foo4504.Bar -> None
