namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6924 =
    | Foo of Foo6923
    | Bar

[<RequireQualifiedAccess>]
module Foo6924 =
    let foo: Foo6924 = Foo6924.Foo Foo6923.foo

    let tryGetFoo (foo: Foo6924) : Foo6923 option =
        match foo with
        | Foo6924.Foo foo -> Some foo
        | Foo6924.Bar -> None
