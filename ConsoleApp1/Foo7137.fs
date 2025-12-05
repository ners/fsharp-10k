namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7137 =
    | Foo of Foo7136
    | Bar

[<RequireQualifiedAccess>]
module Foo7137 =
    let foo: Foo7137 = Foo7137.Foo Foo7136.foo

    let tryGetFoo (foo: Foo7137) : Foo7136 option =
        match foo with
        | Foo7137.Foo foo -> Some foo
        | Foo7137.Bar -> None
