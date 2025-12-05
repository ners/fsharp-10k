namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7545 =
    | Foo of Foo7544
    | Bar

[<RequireQualifiedAccess>]
module Foo7545 =
    let foo: Foo7545 = Foo7545.Foo Foo7544.foo

    let tryGetFoo (foo: Foo7545) : Foo7544 option =
        match foo with
        | Foo7545.Foo foo -> Some foo
        | Foo7545.Bar -> None
