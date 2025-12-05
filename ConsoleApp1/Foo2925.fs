namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2925 =
    | Foo of Foo2924
    | Bar

[<RequireQualifiedAccess>]
module Foo2925 =
    let foo: Foo2925 = Foo2925.Foo Foo2924.foo

    let tryGetFoo (foo: Foo2925) : Foo2924 option =
        match foo with
        | Foo2925.Foo foo -> Some foo
        | Foo2925.Bar -> None
