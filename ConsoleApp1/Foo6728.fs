namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6728 =
    | Foo of Foo6727
    | Bar

[<RequireQualifiedAccess>]
module Foo6728 =
    let foo: Foo6728 = Foo6728.Foo Foo6727.foo

    let tryGetFoo (foo: Foo6728) : Foo6727 option =
        match foo with
        | Foo6728.Foo foo -> Some foo
        | Foo6728.Bar -> None
