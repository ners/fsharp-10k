namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7808 =
    | Foo of Foo7807
    | Bar

[<RequireQualifiedAccess>]
module Foo7808 =
    let foo: Foo7808 = Foo7808.Foo Foo7807.foo

    let tryGetFoo (foo: Foo7808) : Foo7807 option =
        match foo with
        | Foo7808.Foo foo -> Some foo
        | Foo7808.Bar -> None
