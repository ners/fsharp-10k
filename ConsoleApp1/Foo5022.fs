namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5022 =
    | Foo of Foo5021
    | Bar

[<RequireQualifiedAccess>]
module Foo5022 =
    let foo: Foo5022 = Foo5022.Foo Foo5021.foo

    let tryGetFoo (foo: Foo5022) : Foo5021 option =
        match foo with
        | Foo5022.Foo foo -> Some foo
        | Foo5022.Bar -> None
