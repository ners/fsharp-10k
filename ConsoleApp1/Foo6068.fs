namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6068 =
    | Foo of Foo6067
    | Bar

[<RequireQualifiedAccess>]
module Foo6068 =
    let foo: Foo6068 = Foo6068.Foo Foo6067.foo

    let tryGetFoo (foo: Foo6068) : Foo6067 option =
        match foo with
        | Foo6068.Foo foo -> Some foo
        | Foo6068.Bar -> None
