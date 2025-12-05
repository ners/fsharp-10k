namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7546 =
    | Foo of Foo7545
    | Bar

[<RequireQualifiedAccess>]
module Foo7546 =
    let foo: Foo7546 = Foo7546.Foo Foo7545.foo

    let tryGetFoo (foo: Foo7546) : Foo7545 option =
        match foo with
        | Foo7546.Foo foo -> Some foo
        | Foo7546.Bar -> None
