namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7056 =
    | Foo of Foo7055
    | Bar

[<RequireQualifiedAccess>]
module Foo7056 =
    let foo: Foo7056 = Foo7056.Foo Foo7055.foo

    let tryGetFoo (foo: Foo7056) : Foo7055 option =
        match foo with
        | Foo7056.Foo foo -> Some foo
        | Foo7056.Bar -> None
