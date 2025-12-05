namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7165 =
    | Foo of Foo7164
    | Bar

[<RequireQualifiedAccess>]
module Foo7165 =
    let foo: Foo7165 = Foo7165.Foo Foo7164.foo

    let tryGetFoo (foo: Foo7165) : Foo7164 option =
        match foo with
        | Foo7165.Foo foo -> Some foo
        | Foo7165.Bar -> None
