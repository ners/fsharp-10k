namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8759 =
    | Foo of Foo8758
    | Bar

[<RequireQualifiedAccess>]
module Foo8759 =
    let foo: Foo8759 = Foo8759.Foo Foo8758.foo

    let tryGetFoo (foo: Foo8759) : Foo8758 option =
        match foo with
        | Foo8759.Foo foo -> Some foo
        | Foo8759.Bar -> None
