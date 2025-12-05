namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6318 =
    | Foo of Foo6317
    | Bar

[<RequireQualifiedAccess>]
module Foo6318 =
    let foo: Foo6318 = Foo6318.Foo Foo6317.foo

    let tryGetFoo (foo: Foo6318) : Foo6317 option =
        match foo with
        | Foo6318.Foo foo -> Some foo
        | Foo6318.Bar -> None
