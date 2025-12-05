namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5873 =
    | Foo of Foo5872
    | Bar

[<RequireQualifiedAccess>]
module Foo5873 =
    let foo: Foo5873 = Foo5873.Foo Foo5872.foo

    let tryGetFoo (foo: Foo5873) : Foo5872 option =
        match foo with
        | Foo5873.Foo foo -> Some foo
        | Foo5873.Bar -> None
