namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6537 =
    | Foo of Foo6536
    | Bar

[<RequireQualifiedAccess>]
module Foo6537 =
    let foo: Foo6537 = Foo6537.Foo Foo6536.foo

    let tryGetFoo (foo: Foo6537) : Foo6536 option =
        match foo with
        | Foo6537.Foo foo -> Some foo
        | Foo6537.Bar -> None
