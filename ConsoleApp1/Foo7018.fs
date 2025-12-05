namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7018 =
    | Foo of Foo7017
    | Bar

[<RequireQualifiedAccess>]
module Foo7018 =
    let foo: Foo7018 = Foo7018.Foo Foo7017.foo

    let tryGetFoo (foo: Foo7018) : Foo7017 option =
        match foo with
        | Foo7018.Foo foo -> Some foo
        | Foo7018.Bar -> None
