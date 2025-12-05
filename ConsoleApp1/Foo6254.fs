namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6254 =
    | Foo of Foo6253
    | Bar

[<RequireQualifiedAccess>]
module Foo6254 =
    let foo: Foo6254 = Foo6254.Foo Foo6253.foo

    let tryGetFoo (foo: Foo6254) : Foo6253 option =
        match foo with
        | Foo6254.Foo foo -> Some foo
        | Foo6254.Bar -> None
