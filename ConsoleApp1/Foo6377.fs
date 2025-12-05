namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6377 =
    | Foo of Foo6376
    | Bar

[<RequireQualifiedAccess>]
module Foo6377 =
    let foo: Foo6377 = Foo6377.Foo Foo6376.foo

    let tryGetFoo (foo: Foo6377) : Foo6376 option =
        match foo with
        | Foo6377.Foo foo -> Some foo
        | Foo6377.Bar -> None
