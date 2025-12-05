namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7027 =
    | Foo of Foo7026
    | Bar

[<RequireQualifiedAccess>]
module Foo7027 =
    let foo: Foo7027 = Foo7027.Foo Foo7026.foo

    let tryGetFoo (foo: Foo7027) : Foo7026 option =
        match foo with
        | Foo7027.Foo foo -> Some foo
        | Foo7027.Bar -> None
