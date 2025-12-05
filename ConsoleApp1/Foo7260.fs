namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7260 =
    | Foo of Foo7259
    | Bar

[<RequireQualifiedAccess>]
module Foo7260 =
    let foo: Foo7260 = Foo7260.Foo Foo7259.foo

    let tryGetFoo (foo: Foo7260) : Foo7259 option =
        match foo with
        | Foo7260.Foo foo -> Some foo
        | Foo7260.Bar -> None
