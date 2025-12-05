namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2964 =
    | Foo of Foo2963
    | Bar

[<RequireQualifiedAccess>]
module Foo2964 =
    let foo: Foo2964 = Foo2964.Foo Foo2963.foo

    let tryGetFoo (foo: Foo2964) : Foo2963 option =
        match foo with
        | Foo2964.Foo foo -> Some foo
        | Foo2964.Bar -> None
