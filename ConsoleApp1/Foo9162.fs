namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9162 =
    | Foo of Foo9161
    | Bar

[<RequireQualifiedAccess>]
module Foo9162 =
    let foo: Foo9162 = Foo9162.Foo Foo9161.foo

    let tryGetFoo (foo: Foo9162) : Foo9161 option =
        match foo with
        | Foo9162.Foo foo -> Some foo
        | Foo9162.Bar -> None
