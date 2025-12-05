namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6579 =
    | Foo of Foo6578
    | Bar

[<RequireQualifiedAccess>]
module Foo6579 =
    let foo: Foo6579 = Foo6579.Foo Foo6578.foo

    let tryGetFoo (foo: Foo6579) : Foo6578 option =
        match foo with
        | Foo6579.Foo foo -> Some foo
        | Foo6579.Bar -> None
