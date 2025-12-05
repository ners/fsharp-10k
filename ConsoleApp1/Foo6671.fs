namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6671 =
    | Foo of Foo6670
    | Bar

[<RequireQualifiedAccess>]
module Foo6671 =
    let foo: Foo6671 = Foo6671.Foo Foo6670.foo

    let tryGetFoo (foo: Foo6671) : Foo6670 option =
        match foo with
        | Foo6671.Foo foo -> Some foo
        | Foo6671.Bar -> None
