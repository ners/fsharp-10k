namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8 =
    | Foo of Foo7
    | Bar

[<RequireQualifiedAccess>]
module Foo8 =
    let foo: Foo8 = Foo8.Foo Foo7.foo

    let tryGetFoo (foo: Foo8) : Foo7 option =
        match foo with
        | Foo8.Foo foo -> Some foo
        | Foo8.Bar -> None
