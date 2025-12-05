namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7099 =
    | Foo of Foo7098
    | Bar

[<RequireQualifiedAccess>]
module Foo7099 =
    let foo: Foo7099 = Foo7099.Foo Foo7098.foo

    let tryGetFoo (foo: Foo7099) : Foo7098 option =
        match foo with
        | Foo7099.Foo foo -> Some foo
        | Foo7099.Bar -> None
