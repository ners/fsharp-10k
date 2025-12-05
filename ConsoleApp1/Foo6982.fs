namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6982 =
    | Foo of Foo6981
    | Bar

[<RequireQualifiedAccess>]
module Foo6982 =
    let foo: Foo6982 = Foo6982.Foo Foo6981.foo

    let tryGetFoo (foo: Foo6982) : Foo6981 option =
        match foo with
        | Foo6982.Foo foo -> Some foo
        | Foo6982.Bar -> None
