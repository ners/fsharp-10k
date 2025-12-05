namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7439 =
    | Foo of Foo7438
    | Bar

[<RequireQualifiedAccess>]
module Foo7439 =
    let foo: Foo7439 = Foo7439.Foo Foo7438.foo

    let tryGetFoo (foo: Foo7439) : Foo7438 option =
        match foo with
        | Foo7439.Foo foo -> Some foo
        | Foo7439.Bar -> None
