namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2916 =
    | Foo of Foo2915
    | Bar

[<RequireQualifiedAccess>]
module Foo2916 =
    let foo: Foo2916 = Foo2916.Foo Foo2915.foo

    let tryGetFoo (foo: Foo2916) : Foo2915 option =
        match foo with
        | Foo2916.Foo foo -> Some foo
        | Foo2916.Bar -> None
