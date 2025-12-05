namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7629 =
    | Foo of Foo7628
    | Bar

[<RequireQualifiedAccess>]
module Foo7629 =
    let foo: Foo7629 = Foo7629.Foo Foo7628.foo

    let tryGetFoo (foo: Foo7629) : Foo7628 option =
        match foo with
        | Foo7629.Foo foo -> Some foo
        | Foo7629.Bar -> None
