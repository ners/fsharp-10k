namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9128 =
    | Foo of Foo9127
    | Bar

[<RequireQualifiedAccess>]
module Foo9128 =
    let foo: Foo9128 = Foo9128.Foo Foo9127.foo

    let tryGetFoo (foo: Foo9128) : Foo9127 option =
        match foo with
        | Foo9128.Foo foo -> Some foo
        | Foo9128.Bar -> None
