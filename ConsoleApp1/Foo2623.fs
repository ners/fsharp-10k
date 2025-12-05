namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2623 =
    | Foo of Foo2622
    | Bar

[<RequireQualifiedAccess>]
module Foo2623 =
    let foo: Foo2623 = Foo2623.Foo Foo2622.foo

    let tryGetFoo (foo: Foo2623) : Foo2622 option =
        match foo with
        | Foo2623.Foo foo -> Some foo
        | Foo2623.Bar -> None
