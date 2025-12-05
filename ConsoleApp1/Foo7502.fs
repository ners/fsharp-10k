namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7502 =
    | Foo of Foo7501
    | Bar

[<RequireQualifiedAccess>]
module Foo7502 =
    let foo: Foo7502 = Foo7502.Foo Foo7501.foo

    let tryGetFoo (foo: Foo7502) : Foo7501 option =
        match foo with
        | Foo7502.Foo foo -> Some foo
        | Foo7502.Bar -> None
