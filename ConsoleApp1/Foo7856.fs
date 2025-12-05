namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7856 =
    | Foo of Foo7855
    | Bar

[<RequireQualifiedAccess>]
module Foo7856 =
    let foo: Foo7856 = Foo7856.Foo Foo7855.foo

    let tryGetFoo (foo: Foo7856) : Foo7855 option =
        match foo with
        | Foo7856.Foo foo -> Some foo
        | Foo7856.Bar -> None
