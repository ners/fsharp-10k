namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6823 =
    | Foo of Foo6822
    | Bar

[<RequireQualifiedAccess>]
module Foo6823 =
    let foo: Foo6823 = Foo6823.Foo Foo6822.foo

    let tryGetFoo (foo: Foo6823) : Foo6822 option =
        match foo with
        | Foo6823.Foo foo -> Some foo
        | Foo6823.Bar -> None
