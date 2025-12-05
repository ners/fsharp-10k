namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6786 =
    | Foo of Foo6785
    | Bar

[<RequireQualifiedAccess>]
module Foo6786 =
    let foo: Foo6786 = Foo6786.Foo Foo6785.foo

    let tryGetFoo (foo: Foo6786) : Foo6785 option =
        match foo with
        | Foo6786.Foo foo -> Some foo
        | Foo6786.Bar -> None
