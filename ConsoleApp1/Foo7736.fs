namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7736 =
    | Foo of Foo7735
    | Bar

[<RequireQualifiedAccess>]
module Foo7736 =
    let foo: Foo7736 = Foo7736.Foo Foo7735.foo

    let tryGetFoo (foo: Foo7736) : Foo7735 option =
        match foo with
        | Foo7736.Foo foo -> Some foo
        | Foo7736.Bar -> None
