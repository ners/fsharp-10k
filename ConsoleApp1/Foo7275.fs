namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7275 =
    | Foo of Foo7274
    | Bar

[<RequireQualifiedAccess>]
module Foo7275 =
    let foo: Foo7275 = Foo7275.Foo Foo7274.foo

    let tryGetFoo (foo: Foo7275) : Foo7274 option =
        match foo with
        | Foo7275.Foo foo -> Some foo
        | Foo7275.Bar -> None
