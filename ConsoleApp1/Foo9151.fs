namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9151 =
    | Foo of Foo9150
    | Bar

[<RequireQualifiedAccess>]
module Foo9151 =
    let foo: Foo9151 = Foo9151.Foo Foo9150.foo

    let tryGetFoo (foo: Foo9151) : Foo9150 option =
        match foo with
        | Foo9151.Foo foo -> Some foo
        | Foo9151.Bar -> None
