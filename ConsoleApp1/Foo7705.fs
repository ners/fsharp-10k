namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7705 =
    | Foo of Foo7704
    | Bar

[<RequireQualifiedAccess>]
module Foo7705 =
    let foo: Foo7705 = Foo7705.Foo Foo7704.foo

    let tryGetFoo (foo: Foo7705) : Foo7704 option =
        match foo with
        | Foo7705.Foo foo -> Some foo
        | Foo7705.Bar -> None
