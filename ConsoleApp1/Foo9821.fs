namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9821 =
    | Foo of Foo9820
    | Bar

[<RequireQualifiedAccess>]
module Foo9821 =
    let foo: Foo9821 = Foo9821.Foo Foo9820.foo

    let tryGetFoo (foo: Foo9821) : Foo9820 option =
        match foo with
        | Foo9821.Foo foo -> Some foo
        | Foo9821.Bar -> None
