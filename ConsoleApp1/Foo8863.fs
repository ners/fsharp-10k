namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8863 =
    | Foo of Foo8862
    | Bar

[<RequireQualifiedAccess>]
module Foo8863 =
    let foo: Foo8863 = Foo8863.Foo Foo8862.foo

    let tryGetFoo (foo: Foo8863) : Foo8862 option =
        match foo with
        | Foo8863.Foo foo -> Some foo
        | Foo8863.Bar -> None
