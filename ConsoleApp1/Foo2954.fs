namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2954 =
    | Foo of Foo2953
    | Bar

[<RequireQualifiedAccess>]
module Foo2954 =
    let foo: Foo2954 = Foo2954.Foo Foo2953.foo

    let tryGetFoo (foo: Foo2954) : Foo2953 option =
        match foo with
        | Foo2954.Foo foo -> Some foo
        | Foo2954.Bar -> None
