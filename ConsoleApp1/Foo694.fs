namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo694 =
    | Foo of Foo693
    | Bar

[<RequireQualifiedAccess>]
module Foo694 =
    let foo: Foo694 = Foo694.Foo Foo693.foo

    let tryGetFoo (foo: Foo694) : Foo693 option =
        match foo with
        | Foo694.Foo foo -> Some foo
        | Foo694.Bar -> None
