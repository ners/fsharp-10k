namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7469 =
    | Foo of Foo7468
    | Bar

[<RequireQualifiedAccess>]
module Foo7469 =
    let foo: Foo7469 = Foo7469.Foo Foo7468.foo

    let tryGetFoo (foo: Foo7469) : Foo7468 option =
        match foo with
        | Foo7469.Foo foo -> Some foo
        | Foo7469.Bar -> None
