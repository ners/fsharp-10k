namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7087 =
    | Foo of Foo7086
    | Bar

[<RequireQualifiedAccess>]
module Foo7087 =
    let foo: Foo7087 = Foo7087.Foo Foo7086.foo

    let tryGetFoo (foo: Foo7087) : Foo7086 option =
        match foo with
        | Foo7087.Foo foo -> Some foo
        | Foo7087.Bar -> None
