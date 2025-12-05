namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8691 =
    | Foo of Foo8690
    | Bar

[<RequireQualifiedAccess>]
module Foo8691 =
    let foo: Foo8691 = Foo8691.Foo Foo8690.foo

    let tryGetFoo (foo: Foo8691) : Foo8690 option =
        match foo with
        | Foo8691.Foo foo -> Some foo
        | Foo8691.Bar -> None
