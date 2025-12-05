namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2977 =
    | Foo of Foo2976
    | Bar

[<RequireQualifiedAccess>]
module Foo2977 =
    let foo: Foo2977 = Foo2977.Foo Foo2976.foo

    let tryGetFoo (foo: Foo2977) : Foo2976 option =
        match foo with
        | Foo2977.Foo foo -> Some foo
        | Foo2977.Bar -> None
