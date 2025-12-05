namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9917 =
    | Foo of Foo9916
    | Bar

[<RequireQualifiedAccess>]
module Foo9917 =
    let foo: Foo9917 = Foo9917.Foo Foo9916.foo

    let tryGetFoo (foo: Foo9917) : Foo9916 option =
        match foo with
        | Foo9917.Foo foo -> Some foo
        | Foo9917.Bar -> None
