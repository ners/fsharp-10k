namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5721 =
    | Foo of Foo5720
    | Bar

[<RequireQualifiedAccess>]
module Foo5721 =
    let foo: Foo5721 = Foo5721.Foo Foo5720.foo

    let tryGetFoo (foo: Foo5721) : Foo5720 option =
        match foo with
        | Foo5721.Foo foo -> Some foo
        | Foo5721.Bar -> None
