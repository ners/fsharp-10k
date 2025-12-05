namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7089 =
    | Foo of Foo7088
    | Bar

[<RequireQualifiedAccess>]
module Foo7089 =
    let foo: Foo7089 = Foo7089.Foo Foo7088.foo

    let tryGetFoo (foo: Foo7089) : Foo7088 option =
        match foo with
        | Foo7089.Foo foo -> Some foo
        | Foo7089.Bar -> None
