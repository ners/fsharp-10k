namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6370 =
    | Foo of Foo6369
    | Bar

[<RequireQualifiedAccess>]
module Foo6370 =
    let foo: Foo6370 = Foo6370.Foo Foo6369.foo

    let tryGetFoo (foo: Foo6370) : Foo6369 option =
        match foo with
        | Foo6370.Foo foo -> Some foo
        | Foo6370.Bar -> None
