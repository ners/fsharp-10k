namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5334 =
    | Foo of Foo5333
    | Bar

[<RequireQualifiedAccess>]
module Foo5334 =
    let foo: Foo5334 = Foo5334.Foo Foo5333.foo

    let tryGetFoo (foo: Foo5334) : Foo5333 option =
        match foo with
        | Foo5334.Foo foo -> Some foo
        | Foo5334.Bar -> None
