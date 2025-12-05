namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7735 =
    | Foo of Foo7734
    | Bar

[<RequireQualifiedAccess>]
module Foo7735 =
    let foo: Foo7735 = Foo7735.Foo Foo7734.foo

    let tryGetFoo (foo: Foo7735) : Foo7734 option =
        match foo with
        | Foo7735.Foo foo -> Some foo
        | Foo7735.Bar -> None
