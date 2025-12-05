namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7645 =
    | Foo of Foo7644
    | Bar

[<RequireQualifiedAccess>]
module Foo7645 =
    let foo: Foo7645 = Foo7645.Foo Foo7644.foo

    let tryGetFoo (foo: Foo7645) : Foo7644 option =
        match foo with
        | Foo7645.Foo foo -> Some foo
        | Foo7645.Bar -> None
