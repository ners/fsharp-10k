namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7144 =
    | Foo of Foo7143
    | Bar

[<RequireQualifiedAccess>]
module Foo7144 =
    let foo: Foo7144 = Foo7144.Foo Foo7143.foo

    let tryGetFoo (foo: Foo7144) : Foo7143 option =
        match foo with
        | Foo7144.Foo foo -> Some foo
        | Foo7144.Bar -> None
