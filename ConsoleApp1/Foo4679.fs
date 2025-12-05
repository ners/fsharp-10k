namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4679 =
    | Foo of Foo4678
    | Bar

[<RequireQualifiedAccess>]
module Foo4679 =
    let foo: Foo4679 = Foo4679.Foo Foo4678.foo

    let tryGetFoo (foo: Foo4679) : Foo4678 option =
        match foo with
        | Foo4679.Foo foo -> Some foo
        | Foo4679.Bar -> None
