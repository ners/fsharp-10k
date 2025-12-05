namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8637 =
    | Foo of Foo8636
    | Bar

[<RequireQualifiedAccess>]
module Foo8637 =
    let foo: Foo8637 = Foo8637.Foo Foo8636.foo

    let tryGetFoo (foo: Foo8637) : Foo8636 option =
        match foo with
        | Foo8637.Foo foo -> Some foo
        | Foo8637.Bar -> None
