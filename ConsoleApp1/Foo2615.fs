namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2615 =
    | Foo of Foo2614
    | Bar

[<RequireQualifiedAccess>]
module Foo2615 =
    let foo: Foo2615 = Foo2615.Foo Foo2614.foo

    let tryGetFoo (foo: Foo2615) : Foo2614 option =
        match foo with
        | Foo2615.Foo foo -> Some foo
        | Foo2615.Bar -> None
