namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7612 =
    | Foo of Foo7611
    | Bar

[<RequireQualifiedAccess>]
module Foo7612 =
    let foo: Foo7612 = Foo7612.Foo Foo7611.foo

    let tryGetFoo (foo: Foo7612) : Foo7611 option =
        match foo with
        | Foo7612.Foo foo -> Some foo
        | Foo7612.Bar -> None
