namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7638 =
    | Foo of Foo7637
    | Bar

[<RequireQualifiedAccess>]
module Foo7638 =
    let foo: Foo7638 = Foo7638.Foo Foo7637.foo

    let tryGetFoo (foo: Foo7638) : Foo7637 option =
        match foo with
        | Foo7638.Foo foo -> Some foo
        | Foo7638.Bar -> None
