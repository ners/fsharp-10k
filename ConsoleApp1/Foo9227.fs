namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9227 =
    | Foo of Foo9226
    | Bar

[<RequireQualifiedAccess>]
module Foo9227 =
    let foo: Foo9227 = Foo9227.Foo Foo9226.foo

    let tryGetFoo (foo: Foo9227) : Foo9226 option =
        match foo with
        | Foo9227.Foo foo -> Some foo
        | Foo9227.Bar -> None
