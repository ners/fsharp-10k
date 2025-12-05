namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7797 =
    | Foo of Foo7796
    | Bar

[<RequireQualifiedAccess>]
module Foo7797 =
    let foo: Foo7797 = Foo7797.Foo Foo7796.foo

    let tryGetFoo (foo: Foo7797) : Foo7796 option =
        match foo with
        | Foo7797.Foo foo -> Some foo
        | Foo7797.Bar -> None
