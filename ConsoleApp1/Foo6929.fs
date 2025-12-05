namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6929 =
    | Foo of Foo6928
    | Bar

[<RequireQualifiedAccess>]
module Foo6929 =
    let foo: Foo6929 = Foo6929.Foo Foo6928.foo

    let tryGetFoo (foo: Foo6929) : Foo6928 option =
        match foo with
        | Foo6929.Foo foo -> Some foo
        | Foo6929.Bar -> None
