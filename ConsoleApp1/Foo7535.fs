namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7535 =
    | Foo of Foo7534
    | Bar

[<RequireQualifiedAccess>]
module Foo7535 =
    let foo: Foo7535 = Foo7535.Foo Foo7534.foo

    let tryGetFoo (foo: Foo7535) : Foo7534 option =
        match foo with
        | Foo7535.Foo foo -> Some foo
        | Foo7535.Bar -> None
