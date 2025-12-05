namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7215 =
    | Foo of Foo7214
    | Bar

[<RequireQualifiedAccess>]
module Foo7215 =
    let foo: Foo7215 = Foo7215.Foo Foo7214.foo

    let tryGetFoo (foo: Foo7215) : Foo7214 option =
        match foo with
        | Foo7215.Foo foo -> Some foo
        | Foo7215.Bar -> None
