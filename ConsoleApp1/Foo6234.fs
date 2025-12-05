namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6234 =
    | Foo of Foo6233
    | Bar

[<RequireQualifiedAccess>]
module Foo6234 =
    let foo: Foo6234 = Foo6234.Foo Foo6233.foo

    let tryGetFoo (foo: Foo6234) : Foo6233 option =
        match foo with
        | Foo6234.Foo foo -> Some foo
        | Foo6234.Bar -> None
