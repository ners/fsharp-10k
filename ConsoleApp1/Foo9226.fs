namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9226 =
    | Foo of Foo9225
    | Bar

[<RequireQualifiedAccess>]
module Foo9226 =
    let foo: Foo9226 = Foo9226.Foo Foo9225.foo

    let tryGetFoo (foo: Foo9226) : Foo9225 option =
        match foo with
        | Foo9226.Foo foo -> Some foo
        | Foo9226.Bar -> None
