namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7611 =
    | Foo of Foo7610
    | Bar

[<RequireQualifiedAccess>]
module Foo7611 =
    let foo: Foo7611 = Foo7611.Foo Foo7610.foo

    let tryGetFoo (foo: Foo7611) : Foo7610 option =
        match foo with
        | Foo7611.Foo foo -> Some foo
        | Foo7611.Bar -> None
