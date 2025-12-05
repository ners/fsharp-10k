namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7134 =
    | Foo of Foo7133
    | Bar

[<RequireQualifiedAccess>]
module Foo7134 =
    let foo: Foo7134 = Foo7134.Foo Foo7133.foo

    let tryGetFoo (foo: Foo7134) : Foo7133 option =
        match foo with
        | Foo7134.Foo foo -> Some foo
        | Foo7134.Bar -> None
