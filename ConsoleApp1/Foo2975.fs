namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2975 =
    | Foo of Foo2974
    | Bar

[<RequireQualifiedAccess>]
module Foo2975 =
    let foo: Foo2975 = Foo2975.Foo Foo2974.foo

    let tryGetFoo (foo: Foo2975) : Foo2974 option =
        match foo with
        | Foo2975.Foo foo -> Some foo
        | Foo2975.Bar -> None
