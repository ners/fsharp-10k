namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6274 =
    | Foo of Foo6273
    | Bar

[<RequireQualifiedAccess>]
module Foo6274 =
    let foo: Foo6274 = Foo6274.Foo Foo6273.foo

    let tryGetFoo (foo: Foo6274) : Foo6273 option =
        match foo with
        | Foo6274.Foo foo -> Some foo
        | Foo6274.Bar -> None
