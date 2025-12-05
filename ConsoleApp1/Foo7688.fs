namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7688 =
    | Foo of Foo7687
    | Bar

[<RequireQualifiedAccess>]
module Foo7688 =
    let foo: Foo7688 = Foo7688.Foo Foo7687.foo

    let tryGetFoo (foo: Foo7688) : Foo7687 option =
        match foo with
        | Foo7688.Foo foo -> Some foo
        | Foo7688.Bar -> None
