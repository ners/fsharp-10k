namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7818 =
    | Foo of Foo7817
    | Bar

[<RequireQualifiedAccess>]
module Foo7818 =
    let foo: Foo7818 = Foo7818.Foo Foo7817.foo

    let tryGetFoo (foo: Foo7818) : Foo7817 option =
        match foo with
        | Foo7818.Foo foo -> Some foo
        | Foo7818.Bar -> None
