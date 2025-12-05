namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7378 =
    | Foo of Foo7377
    | Bar

[<RequireQualifiedAccess>]
module Foo7378 =
    let foo: Foo7378 = Foo7378.Foo Foo7377.foo

    let tryGetFoo (foo: Foo7378) : Foo7377 option =
        match foo with
        | Foo7378.Foo foo -> Some foo
        | Foo7378.Bar -> None
