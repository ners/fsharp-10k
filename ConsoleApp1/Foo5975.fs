namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5975 =
    | Foo of Foo5974
    | Bar

[<RequireQualifiedAccess>]
module Foo5975 =
    let foo: Foo5975 = Foo5975.Foo Foo5974.foo

    let tryGetFoo (foo: Foo5975) : Foo5974 option =
        match foo with
        | Foo5975.Foo foo -> Some foo
        | Foo5975.Bar -> None
