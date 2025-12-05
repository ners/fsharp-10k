namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7129 =
    | Foo of Foo7128
    | Bar

[<RequireQualifiedAccess>]
module Foo7129 =
    let foo: Foo7129 = Foo7129.Foo Foo7128.foo

    let tryGetFoo (foo: Foo7129) : Foo7128 option =
        match foo with
        | Foo7129.Foo foo -> Some foo
        | Foo7129.Bar -> None
