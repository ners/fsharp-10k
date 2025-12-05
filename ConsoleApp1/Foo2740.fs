namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2740 =
    | Foo of Foo2739
    | Bar

[<RequireQualifiedAccess>]
module Foo2740 =
    let foo: Foo2740 = Foo2740.Foo Foo2739.foo

    let tryGetFoo (foo: Foo2740) : Foo2739 option =
        match foo with
        | Foo2740.Foo foo -> Some foo
        | Foo2740.Bar -> None
