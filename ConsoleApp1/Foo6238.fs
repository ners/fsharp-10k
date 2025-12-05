namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6238 =
    | Foo of Foo6237
    | Bar

[<RequireQualifiedAccess>]
module Foo6238 =
    let foo: Foo6238 = Foo6238.Foo Foo6237.foo

    let tryGetFoo (foo: Foo6238) : Foo6237 option =
        match foo with
        | Foo6238.Foo foo -> Some foo
        | Foo6238.Bar -> None
