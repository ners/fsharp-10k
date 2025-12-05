namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7836 =
    | Foo of Foo7835
    | Bar

[<RequireQualifiedAccess>]
module Foo7836 =
    let foo: Foo7836 = Foo7836.Foo Foo7835.foo

    let tryGetFoo (foo: Foo7836) : Foo7835 option =
        match foo with
        | Foo7836.Foo foo -> Some foo
        | Foo7836.Bar -> None
