namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8056 =
    | Foo of Foo8055
    | Bar

[<RequireQualifiedAccess>]
module Foo8056 =
    let foo: Foo8056 = Foo8056.Foo Foo8055.foo

    let tryGetFoo (foo: Foo8056) : Foo8055 option =
        match foo with
        | Foo8056.Foo foo -> Some foo
        | Foo8056.Bar -> None
