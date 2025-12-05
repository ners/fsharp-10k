namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5335 =
    | Foo of Foo5334
    | Bar

[<RequireQualifiedAccess>]
module Foo5335 =
    let foo: Foo5335 = Foo5335.Foo Foo5334.foo

    let tryGetFoo (foo: Foo5335) : Foo5334 option =
        match foo with
        | Foo5335.Foo foo -> Some foo
        | Foo5335.Bar -> None
