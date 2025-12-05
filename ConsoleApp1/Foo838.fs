namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo838 =
    | Foo of Foo837
    | Bar

[<RequireQualifiedAccess>]
module Foo838 =
    let foo: Foo838 = Foo838.Foo Foo837.foo

    let tryGetFoo (foo: Foo838) : Foo837 option =
        match foo with
        | Foo838.Foo foo -> Some foo
        | Foo838.Bar -> None
