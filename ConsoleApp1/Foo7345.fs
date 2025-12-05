namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7345 =
    | Foo of Foo7344
    | Bar

[<RequireQualifiedAccess>]
module Foo7345 =
    let foo: Foo7345 = Foo7345.Foo Foo7344.foo

    let tryGetFoo (foo: Foo7345) : Foo7344 option =
        match foo with
        | Foo7345.Foo foo -> Some foo
        | Foo7345.Bar -> None
