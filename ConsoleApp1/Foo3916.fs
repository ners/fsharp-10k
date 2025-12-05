namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3916 =
    | Foo of Foo3915
    | Bar

[<RequireQualifiedAccess>]
module Foo3916 =
    let foo: Foo3916 = Foo3916.Foo Foo3915.foo

    let tryGetFoo (foo: Foo3916) : Foo3915 option =
        match foo with
        | Foo3916.Foo foo -> Some foo
        | Foo3916.Bar -> None
