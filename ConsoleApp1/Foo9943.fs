namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9943 =
    | Foo of Foo9942
    | Bar

[<RequireQualifiedAccess>]
module Foo9943 =
    let foo: Foo9943 = Foo9943.Foo Foo9942.foo

    let tryGetFoo (foo: Foo9943) : Foo9942 option =
        match foo with
        | Foo9943.Foo foo -> Some foo
        | Foo9943.Bar -> None
