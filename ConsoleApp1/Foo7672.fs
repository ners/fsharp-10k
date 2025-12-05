namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7672 =
    | Foo of Foo7671
    | Bar

[<RequireQualifiedAccess>]
module Foo7672 =
    let foo: Foo7672 = Foo7672.Foo Foo7671.foo

    let tryGetFoo (foo: Foo7672) : Foo7671 option =
        match foo with
        | Foo7672.Foo foo -> Some foo
        | Foo7672.Bar -> None
