namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3917 =
    | Foo of Foo3916
    | Bar

[<RequireQualifiedAccess>]
module Foo3917 =
    let foo: Foo3917 = Foo3917.Foo Foo3916.foo

    let tryGetFoo (foo: Foo3917) : Foo3916 option =
        match foo with
        | Foo3917.Foo foo -> Some foo
        | Foo3917.Bar -> None
