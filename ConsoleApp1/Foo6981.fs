namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6981 =
    | Foo of Foo6980
    | Bar

[<RequireQualifiedAccess>]
module Foo6981 =
    let foo: Foo6981 = Foo6981.Foo Foo6980.foo

    let tryGetFoo (foo: Foo6981) : Foo6980 option =
        match foo with
        | Foo6981.Foo foo -> Some foo
        | Foo6981.Bar -> None
