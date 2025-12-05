namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7067 =
    | Foo of Foo7066
    | Bar

[<RequireQualifiedAccess>]
module Foo7067 =
    let foo: Foo7067 = Foo7067.Foo Foo7066.foo

    let tryGetFoo (foo: Foo7067) : Foo7066 option =
        match foo with
        | Foo7067.Foo foo -> Some foo
        | Foo7067.Bar -> None
