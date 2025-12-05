namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9404 =
    | Foo of Foo9403
    | Bar

[<RequireQualifiedAccess>]
module Foo9404 =
    let foo: Foo9404 = Foo9404.Foo Foo9403.foo

    let tryGetFoo (foo: Foo9404) : Foo9403 option =
        match foo with
        | Foo9404.Foo foo -> Some foo
        | Foo9404.Bar -> None
