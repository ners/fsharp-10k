namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8837 =
    | Foo of Foo8836
    | Bar

[<RequireQualifiedAccess>]
module Foo8837 =
    let foo: Foo8837 = Foo8837.Foo Foo8836.foo

    let tryGetFoo (foo: Foo8837) : Foo8836 option =
        match foo with
        | Foo8837.Foo foo -> Some foo
        | Foo8837.Bar -> None
