namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7811 =
    | Foo of Foo7810
    | Bar

[<RequireQualifiedAccess>]
module Foo7811 =
    let foo: Foo7811 = Foo7811.Foo Foo7810.foo

    let tryGetFoo (foo: Foo7811) : Foo7810 option =
        match foo with
        | Foo7811.Foo foo -> Some foo
        | Foo7811.Bar -> None
