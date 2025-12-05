namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7148 =
    | Foo of Foo7147
    | Bar

[<RequireQualifiedAccess>]
module Foo7148 =
    let foo: Foo7148 = Foo7148.Foo Foo7147.foo

    let tryGetFoo (foo: Foo7148) : Foo7147 option =
        match foo with
        | Foo7148.Foo foo -> Some foo
        | Foo7148.Bar -> None
