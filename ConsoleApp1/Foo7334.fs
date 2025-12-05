namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7334 =
    | Foo of Foo7333
    | Bar

[<RequireQualifiedAccess>]
module Foo7334 =
    let foo: Foo7334 = Foo7334.Foo Foo7333.foo

    let tryGetFoo (foo: Foo7334) : Foo7333 option =
        match foo with
        | Foo7334.Foo foo -> Some foo
        | Foo7334.Bar -> None
