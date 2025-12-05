namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8793 =
    | Foo of Foo8792
    | Bar

[<RequireQualifiedAccess>]
module Foo8793 =
    let foo: Foo8793 = Foo8793.Foo Foo8792.foo

    let tryGetFoo (foo: Foo8793) : Foo8792 option =
        match foo with
        | Foo8793.Foo foo -> Some foo
        | Foo8793.Bar -> None
