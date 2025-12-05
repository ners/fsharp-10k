namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7723 =
    | Foo of Foo7722
    | Bar

[<RequireQualifiedAccess>]
module Foo7723 =
    let foo: Foo7723 = Foo7723.Foo Foo7722.foo

    let tryGetFoo (foo: Foo7723) : Foo7722 option =
        match foo with
        | Foo7723.Foo foo -> Some foo
        | Foo7723.Bar -> None
