namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6392 =
    | Foo of Foo6391
    | Bar

[<RequireQualifiedAccess>]
module Foo6392 =
    let foo: Foo6392 = Foo6392.Foo Foo6391.foo

    let tryGetFoo (foo: Foo6392) : Foo6391 option =
        match foo with
        | Foo6392.Foo foo -> Some foo
        | Foo6392.Bar -> None
