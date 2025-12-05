namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7019 =
    | Foo of Foo7018
    | Bar

[<RequireQualifiedAccess>]
module Foo7019 =
    let foo: Foo7019 = Foo7019.Foo Foo7018.foo

    let tryGetFoo (foo: Foo7019) : Foo7018 option =
        match foo with
        | Foo7019.Foo foo -> Some foo
        | Foo7019.Bar -> None
