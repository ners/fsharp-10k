namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5545 =
    | Foo of Foo5544
    | Bar

[<RequireQualifiedAccess>]
module Foo5545 =
    let foo: Foo5545 = Foo5545.Foo Foo5544.foo

    let tryGetFoo (foo: Foo5545) : Foo5544 option =
        match foo with
        | Foo5545.Foo foo -> Some foo
        | Foo5545.Bar -> None
