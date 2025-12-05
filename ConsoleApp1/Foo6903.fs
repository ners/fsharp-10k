namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6903 =
    | Foo of Foo6902
    | Bar

[<RequireQualifiedAccess>]
module Foo6903 =
    let foo: Foo6903 = Foo6903.Foo Foo6902.foo

    let tryGetFoo (foo: Foo6903) : Foo6902 option =
        match foo with
        | Foo6903.Foo foo -> Some foo
        | Foo6903.Bar -> None
