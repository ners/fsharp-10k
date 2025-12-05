namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2511 =
    | Foo of Foo2510
    | Bar

[<RequireQualifiedAccess>]
module Foo2511 =
    let foo: Foo2511 = Foo2511.Foo Foo2510.foo

    let tryGetFoo (foo: Foo2511) : Foo2510 option =
        match foo with
        | Foo2511.Foo foo -> Some foo
        | Foo2511.Bar -> None
