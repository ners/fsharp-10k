namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5357 =
    | Foo of Foo5356
    | Bar

[<RequireQualifiedAccess>]
module Foo5357 =
    let foo: Foo5357 = Foo5357.Foo Foo5356.foo

    let tryGetFoo (foo: Foo5357) : Foo5356 option =
        match foo with
        | Foo5357.Foo foo -> Some foo
        | Foo5357.Bar -> None
