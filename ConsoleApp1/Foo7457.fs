namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7457 =
    | Foo of Foo7456
    | Bar

[<RequireQualifiedAccess>]
module Foo7457 =
    let foo: Foo7457 = Foo7457.Foo Foo7456.foo

    let tryGetFoo (foo: Foo7457) : Foo7456 option =
        match foo with
        | Foo7457.Foo foo -> Some foo
        | Foo7457.Bar -> None
