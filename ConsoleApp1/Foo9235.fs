namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9235 =
    | Foo of Foo9234
    | Bar

[<RequireQualifiedAccess>]
module Foo9235 =
    let foo: Foo9235 = Foo9235.Foo Foo9234.foo

    let tryGetFoo (foo: Foo9235) : Foo9234 option =
        match foo with
        | Foo9235.Foo foo -> Some foo
        | Foo9235.Bar -> None
