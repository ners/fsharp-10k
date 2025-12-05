namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9056 =
    | Foo of Foo9055
    | Bar

[<RequireQualifiedAccess>]
module Foo9056 =
    let foo: Foo9056 = Foo9056.Foo Foo9055.foo

    let tryGetFoo (foo: Foo9056) : Foo9055 option =
        match foo with
        | Foo9056.Foo foo -> Some foo
        | Foo9056.Bar -> None
