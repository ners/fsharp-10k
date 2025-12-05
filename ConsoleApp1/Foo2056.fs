namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2056 =
    | Foo of Foo2055
    | Bar

[<RequireQualifiedAccess>]
module Foo2056 =
    let foo: Foo2056 = Foo2056.Foo Foo2055.foo

    let tryGetFoo (foo: Foo2056) : Foo2055 option =
        match foo with
        | Foo2056.Foo foo -> Some foo
        | Foo2056.Bar -> None
