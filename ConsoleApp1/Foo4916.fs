namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4916 =
    | Foo of Foo4915
    | Bar

[<RequireQualifiedAccess>]
module Foo4916 =
    let foo: Foo4916 = Foo4916.Foo Foo4915.foo

    let tryGetFoo (foo: Foo4916) : Foo4915 option =
        match foo with
        | Foo4916.Foo foo -> Some foo
        | Foo4916.Bar -> None
