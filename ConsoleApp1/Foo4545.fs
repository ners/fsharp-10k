namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4545 =
    | Foo of Foo4544
    | Bar

[<RequireQualifiedAccess>]
module Foo4545 =
    let foo: Foo4545 = Foo4545.Foo Foo4544.foo

    let tryGetFoo (foo: Foo4545) : Foo4544 option =
        match foo with
        | Foo4545.Foo foo -> Some foo
        | Foo4545.Bar -> None
