namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6273 =
    | Foo of Foo6272
    | Bar

[<RequireQualifiedAccess>]
module Foo6273 =
    let foo: Foo6273 = Foo6273.Foo Foo6272.foo

    let tryGetFoo (foo: Foo6273) : Foo6272 option =
        match foo with
        | Foo6273.Foo foo -> Some foo
        | Foo6273.Bar -> None
