namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7047 =
    | Foo of Foo7046
    | Bar

[<RequireQualifiedAccess>]
module Foo7047 =
    let foo: Foo7047 = Foo7047.Foo Foo7046.foo

    let tryGetFoo (foo: Foo7047) : Foo7046 option =
        match foo with
        | Foo7047.Foo foo -> Some foo
        | Foo7047.Bar -> None
