namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7101 =
    | Foo of Foo7100
    | Bar

[<RequireQualifiedAccess>]
module Foo7101 =
    let foo: Foo7101 = Foo7101.Foo Foo7100.foo

    let tryGetFoo (foo: Foo7101) : Foo7100 option =
        match foo with
        | Foo7101.Foo foo -> Some foo
        | Foo7101.Bar -> None
