namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9222 =
    | Foo of Foo9221
    | Bar

[<RequireQualifiedAccess>]
module Foo9222 =
    let foo: Foo9222 = Foo9222.Foo Foo9221.foo

    let tryGetFoo (foo: Foo9222) : Foo9221 option =
        match foo with
        | Foo9222.Foo foo -> Some foo
        | Foo9222.Bar -> None
