namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7187 =
    | Foo of Foo7186
    | Bar

[<RequireQualifiedAccess>]
module Foo7187 =
    let foo: Foo7187 = Foo7187.Foo Foo7186.foo

    let tryGetFoo (foo: Foo7187) : Foo7186 option =
        match foo with
        | Foo7187.Foo foo -> Some foo
        | Foo7187.Bar -> None
