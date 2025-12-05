namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4618 =
    | Foo of Foo4617
    | Bar

[<RequireQualifiedAccess>]
module Foo4618 =
    let foo: Foo4618 = Foo4618.Foo Foo4617.foo

    let tryGetFoo (foo: Foo4618) : Foo4617 option =
        match foo with
        | Foo4618.Foo foo -> Some foo
        | Foo4618.Bar -> None
