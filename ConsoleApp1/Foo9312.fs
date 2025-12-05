namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9312 =
    | Foo of Foo9311
    | Bar

[<RequireQualifiedAccess>]
module Foo9312 =
    let foo: Foo9312 = Foo9312.Foo Foo9311.foo

    let tryGetFoo (foo: Foo9312) : Foo9311 option =
        match foo with
        | Foo9312.Foo foo -> Some foo
        | Foo9312.Bar -> None
