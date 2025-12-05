namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7220 =
    | Foo of Foo7219
    | Bar

[<RequireQualifiedAccess>]
module Foo7220 =
    let foo: Foo7220 = Foo7220.Foo Foo7219.foo

    let tryGetFoo (foo: Foo7220) : Foo7219 option =
        match foo with
        | Foo7220.Foo foo -> Some foo
        | Foo7220.Bar -> None
