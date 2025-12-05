namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7778 =
    | Foo of Foo7777
    | Bar

[<RequireQualifiedAccess>]
module Foo7778 =
    let foo: Foo7778 = Foo7778.Foo Foo7777.foo

    let tryGetFoo (foo: Foo7778) : Foo7777 option =
        match foo with
        | Foo7778.Foo foo -> Some foo
        | Foo7778.Bar -> None
