namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6953 =
    | Foo of Foo6952
    | Bar

[<RequireQualifiedAccess>]
module Foo6953 =
    let foo: Foo6953 = Foo6953.Foo Foo6952.foo

    let tryGetFoo (foo: Foo6953) : Foo6952 option =
        match foo with
        | Foo6953.Foo foo -> Some foo
        | Foo6953.Bar -> None
