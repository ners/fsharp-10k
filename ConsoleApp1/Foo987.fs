namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo987 =
    | Foo of Foo986
    | Bar

[<RequireQualifiedAccess>]
module Foo987 =
    let foo: Foo987 = Foo987.Foo Foo986.foo

    let tryGetFoo (foo: Foo987) : Foo986 option =
        match foo with
        | Foo987.Foo foo -> Some foo
        | Foo987.Bar -> None
