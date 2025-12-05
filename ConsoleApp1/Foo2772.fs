namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2772 =
    | Foo of Foo2771
    | Bar

[<RequireQualifiedAccess>]
module Foo2772 =
    let foo: Foo2772 = Foo2772.Foo Foo2771.foo

    let tryGetFoo (foo: Foo2772) : Foo2771 option =
        match foo with
        | Foo2772.Foo foo -> Some foo
        | Foo2772.Bar -> None
