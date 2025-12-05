namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7198 =
    | Foo of Foo7197
    | Bar

[<RequireQualifiedAccess>]
module Foo7198 =
    let foo: Foo7198 = Foo7198.Foo Foo7197.foo

    let tryGetFoo (foo: Foo7198) : Foo7197 option =
        match foo with
        | Foo7198.Foo foo -> Some foo
        | Foo7198.Bar -> None
