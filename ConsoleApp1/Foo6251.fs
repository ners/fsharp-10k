namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6251 =
    | Foo of Foo6250
    | Bar

[<RequireQualifiedAccess>]
module Foo6251 =
    let foo: Foo6251 = Foo6251.Foo Foo6250.foo

    let tryGetFoo (foo: Foo6251) : Foo6250 option =
        match foo with
        | Foo6251.Foo foo -> Some foo
        | Foo6251.Bar -> None
