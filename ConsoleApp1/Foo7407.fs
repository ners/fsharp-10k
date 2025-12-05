namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7407 =
    | Foo of Foo7406
    | Bar

[<RequireQualifiedAccess>]
module Foo7407 =
    let foo: Foo7407 = Foo7407.Foo Foo7406.foo

    let tryGetFoo (foo: Foo7407) : Foo7406 option =
        match foo with
        | Foo7407.Foo foo -> Some foo
        | Foo7407.Bar -> None
