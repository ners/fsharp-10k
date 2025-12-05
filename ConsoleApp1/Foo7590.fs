namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7590 =
    | Foo of Foo7589
    | Bar

[<RequireQualifiedAccess>]
module Foo7590 =
    let foo: Foo7590 = Foo7590.Foo Foo7589.foo

    let tryGetFoo (foo: Foo7590) : Foo7589 option =
        match foo with
        | Foo7590.Foo foo -> Some foo
        | Foo7590.Bar -> None
