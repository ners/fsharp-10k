namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6838 =
    | Foo of Foo6837
    | Bar

[<RequireQualifiedAccess>]
module Foo6838 =
    let foo: Foo6838 = Foo6838.Foo Foo6837.foo

    let tryGetFoo (foo: Foo6838) : Foo6837 option =
        match foo with
        | Foo6838.Foo foo -> Some foo
        | Foo6838.Bar -> None
