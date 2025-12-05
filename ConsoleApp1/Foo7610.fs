namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7610 =
    | Foo of Foo7609
    | Bar

[<RequireQualifiedAccess>]
module Foo7610 =
    let foo: Foo7610 = Foo7610.Foo Foo7609.foo

    let tryGetFoo (foo: Foo7610) : Foo7609 option =
        match foo with
        | Foo7610.Foo foo -> Some foo
        | Foo7610.Bar -> None
