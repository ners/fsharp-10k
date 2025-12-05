namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4962 =
    | Foo of Foo4961
    | Bar

[<RequireQualifiedAccess>]
module Foo4962 =
    let foo: Foo4962 = Foo4962.Foo Foo4961.foo

    let tryGetFoo (foo: Foo4962) : Foo4961 option =
        match foo with
        | Foo4962.Foo foo -> Some foo
        | Foo4962.Bar -> None
