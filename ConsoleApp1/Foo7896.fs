namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7896 =
    | Foo of Foo7895
    | Bar

[<RequireQualifiedAccess>]
module Foo7896 =
    let foo: Foo7896 = Foo7896.Foo Foo7895.foo

    let tryGetFoo (foo: Foo7896) : Foo7895 option =
        match foo with
        | Foo7896.Foo foo -> Some foo
        | Foo7896.Bar -> None
