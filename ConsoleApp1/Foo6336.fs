namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6336 =
    | Foo of Foo6335
    | Bar

[<RequireQualifiedAccess>]
module Foo6336 =
    let foo: Foo6336 = Foo6336.Foo Foo6335.foo

    let tryGetFoo (foo: Foo6336) : Foo6335 option =
        match foo with
        | Foo6336.Foo foo -> Some foo
        | Foo6336.Bar -> None
