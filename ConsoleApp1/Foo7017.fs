namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7017 =
    | Foo of Foo7016
    | Bar

[<RequireQualifiedAccess>]
module Foo7017 =
    let foo: Foo7017 = Foo7017.Foo Foo7016.foo

    let tryGetFoo (foo: Foo7017) : Foo7016 option =
        match foo with
        | Foo7017.Foo foo -> Some foo
        | Foo7017.Bar -> None
