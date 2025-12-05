namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7177 =
    | Foo of Foo7176
    | Bar

[<RequireQualifiedAccess>]
module Foo7177 =
    let foo: Foo7177 = Foo7177.Foo Foo7176.foo

    let tryGetFoo (foo: Foo7177) : Foo7176 option =
        match foo with
        | Foo7177.Foo foo -> Some foo
        | Foo7177.Bar -> None
