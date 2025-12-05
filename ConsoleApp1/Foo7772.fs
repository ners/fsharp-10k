namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7772 =
    | Foo of Foo7771
    | Bar

[<RequireQualifiedAccess>]
module Foo7772 =
    let foo: Foo7772 = Foo7772.Foo Foo7771.foo

    let tryGetFoo (foo: Foo7772) : Foo7771 option =
        match foo with
        | Foo7772.Foo foo -> Some foo
        | Foo7772.Bar -> None
