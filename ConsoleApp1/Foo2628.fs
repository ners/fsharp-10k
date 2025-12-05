namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2628 =
    | Foo of Foo2627
    | Bar

[<RequireQualifiedAccess>]
module Foo2628 =
    let foo: Foo2628 = Foo2628.Foo Foo2627.foo

    let tryGetFoo (foo: Foo2628) : Foo2627 option =
        match foo with
        | Foo2628.Foo foo -> Some foo
        | Foo2628.Bar -> None
