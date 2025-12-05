namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7166 =
    | Foo of Foo7165
    | Bar

[<RequireQualifiedAccess>]
module Foo7166 =
    let foo: Foo7166 = Foo7166.Foo Foo7165.foo

    let tryGetFoo (foo: Foo7166) : Foo7165 option =
        match foo with
        | Foo7166.Foo foo -> Some foo
        | Foo7166.Bar -> None
