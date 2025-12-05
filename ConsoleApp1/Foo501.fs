namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo501 =
    | Foo of Foo500
    | Bar

[<RequireQualifiedAccess>]
module Foo501 =
    let foo: Foo501 = Foo501.Foo Foo500.foo

    let tryGetFoo (foo: Foo501) : Foo500 option =
        match foo with
        | Foo501.Foo foo -> Some foo
        | Foo501.Bar -> None
