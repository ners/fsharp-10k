namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7138 =
    | Foo of Foo7137
    | Bar

[<RequireQualifiedAccess>]
module Foo7138 =
    let foo: Foo7138 = Foo7138.Foo Foo7137.foo

    let tryGetFoo (foo: Foo7138) : Foo7137 option =
        match foo with
        | Foo7138.Foo foo -> Some foo
        | Foo7138.Bar -> None
