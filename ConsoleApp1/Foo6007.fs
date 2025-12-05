namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6007 =
    | Foo of Foo6006
    | Bar

[<RequireQualifiedAccess>]
module Foo6007 =
    let foo: Foo6007 = Foo6007.Foo Foo6006.foo

    let tryGetFoo (foo: Foo6007) : Foo6006 option =
        match foo with
        | Foo6007.Foo foo -> Some foo
        | Foo6007.Bar -> None
