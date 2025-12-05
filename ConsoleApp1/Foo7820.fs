namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7820 =
    | Foo of Foo7819
    | Bar

[<RequireQualifiedAccess>]
module Foo7820 =
    let foo: Foo7820 = Foo7820.Foo Foo7819.foo

    let tryGetFoo (foo: Foo7820) : Foo7819 option =
        match foo with
        | Foo7820.Foo foo -> Some foo
        | Foo7820.Bar -> None
