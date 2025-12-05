namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6040 =
    | Foo of Foo6039
    | Bar

[<RequireQualifiedAccess>]
module Foo6040 =
    let foo: Foo6040 = Foo6040.Foo Foo6039.foo

    let tryGetFoo (foo: Foo6040) : Foo6039 option =
        match foo with
        | Foo6040.Foo foo -> Some foo
        | Foo6040.Bar -> None
