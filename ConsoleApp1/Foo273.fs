namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo273 =
    | Foo of Foo272
    | Bar

[<RequireQualifiedAccess>]
module Foo273 =
    let foo: Foo273 = Foo273.Foo Foo272.foo

    let tryGetFoo (foo: Foo273) : Foo272 option =
        match foo with
        | Foo273.Foo foo -> Some foo
        | Foo273.Bar -> None
