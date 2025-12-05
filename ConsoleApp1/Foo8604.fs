namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8604 =
    | Foo of Foo8603
    | Bar

[<RequireQualifiedAccess>]
module Foo8604 =
    let foo: Foo8604 = Foo8604.Foo Foo8603.foo

    let tryGetFoo (foo: Foo8604) : Foo8603 option =
        match foo with
        | Foo8604.Foo foo -> Some foo
        | Foo8604.Bar -> None
