namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2618 =
    | Foo of Foo2617
    | Bar

[<RequireQualifiedAccess>]
module Foo2618 =
    let foo: Foo2618 = Foo2618.Foo Foo2617.foo

    let tryGetFoo (foo: Foo2618) : Foo2617 option =
        match foo with
        | Foo2618.Foo foo -> Some foo
        | Foo2618.Bar -> None
