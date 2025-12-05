namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6303 =
    | Foo of Foo6302
    | Bar

[<RequireQualifiedAccess>]
module Foo6303 =
    let foo: Foo6303 = Foo6303.Foo Foo6302.foo

    let tryGetFoo (foo: Foo6303) : Foo6302 option =
        match foo with
        | Foo6303.Foo foo -> Some foo
        | Foo6303.Bar -> None
