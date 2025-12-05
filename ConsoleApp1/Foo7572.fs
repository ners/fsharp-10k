namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7572 =
    | Foo of Foo7571
    | Bar

[<RequireQualifiedAccess>]
module Foo7572 =
    let foo: Foo7572 = Foo7572.Foo Foo7571.foo

    let tryGetFoo (foo: Foo7572) : Foo7571 option =
        match foo with
        | Foo7572.Foo foo -> Some foo
        | Foo7572.Bar -> None
