namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2976 =
    | Foo of Foo2975
    | Bar

[<RequireQualifiedAccess>]
module Foo2976 =
    let foo: Foo2976 = Foo2976.Foo Foo2975.foo

    let tryGetFoo (foo: Foo2976) : Foo2975 option =
        match foo with
        | Foo2976.Foo foo -> Some foo
        | Foo2976.Bar -> None
