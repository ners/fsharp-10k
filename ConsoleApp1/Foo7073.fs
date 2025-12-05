namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7073 =
    | Foo of Foo7072
    | Bar

[<RequireQualifiedAccess>]
module Foo7073 =
    let foo: Foo7073 = Foo7073.Foo Foo7072.foo

    let tryGetFoo (foo: Foo7073) : Foo7072 option =
        match foo with
        | Foo7073.Foo foo -> Some foo
        | Foo7073.Bar -> None
