namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7576 =
    | Foo of Foo7575
    | Bar

[<RequireQualifiedAccess>]
module Foo7576 =
    let foo: Foo7576 = Foo7576.Foo Foo7575.foo

    let tryGetFoo (foo: Foo7576) : Foo7575 option =
        match foo with
        | Foo7576.Foo foo -> Some foo
        | Foo7576.Bar -> None
