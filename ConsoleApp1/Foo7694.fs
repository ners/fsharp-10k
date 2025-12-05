namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7694 =
    | Foo of Foo7693
    | Bar

[<RequireQualifiedAccess>]
module Foo7694 =
    let foo: Foo7694 = Foo7694.Foo Foo7693.foo

    let tryGetFoo (foo: Foo7694) : Foo7693 option =
        match foo with
        | Foo7694.Foo foo -> Some foo
        | Foo7694.Bar -> None
