namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8341 =
    | Foo of Foo8340
    | Bar

[<RequireQualifiedAccess>]
module Foo8341 =
    let foo: Foo8341 = Foo8341.Foo Foo8340.foo

    let tryGetFoo (foo: Foo8341) : Foo8340 option =
        match foo with
        | Foo8341.Foo foo -> Some foo
        | Foo8341.Bar -> None
