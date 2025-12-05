namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7987 =
    | Foo of Foo7986
    | Bar

[<RequireQualifiedAccess>]
module Foo7987 =
    let foo: Foo7987 = Foo7987.Foo Foo7986.foo

    let tryGetFoo (foo: Foo7987) : Foo7986 option =
        match foo with
        | Foo7987.Foo foo -> Some foo
        | Foo7987.Bar -> None
