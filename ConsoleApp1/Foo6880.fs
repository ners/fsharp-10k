namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6880 =
    | Foo of Foo6879
    | Bar

[<RequireQualifiedAccess>]
module Foo6880 =
    let foo: Foo6880 = Foo6880.Foo Foo6879.foo

    let tryGetFoo (foo: Foo6880) : Foo6879 option =
        match foo with
        | Foo6880.Foo foo -> Some foo
        | Foo6880.Bar -> None
