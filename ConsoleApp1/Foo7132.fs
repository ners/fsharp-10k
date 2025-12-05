namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7132 =
    | Foo of Foo7131
    | Bar

[<RequireQualifiedAccess>]
module Foo7132 =
    let foo: Foo7132 = Foo7132.Foo Foo7131.foo

    let tryGetFoo (foo: Foo7132) : Foo7131 option =
        match foo with
        | Foo7132.Foo foo -> Some foo
        | Foo7132.Bar -> None
