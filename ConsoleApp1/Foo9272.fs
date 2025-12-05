namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9272 =
    | Foo of Foo9271
    | Bar

[<RequireQualifiedAccess>]
module Foo9272 =
    let foo: Foo9272 = Foo9272.Foo Foo9271.foo

    let tryGetFoo (foo: Foo9272) : Foo9271 option =
        match foo with
        | Foo9272.Foo foo -> Some foo
        | Foo9272.Bar -> None
