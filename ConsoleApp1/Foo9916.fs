namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9916 =
    | Foo of Foo9915
    | Bar

[<RequireQualifiedAccess>]
module Foo9916 =
    let foo: Foo9916 = Foo9916.Foo Foo9915.foo

    let tryGetFoo (foo: Foo9916) : Foo9915 option =
        match foo with
        | Foo9916.Foo foo -> Some foo
        | Foo9916.Bar -> None
