namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7527 =
    | Foo of Foo7526
    | Bar

[<RequireQualifiedAccess>]
module Foo7527 =
    let foo: Foo7527 = Foo7527.Foo Foo7526.foo

    let tryGetFoo (foo: Foo7527) : Foo7526 option =
        match foo with
        | Foo7527.Foo foo -> Some foo
        | Foo7527.Bar -> None
