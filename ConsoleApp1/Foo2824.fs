namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2824 =
    | Foo of Foo2823
    | Bar

[<RequireQualifiedAccess>]
module Foo2824 =
    let foo: Foo2824 = Foo2824.Foo Foo2823.foo

    let tryGetFoo (foo: Foo2824) : Foo2823 option =
        match foo with
        | Foo2824.Foo foo -> Some foo
        | Foo2824.Bar -> None
