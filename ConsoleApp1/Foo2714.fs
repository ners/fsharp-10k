namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2714 =
    | Foo of Foo2713
    | Bar

[<RequireQualifiedAccess>]
module Foo2714 =
    let foo: Foo2714 = Foo2714.Foo Foo2713.foo

    let tryGetFoo (foo: Foo2714) : Foo2713 option =
        match foo with
        | Foo2714.Foo foo -> Some foo
        | Foo2714.Bar -> None
