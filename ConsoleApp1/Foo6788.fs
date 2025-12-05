namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6788 =
    | Foo of Foo6787
    | Bar

[<RequireQualifiedAccess>]
module Foo6788 =
    let foo: Foo6788 = Foo6788.Foo Foo6787.foo

    let tryGetFoo (foo: Foo6788) : Foo6787 option =
        match foo with
        | Foo6788.Foo foo -> Some foo
        | Foo6788.Bar -> None
