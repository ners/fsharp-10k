namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9527 =
    | Foo of Foo9526
    | Bar

[<RequireQualifiedAccess>]
module Foo9527 =
    let foo: Foo9527 = Foo9527.Foo Foo9526.foo

    let tryGetFoo (foo: Foo9527) : Foo9526 option =
        match foo with
        | Foo9527.Foo foo -> Some foo
        | Foo9527.Bar -> None
