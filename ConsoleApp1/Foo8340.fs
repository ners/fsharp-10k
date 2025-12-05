namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8340 =
    | Foo of Foo8339
    | Bar

[<RequireQualifiedAccess>]
module Foo8340 =
    let foo: Foo8340 = Foo8340.Foo Foo8339.foo

    let tryGetFoo (foo: Foo8340) : Foo8339 option =
        match foo with
        | Foo8340.Foo foo -> Some foo
        | Foo8340.Bar -> None
