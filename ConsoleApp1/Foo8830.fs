namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8830 =
    | Foo of Foo8829
    | Bar

[<RequireQualifiedAccess>]
module Foo8830 =
    let foo: Foo8830 = Foo8830.Foo Foo8829.foo

    let tryGetFoo (foo: Foo8830) : Foo8829 option =
        match foo with
        | Foo8830.Foo foo -> Some foo
        | Foo8830.Bar -> None
