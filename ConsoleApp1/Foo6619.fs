namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6619 =
    | Foo of Foo6618
    | Bar

[<RequireQualifiedAccess>]
module Foo6619 =
    let foo: Foo6619 = Foo6619.Foo Foo6618.foo

    let tryGetFoo (foo: Foo6619) : Foo6618 option =
        match foo with
        | Foo6619.Foo foo -> Some foo
        | Foo6619.Bar -> None
