namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5345 =
    | Foo of Foo5344
    | Bar

[<RequireQualifiedAccess>]
module Foo5345 =
    let foo: Foo5345 = Foo5345.Foo Foo5344.foo

    let tryGetFoo (foo: Foo5345) : Foo5344 option =
        match foo with
        | Foo5345.Foo foo -> Some foo
        | Foo5345.Bar -> None
