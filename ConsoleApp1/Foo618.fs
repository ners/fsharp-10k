namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo618 =
    | Foo of Foo617
    | Bar

[<RequireQualifiedAccess>]
module Foo618 =
    let foo: Foo618 = Foo618.Foo Foo617.foo

    let tryGetFoo (foo: Foo618) : Foo617 option =
        match foo with
        | Foo618.Foo foo -> Some foo
        | Foo618.Bar -> None
