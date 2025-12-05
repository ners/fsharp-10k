namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6545 =
    | Foo of Foo6544
    | Bar

[<RequireQualifiedAccess>]
module Foo6545 =
    let foo: Foo6545 = Foo6545.Foo Foo6544.foo

    let tryGetFoo (foo: Foo6545) : Foo6544 option =
        match foo with
        | Foo6545.Foo foo -> Some foo
        | Foo6545.Bar -> None
