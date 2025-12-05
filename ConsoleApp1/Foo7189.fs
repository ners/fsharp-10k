namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7189 =
    | Foo of Foo7188
    | Bar

[<RequireQualifiedAccess>]
module Foo7189 =
    let foo: Foo7189 = Foo7189.Foo Foo7188.foo

    let tryGetFoo (foo: Foo7189) : Foo7188 option =
        match foo with
        | Foo7189.Foo foo -> Some foo
        | Foo7189.Bar -> None
