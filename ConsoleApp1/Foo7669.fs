namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7669 =
    | Foo of Foo7668
    | Bar

[<RequireQualifiedAccess>]
module Foo7669 =
    let foo: Foo7669 = Foo7669.Foo Foo7668.foo

    let tryGetFoo (foo: Foo7669) : Foo7668 option =
        match foo with
        | Foo7669.Foo foo -> Some foo
        | Foo7669.Bar -> None
