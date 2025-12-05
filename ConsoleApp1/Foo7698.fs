namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7698 =
    | Foo of Foo7697
    | Bar

[<RequireQualifiedAccess>]
module Foo7698 =
    let foo: Foo7698 = Foo7698.Foo Foo7697.foo

    let tryGetFoo (foo: Foo7698) : Foo7697 option =
        match foo with
        | Foo7698.Foo foo -> Some foo
        | Foo7698.Bar -> None
