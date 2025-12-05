namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8714 =
    | Foo of Foo8713
    | Bar

[<RequireQualifiedAccess>]
module Foo8714 =
    let foo: Foo8714 = Foo8714.Foo Foo8713.foo

    let tryGetFoo (foo: Foo8714) : Foo8713 option =
        match foo with
        | Foo8714.Foo foo -> Some foo
        | Foo8714.Bar -> None
