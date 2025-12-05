namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7351 =
    | Foo of Foo7350
    | Bar

[<RequireQualifiedAccess>]
module Foo7351 =
    let foo: Foo7351 = Foo7351.Foo Foo7350.foo

    let tryGetFoo (foo: Foo7351) : Foo7350 option =
        match foo with
        | Foo7351.Foo foo -> Some foo
        | Foo7351.Bar -> None
