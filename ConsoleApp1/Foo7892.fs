namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7892 =
    | Foo of Foo7891
    | Bar

[<RequireQualifiedAccess>]
module Foo7892 =
    let foo: Foo7892 = Foo7892.Foo Foo7891.foo

    let tryGetFoo (foo: Foo7892) : Foo7891 option =
        match foo with
        | Foo7892.Foo foo -> Some foo
        | Foo7892.Bar -> None
