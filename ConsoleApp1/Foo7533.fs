namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7533 =
    | Foo of Foo7532
    | Bar

[<RequireQualifiedAccess>]
module Foo7533 =
    let foo: Foo7533 = Foo7533.Foo Foo7532.foo

    let tryGetFoo (foo: Foo7533) : Foo7532 option =
        match foo with
        | Foo7533.Foo foo -> Some foo
        | Foo7533.Bar -> None
