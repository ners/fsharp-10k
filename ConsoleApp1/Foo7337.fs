namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7337 =
    | Foo of Foo7336
    | Bar

[<RequireQualifiedAccess>]
module Foo7337 =
    let foo: Foo7337 = Foo7337.Foo Foo7336.foo

    let tryGetFoo (foo: Foo7337) : Foo7336 option =
        match foo with
        | Foo7337.Foo foo -> Some foo
        | Foo7337.Bar -> None
