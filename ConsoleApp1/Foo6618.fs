namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6618 =
    | Foo of Foo6617
    | Bar

[<RequireQualifiedAccess>]
module Foo6618 =
    let foo: Foo6618 = Foo6618.Foo Foo6617.foo

    let tryGetFoo (foo: Foo6618) : Foo6617 option =
        match foo with
        | Foo6618.Foo foo -> Some foo
        | Foo6618.Bar -> None
