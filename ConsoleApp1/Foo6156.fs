namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6156 =
    | Foo of Foo6155
    | Bar

[<RequireQualifiedAccess>]
module Foo6156 =
    let foo: Foo6156 = Foo6156.Foo Foo6155.foo

    let tryGetFoo (foo: Foo6156) : Foo6155 option =
        match foo with
        | Foo6156.Foo foo -> Some foo
        | Foo6156.Bar -> None
