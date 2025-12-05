namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7809 =
    | Foo of Foo7808
    | Bar

[<RequireQualifiedAccess>]
module Foo7809 =
    let foo: Foo7809 = Foo7809.Foo Foo7808.foo

    let tryGetFoo (foo: Foo7809) : Foo7808 option =
        match foo with
        | Foo7809.Foo foo -> Some foo
        | Foo7809.Bar -> None
