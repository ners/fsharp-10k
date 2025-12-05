namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6285 =
    | Foo of Foo6284
    | Bar

[<RequireQualifiedAccess>]
module Foo6285 =
    let foo: Foo6285 = Foo6285.Foo Foo6284.foo

    let tryGetFoo (foo: Foo6285) : Foo6284 option =
        match foo with
        | Foo6285.Foo foo -> Some foo
        | Foo6285.Bar -> None
