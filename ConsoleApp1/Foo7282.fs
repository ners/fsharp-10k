namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7282 =
    | Foo of Foo7281
    | Bar

[<RequireQualifiedAccess>]
module Foo7282 =
    let foo: Foo7282 = Foo7282.Foo Foo7281.foo

    let tryGetFoo (foo: Foo7282) : Foo7281 option =
        match foo with
        | Foo7282.Foo foo -> Some foo
        | Foo7282.Bar -> None
