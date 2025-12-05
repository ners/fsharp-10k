namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9810 =
    | Foo of Foo9809
    | Bar

[<RequireQualifiedAccess>]
module Foo9810 =
    let foo: Foo9810 = Foo9810.Foo Foo9809.foo

    let tryGetFoo (foo: Foo9810) : Foo9809 option =
        match foo with
        | Foo9810.Foo foo -> Some foo
        | Foo9810.Bar -> None
