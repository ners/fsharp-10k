namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6321 =
    | Foo of Foo6320
    | Bar

[<RequireQualifiedAccess>]
module Foo6321 =
    let foo: Foo6321 = Foo6321.Foo Foo6320.foo

    let tryGetFoo (foo: Foo6321) : Foo6320 option =
        match foo with
        | Foo6321.Foo foo -> Some foo
        | Foo6321.Bar -> None
