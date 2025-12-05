namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2917 =
    | Foo of Foo2916
    | Bar

[<RequireQualifiedAccess>]
module Foo2917 =
    let foo: Foo2917 = Foo2917.Foo Foo2916.foo

    let tryGetFoo (foo: Foo2917) : Foo2916 option =
        match foo with
        | Foo2917.Foo foo -> Some foo
        | Foo2917.Bar -> None
