namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7036 =
    | Foo of Foo7035
    | Bar

[<RequireQualifiedAccess>]
module Foo7036 =
    let foo: Foo7036 = Foo7036.Foo Foo7035.foo

    let tryGetFoo (foo: Foo7036) : Foo7035 option =
        match foo with
        | Foo7036.Foo foo -> Some foo
        | Foo7036.Bar -> None
