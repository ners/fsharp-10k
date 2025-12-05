namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7793 =
    | Foo of Foo7792
    | Bar

[<RequireQualifiedAccess>]
module Foo7793 =
    let foo: Foo7793 = Foo7793.Foo Foo7792.foo

    let tryGetFoo (foo: Foo7793) : Foo7792 option =
        match foo with
        | Foo7793.Foo foo -> Some foo
        | Foo7793.Bar -> None
