namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9002 =
    | Foo of Foo9001
    | Bar

[<RequireQualifiedAccess>]
module Foo9002 =
    let foo: Foo9002 = Foo9002.Foo Foo9001.foo

    let tryGetFoo (foo: Foo9002) : Foo9001 option =
        match foo with
        | Foo9002.Foo foo -> Some foo
        | Foo9002.Bar -> None
