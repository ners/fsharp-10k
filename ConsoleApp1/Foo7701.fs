namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7701 =
    | Foo of Foo7700
    | Bar

[<RequireQualifiedAccess>]
module Foo7701 =
    let foo: Foo7701 = Foo7701.Foo Foo7700.foo

    let tryGetFoo (foo: Foo7701) : Foo7700 option =
        match foo with
        | Foo7701.Foo foo -> Some foo
        | Foo7701.Bar -> None
