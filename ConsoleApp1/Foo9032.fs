namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9032 =
    | Foo of Foo9031
    | Bar

[<RequireQualifiedAccess>]
module Foo9032 =
    let foo: Foo9032 = Foo9032.Foo Foo9031.foo

    let tryGetFoo (foo: Foo9032) : Foo9031 option =
        match foo with
        | Foo9032.Foo foo -> Some foo
        | Foo9032.Bar -> None
