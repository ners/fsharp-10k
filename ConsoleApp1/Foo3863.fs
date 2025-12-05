namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3863 =
    | Foo of Foo3862
    | Bar

[<RequireQualifiedAccess>]
module Foo3863 =
    let foo: Foo3863 = Foo3863.Foo Foo3862.foo

    let tryGetFoo (foo: Foo3863) : Foo3862 option =
        match foo with
        | Foo3863.Foo foo -> Some foo
        | Foo3863.Bar -> None
