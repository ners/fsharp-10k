namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7642 =
    | Foo of Foo7641
    | Bar

[<RequireQualifiedAccess>]
module Foo7642 =
    let foo: Foo7642 = Foo7642.Foo Foo7641.foo

    let tryGetFoo (foo: Foo7642) : Foo7641 option =
        match foo with
        | Foo7642.Foo foo -> Some foo
        | Foo7642.Bar -> None
