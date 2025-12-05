namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7046 =
    | Foo of Foo7045
    | Bar

[<RequireQualifiedAccess>]
module Foo7046 =
    let foo: Foo7046 = Foo7046.Foo Foo7045.foo

    let tryGetFoo (foo: Foo7046) : Foo7045 option =
        match foo with
        | Foo7046.Foo foo -> Some foo
        | Foo7046.Bar -> None
