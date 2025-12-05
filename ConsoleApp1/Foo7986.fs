namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7986 =
    | Foo of Foo7985
    | Bar

[<RequireQualifiedAccess>]
module Foo7986 =
    let foo: Foo7986 = Foo7986.Foo Foo7985.foo

    let tryGetFoo (foo: Foo7986) : Foo7985 option =
        match foo with
        | Foo7986.Foo foo -> Some foo
        | Foo7986.Bar -> None
