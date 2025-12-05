namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7038 =
    | Foo of Foo7037
    | Bar

[<RequireQualifiedAccess>]
module Foo7038 =
    let foo: Foo7038 = Foo7038.Foo Foo7037.foo

    let tryGetFoo (foo: Foo7038) : Foo7037 option =
        match foo with
        | Foo7038.Foo foo -> Some foo
        | Foo7038.Bar -> None
