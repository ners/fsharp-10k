namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9392 =
    | Foo of Foo9391
    | Bar

[<RequireQualifiedAccess>]
module Foo9392 =
    let foo: Foo9392 = Foo9392.Foo Foo9391.foo

    let tryGetFoo (foo: Foo9392) : Foo9391 option =
        match foo with
        | Foo9392.Foo foo -> Some foo
        | Foo9392.Bar -> None
