namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7788 =
    | Foo of Foo7787
    | Bar

[<RequireQualifiedAccess>]
module Foo7788 =
    let foo: Foo7788 = Foo7788.Foo Foo7787.foo

    let tryGetFoo (foo: Foo7788) : Foo7787 option =
        match foo with
        | Foo7788.Foo foo -> Some foo
        | Foo7788.Bar -> None
