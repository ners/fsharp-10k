namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo714 =
    | Foo of Foo713
    | Bar

[<RequireQualifiedAccess>]
module Foo714 =
    let foo: Foo714 = Foo714.Foo Foo713.foo

    let tryGetFoo (foo: Foo714) : Foo713 option =
        match foo with
        | Foo714.Foo foo -> Some foo
        | Foo714.Bar -> None
