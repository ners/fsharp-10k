namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9003 =
    | Foo of Foo9002
    | Bar

[<RequireQualifiedAccess>]
module Foo9003 =
    let foo: Foo9003 = Foo9003.Foo Foo9002.foo

    let tryGetFoo (foo: Foo9003) : Foo9002 option =
        match foo with
        | Foo9003.Foo foo -> Some foo
        | Foo9003.Bar -> None
