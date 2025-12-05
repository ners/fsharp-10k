namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7665 =
    | Foo of Foo7664
    | Bar

[<RequireQualifiedAccess>]
module Foo7665 =
    let foo: Foo7665 = Foo7665.Foo Foo7664.foo

    let tryGetFoo (foo: Foo7665) : Foo7664 option =
        match foo with
        | Foo7665.Foo foo -> Some foo
        | Foo7665.Bar -> None
