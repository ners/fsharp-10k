namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7726 =
    | Foo of Foo7725
    | Bar

[<RequireQualifiedAccess>]
module Foo7726 =
    let foo: Foo7726 = Foo7726.Foo Foo7725.foo

    let tryGetFoo (foo: Foo7726) : Foo7725 option =
        match foo with
        | Foo7726.Foo foo -> Some foo
        | Foo7726.Bar -> None
