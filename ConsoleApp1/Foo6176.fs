namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6176 =
    | Foo of Foo6175
    | Bar

[<RequireQualifiedAccess>]
module Foo6176 =
    let foo: Foo6176 = Foo6176.Foo Foo6175.foo

    let tryGetFoo (foo: Foo6176) : Foo6175 option =
        match foo with
        | Foo6176.Foo foo -> Some foo
        | Foo6176.Bar -> None
