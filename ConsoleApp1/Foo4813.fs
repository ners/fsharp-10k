namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4813 =
    | Foo of Foo4812
    | Bar

[<RequireQualifiedAccess>]
module Foo4813 =
    let foo: Foo4813 = Foo4813.Foo Foo4812.foo

    let tryGetFoo (foo: Foo4813) : Foo4812 option =
        match foo with
        | Foo4813.Foo foo -> Some foo
        | Foo4813.Bar -> None
