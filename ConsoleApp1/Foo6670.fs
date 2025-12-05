namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6670 =
    | Foo of Foo6669
    | Bar

[<RequireQualifiedAccess>]
module Foo6670 =
    let foo: Foo6670 = Foo6670.Foo Foo6669.foo

    let tryGetFoo (foo: Foo6670) : Foo6669 option =
        match foo with
        | Foo6670.Foo foo -> Some foo
        | Foo6670.Bar -> None
