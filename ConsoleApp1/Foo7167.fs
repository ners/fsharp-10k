namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7167 =
    | Foo of Foo7166
    | Bar

[<RequireQualifiedAccess>]
module Foo7167 =
    let foo: Foo7167 = Foo7167.Foo Foo7166.foo

    let tryGetFoo (foo: Foo7167) : Foo7166 option =
        match foo with
        | Foo7167.Foo foo -> Some foo
        | Foo7167.Bar -> None
