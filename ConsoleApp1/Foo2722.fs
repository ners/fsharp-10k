namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2722 =
    | Foo of Foo2721
    | Bar

[<RequireQualifiedAccess>]
module Foo2722 =
    let foo: Foo2722 = Foo2722.Foo Foo2721.foo

    let tryGetFoo (foo: Foo2722) : Foo2721 option =
        match foo with
        | Foo2722.Foo foo -> Some foo
        | Foo2722.Bar -> None
