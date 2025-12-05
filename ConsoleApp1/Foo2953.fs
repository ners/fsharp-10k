namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2953 =
    | Foo of Foo2952
    | Bar

[<RequireQualifiedAccess>]
module Foo2953 =
    let foo: Foo2953 = Foo2953.Foo Foo2952.foo

    let tryGetFoo (foo: Foo2953) : Foo2952 option =
        match foo with
        | Foo2953.Foo foo -> Some foo
        | Foo2953.Bar -> None
