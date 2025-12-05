namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo837 =
    | Foo of Foo836
    | Bar

[<RequireQualifiedAccess>]
module Foo837 =
    let foo: Foo837 = Foo837.Foo Foo836.foo

    let tryGetFoo (foo: Foo837) : Foo836 option =
        match foo with
        | Foo837.Foo foo -> Some foo
        | Foo837.Bar -> None
