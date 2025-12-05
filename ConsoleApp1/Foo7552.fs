namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7552 =
    | Foo of Foo7551
    | Bar

[<RequireQualifiedAccess>]
module Foo7552 =
    let foo: Foo7552 = Foo7552.Foo Foo7551.foo

    let tryGetFoo (foo: Foo7552) : Foo7551 option =
        match foo with
        | Foo7552.Foo foo -> Some foo
        | Foo7552.Bar -> None
