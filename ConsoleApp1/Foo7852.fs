namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7852 =
    | Foo of Foo7851
    | Bar

[<RequireQualifiedAccess>]
module Foo7852 =
    let foo: Foo7852 = Foo7852.Foo Foo7851.foo

    let tryGetFoo (foo: Foo7852) : Foo7851 option =
        match foo with
        | Foo7852.Foo foo -> Some foo
        | Foo7852.Bar -> None
