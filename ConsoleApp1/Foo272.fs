namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo272 =
    | Foo of Foo271
    | Bar

[<RequireQualifiedAccess>]
module Foo272 =
    let foo: Foo272 = Foo272.Foo Foo271.foo

    let tryGetFoo (foo: Foo272) : Foo271 option =
        match foo with
        | Foo272.Foo foo -> Some foo
        | Foo272.Bar -> None
