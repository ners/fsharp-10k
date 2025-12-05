namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6879 =
    | Foo of Foo6878
    | Bar

[<RequireQualifiedAccess>]
module Foo6879 =
    let foo: Foo6879 = Foo6879.Foo Foo6878.foo

    let tryGetFoo (foo: Foo6879) : Foo6878 option =
        match foo with
        | Foo6879.Foo foo -> Some foo
        | Foo6879.Bar -> None
