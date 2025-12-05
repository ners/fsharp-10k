namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7835 =
    | Foo of Foo7834
    | Bar

[<RequireQualifiedAccess>]
module Foo7835 =
    let foo: Foo7835 = Foo7835.Foo Foo7834.foo

    let tryGetFoo (foo: Foo7835) : Foo7834 option =
        match foo with
        | Foo7835.Foo foo -> Some foo
        | Foo7835.Bar -> None
