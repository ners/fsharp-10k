namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7316 =
    | Foo of Foo7315
    | Bar

[<RequireQualifiedAccess>]
module Foo7316 =
    let foo: Foo7316 = Foo7316.Foo Foo7315.foo

    let tryGetFoo (foo: Foo7316) : Foo7315 option =
        match foo with
        | Foo7316.Foo foo -> Some foo
        | Foo7316.Bar -> None
