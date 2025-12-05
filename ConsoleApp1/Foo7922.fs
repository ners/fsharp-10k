namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7922 =
    | Foo of Foo7921
    | Bar

[<RequireQualifiedAccess>]
module Foo7922 =
    let foo: Foo7922 = Foo7922.Foo Foo7921.foo

    let tryGetFoo (foo: Foo7922) : Foo7921 option =
        match foo with
        | Foo7922.Foo foo -> Some foo
        | Foo7922.Bar -> None
