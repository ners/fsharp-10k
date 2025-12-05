namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo631 =
    | Foo of Foo630
    | Bar

[<RequireQualifiedAccess>]
module Foo631 =
    let foo: Foo631 = Foo631.Foo Foo630.foo

    let tryGetFoo (foo: Foo631) : Foo630 option =
        match foo with
        | Foo631.Foo foo -> Some foo
        | Foo631.Bar -> None
