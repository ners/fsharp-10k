namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5326 =
    | Foo of Foo5325
    | Bar

[<RequireQualifiedAccess>]
module Foo5326 =
    let foo: Foo5326 = Foo5326.Foo Foo5325.foo

    let tryGetFoo (foo: Foo5326) : Foo5325 option =
        match foo with
        | Foo5326.Foo foo -> Some foo
        | Foo5326.Bar -> None
