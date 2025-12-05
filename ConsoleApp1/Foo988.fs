namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo988 =
    | Foo of Foo987
    | Bar

[<RequireQualifiedAccess>]
module Foo988 =
    let foo: Foo988 = Foo988.Foo Foo987.foo

    let tryGetFoo (foo: Foo988) : Foo987 option =
        match foo with
        | Foo988.Foo foo -> Some foo
        | Foo988.Bar -> None
