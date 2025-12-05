namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4863 =
    | Foo of Foo4862
    | Bar

[<RequireQualifiedAccess>]
module Foo4863 =
    let foo: Foo4863 = Foo4863.Foo Foo4862.foo

    let tryGetFoo (foo: Foo4863) : Foo4862 option =
        match foo with
        | Foo4863.Foo foo -> Some foo
        | Foo4863.Bar -> None
