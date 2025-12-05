namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2610 =
    | Foo of Foo2609
    | Bar

[<RequireQualifiedAccess>]
module Foo2610 =
    let foo: Foo2610 = Foo2610.Foo Foo2609.foo

    let tryGetFoo (foo: Foo2610) : Foo2609 option =
        match foo with
        | Foo2610.Foo foo -> Some foo
        | Foo2610.Bar -> None
