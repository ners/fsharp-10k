namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9292 =
    | Foo of Foo9291
    | Bar

[<RequireQualifiedAccess>]
module Foo9292 =
    let foo: Foo9292 = Foo9292.Foo Foo9291.foo

    let tryGetFoo (foo: Foo9292) : Foo9291 option =
        match foo with
        | Foo9292.Foo foo -> Some foo
        | Foo9292.Bar -> None
