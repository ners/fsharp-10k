namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9824 =
    | Foo of Foo9823
    | Bar

[<RequireQualifiedAccess>]
module Foo9824 =
    let foo: Foo9824 = Foo9824.Foo Foo9823.foo

    let tryGetFoo (foo: Foo9824) : Foo9823 option =
        match foo with
        | Foo9824.Foo foo -> Some foo
        | Foo9824.Bar -> None
