namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6806 =
    | Foo of Foo6805
    | Bar

[<RequireQualifiedAccess>]
module Foo6806 =
    let foo: Foo6806 = Foo6806.Foo Foo6805.foo

    let tryGetFoo (foo: Foo6806) : Foo6805 option =
        match foo with
        | Foo6806.Foo foo -> Some foo
        | Foo6806.Bar -> None
