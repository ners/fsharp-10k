namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8022 =
    | Foo of Foo8021
    | Bar

[<RequireQualifiedAccess>]
module Foo8022 =
    let foo: Foo8022 = Foo8022.Foo Foo8021.foo

    let tryGetFoo (foo: Foo8022) : Foo8021 option =
        match foo with
        | Foo8022.Foo foo -> Some foo
        | Foo8022.Bar -> None
