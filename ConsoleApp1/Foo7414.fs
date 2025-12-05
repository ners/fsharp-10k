namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7414 =
    | Foo of Foo7413
    | Bar

[<RequireQualifiedAccess>]
module Foo7414 =
    let foo: Foo7414 = Foo7414.Foo Foo7413.foo

    let tryGetFoo (foo: Foo7414) : Foo7413 option =
        match foo with
        | Foo7414.Foo foo -> Some foo
        | Foo7414.Bar -> None
