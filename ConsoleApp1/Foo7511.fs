namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7511 =
    | Foo of Foo7510
    | Bar

[<RequireQualifiedAccess>]
module Foo7511 =
    let foo: Foo7511 = Foo7511.Foo Foo7510.foo

    let tryGetFoo (foo: Foo7511) : Foo7510 option =
        match foo with
        | Foo7511.Foo foo -> Some foo
        | Foo7511.Bar -> None
