namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7524 =
    | Foo of Foo7523
    | Bar

[<RequireQualifiedAccess>]
module Foo7524 =
    let foo: Foo7524 = Foo7524.Foo Foo7523.foo

    let tryGetFoo (foo: Foo7524) : Foo7523 option =
        match foo with
        | Foo7524.Foo foo -> Some foo
        | Foo7524.Bar -> None
