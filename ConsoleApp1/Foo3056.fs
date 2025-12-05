namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3056 =
    | Foo of Foo3055
    | Bar

[<RequireQualifiedAccess>]
module Foo3056 =
    let foo: Foo3056 = Foo3056.Foo Foo3055.foo

    let tryGetFoo (foo: Foo3056) : Foo3055 option =
        match foo with
        | Foo3056.Foo foo -> Some foo
        | Foo3056.Bar -> None
