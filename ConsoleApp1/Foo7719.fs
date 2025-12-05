namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7719 =
    | Foo of Foo7718
    | Bar

[<RequireQualifiedAccess>]
module Foo7719 =
    let foo: Foo7719 = Foo7719.Foo Foo7718.foo

    let tryGetFoo (foo: Foo7719) : Foo7718 option =
        match foo with
        | Foo7719.Foo foo -> Some foo
        | Foo7719.Bar -> None
