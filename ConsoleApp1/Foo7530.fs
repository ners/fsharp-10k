namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7530 =
    | Foo of Foo7529
    | Bar

[<RequireQualifiedAccess>]
module Foo7530 =
    let foo: Foo7530 = Foo7530.Foo Foo7529.foo

    let tryGetFoo (foo: Foo7530) : Foo7529 option =
        match foo with
        | Foo7530.Foo foo -> Some foo
        | Foo7530.Bar -> None
