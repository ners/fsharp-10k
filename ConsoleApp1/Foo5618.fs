namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5618 =
    | Foo of Foo5617
    | Bar

[<RequireQualifiedAccess>]
module Foo5618 =
    let foo: Foo5618 = Foo5618.Foo Foo5617.foo

    let tryGetFoo (foo: Foo5618) : Foo5617 option =
        match foo with
        | Foo5618.Foo foo -> Some foo
        | Foo5618.Bar -> None
