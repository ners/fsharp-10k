namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7568 =
    | Foo of Foo7567
    | Bar

[<RequireQualifiedAccess>]
module Foo7568 =
    let foo: Foo7568 = Foo7568.Foo Foo7567.foo

    let tryGetFoo (foo: Foo7568) : Foo7567 option =
        match foo with
        | Foo7568.Foo foo -> Some foo
        | Foo7568.Bar -> None
