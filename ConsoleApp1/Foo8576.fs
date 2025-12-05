namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8576 =
    | Foo of Foo8575
    | Bar

[<RequireQualifiedAccess>]
module Foo8576 =
    let foo: Foo8576 = Foo8576.Foo Foo8575.foo

    let tryGetFoo (foo: Foo8576) : Foo8575 option =
        match foo with
        | Foo8576.Foo foo -> Some foo
        | Foo8576.Bar -> None
