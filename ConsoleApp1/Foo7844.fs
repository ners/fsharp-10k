namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7844 =
    | Foo of Foo7843
    | Bar

[<RequireQualifiedAccess>]
module Foo7844 =
    let foo: Foo7844 = Foo7844.Foo Foo7843.foo

    let tryGetFoo (foo: Foo7844) : Foo7843 option =
        match foo with
        | Foo7844.Foo foo -> Some foo
        | Foo7844.Bar -> None
