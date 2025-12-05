namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6908 =
    | Foo of Foo6907
    | Bar

[<RequireQualifiedAccess>]
module Foo6908 =
    let foo: Foo6908 = Foo6908.Foo Foo6907.foo

    let tryGetFoo (foo: Foo6908) : Foo6907 option =
        match foo with
        | Foo6908.Foo foo -> Some foo
        | Foo6908.Bar -> None
