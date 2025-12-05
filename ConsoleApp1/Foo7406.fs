namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7406 =
    | Foo of Foo7405
    | Bar

[<RequireQualifiedAccess>]
module Foo7406 =
    let foo: Foo7406 = Foo7406.Foo Foo7405.foo

    let tryGetFoo (foo: Foo7406) : Foo7405 option =
        match foo with
        | Foo7406.Foo foo -> Some foo
        | Foo7406.Bar -> None
