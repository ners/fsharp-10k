namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7438 =
    | Foo of Foo7437
    | Bar

[<RequireQualifiedAccess>]
module Foo7438 =
    let foo: Foo7438 = Foo7438.Foo Foo7437.foo

    let tryGetFoo (foo: Foo7438) : Foo7437 option =
        match foo with
        | Foo7438.Foo foo -> Some foo
        | Foo7438.Bar -> None
