namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6302 =
    | Foo of Foo6301
    | Bar

[<RequireQualifiedAccess>]
module Foo6302 =
    let foo: Foo6302 = Foo6302.Foo Foo6301.foo

    let tryGetFoo (foo: Foo6302) : Foo6301 option =
        match foo with
        | Foo6302.Foo foo -> Some foo
        | Foo6302.Bar -> None
