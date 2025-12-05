namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7804 =
    | Foo of Foo7803
    | Bar

[<RequireQualifiedAccess>]
module Foo7804 =
    let foo: Foo7804 = Foo7804.Foo Foo7803.foo

    let tryGetFoo (foo: Foo7804) : Foo7803 option =
        match foo with
        | Foo7804.Foo foo -> Some foo
        | Foo7804.Bar -> None
