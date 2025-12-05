namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6841 =
    | Foo of Foo6840
    | Bar

[<RequireQualifiedAccess>]
module Foo6841 =
    let foo: Foo6841 = Foo6841.Foo Foo6840.foo

    let tryGetFoo (foo: Foo6841) : Foo6840 option =
        match foo with
        | Foo6841.Foo foo -> Some foo
        | Foo6841.Bar -> None
