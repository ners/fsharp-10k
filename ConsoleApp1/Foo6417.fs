namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6417 =
    | Foo of Foo6416
    | Bar

[<RequireQualifiedAccess>]
module Foo6417 =
    let foo: Foo6417 = Foo6417.Foo Foo6416.foo

    let tryGetFoo (foo: Foo6417) : Foo6416 option =
        match foo with
        | Foo6417.Foo foo -> Some foo
        | Foo6417.Bar -> None
