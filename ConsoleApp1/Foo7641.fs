namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7641 =
    | Foo of Foo7640
    | Bar

[<RequireQualifiedAccess>]
module Foo7641 =
    let foo: Foo7641 = Foo7641.Foo Foo7640.foo

    let tryGetFoo (foo: Foo7641) : Foo7640 option =
        match foo with
        | Foo7641.Foo foo -> Some foo
        | Foo7641.Bar -> None
