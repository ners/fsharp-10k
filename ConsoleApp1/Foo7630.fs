namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7630 =
    | Foo of Foo7629
    | Bar

[<RequireQualifiedAccess>]
module Foo7630 =
    let foo: Foo7630 = Foo7630.Foo Foo7629.foo

    let tryGetFoo (foo: Foo7630) : Foo7629 option =
        match foo with
        | Foo7630.Foo foo -> Some foo
        | Foo7630.Bar -> None
