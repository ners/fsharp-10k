namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6150 =
    | Foo of Foo6149
    | Bar

[<RequireQualifiedAccess>]
module Foo6150 =
    let foo: Foo6150 = Foo6150.Foo Foo6149.foo

    let tryGetFoo (foo: Foo6150) : Foo6149 option =
        match foo with
        | Foo6150.Foo foo -> Some foo
        | Foo6150.Bar -> None
