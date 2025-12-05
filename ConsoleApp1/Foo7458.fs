namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7458 =
    | Foo of Foo7457
    | Bar

[<RequireQualifiedAccess>]
module Foo7458 =
    let foo: Foo7458 = Foo7458.Foo Foo7457.foo

    let tryGetFoo (foo: Foo7458) : Foo7457 option =
        match foo with
        | Foo7458.Foo foo -> Some foo
        | Foo7458.Bar -> None
