namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8113 =
    | Foo of Foo8112
    | Bar

[<RequireQualifiedAccess>]
module Foo8113 =
    let foo: Foo8113 = Foo8113.Foo Foo8112.foo

    let tryGetFoo (foo: Foo8113) : Foo8112 option =
        match foo with
        | Foo8113.Foo foo -> Some foo
        | Foo8113.Bar -> None
