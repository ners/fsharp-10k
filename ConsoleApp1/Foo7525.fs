namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7525 =
    | Foo of Foo7524
    | Bar

[<RequireQualifiedAccess>]
module Foo7525 =
    let foo: Foo7525 = Foo7525.Foo Foo7524.foo

    let tryGetFoo (foo: Foo7525) : Foo7524 option =
        match foo with
        | Foo7525.Foo foo -> Some foo
        | Foo7525.Bar -> None
