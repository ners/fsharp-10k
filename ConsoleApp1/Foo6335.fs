namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6335 =
    | Foo of Foo6334
    | Bar

[<RequireQualifiedAccess>]
module Foo6335 =
    let foo: Foo6335 = Foo6335.Foo Foo6334.foo

    let tryGetFoo (foo: Foo6335) : Foo6334 option =
        match foo with
        | Foo6335.Foo foo -> Some foo
        | Foo6335.Bar -> None
