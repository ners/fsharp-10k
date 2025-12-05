namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7859 =
    | Foo of Foo7858
    | Bar

[<RequireQualifiedAccess>]
module Foo7859 =
    let foo: Foo7859 = Foo7859.Foo Foo7858.foo

    let tryGetFoo (foo: Foo7859) : Foo7858 option =
        match foo with
        | Foo7859.Foo foo -> Some foo
        | Foo7859.Bar -> None
