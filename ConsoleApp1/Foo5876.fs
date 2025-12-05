namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5876 =
    | Foo of Foo5875
    | Bar

[<RequireQualifiedAccess>]
module Foo5876 =
    let foo: Foo5876 = Foo5876.Foo Foo5875.foo

    let tryGetFoo (foo: Foo5876) : Foo5875 option =
        match foo with
        | Foo5876.Foo foo -> Some foo
        | Foo5876.Bar -> None
