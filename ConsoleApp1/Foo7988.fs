namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7988 =
    | Foo of Foo7987
    | Bar

[<RequireQualifiedAccess>]
module Foo7988 =
    let foo: Foo7988 = Foo7988.Foo Foo7987.foo

    let tryGetFoo (foo: Foo7988) : Foo7987 option =
        match foo with
        | Foo7988.Foo foo -> Some foo
        | Foo7988.Bar -> None
