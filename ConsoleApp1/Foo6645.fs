namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6645 =
    | Foo of Foo6644
    | Bar

[<RequireQualifiedAccess>]
module Foo6645 =
    let foo: Foo6645 = Foo6645.Foo Foo6644.foo

    let tryGetFoo (foo: Foo6645) : Foo6644 option =
        match foo with
        | Foo6645.Foo foo -> Some foo
        | Foo6645.Bar -> None
