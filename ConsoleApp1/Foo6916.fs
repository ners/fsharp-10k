namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6916 =
    | Foo of Foo6915
    | Bar

[<RequireQualifiedAccess>]
module Foo6916 =
    let foo: Foo6916 = Foo6916.Foo Foo6915.foo

    let tryGetFoo (foo: Foo6916) : Foo6915 option =
        match foo with
        | Foo6916.Foo foo -> Some foo
        | Foo6916.Bar -> None
