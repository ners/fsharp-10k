namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7945 =
    | Foo of Foo7944
    | Bar

[<RequireQualifiedAccess>]
module Foo7945 =
    let foo: Foo7945 = Foo7945.Foo Foo7944.foo

    let tryGetFoo (foo: Foo7945) : Foo7944 option =
        match foo with
        | Foo7945.Foo foo -> Some foo
        | Foo7945.Bar -> None
