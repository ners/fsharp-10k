namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5916 =
    | Foo of Foo5915
    | Bar

[<RequireQualifiedAccess>]
module Foo5916 =
    let foo: Foo5916 = Foo5916.Foo Foo5915.foo

    let tryGetFoo (foo: Foo5916) : Foo5915 option =
        match foo with
        | Foo5916.Foo foo -> Some foo
        | Foo5916.Bar -> None
