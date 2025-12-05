namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5122 =
    | Foo of Foo5121
    | Bar

[<RequireQualifiedAccess>]
module Foo5122 =
    let foo: Foo5122 = Foo5122.Foo Foo5121.foo

    let tryGetFoo (foo: Foo5122) : Foo5121 option =
        match foo with
        | Foo5122.Foo foo -> Some foo
        | Foo5122.Bar -> None
