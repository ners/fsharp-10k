namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7773 =
    | Foo of Foo7772
    | Bar

[<RequireQualifiedAccess>]
module Foo7773 =
    let foo: Foo7773 = Foo7773.Foo Foo7772.foo

    let tryGetFoo (foo: Foo7773) : Foo7772 option =
        match foo with
        | Foo7773.Foo foo -> Some foo
        | Foo7773.Bar -> None
