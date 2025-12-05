namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5056 =
    | Foo of Foo5055
    | Bar

[<RequireQualifiedAccess>]
module Foo5056 =
    let foo: Foo5056 = Foo5056.Foo Foo5055.foo

    let tryGetFoo (foo: Foo5056) : Foo5055 option =
        match foo with
        | Foo5056.Foo foo -> Some foo
        | Foo5056.Bar -> None
