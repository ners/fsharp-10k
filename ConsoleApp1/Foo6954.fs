namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6954 =
    | Foo of Foo6953
    | Bar

[<RequireQualifiedAccess>]
module Foo6954 =
    let foo: Foo6954 = Foo6954.Foo Foo6953.foo

    let tryGetFoo (foo: Foo6954) : Foo6953 option =
        match foo with
        | Foo6954.Foo foo -> Some foo
        | Foo6954.Bar -> None
