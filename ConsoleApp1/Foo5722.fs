namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5722 =
    | Foo of Foo5721
    | Bar

[<RequireQualifiedAccess>]
module Foo5722 =
    let foo: Foo5722 = Foo5722.Foo Foo5721.foo

    let tryGetFoo (foo: Foo5722) : Foo5721 option =
        match foo with
        | Foo5722.Foo foo -> Some foo
        | Foo5722.Bar -> None
