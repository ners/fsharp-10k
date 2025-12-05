namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9194 =
    | Foo of Foo9193
    | Bar

[<RequireQualifiedAccess>]
module Foo9194 =
    let foo: Foo9194 = Foo9194.Foo Foo9193.foo

    let tryGetFoo (foo: Foo9194) : Foo9193 option =
        match foo with
        | Foo9194.Foo foo -> Some foo
        | Foo9194.Bar -> None
