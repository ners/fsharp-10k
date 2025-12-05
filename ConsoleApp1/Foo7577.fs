namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7577 =
    | Foo of Foo7576
    | Bar

[<RequireQualifiedAccess>]
module Foo7577 =
    let foo: Foo7577 = Foo7577.Foo Foo7576.foo

    let tryGetFoo (foo: Foo7577) : Foo7576 option =
        match foo with
        | Foo7577.Foo foo -> Some foo
        | Foo7577.Bar -> None
