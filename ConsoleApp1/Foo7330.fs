namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7330 =
    | Foo of Foo7329
    | Bar

[<RequireQualifiedAccess>]
module Foo7330 =
    let foo: Foo7330 = Foo7330.Foo Foo7329.foo

    let tryGetFoo (foo: Foo7330) : Foo7329 option =
        match foo with
        | Foo7330.Foo foo -> Some foo
        | Foo7330.Bar -> None
