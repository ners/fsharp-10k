namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7108 =
    | Foo of Foo7107
    | Bar

[<RequireQualifiedAccess>]
module Foo7108 =
    let foo: Foo7108 = Foo7108.Foo Foo7107.foo

    let tryGetFoo (foo: Foo7108) : Foo7107 option =
        match foo with
        | Foo7108.Foo foo -> Some foo
        | Foo7108.Bar -> None
